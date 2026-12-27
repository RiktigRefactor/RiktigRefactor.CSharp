using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.IntroduceParameter;

/// <summary>The expression as an argument of one call, or why the call can't pass it.</summary>
public record IntroducedArgument(SourceEdit? Edit, RefusalReason? Problem)
{
    const string ExtractFirst = "Extract the argument into a variable first (`extract-variable`).";

    public static IntroducedArgument Write(FunctionCall call, IntroducedExpression expression, string newName, CancellationToken cancellationToken)
    {
        IntroducedArgument Refuse(string code, string message, string? suggestion = null) => new(null, new RefusalReason(code, message, Ranges.FromLocation(call.Node.GetLocation()), suggestion));

        var list = ((InvocationExpressionSyntax)call.Node).ArgumentList;
        var isReduced = call.Operations.Any(call.IsReceiver);
        var place = expression.Ordinal - (isReduced ? 1 : 0);
        var positional = list.Arguments.TakeWhile(argument => argument.NameColon is null).Count();
        var isInMiddle = positional > place;
        if (!expression.IsConstant && FindProblemWithTiming(call, expression, isInMiddle, cancellationToken) is var (code, message))
        {
            return Refuse(code, message);
        }

        var (pieces, substitutionProblem) = PiecesFor(call, expression, cancellationToken);
        if (pieces is null)
        {
            return substitutionProblem is null ? Refuse(RefusalCodes.UnsupportedConstruct, "The expression has a construct that can't be copied and checked, such as a comment with a directive.") : Refuse(substitutionProblem.Value.Code, substitutionProblem.Value.Message, ExtractFirst);
        }

        if (list.Arguments.Count == 0)
        {
            return new(SourceEdit.Insert(call.Document, list.OpenParenToken.Span.End, [.. pieces]), null);
        }

        if (isInMiddle)
        {
            return new(place == 0
                ? SourceEdit.Insert(call.Document, list.Arguments[0].SpanStart, [.. pieces, new LiteralPiece(", ")])
                : SourceEdit.Insert(call.Document, list.Arguments[place - 1].Span.End, [new LiteralPiece(Separator(list.Arguments[place - 1], list.Arguments.Count > 1)), .. pieces]), null);
        }

        SourcePiece[] name = positional < list.Arguments.Count ? [new NamePiece(newName, new BindsToDeclaration(IntroduceParameterRefactoring.Anchor)), new LiteralPiece(": ")] : [];
        return new(SourceEdit.Insert(call.Document, list.Arguments[^1].Span.End, [new LiteralPiece(Separator(list.Arguments[^1], list.Arguments.Count > 1)), .. name, .. pieces]), null);
    }

    /// <summary>The comma, and the line break and indentation of the item before when each has a line of its own.</summary>
    public static string Separator(SyntaxNode before, bool hasSeveral)
    {
        var text = before.SyntaxTree.GetText();
        var line = text.Lines.GetLineFromPosition(before.SpanStart);
        var indentation = text.ToString(Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(line.Start, before.SpanStart));
        return hasSeveral && indentation.Length > 0 && indentation.Trim().Length == 0 && before.GetFirstToken().GetPreviousToken().IsKind(SyntaxKind.CommaToken)
            ? "," + text.ToString(Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(line.End, line.EndIncludingLineBreak)) + indentation
            : ", ";
    }

    /// <summary>What a call does between its last argument and the body: it looks at the receiver, and may start the function's type.</summary>
    static (string Code, string Message)? FindProblemWithTiming(FunctionCall call, IntroducedExpression expression, bool isInMiddle, CancellationToken cancellationToken)
    {
        if (call.Model.Compilation != expression.Model.Compilation)
        {
            return (RefusalCodes.UnsupportedConstruct, "The call is in another project, whose compiler options may differ, and the expression is not a constant.");
        }

        if (call.Node.Ancestors().Any(ancestor => ancestor is CheckedExpressionSyntax or CheckedStatementSyntax))
        {
            return (RefusalCodes.ArithmeticContext, "The call is inside `checked` or `unchecked`, which does not cover the function's body now, and would cover the expression.");
        }

        if (isInMiddle)
        {
            return (RefusalCodes.EvaluationOrder, "The call passes an optional or `params` parameter after the new one, which would be evaluated after the expression.");
        }

        var function = expression.Function;
        if (expression.RunsCode && function is { MethodKind: MethodKind.Ordinary, IsStatic: false } && !function.ContainingType.IsValueType && !IsOnThis(call))
        {
            return (RefusalCodes.ReceiverMayBeNull, "The call is on another object, which may be null, and then the expression would run where it did not.");
        }

        var caller = call.Node.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault() is { } declaration ? call.Model.GetDeclaredSymbol(declaration, cancellationToken) : null;
        return !SymbolEqualityComparer.Default.Equals(caller, function.ContainingType) && StaticInitialization.FindStaticConstructor(function.ContainingType) is not null
            ? (RefusalCodes.InitializationOrder, "The function's type has a static constructor, which the call starts, and the expression would run before it.")
            : null;
    }

    static bool IsOnThis(FunctionCall call)
        => ((InvocationExpressionSyntax)call.Node).Expression is SimpleNameSyntax or MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax or BaseExpressionSyntax };

    /// <summary>The expression with the call's arguments in place of the parameters.</summary>
    static (List<SourcePiece>? Pieces, (string Code, string Message)? Problem) PiecesFor(FunctionCall call, IntroducedExpression expression, CancellationToken cancellationToken)
    {
        var function = expression.Function.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken);
        var parameters = expression.Function.Parameters.ToDictionary(AnchorFor, parameter => parameter, StringComparer.Ordinal);
        if (RepeatedCode.Pieces([.. expression.Selected.DescendantTokens()], expression.Model, function, AnchorFor, 0, new RepeatedCode.CopyOptions(false, true, true), cancellationToken) is not { } copied)
        {
            return (null, null);
        }

        if (!expression.IsConstant && NamesInstance(expression, cancellationToken) && !IsOnThis(call))
        {
            return (null, (RefusalCodes.ReceiverNotVariable, "The expression uses the object of the function, and the call is on another object."));
        }

        var pieces = new List<SourcePiece>();
        foreach (var piece in copied)
        {
            if (piece is not NamePiece { Expected: BindsToDeclaration { Anchor: var anchor } })
            {
                pieces.Add(piece);
                continue;
            }

            if (!parameters.TryGetValue(anchor, out var parameter))
            {
                return (null, null);
            }

            if (ArgumentFor(call, parameter, cancellationToken) is not { } argument)
            {
                return (null, (RefusalCodes.ArgumentNotRepeatable, $"The expression reads `{parameter.Name}`, and what this call passes for it can't be written twice: it is not a literal, or a variable of the same type that nothing else in the call changes."));
            }

            pieces.AddRange(argument);
        }

        return (pieces, null);
    }

    static string AnchorFor(ISymbol symbol) => $"introduce-parameter-{symbol.Name}-{symbol.Locations[0].SourceSpan.Start}";

    static bool NamesInstance(IntroducedExpression expression, CancellationToken cancellationToken)
        => WrittenOperations.Of(expression.Model, expression.Selected, cancellationToken)!.DescendantsAndSelf().Any(operation => operation is IInstanceReferenceOperation);

    static IReadOnlyList<SourcePiece>? ArgumentFor(FunctionCall call, IParameterSymbol parameter, CancellationToken cancellationToken)
    {
        var passed = call.Operations.FirstOrDefault(operation => ArgumentPlan.ParameterIndexOf(operation) == parameter.Ordinal);
        if (passed is not { ArgumentKind: ArgumentKind.Explicit })
        {
            return null;
        }

        var value = passed.Syntax is ArgumentSyntax argument ? argument.Expression : passed.Syntax as ExpressionSyntax;
        if (value is null || call.Model.GetTypeInfo(value, cancellationToken) is not { Type: { } type } info || !SymbolEqualityComparer.Default.Equals(type, parameter.Type) || !SymbolEqualityComparer.Default.Equals(type, info.ConvertedType))
        {
            return null;
        }

        if (IntroducedExpression.IsLiteral(value))
        {
            return value is LiteralExpressionSyntax ? [new LiteralPiece(value.ToString())] : [new LiteralPiece("(" + value + ")")];
        }

        var isUnchanged = value is IdentifierNameSyntax name
            && call.Model.GetSymbolInfo(name, cancellationToken).Symbol is ILocalSymbol { RefKind: RefKind.None } or IParameterSymbol { RefKind: RefKind.None }
            && new VariableUses(call.Model, call.Model.GetSymbolInfo(name, cancellationToken).Symbol!, cancellationToken).IsUnchangedBy(call.Node);
        return isUnchanged ? [new NamePiece(value.ToString(), new BindsToOriginal(call.Model.GetSymbolInfo(value, cancellationToken).Symbol!))] : null;
    }
}

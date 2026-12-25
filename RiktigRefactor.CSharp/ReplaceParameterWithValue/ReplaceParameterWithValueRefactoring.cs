using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReplaceParameterWithValue;

/// <summary>
/// Replace Parameter with Value: when every call of a method passes the same literal for one parameter, the parameter becomes a local, assigned that literal as the first statement of the body, and every call drops the argument.
/// </summary>
public static class ReplaceParameterWithValueRefactoring
{
    const string Anchor = "replace-parameter-with-value-new-local";

    public static async Task<RefactoringResult> ReplaceAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (ExperimentalRefactorings.FindRefusal("Replace Parameter with Value", experimental) is { } notAllowed)
        {
            return notAllowed;
        }

        if (await InputErrors.FindRefusalAsync(solution, [documentId], cancellationToken).ConfigureAwait(false) is { } inputRefusal)
        {
            return inputRefusal;
        }

        return await EveryCopy.RefactorAsync(
            solution,
            [documentId],
            (separated, copies) => ReplaceInOneCopyAsync(separated, copies[0], position, allowCallerInfoChanges, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    static async Task<RefactoringResult> ReplaceInOneCopyAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));
        RefactoringResult Refuse(string code, string message) => RefactoringResult.Refuse(code, message, location);

        var symbol = await SymbolFinder.FindSymbolAtPositionAsync(document, position, cancellationToken).ConfigureAwait(false);
        if (symbol is not IParameterSymbol { ContainingSymbol: IMethodSymbol method } parameter)
        {
            return Refuse(RefusalCodes.NoSymbol, "The cursor is not on a method parameter or a use of one.");
        }

        if (FindProblemWithParameter(parameter, method) is { } parameterProblem)
        {
            return Refuse(parameterProblem.Code, parameterProblem.Message);
        }

        if (await FindProblemWithMethodAsync(solution, method, cancellationToken).ConfigureAwait(false) is { } methodProblem)
        {
            return Refuse(methodProblem.Code, methodProblem.Message);
        }

        if (await MemberLookups.FindAsync(solution, method, cancellationToken).ConfigureAwait(false) is { } lookup)
        {
            return RefactoringResult.Refuse(lookup);
        }

        var declaration = method.DeclaringSyntaxReferences.Single().GetSyntax(cancellationToken);
        var (parameterList, body) = declaration switch
        {
            MethodDeclarationSyntax methodSyntax => (methodSyntax.ParameterList, methodSyntax.Body),
            LocalFunctionStatementSyntax local => (local.ParameterList, local.Body),
            _ => (null, null),
        };
        if (parameterList is null || body is null)
        {
            return Refuse(RefusalCodes.NotInstanceMethod, "The method has no block body, or is not an ordinary method or local function.");
        }

        var parameterSyntax = parameterList.Parameters.Single(candidate => candidate.Identifier.Span == parameter.Locations[0].SourceSpan);
        var calls = await FindCallsAsync(solution, method, parameter, cancellationToken).ConfigureAwait(false);
        if (calls.Problem is { } callProblem)
        {
            return Refuse(callProblem.Code, callProblem.Message);
        }

        var edits = new List<SourceEdit>();
        var removed = new List<(SyntaxTree Tree, TextSpan Span)>();
        var literal = calls.Literal!;
        foreach (var call in calls.Arguments)
        {
            var span = ArgumentRemovalSpan(call);
            if (span is null)
            {
                return Refuse(RefusalCodes.PreprocessorRegion, "A directive next to an argument would be deleted.");
            }

            edits.Add(SourceEdit.Delete(solution.GetDocumentId(call.SyntaxTree)!, span.Value));
            removed.Add((call.SyntaxTree, span.Value));
        }

        if (HasDirective(parameterList))
        {
            return Refuse(RefusalCodes.PreprocessorRegion, "The parameter list has a directive.");
        }

        edits.Add(SourceEdit.Delete(documentId, ParameterRemovalSpan(parameterList, parameterSyntax)));
        edits.Add(InsertLocal(text, documentId, body, parameterSyntax, literal));
        removed.Add((parameterSyntax.SyntaxTree, parameterSyntax.Identifier.Span));
        var result = await RewriteAndVerify.RunAsync(
            solution,
            edits,
            [],
            (name, _) => removed.Any(deleted => deleted.Tree == name.SyntaxTree && deleted.Span.Contains(name.Identifier.Span)),
            [(parameter, Anchor)],
            new Dictionary<string, string>(),
            allowCallerInfoChanges,
            [],
            RewriteAndVerify.DispatchChecks,
            cancellationToken).ConfigureAwait(false);
        return result
            .WithWarnings(FrameworkUse.FindWarnings(method))
            .WithWarnings(OutsideVisibility.FindWarnings([method], "where its calls are not updated, and would no longer compile or, in a compiled assembly, find it"));
    }

    static bool HasDirective(SyntaxNode node) => node.DescendantTrivia().Any(trivia => trivia.IsDirective);

    static Problem? FindProblemWithParameter(IParameterSymbol parameter, IMethodSymbol method)
    {
        if (parameter.RefKind != RefKind.None || parameter.IsParams || parameter.IsThis || parameter.HasExplicitDefaultValue || parameter.ScopedKind != ScopedKind.None)
        {
            return new Problem(RefusalCodes.NotOrdinaryParameter, "The parameter is `ref`, `out`, `in`, `params`, `this`, `scoped` or optional.");
        }

        if (parameter.GetAttributes().Length > 0)
        {
            return new Problem(RefusalCodes.NotOrdinaryParameter, "The parameter has an attribute, which a local can't have.");
        }

        _ = method;
        return null;
    }

    static async Task<Problem?> FindProblemWithMethodAsync(Solution solution, IMethodSymbol method, CancellationToken cancellationToken)
    {
        if (method.MethodKind is not (MethodKind.Ordinary or MethodKind.LocalFunction) || method.DeclaringSyntaxReferences.Length != 1 || method.PartialImplementationPart is not null || method.PartialDefinitionPart is not null || method.IsExtern)
        {
            return new Problem(RefusalCodes.NotInstanceMethod, "The method is not an ordinary method or local function declared once, without `partial` or `extern`.");
        }

        if (method.IsVirtual || method.IsAbstract || method.IsOverride || method.ExplicitInterfaceImplementations.Length > 0 || await MethodTargets.ImplementsInterfaceMemberAsync(solution, method, cancellationToken).ConfigureAwait(false))
        {
            return new Problem(RefusalCodes.DynamicDispatch, "The method is virtual, abstract, an override, or implements an interface member, so not every call can be found.");
        }

        if (MethodRoles.FindRole(method) is { } role)
        {
            return new Problem(role.Code, role.Message);
        }

        return null;
    }

    static async Task<Calls> FindCallsAsync(Solution solution, IMethodSymbol method, IParameterSymbol parameter, CancellationToken cancellationToken)
    {
        static Calls Refused(string code, string message) => new(new Problem(code, message), [], null);
        var arguments = new List<ArgumentSyntax>();
        object? firstValue = null;
        ITypeSymbol? firstType = null;
        string? literalText = null;
        foreach (var reference in await MethodTargets.FindReferenceLocationsAsync(solution, method, cancellationToken).ConfigureAwait(false))
        {
            var root = await reference.SourceTree!.GetRootAsync(cancellationToken).ConfigureAwait(false);
            if (root.FindNode(reference.SourceSpan) is not SimpleNameSyntax name)
            {
                return Refused(RefusalCodes.MethodGroupReference, "A reference to the method is not a call.");
            }

            var callee = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : (ExpressionSyntax)name;
            if (callee.Parent is not InvocationExpressionSyntax invocation || invocation.Expression != callee)
            {
                return Refused(RefusalCodes.MethodGroupReference, "The method is used other than by calling it, such as as a delegate or in `nameof`.");
            }

            var model = (await solution.GetDocument(reference.SourceTree)!.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            if (model.GetOperation(invocation, cancellationToken) is not IInvocationOperation operation)
            {
                return Refused(RefusalCodes.CallDoesNotBind, "A call can't be analyzed.");
            }

            if (ExpressionTrees.IsInsideExpressionTreeOrQuery(model, invocation, cancellationToken))
            {
                return Refused(RefusalCodes.ExpressionTreeOrQuery, "A call is inside an expression tree or a query, whose shape would change.");
            }

            var argument = operation.Arguments.FirstOrDefault(candidate => SymbolEqualityComparer.Default.Equals(candidate.Parameter?.OriginalDefinition, parameter.OriginalDefinition));
            if (argument is not { ArgumentKind: ArgumentKind.Explicit, Syntax: ArgumentSyntax { RefKindKeyword.RawKind: (int)SyntaxKind.None } argumentSyntax })
            {
                return Refused(RefusalCodes.CallDoesNotBind, "A call does not pass the parameter as an ordinary argument, or can't be bound exactly.");
            }

            var expression = argumentSyntax.Expression;
            var isLiteral = expression is LiteralExpressionSyntax { RawKind: not (int)SyntaxKind.DefaultLiteralExpression }
                or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression or (int)SyntaxKind.UnaryPlusExpression, Operand: LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NumericLiteralExpression } };
            if (!isLiteral || model.GetConstantValue(expression, cancellationToken) is not { HasValue: true } constant)
            {
                return Refused(RefusalCodes.ArgumentNotLiteral, "An argument is not a literal number, string, character, boolean or null.");
            }

            if (!ImplicitConversions.HaveNoEffect(argument))
            {
                return Refused(RefusalCodes.EvaluationOrder, "The literal is converted to the parameter's type by code, which would run in the body instead of before the arguments after it.");
            }

            var type = model.GetTypeInfo(expression, cancellationToken).Type;
            if (literalText is null)
            {
                (firstValue, firstType, literalText) = (constant.Value, type, expression.ToString());
            }
            else if (!IsSameValue(firstValue, constant.Value) || !SymbolEqualityComparer.Default.Equals(firstType, type))
            {
                return Refused(RefusalCodes.ArgumentsDiffer, "The calls do not all pass the same literal of the same type.");
            }

            arguments.Add(argumentSyntax);
        }

        return arguments.Count == 0
            ? Refused(RefusalCodes.ArgumentsDiffer, "The method has no calls, so there is no value to move.")
            : new Calls(null, arguments, literalText);
    }

    /// <summary>`0.0` equals `-0.0`, and `1.0m` equals `1.00m`, but a program can tell them apart, such as by their text.</summary>
    static bool IsSameValue(object? first, object? second) => (first, second) switch
    {
        (double one, double other) => BitConverter.DoubleToInt64Bits(one) == BitConverter.DoubleToInt64Bits(other),
        (float one, float other) => BitConverter.SingleToInt32Bits(one) == BitConverter.SingleToInt32Bits(other),
        (decimal one, decimal other) => decimal.GetBits(one).SequenceEqual(decimal.GetBits(other)),
        _ => Equals(first, second) && first?.GetType() == second?.GetType(),
    };

    /// <summary>The argument and its separator, or null if a comment or directive next to it would be deleted.</summary>
    static TextSpan? ArgumentRemovalSpan(ArgumentSyntax argument)
    {
        var list = (ArgumentListSyntax)argument.Parent!;
        var index = list.Arguments.IndexOf(argument);
        var span = RemovalSpan(list.Arguments.GetWithSeparators(), list.Arguments.Count, index, argument.Span);
        return list.DescendantTrivia(span).Any(trivia => trivia.IsDirective) ? null : span;
    }

    static TextSpan ParameterRemovalSpan(ParameterListSyntax list, ParameterSyntax parameter)
        => RemovalSpan(list.Parameters.GetWithSeparators(), list.Parameters.Count, list.Parameters.IndexOf(parameter), parameter.Span);

    static TextSpan RemovalSpan(SyntaxNodeOrTokenList withSeparators, int count, int index, TextSpan own)
    {
        if (count == 1)
        {
            return own;
        }

        return index > 0
            ? TextSpan.FromBounds(withSeparators[(index * 2) - 1].Span.Start, own.End)
            : TextSpan.FromBounds(own.Start, withSeparators[2].Span.Start);
    }

    static SourceEdit InsertLocal(SourceText text, DocumentId documentId, BlockSyntax body, ParameterSyntax parameter, string literal)
    {
        var pieces = new SourcePiece[]
        {
            new CopyPiece(documentId, parameter.Type!.Span),
            new LiteralPiece(" "),
            new DeclarationPiece(parameter.Identifier.Text, Anchor),
            new LiteralPiece(" = " + literal + ";"),
        };
        var openBrace = body.OpenBraceToken;
        if (!openBrace.TrailingTrivia.Any(trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia)) && body.Statements.Count > 0)
        {
            return SourceEdit.Insert(documentId, openBrace.Span.End, [new LiteralPiece(" "), .. pieces]);
        }

        var braceLine = text.Lines.GetLineFromPosition(openBrace.SpanStart);
        var lineBreak = braceLine.EndIncludingLineBreak == braceLine.End ? "\n" : text.ToString(TextSpan.FromBounds(braceLine.End, braceLine.EndIncludingLineBreak));
        var indentation = body.Statements.Count > 0 ? LineIndentation(text, body.Statements[0].SpanStart) : LineIndentation(text, openBrace.SpanStart) + "    ";
        return SourceEdit.Insert(documentId, openBrace.Span.End, [new LiteralPiece(lineBreak + indentation), .. pieces]);
    }

    static string LineIndentation(SourceText text, int position)
    {
        var line = text.Lines.GetLineFromPosition(position);
        var lineText = text.ToString(line.Span);
        return lineText[..(lineText.Length - lineText.TrimStart().Length)];
    }

    record Calls(Problem? Problem, IReadOnlyList<ArgumentSyntax> Arguments, string? Literal);

    record Problem(string Code, string Message);
}

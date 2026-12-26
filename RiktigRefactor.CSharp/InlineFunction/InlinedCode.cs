using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.InlineFunction;

/// <summary>Writes an inlined method in the caller: the arguments, the statements of the body, and the returned expression in place of the call.</summary>
public class InlinedCode(CursorContext caller, CursorContext callee, InvocationExpressionSyntax call, StatementSyntax statement, IReadOnlyList<BoundArgument> arguments, InlinedMethod method, InlinedNames names)
{
    /// <returns>Null when a part of the method can't be copied and checked, or the call's statement shares its line with code before it.</returns>
    public List<SourceEdit>? WriteEdits(CancellationToken cancellationToken)
    {
        var document = caller.Document.Id;
        var layout = new Reindentation(caller);
        var returned = CopyOf([.. method.Returned.DescendantTokens()], cancellationToken);
        if (!layout.StartsItsLine(statement.SpanStart) || returned is null)
        {
            return null;
        }

        var nextLine = new LiteralPiece(layout.LineBreakAt(statement.SpanStart) + layout.IndentationAt(statement.SpanStart));
        var before = new List<SourcePiece>();
        foreach (var argument in arguments.Where(argument => !names.UsedAsTheyAre.ContainsKey(argument.Parameter)))
        {
            var parameter = method.Declaration.ParameterList.Parameters.Single(candidate => candidate.Identifier.ValueText == argument.Parameter.Name);
            if (CopyOf([.. parameter.Type!.DescendantTokens()], cancellationToken) is not { } type)
            {
                return null;
            }

            before.AddRange(type);
            before.Add(new LiteralPiece(" "));
            before.Add(new DeclarationPiece(names.NameOf(argument.Parameter, parameter.Identifier.Text), InlinedNames.AnchorFor(argument.Parameter)));
            before.Add(new LiteralPiece(" = "));
            before.Add(new CopyPiece(document, argument.Argument.Expression.Span));
            before.Add(new LiteralPiece(";"));
            before.Add(nextLine);
        }

        if (method.Statements.Count > 0)
        {
            if (CopyOfStatements(layout.IndentationAt(statement.SpanStart), cancellationToken) is not { } statements)
            {
                return null;
            }

            before.AddRange(statements);
            before.Add(nextLine);
        }

        if (!DeclaresWhatItNames([.. before, .. returned]))
        {
            return null;
        }

        var replacement = call.Parent is ExpressionStatementSyntax && !IsStatementExpression(method.Returned)
            ? [new NamePiece("_", new BindsToDiscard()), new LiteralPiece(" = "), .. returned]
            : NeedsParentheses() ? [new LiteralPiece("("), .. returned, new LiteralPiece(")")] : returned;
        return call.SpanStart == statement.SpanStart
            ? [SourceEdit.Replace(document, call.Span, [.. before, .. replacement])]
            : before.Count == 0
                ? [SourceEdit.Replace(document, call.Span, [.. replacement])]
                : [SourceEdit.Insert(document, statement.SpanStart, [.. before]), SourceEdit.Replace(document, call.Span, [.. replacement])];
    }

    /// <summary>False if a name is declared only in code that is not copied, such as a tuple element that is named in the type of a parameter that gets no variable.</summary>
    static bool DeclaresWhatItNames(IReadOnlyList<SourcePiece> pieces)
    {
        var declared = pieces.OfType<DeclarationPiece>().Select(piece => piece.Anchor).ToHashSet(StringComparer.Ordinal);
        return pieces.OfType<NamePiece>().All(name => name.Expected is not BindsToDeclaration { Anchor: var anchor } || declared.Contains(anchor));
    }

    public static bool IsStatementExpression(ExpressionSyntax expression)
        => expression is InvocationExpressionSyntax or ObjectCreationExpressionSyntax or AssignmentExpressionSyntax
            or PrefixUnaryExpressionSyntax { OperatorToken.Text: "++" or "--" } or PostfixUnaryExpressionSyntax { OperatorToken.Text: "++" or "--" };

    IReadOnlyList<SourcePiece>? CopyOf(IReadOnlyList<SyntaxToken> tokens, CancellationToken cancellationToken)
        => RepeatedCode.Pieces(tokens, method.Model, method.Declaration, InlinedNames.AnchorFor, 0, new RepeatedCode.CopyOptions(false, true, true), cancellationToken) is { } pieces ? names.In(pieces) : null;

    /// <summary>The statements before the `return`, with the comments above and between them, at the indentation of the caller.</summary>
    IReadOnlyList<SourcePiece>? CopyOfStatements(string indentation, CancellationToken cancellationToken)
    {
        var body = method.Declaration.Body!;
        var layout = new Reindentation(callee);
        var first = body.Statements[0];
        var start = body.OpenBraceToken.TrailingTrivia.Concat(first.GetLeadingTrivia()).Where(Comments.IsComment).Select(comment => comment.SpanStart).Append(first.SpanStart).Min();
        var lastTrivia = method.Statements[^1].GetTrailingTrivia().Concat(body.Statements[^1].GetLeadingTrivia()).Where(Comments.IsComment).Select(comment => comment.Span.End);
        var end = lastTrivia.Append(method.Statements[^1].Span.End).Max();
        var from = layout.IndentationAt(start);
        var lines = layout.StartsItsLine(start)
            ? layout.MovedTo(TextSpan.FromBounds(callee.Text.Lines.GetLineFromPosition(start).Start, end), from, indentation).Skip(1)
            : [new CopyPiece(callee.Document.Id, TextSpan.FromBounds(start, end))];
        return RepeatedCode.FromCopies(lines, callee.Text, body, method.Model, InlinedNames.AnchorFor, cancellationToken, declaredWithin: method.Declaration) is { } pieces ? names.In(pieces) : null;
    }

    bool NeedsParentheses()
        => method.Returned is not (LiteralExpressionSyntax or IdentifierNameSyntax or MemberAccessExpressionSyntax or InvocationExpressionSyntax or ParenthesizedExpressionSyntax or ElementAccessExpressionSyntax or TypeOfExpressionSyntax or DefaultExpressionSyntax)
            && call.Parent is not (ArgumentSyntax or EqualsValueClauseSyntax or ReturnStatementSyntax or ArrowExpressionClauseSyntax or ExpressionStatementSyntax or ParenthesizedExpressionSyntax)
            && !(call.Parent is AssignmentExpressionSyntax assignment && assignment.Right == call);
}

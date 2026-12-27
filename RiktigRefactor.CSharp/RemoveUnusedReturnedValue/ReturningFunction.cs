using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.RemoveUnusedReturnedValue;

/// <summary>A function that returns a tuple, written out in its type and in every <c>return</c>.</summary>
public record ReturningFunction(DocumentId Document, SemanticModel Model, TupleTypeSyntax Type, IReadOnlyList<TupleExpressionSyntax> Returned)
{
    public static (ReturningFunction? Function, RefusalReason? Problem) Read(Solution solution, IMethodSymbol function, SemanticModel model, CancellationToken cancellationToken)
    {
        var declaration = function.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken);
        var (type, body) = declaration switch
        {
            MethodDeclarationSyntax method => (method.ReturnType, method.Body),
            LocalFunctionStatementSyntax local => (local.ReturnType, local.Body),
            _ => (null, null),
        };
        if (type is null || function.IsAsync || function.IsIterator)
        {
            return (null, Refuse(declaration, RefusalCodes.UnsupportedFunction, "The function is `async`, an iterator, or not a method or a local function."));
        }

        if (type is not TupleTypeSyntax { Elements.Count: >= 2 } tupleType || type.ContainsDirectives)
        {
            return (null, Refuse(type, RefusalCodes.UnsupportedFunction, "The return type is not a tuple type that is written out, such as `(string, int)`."));
        }

        if (body is null)
        {
            return (null, Refuse(declaration, RefusalCodes.UnsupportedBody, "The function has no block body."));
        }

        var returns = body.DescendantNodes(node => node is not (AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax)).OfType<ReturnStatementSyntax>().ToList();
        return returns.Find(statement => statement.Expression is not TupleExpressionSyntax || statement.ContainsDirectives) is { } other
            ? (null, Refuse(other, RefusalCodes.UnsupportedBody, "Not every `return` of the function has a tuple written out, such as `return (first, second);`."))
            : (new ReturningFunction(solution.GetDocumentId(declaration.SyntaxTree)!, model, tupleType, [.. returns.Select(statement => (TupleExpressionSyntax)statement.Expression!)]), null);
    }

    static RefusalReason Refuse(SyntaxNode node, string code, string message, string? suggestion = null)
        => new(code, message, Ranges.FromSpan(node.SyntaxTree, node is LocalFunctionStatementSyntax or MethodDeclarationSyntax ? node.GetFirstToken().Span : node.Span), suggestion);

    /// <summary>Finds a <c>return</c> where not evaluating the value could make a difference, or its end.</summary>
    public RefusalReason? FindProblem(int index, CancellationToken cancellationToken)
    {
        foreach (var value in Returned.Select(tuple => tuple.Arguments[index].Expression))
        {
            if (!IsReadWithoutEffect(value, cancellationToken))
            {
                return Refuse(value, RefusalCodes.ValueHasEffect, "The value is not a constant, or a local variable or parameter that is not converted by code of the program, so not reading it could make a difference.", "Extract it into a variable first (`extract-variable`).");
            }

            var type = Model.GetTypeInfo(value, cancellationToken).Type;
            if (type is not null && !ReleasedValues.IsPlainValue(type))
            {
                return Refuse(value, RefusalCodes.ValueEndMayMatter, $"The value is an object of type `{type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)}`, which the callers would no longer hold, and something may happen when it is freed.");
            }
        }

        return null;
    }

    public IEnumerable<SourceEdit> Edits(int index)
    {
        if (Type.Elements.Count > 2)
        {
            yield return SourceEdit.Delete(Document, ListItems.RemovalSpan(Type.Elements.GetWithSeparators(), index));
            foreach (var tuple in Returned)
            {
                yield return SourceEdit.Delete(Document, ListItems.RemovalSpan(tuple.Arguments.GetWithSeparators(), index));
            }

            yield break;
        }

        foreach (var edit in Without(Type, Type.Elements[1 - index].Type).Concat(Returned.SelectMany(tuple => Without(tuple, tuple.Arguments[1 - index].Expression))))
        {
            yield return edit;
        }
    }

    /// <summary>Leaves only one part of a tuple, without its name.</summary>
    IEnumerable<SourceEdit> Without(SyntaxNode tuple, SyntaxNode kept)
    {
        var needsSpace = tuple.GetFirstToken().GetPreviousToken().Span.End == tuple.SpanStart;
        yield return SourceEdit.Replace(Document, TextSpan.FromBounds(tuple.SpanStart, kept.SpanStart), needsSpace ? [new LiteralPiece(" ")] : []);
        yield return SourceEdit.Delete(Document, TextSpan.FromBounds(kept.Span.End, tuple.Span.End));
    }

    bool IsReadWithoutEffect(ExpressionSyntax value, CancellationToken cancellationToken)
        => !Model.GetConversion(value, cancellationToken).IsUserDefined
            && !Model.GetConversion(value, cancellationToken).IsInterpolatedStringHandler
            && (Model.GetConstantValue(value, cancellationToken).HasValue
                || (value is IdentifierNameSyntax && Model.GetSymbolInfo(value, cancellationToken).Symbol is ILocalSymbol { IsRef: false } or IParameterSymbol { RefKind: RefKind.None }));
}

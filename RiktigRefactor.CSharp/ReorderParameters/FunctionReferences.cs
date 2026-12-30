using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReplaceDuplicateMethod;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReorderParameters;

/// <summary>
/// Finds everything in a solution that refers to a function, by binding all of its code, so that no call can be missed.
/// A missed call can still compile, and pass its arguments to other parameters.
/// </summary>
public class FunctionReferences
{
    readonly ReorderedFunction _function;
    readonly CancellationToken _cancellationToken;
    readonly List<FunctionCall> _calls = [];
    readonly List<(DocumentId Document, CrefParameterListSyntax Parameters)> _documentation = [];

    FunctionReferences(ReorderedFunction function, CancellationToken cancellationToken)
    {
        this._function = function;
        this._cancellationToken = cancellationToken;
    }

    enum ReferenceKind
    {
        None,
        Exact,
        Unclear,
    }

    public IReadOnlyList<FunctionCall> Calls => this._calls;

    /// <summary>Gets the parameter lists in documentation comments that spell the types of the function's parameters.</summary>
    public IReadOnlyList<(DocumentId Document, CrefParameterListSyntax Parameters)> Documentation => this._documentation;

    /// <returns>The references, or why one of them is not a call that can be changed.</returns>
    public static async Task<(FunctionReferences? References, RefusalReason? Refusal)> FindAsync(ReorderedFunction function, CancellationToken cancellationToken)
    {
        var references = new FunctionReferences(function, cancellationToken);
        foreach (var project in function.Solution.Projects)
        {
            foreach (var document in project.Documents)
            {
                if (references.FindIn(document.Id, (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!) is { } refusal)
                {
                    return (null, refusal);
                }
            }

            foreach (var generated in await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false))
            {
                var model = (await generated.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
                if (references.FindInGenerated(model) is { } refusal)
                {
                    return (null, refusal);
                }
            }
        }

        return (references, null);
    }

    RefusalReason? FindIn(DocumentId document, SemanticModel model)
    {
        var root = model.SyntaxTree.GetRoot(this._cancellationToken);
        foreach (var node in root.DescendantNodes(descendIntoTrivia: true).Where(MayRefer))
        {
            if (AddReference(document, model, node) is { } refusal)
            {
                return refusal;
            }
        }

        var calls = this._calls.Where(call => call.Document == document).Select(call => call.Node).ToHashSet();
        return FindCallNotWritten(model, calls);
    }

    RefusalReason? FindInGenerated(SemanticModel model)
    {
        var reference = model.SyntaxTree.GetRoot(this._cancellationToken).DescendantNodes().Where(MayRefer).FirstOrDefault(node => ReferenceTo(model, node) != ReferenceKind.None && !IsInNameOf(model, node));
        return reference is null
            ? FindCallNotWritten(model, [])
            : Refuse(reference, RefusalCodes.GeneratedCode, "Generated code uses the function, and can't be changed.");
    }

    /// <summary>
    /// The compiler calls functions for code that has no call, such as <c>Add</c> for a collection initializer.
    /// The operations tell most of them; the names of the others are refused before.
    /// </summary>
    RefusalReason? FindCallNotWritten(SemanticModel model, HashSet<SyntaxNode> writtenCalls)
        => OperationDescriber.Roots(model, this._cancellationToken)
            .SelectMany(root => root.DescendantsAndSelf())
            .Where(operation => (CallOf(operation) ?? CreationOf(operation)) is { } call && this._function.Is(call.Function) && call.Arguments.Any(argument => argument.ArgumentKind != ArgumentKind.DefaultValue))
            .Where(operation => !writtenCalls.Contains(operation.Syntax))
            .Select(operation => Refuse(operation.Syntax, RefusalCodes.ImplicitReference, "The compiler calls the function here, though the code does not write a call of it."))
            .FirstOrDefault();

    public static (IMethodSymbol? Function, ImmutableArray<IArgumentOperation> Arguments)? CallOf(IOperation? operation) => operation switch
    {
        IInvocationOperation invocation => (invocation.TargetMethod, invocation.Arguments),
        IObjectCreationOperation creation => (creation.Constructor, creation.Arguments),
        _ => null,
    };

    /// <summary>A collection expression can pass arguments to the constructor or the builder of its type, with <c>with(...)</c>.</summary>
    static (IMethodSymbol? Function, ImmutableArray<IArgumentOperation> Arguments)? CreationOf(IOperation operation)
        => operation is ICollectionExpressionOperation collection
            ? (collection.ConstructMethod, [.. collection.ConstructArguments.OfType<IArgumentOperation>()])
            : null;

    bool MayRefer(SyntaxNode node) => this._function.IsConstructor
        ? node is BaseObjectCreationExpressionSyntax or ConstructorInitializerSyntax or PrimaryConstructorBaseTypeSyntax or AttributeSyntax or CrefSyntax
        : node is SimpleNameSyntax name && name.Identifier.ValueText == this._function.Name;

    ReferenceKind ReferenceTo(SemanticModel model, SyntaxNode node)
    {
        var info = model.GetSymbolInfo(node, this._cancellationToken);
        if (info.Symbol is { } symbol)
        {
            return this._function.Is(symbol) ? ReferenceKind.Exact : ReferenceKind.None;
        }

        return info.CandidateSymbols.Any(this._function.Is) ? ReferenceKind.Unclear : ReferenceKind.None;
    }

    RefusalReason? AddReference(DocumentId document, SemanticModel model, SyntaxNode node)
    {
        if (node.FirstAncestorOrSelf<CrefSyntax>() is { } cref)
        {
            AddDocumentation(document, model, cref);
            return null;
        }

        var kind = ReferenceTo(model, node);
        if (kind == ReferenceKind.None || IsInNameOf(model, node))
        {
            return null;
        }

        if (node is AttributeSyntax)
        {
            return Refuse(node, RefusalCodes.UnsupportedConstruct, "An attribute uses the constructor, and code can read an attribute's arguments by their position.");
        }

        var (call, arguments) = node is SimpleNameSyntax name ? InvocationOf(name) : (node, ArgumentsOf(node));
        if (call is null)
        {
            return Refuse(node, RefusalCodes.MethodGroupReference, "The function is used as a value here, such as a delegate, whose calls can't be updated.");
        }

        if (kind == ReferenceKind.Unclear || CallOf(model.GetOperation(call, this._cancellationToken)) is not var (function, operations) || !this._function.Is(function))
        {
            return Refuse(call, RefusalCodes.CallDoesNotBind, "This call can't be bound exactly.");
        }

        var found = new FunctionCall(document, model, call, [.. arguments?.Arguments ?? []], operations);
        this._calls.Add(found);
        return FindProblem(found);
    }

    void AddDocumentation(DocumentId document, SemanticModel model, CrefSyntax cref)
    {
        var parameters = cref.DescendantNodesAndSelf().OfType<NameMemberCrefSyntax>().LastOrDefault()?.Parameters;
        if (parameters?.Parameters.Count > 1
            && this._documentation.All(known => known.Parameters != parameters)
            && this._function.Is(model.GetSymbolInfo(cref, this._cancellationToken).Symbol))
        {
            this._documentation.Add((document, parameters));
        }
    }

    RefusalReason? FindProblem(FunctionCall call)
    {
        if (call.Arguments.Any(argument => call.OperationOf(argument)?.Parameter is null))
        {
            return Refuse(call.Node, RefusalCodes.CallDoesNotBind, "The arguments of this call can't be matched to parameters.");
        }

        if (ExpressionTrees.IsInsideExpressionTreeOrQuery(call.Model, call.Node, this._cancellationToken))
        {
            return Refuse(call.Node, RefusalCodes.ExpressionTreeOrQuery, "The call is in a query or an expression tree, whose shape would change.");
        }

        return call.Arguments.Any(argument => argument.ContainsDirectives || argument.GetLastToken().GetNextToken().ContainsDirectives) || ConditionalRegions.Contains(call.Node)
            ? Refuse(call.Node, RefusalCodes.PreprocessorRegion, "The call is in conditional code, or has a preprocessor directive in it.")
            : null;
    }

    static (SyntaxNode? Call, BaseArgumentListSyntax? Arguments) InvocationOf(SimpleNameSyntax name)
    {
        ExpressionSyntax callee = InvokedExpressionOf(name);
        return callee.Parent is InvocationExpressionSyntax invocation && invocation.Expression == callee ? (invocation, invocation.ArgumentList) : (null, null);
    }

    private static ExpressionSyntax InvokedExpressionOf(SimpleNameSyntax name)
    {
        ExpressionSyntax callee = name.Parent switch
        {
            MemberAccessExpressionSyntax access when access.Name == name => access,
            MemberBindingExpressionSyntax binding => binding,
            _ => name,
        };
        return callee;
    }

    static ArgumentListSyntax? ArgumentsOf(SyntaxNode call) => call switch
    {
        BaseObjectCreationExpressionSyntax creation => creation.ArgumentList,
        ConstructorInitializerSyntax initializer => initializer.ArgumentList,
        PrimaryConstructorBaseTypeSyntax baseType => baseType.ArgumentList,
        _ => null,
    };

    bool IsInNameOf(SemanticModel model, SyntaxNode node)
        => node.Ancestors().OfType<InvocationExpressionSyntax>()
            .Any(invocation => invocation.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" }
                && model.GetSymbolInfo(invocation, this._cancellationToken).Symbol is null
                && model.GetConstantValue(invocation, this._cancellationToken).HasValue);

    static RefusalReason Refuse(SyntaxNode node, string code, string message) => new(code, message, Ranges.FromSpan(node.SyntaxTree, node.Span), null);
}

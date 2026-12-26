using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.InlineFunction;

/// <summary>The method whose call is inlined: the statements of its body, and the expression that it returns after them.</summary>
public record InlinedMethod(IMethodSymbol Symbol, MethodDeclarationSyntax Declaration, IReadOnlyList<StatementSyntax> Statements, ExpressionSyntax Returned, SemanticModel Model)
{
    static readonly HashSet<string> NamesThatObserveTheCurrentMethod = new(StringComparer.Ordinal) { "GetCurrentMethod", "GetCallingAssembly", "GetExecutingAssembly", "StackTrace", "StackFrame" };

    IEnumerable<SyntaxNode> Nodes => Statements.Append<SyntaxNode>(Returned).SelectMany(part => part.DescendantNodesAndSelf());

    public static async Task<(InlinedMethod? Method, RefusalReason? Problem)> FindAsync(Solution solution, IMethodSymbol method, FileRange location, CancellationToken cancellationToken)
    {
        if (FindProblemWithSignature(method) is var (code, message))
        {
            return (null, new RefusalReason(code, message, location, null));
        }

        if (method.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken) is not MethodDeclarationSyntax declaration || declaration.Modifiers.Any(SyntaxKind.UnsafeKeyword) || solution.GetDocument(declaration.SyntaxTree) is not { } document)
        {
            return (null, new RefusalReason(RefusalCodes.NotStaticMethod, "The method is not declared by an ordinary method declaration in a document of the workspace, or is unsafe.", location, null));
        }

        var returned = declaration.ExpressionBody?.Expression ?? (declaration.Body?.Statements.LastOrDefault() as ReturnStatementSyntax)?.Expression;
        if (returned is null)
        {
            return (null, new RefusalReason(RefusalCodes.UnsupportedBody, "The method's body does not end with `return expression;`.", location, null));
        }

        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        IReadOnlyList<StatementSyntax> statements = declaration.Body is { } body ? [.. body.Statements.SkipLast(1)] : [];
        var found = new InlinedMethod(method, declaration, statements, returned, model);
        return found.FindProblem(cancellationToken) is var (bodyCode, bodyMessage) ? (null, new RefusalReason(bodyCode, bodyMessage, location, null)) : (found, null);
    }

    /// <summary>Every variable that the method declares: its parameters, its locals, and the parameters of its lambdas.</summary>
    public IReadOnlyList<ISymbol> Variables(CancellationToken cancellationToken)
        => [.. Declaration.DescendantNodes().Select(node => Model.GetDeclaredSymbol(node, cancellationToken)).Where(symbol => symbol is ILocalSymbol or IParameterSymbol).OfType<ISymbol>().Distinct(SymbolEqualityComparer.Default)];

    /// <summary>True if nothing in the method changes the parameter, so that the caller's own variable can be used in its place.</summary>
    public bool OnlyReads(IParameterSymbol parameter, CancellationToken cancellationToken)
    {
        var uses = Nodes.OfType<IdentifierNameSyntax>()
            .Where(name => SymbolEqualityComparer.Default.Equals(Model.GetSymbolInfo(name, cancellationToken).Symbol, parameter))
            .ToList();
        return uses.TrueForAll(use => Model.GetOperation(use, cancellationToken) is IParameterReferenceOperation reference && !StructCopies.MayWrite(reference))
            && !uses.Exists(use => use.Ancestors().TakeWhile(ancestor => ancestor != Declaration).Any(ancestor => ancestor is AnonymousFunctionExpressionSyntax))
            && !new LastingReferences(Model, cancellationToken).FindVariables(Declaration).Contains(parameter);
    }

    /// <summary>True if a lambda of the method captures a variable, which each call makes anew.</summary>
    public bool HasLambda() => Nodes.Any(node => node is AnonymousFunctionExpressionSyntax);

    static (string Code, string Message)? FindProblemWithSignature(IMethodSymbol method)
    {
        if (!method.IsStatic || method.MethodKind != MethodKind.Ordinary || method.IsGenericMethod || method.IsAsync || method.ReturnsVoid || method.ReturnsByRef || method.ReturnsByRefReadonly || method.IsExtensionMethod || method.IsExtern)
        {
            return (RefusalCodes.NotStaticMethod, "The method is not an ordinary static, non-generic, non-async method that returns a value.");
        }

        if (method.DeclaringSyntaxReferences.Length != 1 || method.PartialImplementationPart is not null || method.PartialDefinitionPart is not null || method.GetAttributes().Length > 0)
        {
            return (RefusalCodes.NotStaticMethod, "The method is partial, declared in more than one place, or has attributes, which could change what a call does.");
        }

        return method.Parameters.Any(parameter => parameter.RefKind != RefKind.None || parameter.IsParams || parameter.HasExplicitDefaultValue || parameter.ScopedKind != ScopedKind.None || parameter.GetAttributes().Length > 0)
            ? (RefusalCodes.NotOrdinaryParameter, "A parameter is `ref`, `out`, `in`, `params`, `scoped`, optional or has attributes.")
            : null;
    }

    (string Code, string Message)? FindProblem(CancellationToken cancellationToken)
    {
        if (Statements.FirstOrDefault(LeavesOrLasts) is { } leaving)
        {
            return (RefusalCodes.UnsupportedBody, $"The method's body has `{ShortText.Of(leaving)}`, which returns early, jumps, or lasts until the method ends.");
        }

        if (Nodes.Any(node => node is LocalFunctionStatementSyntax or QueryExpressionSyntax || (node is AnonymousFunctionExpressionSyntax lambda && !IsOnlyUsedByEnumerable(lambda, cancellationToken))) || Returned.DescendantNodesAndSelf().Any(node => node is CheckedExpressionSyntax))
        {
            return (RefusalCodes.UnsupportedConstruct, "The method has a local function, a query, a lambda that is not an argument of a LINQ method, or returns a `checked` expression.");
        }

        if (Nodes.OfType<IdentifierNameSyntax>().Any(name => NamesThatObserveTheCurrentMethod.Contains(name.Identifier.ValueText)))
        {
            return (RefusalCodes.MethodIdentityObservable, "The method looks at the current method or the call stack.");
        }

        var info = Model.GetTypeInfo(Returned, cancellationToken);
        if (info.Type is null || !SymbolEqualityComparer.Default.Equals(info.Type, info.ConvertedType) || !SymbolEqualityComparer.Default.Equals(info.Type, Symbol.ReturnType))
        {
            return (RefusalCodes.TargetTypedExpression, "The expression is converted to the method's return type, so it would mean something else where the call is.");
        }

        var operations = Statements.Select(statement => Model.GetOperation(statement, cancellationToken)).ToList();
        return operations.Contains(null) || MovableOperations.FindUnmovable(operations.SelectMany(operation => operation!.DescendantsAndSelf())) is not null
            ? (RefusalCodes.UnsupportedConstruct, "The method's body has a construct that may mean something else in another method, such as a `dynamic` operation or unsafe code.")
            : null;
    }

    /// <summary>The method returns only at its end, and has nothing of its own that happens then, such as the disposal of a `using` declaration.</summary>
    static bool LeavesOrLasts(StatementSyntax statement)
        => statement.DescendantNodesAndSelf(node => node is not AnonymousFunctionExpressionSyntax)
            .Any(node => node is ReturnStatementSyntax or YieldStatementSyntax or GotoStatementSyntax or LabeledStatementSyntax or AwaitExpressionSyntax)
            || statement is LocalDeclarationStatementSyntax { UsingKeyword.RawKind: not 0 };

    /// <summary>LINQ to Objects can't tell the delegate of a copied lambda from the original, and what the lambda captures is the caller's new variable, which nothing else changes.</summary>
    bool IsOnlyUsedByEnumerable(AnonymousFunctionExpressionSyntax lambda, CancellationToken cancellationToken)
        => Model.GetOperation(lambda, cancellationToken) is { Parent: IDelegateCreationOperation creation } && DelegateIdentity.IsPassedToEnumerable(creation);
}

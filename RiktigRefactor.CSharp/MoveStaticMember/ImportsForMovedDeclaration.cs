using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.MoveStaticMember;

/// <summary>
/// Writes the `using` directives the target's file lacks for the types and extension methods the moved declaration names without qualification, and the extension methods that its queries, loops and other syntax call without naming them.
/// Whether adding them changes what another name in the file binds to is left to the verifier.
/// </summary>
public static class ImportsForMovedDeclaration
{
    /// <summary>The namespaces the declaration relies on that aren't in scope inside the target.</summary>
    public static IReadOnlyList<INamespaceSymbol> FindMissingNamespaces(SemanticModel sourceModel, MemberDeclarationSyntax declaration, SemanticModel targetModel, TypeDeclarationSyntax targetDeclaration, CancellationToken cancellationToken)
    {
        var inScope = NamespacesInScope(targetModel, targetDeclaration, cancellationToken);
        return [.. declaration.DescendantNodes(descendIntoTrivia: true)
            .OfType<SimpleNameSyntax>()
            .Select(name => NamespaceNeededBy(sourceModel, name, cancellationToken))
            .OfType<INamespaceSymbol>()
            .Concat(ImplicitlyCalledExtensions(sourceModel, declaration, cancellationToken).Select(extension => extension.ContainingNamespace).Where(needed => !needed.IsGlobalNamespace))
            .Where(needed => !inScope.Contains(needed.ToDisplayString()))
            .DistinctBy(needed => needed.ToDisplayString(), StringComparer.Ordinal)
            .OrderBy(needed => needed.ToDisplayString(), StringComparer.Ordinal)];
    }

    /// <summary>The edit that adds the directives after the file's last `using`, or at its start when it has none.</summary>
    public static SourceEdit AddUsings(DocumentId documentId, CompilationUnitSyntax root, IReadOnlyList<INamespaceSymbol> namespaces)
    {
        var newline = root.ToFullString().Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var directives = UsingDirectives(namespaces, newline);
        if (root.Usings.Count > 0)
        {
            return SourceEdit.Insert(documentId, root.Usings.Last().FullSpan.End, [.. directives]);
        }

        return SourceEdit.Insert(documentId, root.GetFirstToken().SpanStart, [.. directives, new LiteralPiece(newline)]);
    }

    /// <summary>The directives, one per line, with each part of each namespace's name checked to still bind to that namespace.</summary>
    public static List<SourcePiece> UsingDirectives(IReadOnlyList<INamespaceSymbol> namespaces, string newline)
        => [.. namespaces.SelectMany(needed => UsingDirective(needed, newline))];

    /// <summary>One directive, with each part of the namespace's name checked to still bind to that namespace.</summary>
    static IEnumerable<SourcePiece> UsingDirective(INamespaceSymbol needed, string newline)
        => [new LiteralPiece("using "), .. NamespaceName(needed), new LiteralPiece(";" + newline)];

    /// <summary>The namespace's qualified name, with each part checked to bind to that part.</summary>
    public static List<SourcePiece> NamespaceName(INamespaceSymbol needed)
    {
        var parts = new Stack<INamespaceSymbol>();
        for (var part = needed; !part.IsGlobalNamespace; part = part.ContainingNamespace)
        {
            parts.Push(part);
        }

        var pieces = new List<SourcePiece>();
        foreach (var part in parts)
        {
            if (pieces.Count > 0)
            {
                pieces.Add(new LiteralPiece("."));
            }

            var escape = SyntaxFacts.GetKeywordKind(part.Name) == SyntaxKind.None ? string.Empty : "@";
            pieces.Add(new NamePiece(escape + part.Name, new BindsToOriginal(part)));
        }

        return pieces;
    }

    /// <summary>True when a preprocessor directive is among the `using`s, so an added one might exist in only some configurations.</summary>
    public static bool HasConditionalUsings(CompilationUnitSyntax root)
        => root.Usings.Any(directive => directive.ContainsDirectives)
            || (root.Usings.Count > 0 && root.Usings.Last().GetLastToken().GetNextToken(includeZeroWidth: true).LeadingTrivia.Any(trivia => trivia.IsDirective));

    static INamespaceSymbol? NamespaceNeededBy(SemanticModel model, SimpleNameSyntax name, CancellationToken cancellationToken)
    {
        var symbol = model.GetSymbolInfo(name, cancellationToken).Symbol;
        if (name.IsVar || (IsQualified(name) && symbol is not IMethodSymbol { ReducedFrom: not null }))
        {
            return null;
        }

        if (model.GetAliasInfo(name, cancellationToken) is not null)
        {
            return null;
        }

        var type = symbol switch
        {
            IMethodSymbol { ReducedFrom: { } extension } => extension.ContainingType,
            IMethodSymbol { MethodKind: MethodKind.Constructor } constructor => constructor.ContainingType,
            INamedTypeSymbol namedType => namedType,
            _ => null,
        };
        if (type is not { ContainingType: null, ContainingNamespace.IsGlobalNamespace: false })
        {
            return null;
        }

        return type.ContainingNamespace;
    }

    /// <summary>The extension methods that the declaration calls through syntax that doesn't name them.</summary>
    static IEnumerable<IMethodSymbol> ImplicitlyCalledExtensions(SemanticModel model, MemberDeclarationSyntax declaration, CancellationToken cancellationToken)
        => OperationDescriber.Roots(model, cancellationToken)
            .Where(root => declaration.Span.Contains(root.Syntax.Span))
            .SelectMany(root => root.DescendantsAndSelf())
            .SelectMany(operation => ImplicitlyCalledMethods(model, operation))
            .OfType<IMethodSymbol>()
            .Select(method => method.ReducedFrom ?? method)
            .Where(method => method.IsExtensionMethod);

    static IEnumerable<IMethodSymbol?> ImplicitlyCalledMethods(SemanticModel model, IOperation operation) => operation switch
    {
        // The clauses of a query, and the `Add` calls of a collection initializer.
        IInvocationOperation { IsImplicit: true } invocation => [invocation.TargetMethod],
        IForEachLoopOperation { Syntax: CommonForEachStatementSyntax loop } => MethodsOfLoop(model, loop),
        IAwaitOperation { Syntax: AwaitExpressionSyntax awaited } => [model.GetAwaitExpressionInfo(awaited).GetAwaiterMethod],
        IDeconstructionAssignmentOperation { Syntax: AssignmentExpressionSyntax assignment } => DeconstructMethods(model.GetDeconstructionInfo(assignment)),
        IRecursivePatternOperation pattern => [pattern.DeconstructSymbol as IMethodSymbol],
        _ => [],
    };

    static IEnumerable<IMethodSymbol?> MethodsOfLoop(SemanticModel model, CommonForEachStatementSyntax loop)
    {
        var getEnumerator = model.GetForEachStatementInfo(loop).GetEnumeratorMethod;
        return loop is ForEachVariableStatementSyntax deconstructing
            ? [getEnumerator, .. DeconstructMethods(model.GetDeconstructionInfo(deconstructing))]
            : [getEnumerator];
    }

    static IEnumerable<IMethodSymbol?> DeconstructMethods(DeconstructionInfo deconstruction)
        => [deconstruction.Method, .. deconstruction.Nested.SelectMany(DeconstructMethods)];

    /// <summary>True for a name found through what is written to its left.</summary>
    static bool IsQualified(SimpleNameSyntax name)
        => name.Parent switch
        {
            QualifiedNameSyntax qualified => qualified.Right == name,
            AliasQualifiedNameSyntax aliasQualified => aliasQualified.Name == name,
            MemberAccessExpressionSyntax memberAccess => memberAccess.Name == name,
            MemberBindingExpressionSyntax => true,
            _ => false,
        };

    static HashSet<string> NamespacesInScope(SemanticModel model, TypeDeclarationSyntax targetDeclaration, CancellationToken cancellationToken)
    {
        var position = targetDeclaration.CloseBraceToken.SpanStart;
        var inScope = model.GetImportScopes(position, cancellationToken)
            .SelectMany(scope => scope.Imports)
            .Select(import => import.NamespaceOrType.ToDisplayString())
            .ToHashSet(StringComparer.Ordinal);
        for (var enclosing = model.GetDeclaredSymbol(targetDeclaration, cancellationToken)!.ContainingNamespace; !enclosing.IsGlobalNamespace; enclosing = enclosing.ContainingNamespace)
        {
            inScope.Add(enclosing.ToDisplayString());
        }

        return inScope;
    }
}

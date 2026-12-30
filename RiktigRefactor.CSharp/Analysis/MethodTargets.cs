using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Helpers for refactorings that change a method and every call to it.</summary>
public static class MethodTargets
{
    /// <summary>Names the compiler or the runtime looks up by pattern, so changing such a method can change code that never names it.</summary>
    public static readonly IReadOnlySet<string> PatternNames = new HashSet<string>(StringComparer.Ordinal)
    {
        "GetEnumerator", "GetAsyncEnumerator", "MoveNext", "MoveNextAsync", "Current", "Dispose", "DisposeAsync",
        "GetAwaiter", "GetResult", "IsCompleted", "OnCompleted", "UnsafeOnCompleted", "Deconstruct", "Add",
        "GetPinnableReference", "Slice", "Length", "Count", "Invoke", "Create",
        "Select", "SelectMany", "Where", "OrderBy", "OrderByDescending", "ThenBy", "ThenByDescending",
        "GroupBy", "Join", "GroupJoin", "Cast",
        "AppendLiteral", "AppendFormatted", "PrintMembers",
        "ToString", "Equals", "GetHashCode", "Finalize", "MemberwiseClone", "GetType",
    };

    public static async Task<IMethodSymbol?> FindMethodAtAsync(Document document, int position, CancellationToken cancellationToken)
    {
        var symbol = await SymbolFinder.FindSymbolAtPositionAsync(document, position, cancellationToken).ConfigureAwait(false);
        return symbol is IMethodSymbol method ? (IMethodSymbol)SymbolIdentity.Normalize(method) : null;
    }

    /// <summary>Every source location that refers to <paramref name="member"/>, excluding its declaration.</summary>
    public static async Task<List<Location>> FindReferenceLocationsAsync(Solution solution, ISymbol member, CancellationToken cancellationToken)
    {
        var references = await SymbolFinder.FindReferencesAsync(member, solution, cancellationToken).ConfigureAwait(false);
        return [.. references
            .Where(reference => SymbolEqualityComparer.Default.Equals(SymbolIdentity.Normalize(reference.Definition), member))
            .SelectMany(reference => reference.Locations)
            .Select(location => location.Location)
            .Where(location => location.IsInSource)
            .Distinct()];
    }

    /// <summary>True if <paramref name="method"/> implements an interface member, for its own type or any type in the solution that derives from it.</summary>
    public static async Task<bool> ImplementsInterfaceMemberAsync(Solution solution, IMethodSymbol method, CancellationToken cancellationToken)
    {
        var methodId = SymbolIdentity.Describe(solution, method);
        foreach (var project in solution.Projects)
        {
            var compilation = await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false);
            foreach (var type in AllTypes(compilation!.Assembly.GlobalNamespace))
            {
                foreach (var member in type.AllInterfaces.SelectMany(face => face.GetMembers()))
                {
                    if (type.FindImplementationForInterfaceMember(member) is { } implementation
                        && SymbolIdentity.Describe(solution, implementation) == methodId)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    public static IEnumerable<INamedTypeSymbol> AllTypes(INamespaceSymbol namespaceSymbol)
    {
        foreach (var type in namespaceSymbol.GetTypeMembers())
        {
            foreach (var nested in AllTypesAndNested(type))
            {
                yield return nested;
            }
        }

        foreach (var child in namespaceSymbol.GetNamespaceMembers())
        {
            foreach (var type in AllTypes(child))
            {
                yield return type;
            }
        }
    }

    /// <summary>The first conditionally compiled region that mentions <paramref name="name"/>, whose code the refactoring can't see.</summary>
    public static async Task<Location?> FindDisabledTextMentioningAsync(Solution solution, string name, CancellationToken cancellationToken)
    {
        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
            var disabled = root?.DescendantTrivia(descendIntoTrivia: true)
                .FirstOrDefault(trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia) && IdentifierText.Mentions(trivia.ToString(), name));
            if (disabled is { } trivia && trivia != default)
            {
                return trivia.GetLocation();
            }
        }

        return null;
    }

    /// <summary>The name of a camel-case local for a type named <paramref name="typeName"/>, escaped if it is a keyword.</summary>
    public static string LocalNameFor(string typeName)
    {
        var name = char.ToLowerInvariant(typeName[0]) + typeName[1..];
        return SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None ? "@" + name : name;
    }

    /// <summary>True if <paramref name="name"/> is a valid identifier; a keyword is valid only escaped with <c>@</c>.</summary>
    public static bool IsValidIdentifier(string name)
    {
        var unescaped = name.StartsWith('@') ? name[1..] : name;
        return SyntaxFacts.IsValidIdentifier(unescaped) && (name.StartsWith('@') || SyntaxFacts.GetKeywordKind(unescaped) == SyntaxKind.None);
    }

    static IEnumerable<INamedTypeSymbol> AllTypesAndNested(INamedTypeSymbol type)
    {
        yield return type;
        foreach (var nested in type.GetTypeMembers().SelectMany(AllTypesAndNested))
        {
            yield return nested;
        }
    }

    internal static bool IsInsideNameof(SemanticModel model, SyntaxNode node, CancellationToken cancellationToken)
        => node.Ancestors().OfType<InvocationExpressionSyntax>().Any(invocation =>
            invocation.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" }
            && model.GetOperation(invocation, cancellationToken) is INameOfOperation);

    internal static InvocationExpressionSyntax? CallOf(SimpleNameSyntax name) => name.Parent switch
    {
        InvocationExpressionSyntax invocation when invocation.Expression == name => invocation,
        MemberAccessExpressionSyntax { Parent: InvocationExpressionSyntax invocation } memberAccess when memberAccess.Name == name && invocation.Expression == memberAccess => invocation,
        _ => null,
    };

    internal static ExpressionSyntax? QualifierOf(SimpleNameSyntax name) => name.Parent switch
    {
        MemberAccessExpressionSyntax memberAccess when memberAccess.Name == name => memberAccess.Expression,
        QualifiedNameSyntax qualified when qualified.Right == name => qualified.Left,
        NameMemberCrefSyntax { Parent: QualifiedCrefSyntax qualifiedCref } => qualifiedCref.Container,
        _ => null,
    };

    internal static ISymbol? OverriddenBy(ISymbol member) => member switch
    {
        IMethodSymbol method => method.OverriddenMethod,
        IPropertySymbol property => property.OverriddenProperty,
        IEventSymbol @event => @event.OverriddenEvent,
        _ => null,
    };

    internal static ExpressionSyntax InvokedExpressionOf(SimpleNameSyntax name)
    {
        ExpressionSyntax invoked = name.Parent switch
        {
            MemberAccessExpressionSyntax memberAccess when memberAccess.Name == name => memberAccess,
            MemberBindingExpressionSyntax binding => binding,
            _ => name,
        };
        return invoked;
    }
}

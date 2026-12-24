using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds calls of the reflection API that are given the name of a declaration as a constant string.</summary>
public static class ReflectionLookups
{
    static readonly string[] AccessorPrefixes = ["", "get_", "set_", "add_", "remove_"];

    /// <summary>The methods that find a declaration by its name, in the namespaces below.</summary>
    static readonly HashSet<string> MethodsThatFindByName = new(StringComparer.Ordinal)
    {
        "GetMethod", "GetField", "GetProperty", "GetEvent", "GetMember", "GetNestedType", "GetInterface", "GetType", "InvokeMember",
        "GetRuntimeMethod", "GetRuntimeField", "GetRuntimeProperty", "GetRuntimeEvent",
        "GetDeclaredMethod", "GetDeclaredMethods", "GetDeclaredField", "GetDeclaredProperty", "GetDeclaredEvent", "GetDeclaredNestedType",
        "CreateInstance", "CreateInstanceFrom", "CreateInstanceAndUnwrap", "CreateDelegate",
        "Call", "Field", "Property", "PropertyOrField", "CreateEvent", "CreateProperty",
    };

    static readonly HashSet<string> Namespaces = new(StringComparer.Ordinal) { "System", "System.Reflection", "System.Linq.Expressions", "System.ComponentModel" };

    /// <summary>Refuses when reflection looks for <paramref name="name"/>, as the name of a type or of a member of <paramref name="container"/>.</summary>
    /// <param name="container">The type that declares the member, or null for a type. A call on `typeof` of a type that has nothing to do with it finds something else.</param>
    public static async Task<RefusalReason?> FindAsync(Solution solution, string name, INamedTypeSymbol? container, CancellationToken cancellationToken)
        => await FindCallAsync(solution, name, container, cancellationToken).ConfigureAwait(false) is { } call
            ? new RefusalReason(
                RefusalCodes.StringNamesSymbol,
                $"`{call}` looks for something named `{name}` when it runs, and would find something else, or nothing, after the change.",
                Ranges.FromSpan(call.SyntaxTree, call.Span),
                null)
            : null;

    /// <summary>The first such call, or null.</summary>
    public static async Task<InvocationExpressionSyntax?> FindCallAsync(Solution solution, string name, INamedTypeSymbol? container, CancellationToken cancellationToken)
    {
        foreach (var project in solution.Projects)
        {
            var generated = await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false);
            foreach (var document in project.Documents.Concat(generated))
            {
                var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
                var candidates = root.DescendantNodes().OfType<InvocationExpressionSyntax>().Where(MayFindByName).ToList();
                if (candidates.Count == 0)
                {
                    continue;
                }

                var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
                if (candidates.Find(call => IsReflection(model, call, cancellationToken) && IsGiven(model, call, name, cancellationToken) && MayFindMemberOf(model, call, container, cancellationToken)) is { } found)
                {
                    return found;
                }
            }
        }

        return null;
    }

    static bool MayFindByName(InvocationExpressionSyntax call) => call.Expression switch
    {
        MemberAccessExpressionSyntax access => MethodsThatFindByName.Contains(access.Name.Identifier.ValueText),
        MemberBindingExpressionSyntax binding => MethodsThatFindByName.Contains(binding.Name.Identifier.ValueText),
        SimpleNameSyntax name => MethodsThatFindByName.Contains(name.Identifier.ValueText),
        _ => false,
    };

    static bool IsReflection(SemanticModel model, InvocationExpressionSyntax call, CancellationToken cancellationToken)
    {
        var symbol = model.GetSymbolInfo(call, cancellationToken);
        return new[] { symbol.Symbol }.Concat(symbol.CandidateSymbols).OfType<IMethodSymbol>()
            .Any(method => Namespaces.Contains(method.ContainingType.ContainingNamespace.ToDisplayString()));
    }

    static bool IsGiven(SemanticModel model, InvocationExpressionSyntax call, string name, CancellationToken cancellationToken)
        => call.ArgumentList.Arguments
            .Select(argument => model.GetConstantValue(argument.Expression, cancellationToken).Value)
            .OfType<string>()
            .Any(text => AccessorPrefixes.Any(prefix => IdentifierText.Mentions(text, prefix + name)));

    static bool MayFindMemberOf(SemanticModel model, InvocationExpressionSyntax call, INamedTypeSymbol? container, CancellationToken cancellationToken)
    {
        if (container is null
            || call.Expression is not MemberAccessExpressionSyntax { Expression: TypeOfExpressionSyntax typeOf }
            || model.GetTypeInfo(typeOf.Type, cancellationToken).Type is not INamedTypeSymbol searched)
        {
            return true;
        }

        return Related(searched).Contains(Describe(container)) || Related(container).Contains(Describe(searched));
    }

    /// <summary>The type, and everything it inherits from or implements.</summary>
    static HashSet<string> Related(INamedTypeSymbol type)
    {
        var related = type.AllInterfaces.Select(Describe).ToHashSet(StringComparer.Ordinal);
        for (var current = type; current is not null; current = current.BaseType)
        {
            related.Add(Describe(current));
        }

        return related;
    }

    /// <summary>Compared as text, because each project has symbols of its own for a type.</summary>
    static string Describe(INamedTypeSymbol type) => type.OriginalDefinition.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
}

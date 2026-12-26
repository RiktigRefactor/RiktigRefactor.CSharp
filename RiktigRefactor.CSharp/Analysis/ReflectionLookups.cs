using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds calls of the reflection API that are given the name of a declaration as a constant string.</summary>
public static class ReflectionLookups
{
    /// <summary>Its methods ignore case when they look for a name.</summary>
    const string ExpressionTreeNamespace = "System.Linq.Expressions";

    static readonly string[] AccessorPrefixes = ["", "get_", "set_", "add_", "remove_"];

    /// <summary>The methods that find a declaration by its name, in the namespaces below.</summary>
    static readonly HashSet<string> MethodsThatFindByName = new(StringComparer.Ordinal)
    {
        "GetMethod", "GetField", "GetProperty", "GetEvent", "GetMember", "GetNestedType", "GetInterface", "GetType", "InvokeMember",
        "GetRuntimeMethod", "GetRuntimeField", "GetRuntimeProperty", "GetRuntimeEvent",
        "GetDeclaredMethod", "GetDeclaredMethods", "GetDeclaredField", "GetDeclaredProperty", "GetDeclaredEvent", "GetDeclaredNestedType",
        "CreateInstance", "CreateInstanceFrom", "CreateInstanceAndUnwrap", "CreateDelegate",
        "Call", "Field", "Property", "PropertyOrField", "CreateEvent", "CreateProperty", "OffsetOf",
    };

    static readonly HashSet<string> Namespaces = new(StringComparer.Ordinal) { "System", "System.Reflection", ExpressionTreeNamespace, "System.ComponentModel", "System.Runtime.InteropServices" };

    /// <summary>Refuses when reflection looks for <paramref name="name"/>, as the name of a type or of a member of <paramref name="container"/>.</summary>
    /// <param name="container">The type that declares the member, or null for a type. A call on `typeof` of a type that has nothing to do with it finds something else.</param>
    public static async Task<RefusalReason?> FindAsync(Solution solution, string name, INamedTypeSymbol? container, CancellationToken cancellationToken)
        => (await FindAllAsync(solution, name, container, null, cancellationToken).ConfigureAwait(false)) is [var lookup, ..]
            ? new RefusalReason(RefusalCodes.StringNamesSymbol, lookup.Message, lookup.Location, null)
            : null;

    /// <summary>A warning for each such call, for a refactoring that the caller allows to change what it finds.</summary>
    /// <param name="renamed">A declaration that is renamed, whose `nameof` gives the new name, or null.</param>
    public static async Task<IReadOnlyList<Warning>> FindAllAsync(Solution solution, string name, INamedTypeSymbol? container, ISymbol? renamed, CancellationToken cancellationToken)
    {
        var calls = new List<InvocationExpressionSyntax>();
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
                calls.AddRange(candidates.Where(call => IsReflection(model, call, cancellationToken) && IsGiven(model, call, name, renamed, cancellationToken) && MayFindMemberOf(model, call, container, cancellationToken)));
            }
        }

        return [.. calls.Select(call => new Warning(
            WarningCodes.DynamicAccess,
            $"`{call}` looks for something named `{name}` when it runs, and would find something else, or nothing, after the change.",
            Ranges.FromSpan(call.SyntaxTree, call.Span)))];
    }

    static bool MayFindByName(InvocationExpressionSyntax call) => call.Expression switch
    {
        MemberAccessExpressionSyntax access => MethodsThatFindByName.Contains(access.Name.Identifier.ValueText),
        MemberBindingExpressionSyntax binding => MethodsThatFindByName.Contains(binding.Name.Identifier.ValueText),
        SimpleNameSyntax name => MethodsThatFindByName.Contains(name.Identifier.ValueText),
        _ => false,
    };

    static bool IsReflection(SemanticModel model, InvocationExpressionSyntax call, CancellationToken cancellationToken)
        => PossibleMethods(model, call, cancellationToken).Any(method => Namespaces.Contains(NamespaceOf(method)));

    static IEnumerable<IMethodSymbol> PossibleMethods(SemanticModel model, InvocationExpressionSyntax call, CancellationToken cancellationToken)
    {
        var symbol = model.GetSymbolInfo(call, cancellationToken);
        return new[] { symbol.Symbol }.Concat(symbol.CandidateSymbols).OfType<IMethodSymbol>();
    }

    static string NamespaceOf(IMethodSymbol method) => method.ContainingType.ContainingNamespace.ToDisplayString();

    static bool IsGiven(SemanticModel model, InvocationExpressionSyntax call, string name, ISymbol? renamed, CancellationToken cancellationToken)
    {
        var comparison = MayIgnoreCase(model, call, cancellationToken) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        return call.ArgumentList.Arguments
            .Where(argument => renamed is null || !IsNameOf(model, argument.Expression, renamed, cancellationToken))
            .Select(argument => model.GetConstantValue(argument.Expression, cancellationToken).Value)
            .OfType<string>()
            .Any(text => AccessorPrefixes.Any(prefix => IdentifierText.Mentions(text, prefix + name, comparison)));
    }

    static bool MayIgnoreCase(SemanticModel model, InvocationExpressionSyntax call, CancellationToken cancellationToken)
        => PossibleMethods(model, call, cancellationToken).Any(method => NamespaceOf(method) == ExpressionTreeNamespace)
            || call.ArgumentList.Arguments.Any(argument => MayAskToIgnoreCase(model.GetOperation(argument, cancellationToken) as IArgumentOperation));

    static bool MayAskToIgnoreCase(IArgumentOperation? argument) => argument switch
    {
        { Parameter.Name: "ignoreCase" } => argument.Value.ConstantValue.Value is not false,
        { Parameter.Type.Name: nameof(BindingFlags) } => argument.Value.ConstantValue.Value is not int flags || ((BindingFlags)flags).HasFlag(BindingFlags.IgnoreCase),
        _ => false,
    };

    static bool IsNameOf(SemanticModel model, ExpressionSyntax expression, ISymbol symbol, CancellationToken cancellationToken)
        => expression is InvocationExpressionSyntax { ArgumentList.Arguments: [{ Expression: var named }] }
            && model.GetOperation(expression, cancellationToken) is INameOfOperation
            && model.GetSymbolInfo(named, cancellationToken) is var info
            && new[] { info.Symbol }.Concat(info.CandidateSymbols).OfType<ISymbol>().Any(candidate => SymbolEqualityComparer.Default.Equals(SymbolIdentity.Normalize(candidate), symbol));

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

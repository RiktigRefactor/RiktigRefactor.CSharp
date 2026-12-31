using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds uses of the reflection API, and of attributes that make the standard library use it, that are given the name of a declaration as a constant string.</summary>
public static class ReflectionLookups
{
    /// <summary>Its methods ignore case when they look for a name.</summary>
    const string ExpressionTreeNamespace = "System.Linq.Expressions";

    /// <summary>Its binders are what the compiler makes of a `dynamic` operation, and code can make them itself.</summary>
    const string RuntimeBinderNamespace = "Microsoft.CSharp.RuntimeBinder";

    static readonly string[] AccessorPrefixes = ["", "get_", "set_", "add_", "remove_"];

    /// <summary>The methods that find a declaration by its name, in the namespaces below.</summary>
    static readonly HashSet<string> MethodsThatFindByName =
    [
        with(StringComparer.Ordinal),
        "GetMethod", "GetField", "GetProperty", "GetEvent", "GetMember", "GetNestedType", "GetInterface", "GetType", "InvokeMember",
        "GetRuntimeMethod", "GetRuntimeField", "GetRuntimeProperty", "GetRuntimeEvent",
        "GetDeclaredMethod", "GetDeclaredMethods", "GetDeclaredField", "GetDeclaredProperty", "GetDeclaredEvent", "GetDeclaredNestedType",
        "CreateInstance", "CreateInstanceFrom", "CreateInstanceAndUnwrap", "CreateDelegate",
        "Call", "Field", "Property", "PropertyOrField", "CreateEvent", "CreateProperty", "OffsetOf", "Find",
        "SetMember", "IsEvent",
    ];

    /// <summary>The methods that are given the names of arguments, by which they find parameters.</summary>
    static readonly HashSet<string> MethodsThatFindParametersByName = [with(StringComparer.Ordinal), "InvokeMember", "Create"];

    /// <summary>Attributes with the name of a type, which the standard library loads.</summary>
    static readonly HashSet<string> AttributesThatFindTypes =
    [
        with(StringComparer.Ordinal),
        "System.ComponentModel.TypeConverterAttribute", "System.ComponentModel.TypeDescriptionProviderAttribute", "System.ComponentModel.EditorAttribute", "System.ComponentModel.DesignerAttribute",
        "System.ComponentModel.ToolboxItemAttribute", "System.ComponentModel.AttributeProviderAttribute", "System.ComponentModel.Design.Serialization.DesignerSerializerAttribute",
        "System.Runtime.InteropServices.ComSourceInterfacesAttribute",
    ];

    /// <summary>Attributes with the name of a member of the type that they are on, which the standard library looks for.</summary>
    static readonly HashSet<string> AttributesThatFindMembers =
    [
        with(StringComparer.Ordinal),
        "System.ComponentModel.DefaultPropertyAttribute", "System.ComponentModel.DefaultEventAttribute", "System.ComponentModel.DefaultBindingPropertyAttribute",
        "System.ComponentModel.LookupBindingPropertiesAttribute", "System.ComponentModel.ComplexBindingPropertiesAttribute",
        "System.Reflection.DefaultMemberAttribute", "System.Xml.Serialization.XmlSchemaProviderAttribute",
    ];

    static readonly HashSet<string> CollectionsOfMembers = [with(StringComparer.Ordinal), "System.ComponentModel.PropertyDescriptorCollection", "System.ComponentModel.EventDescriptorCollection"];

    static readonly HashSet<string> Namespaces = [with(StringComparer.Ordinal), "System", "System.Reflection", ExpressionTreeNamespace, "System.ComponentModel", "System.Runtime.InteropServices", RuntimeBinderNamespace];

    /// <summary>Refuses when reflection looks for <paramref name="name"/>, as the name of a new declaration of any kind.</summary>
    public static async Task<RefusalReason?> FindNewAsync(Solution solution, string name, CancellationToken cancellationToken)
        => Refuse(await FindAllAsync(solution, name, null, null, cancellationToken).ConfigureAwait(false));

    /// <summary>Refuses when reflection looks for <paramref name="member"/>, or texts have its name and the full name of its type, which reflection can get later.</summary>
    /// <param name="newContainer">The type that gets the member, or null when it stays where it is.</param>
    public static async Task<RefusalReason?> FindMemberAsync(Solution solution, ISymbol member, INamedTypeSymbol? newContainer, CancellationToken cancellationToken)
        => Refuse(await FindAllAsync(solution, member.Name, member.ContainingType, null, cancellationToken).ConfigureAwait(false))
            ?? Refuse(await FullNamesInTexts.FindMemberAsync(solution, newContainer is null ? [member.ContainingType] : [member.ContainingType, newContainer], [member.Name], null, cancellationToken).ConfigureAwait(false));

    public static RefusalReason? Refuse(IReadOnlyList<Warning> lookups)
        => lookups is [var lookup, ..] ? new RefusalReason(RefusalCodes.StringNamesSymbol, lookup.Message, lookup.Location, null) : null;

    /// <summary>The names by which reflection finds a member: its own, and those of its accessors.</summary>
    public static IEnumerable<string> SpellingsOf(string name) => AccessorPrefixes.Select(prefix => prefix + name);

    /// <summary>Whether the workspace has a lookup by name that may ignore case.</summary>
    public static async Task<bool> AnyMayIgnoreCaseAsync(Solution solution, CancellationToken cancellationToken)
    {
        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
            if (root.DescendantNodes().Any(use => use is InvocationExpressionSyntax { ArgumentList.Arguments.Count: > 0 } && MayFindByName(use) && IsReflection(model, use, cancellationToken) && MayIgnoreCase(model, use, cancellationToken)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>A warning for each use that looks for <paramref name="name"/>, as the name of a type or of a member of <paramref name="container"/>, for a refactoring that the caller allows to change what it finds.</summary>
    /// <param name="container">The type that declares the member, or null for a type. A call on `typeof` of a type that has nothing to do with it finds something else.</param>
    /// <param name="renamed">A declaration that is renamed, whose `nameof` gives the new name, or null.</param>
    public static Task<IReadOnlyList<Warning>> FindAllAsync(Solution solution, string name, INamedTypeSymbol? container, ISymbol? renamed, CancellationToken cancellationToken)
        => FindUsesAsync(solution, name, MayFindByName, (model, use) => IsReflection(model, use, cancellationToken) && IsGiven(model, use, name, renamed, cancellationToken) && MayFindMemberOf(model, use, container, cancellationToken), cancellationToken);

    /// <summary>A warning for each call that is given <paramref name="name"/> where it may be the name of an argument, such as in the `namedParameters` of `InvokeMember`, and would no longer find the parameter.</summary>
    public static Task<IReadOnlyList<Warning>> FindAllOfParameterAsync(Solution solution, string name, CancellationToken cancellationToken)
        => FindUsesAsync(solution, name, MayFindParameterByName, (model, use) => FindsParameterByName(model, use, cancellationToken) && IsGiven(model, use, name, null, cancellationToken), cancellationToken);

    static async Task<IReadOnlyList<Warning>> FindUsesAsync(Solution solution, string name, Func<SyntaxNode, bool> mayFind, Func<SemanticModel, SyntaxNode, bool> finds, CancellationToken cancellationToken)
    {
        var uses = new List<SyntaxNode>();
        foreach (var project in solution.Projects)
        {
            var generated = await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false);
            foreach (var document in project.Documents.Concat(generated))
            {
                var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
                var candidates = root.DescendantNodes().Where(mayFind).ToList();
                if (candidates.Count == 0)
                {
                    continue;
                }

                var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
                uses.AddRange(candidates.Where(use => finds(model, use)));
            }
        }

        return [.. uses.Select(use => new Warning(
            WarningCodes.DynamicAccess,
            $"`{(use is AttributeSyntax ? $"[{use}]" : use)}` looks for something named `{name}` when it runs, and would find something else, or nothing, after the change.",
            Ranges.FromSpan(use.SyntaxTree, use.Span)))];
    }

    /// <summary>Whether it is a call, an indexer or an attribute that this class takes for a lookup of a member or type by its name.</summary>
    public static bool IsLookupByName(SemanticModel model, SyntaxNode node, CancellationToken cancellationToken)
        => MayFindByName(node) && Arguments(node).Any() && IsReflection(model, node, cancellationToken);

    static bool MayFindByName(SyntaxNode node) => node switch
    {
        InvocationExpressionSyntax call => CalledName(call) is { } name && MethodsThatFindByName.Contains(name),
        ElementAccessExpressionSyntax or ElementBindingExpressionSyntax => true,
        AttributeSyntax { ArgumentList: not null } => true,
        _ => false,
    };

    static string? CalledName(InvocationExpressionSyntax call) => call.Expression switch
    {
        MemberAccessExpressionSyntax access => access.Name.Identifier.ValueText,
        MemberBindingExpressionSyntax binding => binding.Name.Identifier.ValueText,
        SimpleNameSyntax name => name.Identifier.ValueText,
        _ => null,
    };

    static bool MayFindParameterByName(SyntaxNode node)
        => node is InvocationExpressionSyntax call && CalledName(call) is { } name && MethodsThatFindParametersByName.Contains(name);

    /// <summary>`InvokeMember` of reflection, or what describes an argument to a binder.</summary>
    static bool FindsParameterByName(SemanticModel model, SyntaxNode use, CancellationToken cancellationToken)
        => PossibleMembers(model, use, cancellationToken).Any(member => NamespaceOf(member) == RuntimeBinderNamespace || (member.Name == "InvokeMember" && Namespaces.Contains(NamespaceOf(member))));

    static bool IsReflection(SemanticModel model, SyntaxNode use, CancellationToken cancellationToken) => use switch
    {
        AttributeSyntax => PossibleMembers(model, use, cancellationToken).Any(member => IsIn(AttributesThatFindTypes, member) || IsIn(AttributesThatFindMembers, member)),
        InvocationExpressionSyntax => PossibleMembers(model, use, cancellationToken).Any(member => Namespaces.Contains(NamespaceOf(member))),
        _ => PossibleMembers(model, use, cancellationToken).Any(member => IsIn(CollectionsOfMembers, member)),
    };

    static IEnumerable<ISymbol> PossibleMembers(SemanticModel model, SyntaxNode use, CancellationToken cancellationToken)
    {
        var symbol = model.GetSymbolInfo(use, cancellationToken);
        return new[] { symbol.Symbol }.Concat(symbol.CandidateSymbols).OfType<ISymbol>().Where(member => member.ContainingType is not null);
    }

    static bool IsIn(HashSet<string> types, ISymbol member) => types.Contains(member.ContainingType.ToDisplayString());

    static string NamespaceOf(ISymbol member) => member.ContainingType.ContainingNamespace.ToDisplayString();

    static IEnumerable<ExpressionSyntax> Arguments(SyntaxNode use) => use switch
    {
        AttributeSyntax attribute => attribute.ArgumentList!.Arguments.Select(argument => argument.Expression),
        InvocationExpressionSyntax call => call.ArgumentList.Arguments.Select(argument => argument.Expression),
        ElementAccessExpressionSyntax access => access.ArgumentList.Arguments.Select(argument => argument.Expression),
        ElementBindingExpressionSyntax binding => binding.ArgumentList.Arguments.Select(argument => argument.Expression),
        _ => [],
    };

    static bool IsGiven(SemanticModel model, SyntaxNode use, string name, ISymbol? renamed, CancellationToken cancellationToken)
    {
        var comparison = MayIgnoreCase(model, use, cancellationToken) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        return Arguments(use)
            .SelectMany(argument => PartsThatMayBeTheResult(argument, part => renamed is not null && IsNameOf(model, part, renamed, cancellationToken)))
            .Select(argument => model.GetConstantValue(argument, cancellationToken).Value)
            .OfType<string>()
            .Any(text => SpellingsOf(name).Any(spelling => IdentifierText.Mentions(text, spelling, comparison)));
    }

    /// <summary>
    /// The argument and the expressions in it, because the name can be one of the results of `?:`, `??` or `switch`, or an element of an array.
    /// Not the code of a lambda, which the method does not get as a name.
    /// </summary>
    static IEnumerable<ExpressionSyntax> PartsThatMayBeTheResult(ExpressionSyntax argument, Func<ExpressionSyntax, bool> isLeftOut)
        => argument.DescendantNodesAndSelf(node => node is not AnonymousFunctionExpressionSyntax && !(node is ExpressionSyntax part && isLeftOut(part)))
            .OfType<ExpressionSyntax>()
            .Where(part => !isLeftOut(part));

    static bool MayIgnoreCase(SemanticModel model, SyntaxNode use, CancellationToken cancellationToken)
        => use is InvocationExpressionSyntax call
            && (PossibleMembers(model, call, cancellationToken).Any(member => NamespaceOf(member) == ExpressionTreeNamespace)
                || call.ArgumentList.Arguments.Any(argument => MayAskToIgnoreCase(model.GetOperation(argument, cancellationToken) as IArgumentOperation)));

    static bool MayAskToIgnoreCase(IArgumentOperation? argument) => argument switch
    {
        { Parameter.Name: "ignoreCase" } => argument.Value.ConstantValue.Value is not false,
        { Parameter.Type.Name: nameof(BindingFlags) } => argument.Value.ConstantValue.Value is not int flags || ((BindingFlags)flags).HasFlag(BindingFlags.IgnoreCase),
        _ => false,
    };

    /// <summary>Whether it is `nameof` of the symbol.</summary>
    public static bool IsNameOf(SemanticModel model, ExpressionSyntax expression, ISymbol symbol, CancellationToken cancellationToken)
        => expression is InvocationExpressionSyntax { ArgumentList.Arguments: [{ Expression: var named }] }
            && model.GetOperation(expression, cancellationToken) is INameOfOperation
            && model.GetSymbolInfo(named, cancellationToken) is var info
            && new[] { info.Symbol }.Concat(info.CandidateSymbols).OfType<ISymbol>().Any(candidate => SymbolEqualityComparer.Default.Equals(SymbolIdentity.Normalize(candidate), symbol));

    static bool MayFindMemberOf(SemanticModel model, SyntaxNode use, INamedTypeSymbol? container, CancellationToken cancellationToken)
        => container is null
            || SearchedType(model, use, cancellationToken) is not { } searched
            || Related(searched).Contains(Describe(container))
            || Related(container).Contains(Describe(searched));

    /// <summary>The type in which the use looks for a member, or null when that is not known.</summary>
    static INamedTypeSymbol? SearchedType(SemanticModel model, SyntaxNode use, CancellationToken cancellationToken) => use switch
    {
        InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Expression: TypeOfExpressionSyntax typeOf } } => model.GetTypeInfo(typeOf.Type, cancellationToken).Type as INamedTypeSymbol,
        AttributeSyntax { Parent.Parent: BaseTypeDeclarationSyntax type } when PossibleMembers(model, use, cancellationToken).Any(member => IsIn(AttributesThatFindMembers, member)) => model.GetDeclaredSymbol(type, cancellationToken) as INamedTypeSymbol,
        _ => null,
    };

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

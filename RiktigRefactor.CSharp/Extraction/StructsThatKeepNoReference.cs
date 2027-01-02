using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Finds the structs whose members keep no pointer or reference to the struct that they are called on, whatever else its project does:
/// those that the compiler generates, such as automatic properties and the members of a record, and those whose code only copies <c>this</c> and its parts (<see cref="UsesOfThis"/>).
/// The members of the struct call those of its fields in place, so the types of the fields count too.
/// </summary>
public class StructsThatKeepNoReference(Compilation compilation, UnsafeCodeReach unsafeCodeReach, CancellationToken cancellationToken)
{
    /// <summary>More types than this in the fields of one struct are not looked at, because the fields of a generic struct can have ever longer types.</summary>
    const int MostTypes = 100;

    /// <summary>With more symbols in a file, there are too many combinations to parse.</summary>
    const int MostSymbols = 6;

    readonly Dictionary<ITypeSymbol, bool> _answers = [with(SymbolEqualityComparer.Default)];

    public bool Contains(ITypeSymbol? type)
    {
        if (type is not INamedTypeSymbol { TypeKind: TypeKind.Struct } named)
        {
            return false;
        }

        if (!this._answers.TryGetValue(named, out var answer))
        {
            answer = KeepsNoReference(named) && TypesInFields(named) is { } types && types.All(IsHarmless);
            this._answers[named] = answer;
        }

        return answer;
    }

    /// <summary>The types of the fields of the struct, of the fields of those that are structs, and so on, or null when there are too many.</summary>
    HashSet<ITypeSymbol>? TypesInFields(INamedTypeSymbol type)
    {
        var found = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
        var toVisit = new Queue<ITypeSymbol>([type]);
        while (toVisit.TryDequeue(out var next))
        {
            foreach (var part in PartsOf(next).Where(found.Add))
            {
                toVisit.Enqueue(part);
            }

            if (found.Count > MostTypes)
            {
                return null;
            }
        }

        return found;
    }

    /// <summary>A struct whose code can be trusted holds others only where its type arguments say so.</summary>
    IEnumerable<ITypeSymbol> PartsOf(ITypeSymbol type) => type switch
    {
        INamedTypeSymbol { TypeKind: TypeKind.Struct } named when !unsafeCodeReach.MayUseUnsafeCode(named.ContainingAssembly) => StructTypes.TypeArgumentsOf(named),
        INamedTypeSymbol { TypeKind: TypeKind.Struct } named => named.GetMembers().OfType<IFieldSymbol>().Where(field => !field.IsStatic).Select(field => field.Type).Concat(TypesThatMembersCanCapture(named)),
        _ => [],
    };

    /// <summary>A member that uses a parameter of the primary constructor makes it a field, which has no symbol.</summary>
    static IEnumerable<ITypeSymbol> TypesThatMembersCanCapture(INamedTypeSymbol type)
        => type.InstanceConstructors.SelectMany(constructor => constructor.Parameters).Where(UsesOfThis.IsPrimaryConstructorParameter).Select(parameter => parameter.Type);

    /// <summary>An object is not part of the struct that refers to it, so its members get no reference to the struct. A type of an assembly that is not referenced is an error, which passes for a class.</summary>
    bool IsHarmless(ITypeSymbol type) => type switch
    {
        { TypeKind: TypeKind.Error } => false,
        { IsReferenceType: true } or { TypeKind: TypeKind.Enum } => true,
        INamedTypeSymbol { TypeKind: TypeKind.Struct } named => !unsafeCodeReach.MayUseUnsafeCode(named.ContainingAssembly) || KeepsNoReference(named),
        _ => false,
    };

    /// <summary>
    /// True if the method can get a reference besides the one to the struct that it is called on, and which it may keep:
    /// as an argument, or through a handler of an interpolated string, whose constructor can get the struct too.
    /// </summary>
    public static bool GetsOtherReferences(IMethodSymbol method)
        => method.Parameters.Any(parameter => parameter.RefKind != RefKind.None
            || parameter.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Runtime.CompilerServices.InterpolatedStringHandlerArgumentAttribute"));

    bool KeepsNoReference(INamedTypeSymbol type)
        => type is { IsRefLikeType: false, DeclaringSyntaxReferences.IsEmpty: false }
            && !type.GetAttributes().Any(ChangesHowTheRuntimeUsesTheType)
            && UnsafeCodeReach.SourceCompilationOf(type.ContainingAssembly, compilation) is { } source
            && type.DeclaringSyntaxReferences.All(reference => reference.GetSyntax(cancellationToken) is TypeDeclarationSyntax declaration && KeepsNoReference(declaration, source));

    /// <summary>Such as <c>[InlineArray]</c>, <c>[StructLayout]</c> and <c>[Union]</c>.</summary>
    static bool ChangesHowTheRuntimeUsesTheType(AttributeData attribute)
        => attribute.AttributeClass?.ContainingNamespace.ToDisplayString() is null or "System.Runtime.CompilerServices" or "System.Runtime.InteropServices";

    bool KeepsNoReference(TypeDeclarationSyntax declaration, Compilation source)
        => declaration.Kind() is SyntaxKind.StructDeclaration or SyntaxKind.RecordStructDeclaration
            && IsTheSameInEveryConfiguration(declaration)
            && source.ContainsSyntaxTree(declaration.SyntaxTree)
            && declaration.Members.All(new UsesOfThis(source.GetSemanticModel(declaration.SyntaxTree), cancellationToken).OnlyCopy);

    /// <summary>
    /// Another configuration may compile other bodies of the members, through an <c>#if</c> in the struct or around it, which can begin far before it.
    /// <see cref="ConfigurationDependentCode"/>, which every refactoring that asks about structs checks too, refuses other declarations, such as a part in another file that this configuration leaves out, but it ignores bodies.
    /// Every combination of the symbols of the file counts, because it is not known here which of them the build files decide.
    /// </summary>
    bool IsTheSameInEveryConfiguration(TypeDeclarationSyntax declaration)
    {
        var root = declaration.SyntaxTree.GetRoot(cancellationToken);
        var symbols = root.ContainsDirectives ? ConditionalSymbols.Read(root).All : [];
        if (symbols.Count > MostSymbols)
        {
            return false;
        }

        var name = declaration.Identifier.ValueText;
        var here = TokensOfTypes(root, name);
        return OtherConfigurations.OtherRoots(root, symbols, cancellationToken).All(other => TokensOfTypes(other, name).SequenceEqual(here, StringComparer.Ordinal));
    }

    static List<string> TokensOfTypes(SyntaxNode root, string name)
        => [.. root.DescendantNodes().OfType<TypeDeclarationSyntax>().Where(type => type.Identifier.ValueText == name).SelectMany(type => type.DescendantTokens()).Select(token => token.Text)];
}

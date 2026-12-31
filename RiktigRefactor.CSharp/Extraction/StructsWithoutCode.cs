using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Finds the structs that have only fields, automatic properties and what the compiler generates, such as the members of a record.
/// None of those members keeps a pointer to the struct, whatever else its project does; but the members of a tuple or a record in it can call those of its fields in place, so the types of the fields count too.
/// </summary>
public class StructsWithoutCode(UnsafeCodeReach unsafeCodeReach, CancellationToken cancellationToken)
{
    /// <summary>More types than this in the fields of one struct are not looked at, because the fields of a generic struct can have ever longer types.</summary>
    const int MostTypes = 100;

    readonly Dictionary<ITypeSymbol, bool> _answers = [with(SymbolEqualityComparer.Default)];

    public bool Contains(ITypeSymbol? type)
    {
        if (type is not INamedTypeSymbol { TypeKind: TypeKind.Struct } named)
        {
            return false;
        }

        if (!this._answers.TryGetValue(named, out var answer))
        {
            answer = DeclaresNoCode(named) && TypesInFields(named) is { } types && types.All(IsHarmless);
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
        INamedTypeSymbol { TypeKind: TypeKind.Struct } named when !unsafeCodeReach.MayUseUnsafeCode(named.ContainingAssembly) => TypeArgumentsOf(named),
        INamedTypeSymbol { TypeKind: TypeKind.Struct } named => named.GetMembers().OfType<IFieldSymbol>().Where(field => !field.IsStatic).Select(field => field.Type),
        _ => [],
    };

    static IEnumerable<ITypeSymbol> TypeArgumentsOf(INamedTypeSymbol type)
        => type.ContainingType is { } outer ? type.TypeArguments.Concat(TypeArgumentsOf(outer)) : type.TypeArguments;

    /// <summary>An object is not part of the struct that refers to it, so its members get no reference to the struct.</summary>
    bool IsHarmless(ITypeSymbol type) => type switch
    {
        { IsReferenceType: true } or { TypeKind: TypeKind.Enum } => true,
        INamedTypeSymbol { TypeKind: TypeKind.Struct } named => !unsafeCodeReach.MayUseUnsafeCode(named.ContainingAssembly) || DeclaresNoCode(named),
        _ => false,
    };

    bool DeclaresNoCode(INamedTypeSymbol type)
        => type is { IsRefLikeType: false, DeclaringSyntaxReferences.IsEmpty: false }
            && !type.GetAttributes().Any(ChangesHowTheRuntimeUsesTheType)
            && type.DeclaringSyntaxReferences.All(reference => reference.GetSyntax(cancellationToken) is TypeDeclarationSyntax declaration && DeclaresNoCode(declaration));

    /// <summary>Such as <c>[InlineArray]</c>, <c>[StructLayout]</c> and <c>[Union]</c>.</summary>
    static bool ChangesHowTheRuntimeUsesTheType(AttributeData attribute)
        => attribute.AttributeClass?.ContainingNamespace.ToDisplayString() is null or "System.Runtime.CompilerServices" or "System.Runtime.InteropServices";

    /// <summary>
    /// Another configuration may compile what an <c>#if</c> in this part leaves out, such as the body of an accessor.
    /// This does not see a whole part that is left out elsewhere: it gives the project other declarations, which <see cref="Analysis.ConfigurationDependentCode"/> refuses.
    /// </summary>
    static bool DeclaresNoCode(TypeDeclarationSyntax declaration)
        => declaration.Kind() is SyntaxKind.StructDeclaration or SyntaxKind.RecordStructDeclaration
            && declaration.Members.All(DeclaresNoCode)
            && !declaration.DescendantTrivia(descendIntoTrivia: true).Any(trivia => trivia.GetStructure() is BranchingDirectiveTriviaSyntax);

    /// <summary>A type in the struct gets no reference to it, and an initializer can't use <c>this</c>.</summary>
    static bool DeclaresNoCode(MemberDeclarationSyntax member) => member switch
    {
        PropertyDeclarationSyntax { ExpressionBody: null, AccessorList.Accessors: var accessors } property => !property.Modifiers.Any(SyntaxKind.ExternKeyword) && accessors.All(IsAutomatic),
        FieldDeclarationSyntax or BaseTypeDeclarationSyntax or DelegateDeclarationSyntax => true,
        _ => false,
    };

    static bool IsAutomatic(AccessorDeclarationSyntax accessor) => accessor is { Body: null, ExpressionBody: null, AttributeLists.Count: 0 };
}

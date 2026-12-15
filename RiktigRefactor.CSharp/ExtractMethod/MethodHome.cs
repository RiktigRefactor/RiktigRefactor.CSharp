using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Extraction;

namespace RiktigRefactor.CSharp.ExtractMethod;

/// <summary>
/// Where the new method is declared, and what kind of method it must be to run the selection as it ran before.
/// Finding a home never refuses; <see cref="MethodPreconditions"/> decides whether the home is safe.
/// </summary>
/// <param name="Member">The member whose body holds the selection; the new method is declared right after it.</param>
/// <param name="EnclosingMethod">The method or accessor of <paramref name="Member"/> that the selection runs in.</param>
/// <param name="Type">The type that holds <paramref name="Member"/>, and will hold the new method.</param>
/// <param name="NestedFunctions">The lambdas and local functions around the selection, innermost first.</param>
/// <param name="IsInBody">False when the selection is in a part of the member that is not a body, such as a constructor initializer or a property initializer.</param>
/// <param name="UsesThis">True when the selection uses <c>this</c>, <c>base</c> or an instance member.</param>
/// <param name="IsStatic">
/// False when the new method must be an instance method: the selection uses <c>this</c>, or it is in an instance member of a struct,
/// or directly in an instance member of a class with a static constructor, where a call of a static method could start the static constructor or wait for it.
/// </param>
/// <param name="IsUnsafe">True when a member, a local function or a statement around the selection makes its context unsafe.</param>
/// <param name="TypeParameters">The type parameters of the methods and local functions around the selection that the new method declares again, outermost first.</param>
/// <param name="InsertionPosition">The offset in the original document where the new method's text is inserted.</param>
public record MethodHome(
    MemberDeclarationSyntax Member,
    IMethodSymbol EnclosingMethod,
    INamedTypeSymbol Type,
    IReadOnlyList<SyntaxNode> NestedFunctions,
    bool IsInBody,
    bool UsesThis,
    bool IsStatic,
    bool IsUnsafe,
    IReadOnlyList<ITypeParameterSymbol> TypeParameters,
    int InsertionPosition)
{
    /// <summary>True when the new method is an instance method of a struct, which runs on the variable that <c>this</c> refers to.</summary>
    public bool IsStructInstanceMethod => !IsStatic && Type.TypeKind == TypeKind.Struct;

    /// <returns>Null when no member of a type holds the selection, as in top-level statements.</returns>
    public static MethodHome? Find(SemanticModel model, ExtractionPlan plan, CancellationToken cancellationToken)
    {
        var first = plan.Selection.TopLevelNodes.First();
        var member = first.Ancestors().OfType<MemberDeclarationSyntax>().FirstOrDefault();
        if (member is null or BaseTypeDeclarationSyntax or GlobalStatementSyntax || member.Parent is not TypeDeclarationSyntax typeDeclaration)
        {
            return null;
        }

        var path = first.AncestorsAndSelf().TakeWhile(ancestor => ancestor != member).ToList();
        var enclosingMethod = FindEnclosingMethod(model, member, path, cancellationToken);
        if (enclosingMethod is null || model.GetDeclaredSymbol(typeDeclaration, cancellationToken) is not { } type)
        {
            return null;
        }

        var nestedFunctions = path.Where(node => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax).ToList();
        var usesThis = plan.InstanceType is not null || plan.Selection.TopLevelNodes.Any(node => node.DescendantNodesAndSelf().Any(descendant => descendant is BaseExpressionSyntax or ThisExpressionSyntax));
        var callOfStaticMethodMayInitializeType = type.TypeKind == TypeKind.Struct || (type.StaticConstructors.Any(constructor => !constructor.IsImplicitlyDeclared) && nestedFunctions.Count == 0);
        var isStatic = !usesThis && (enclosingMethod.IsStatic || !callOfStaticMethodMayInitializeType);
        var isUnsafe = path.Append(member).Any(MakesContextUnsafe);
        var typeParameters = MethodTypeParameters.Find(model, plan, enclosingMethod, nestedFunctions, cancellationToken);
        return new MethodHome(member, enclosingMethod, type, nestedFunctions, IsBody(member, path), usesThis, isStatic, isUnsafe, typeParameters, FindInsertionPosition(member));
    }

    static IMethodSymbol? FindEnclosingMethod(SemanticModel model, MemberDeclarationSyntax member, List<SyntaxNode> path, CancellationToken cancellationToken)
    {
        if (path.OfType<AccessorDeclarationSyntax>().LastOrDefault() is { } accessor)
        {
            return model.GetDeclaredSymbol(accessor, cancellationToken);
        }

        return model.GetDeclaredSymbol(member, cancellationToken) switch
        {
            IMethodSymbol method => method,
            IPropertySymbol property => property.GetMethod,
            _ => null,
        };
    }

    /// <param name="path">The nodes from the selection up to the child of <paramref name="member"/> that holds it.</param>
    static bool IsBody(MemberDeclarationSyntax member, List<SyntaxNode> path)
    {
        var isBody = path[^1] is BlockSyntax or ArrowExpressionClauseSyntax;
        var isAccessorBody = path is [.., BlockSyntax or ArrowExpressionClauseSyntax, AccessorDeclarationSyntax, AccessorListSyntax];
        var isInDeclarationOfNestedFunction = path.Any(node => node is ParameterSyntax or AttributeSyntax or TypeParameterConstraintClauseSyntax);
        return !isInDeclarationOfNestedFunction && member switch
        {
            MethodDeclarationSyntax or ConstructorDeclarationSyntax or OperatorDeclarationSyntax or ConversionOperatorDeclarationSyntax => isBody,
            PropertyDeclarationSyntax or IndexerDeclarationSyntax or EventDeclarationSyntax => isBody || isAccessorBody,
            _ => false,
        };
    }

    static bool MakesContextUnsafe(SyntaxNode node) => node switch
    {
        UnsafeStatementSyntax => true,
        MemberDeclarationSyntax member => member.Modifiers.Any(SyntaxKind.UnsafeKeyword),
        LocalFunctionStatementSyntax localFunction => localFunction.Modifiers.Any(SyntaxKind.UnsafeKeyword),
        _ => false,
    };

    /// <summary>The end of the member's last line, after a comment that follows the member on that line.</summary>
    static int FindInsertionPosition(MemberDeclarationSyntax member)
    {
        var endOfLine = member.GetLastToken().TrailingTrivia.Where(trivia => trivia.IsKind(SyntaxKind.EndOfLineTrivia)).Select(trivia => (int?)trivia.SpanStart).FirstOrDefault();
        return endOfLine ?? member.Span.End;
    }
}

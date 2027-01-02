using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Decides whether the code of a member of a struct only copies <c>this</c> and the parts of it, or calls members on them.
/// Nothing else gives a pointer or a reference to the struct to other code, so it doesn't matter what the rest of the code does, or what other code does with a copy.
/// </summary>
public class UsesOfThis(SemanticModel model, CancellationToken cancellationToken)
{
    static readonly CopiedValues Copies = new(MayGetAnotherReference);

    /// <summary>A static member has no <c>this</c>, and a type in the struct gets no reference to it.</summary>
    public bool OnlyCopy(MemberDeclarationSyntax member) => member switch
    {
        BaseTypeDeclarationSyntax or DelegateDeclarationSyntax => true,
        FieldDeclarationSyntax or PropertyDeclarationSyntax or IndexerDeclarationSyntax or MethodDeclarationSyntax or ConstructorDeclarationSyntax or OperatorDeclarationSyntax or ConversionOperatorDeclarationSyntax
            => member.Modifiers.Any(SyntaxKind.StaticKeyword) || (!UnsafeCode.IsIn(member) && CodeOf(member).All(OnlyCopiesThis)),
        _ => false,
    };

    /// <summary>The code of a member that runs with a <c>this</c>. A part of a partial member that only declares it has none.</summary>
    static IEnumerable<SyntaxNode> CodeOf(MemberDeclarationSyntax member) => member switch
    {
        FieldDeclarationSyntax field => field.Declaration.Variables.Select(variable => variable.Initializer).OfType<SyntaxNode>(),
        PropertyDeclarationSyntax property => AccessorsWithCode(property).Concat(new SyntaxNode?[] { property.ExpressionBody, property.Initializer }.OfType<SyntaxNode>()),
        IndexerDeclarationSyntax { ExpressionBody: { } expression } => [expression],
        IndexerDeclarationSyntax indexer => AccessorsWithCode(indexer),
        BaseMethodDeclarationSyntax { Body: null, ExpressionBody: null } => [],
        _ => [member],
    };

    /// <summary>An automatic accessor has no code.</summary>
    static IEnumerable<SyntaxNode> AccessorsWithCode(BasePropertyDeclarationSyntax property)
        => property.AccessorList?.Accessors.Where(accessor => accessor is not { Body: null, ExpressionBody: null, AttributeLists.Count: 0 }) ?? [];

    /// <summary>The compiler does not say what an operation of the kind `None` does, such as a <c>fixed</c> statement, and has no operation for an automatic accessor that has an attribute. A call names another method than the one that runs when a source generator intercepts it.</summary>
    bool OnlyCopiesThis(SyntaxNode code)
        => model.GetOperation(code, cancellationToken) is { } body
            && body.DescendantsAndSelf().All(operation => operation switch
            {
                { Kind: OperationKind.None or OperationKind.Invalid } => false,
                IInvocationOperation { Syntax: InvocationExpressionSyntax call } when model.GetInterceptorMethod(call, cancellationToken) is not null => false,
                ICollectionExpressionOperation collection => !NewStructs.IsFilledInPlace(collection),
                _ => !MayBePartOfThis(operation) || Copies.IsCopied(operation),
            });

    /// <summary>A parameter of the primary constructor that a member uses is a field of the struct, and the compiler can make a new struct that an initializer fills in a field.</summary>
    static bool MayBePartOfThis(IOperation operation)
        => operation is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance or InstanceReferenceKind.ImplicitReceiver }
            || (operation is IParameterReferenceOperation reference && IsPrimaryConstructorParameter(reference.Parameter));

    public static bool IsPrimaryConstructorParameter(IParameterSymbol parameter)
        => parameter.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax().Parent?.Parent is TypeDeclarationSyntax);

    /// <summary>
    /// The structs that the parts of <c>this</c> have are looked at themselves, so a call on one gives no reference to other code by itself.
    /// It can with a second reference, in an argument or from <c>[InterpolatedStringHandlerArgument("")]</c>, or by returning what it got.
    /// </summary>
    static bool MayGetAnotherReference(IMethodSymbol method) => StructsThatKeepNoReference.GetsOtherReferences(method) || LastingReferences.IsUnscoped(method) || (method.AssociatedSymbol is { } property && LastingReferences.IsUnscoped(property));
}

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.MoveStaticMember;

/// <summary>
/// What the compiler shares between the delegates made in one type, which a member that moves to another type stops sharing with the source, and starts sharing with the target.
/// The lambdas of a type that capture nothing have one object as their <c>Target</c>, and every place in a type that converts the same static method to the same delegate type gets the same delegate.
/// </summary>
public class SharedDelegates(Compilation compilation, MemberDeclarationSyntax movedDeclaration, CancellationToken cancellationToken)
{
    /// <returns>A delegate the moved member makes that shares something with one made elsewhere in <paramref name="types"/>, or null.</returns>
    public RefusalReason? FindChange(IReadOnlyList<INamedTypeSymbol> types)
    {
        var moved = Delegates(movedDeclaration).ToList();
        if (moved.Count == 0)
        {
            return null;
        }

        var others = types
            .SelectMany(type => type.DeclaringSyntaxReferences)
            .Select(reference => reference.GetSyntax(cancellationToken))
            .SelectMany(Delegates)
            .Where(other => !movedDeclaration.Contains(other.Syntax))
            .ToList();
        return moved.Find(creation => others.Exists(other => SharesWith(creation, other))) is { } shared
            ? new RefusalReason(
                RefusalCodes.MethodIdentityObservable,
                $"The compiler shares the delegate of `{shared.Syntax}`, or its `Target`, among the code of one type, so after the move it could be another object than before.",
                Ranges.FromSpan(shared.Syntax.SyntaxTree, shared.Syntax.Span),
                DelegateIdentityChanges.Suggestion)
            : null;
    }

    static bool SharesWith(IDelegateCreationOperation creation, IDelegateCreationOperation other) => (creation.Target, other.Target) switch
    {
        (IAnonymousFunctionOperation, IAnonymousFunctionOperation) => true,
        (IMethodReferenceOperation method, IMethodReferenceOperation otherMethod) => SymbolEqualityComparer.Default.Equals(method.Method.OriginalDefinition, otherMethod.Method.OriginalDefinition),
        _ => false,
    };

    /// <summary>The delegates made in <paramref name="declaration"/>, but not in the types nested in it, that the compiler may keep, or whose <c>Target</c> it may share.</summary>
    IEnumerable<IDelegateCreationOperation> Delegates(SyntaxNode declaration)
        => OperationDescriber.Roots(compilation.GetSemanticModel(declaration.SyntaxTree), cancellationToken)
            .Where(root => declaration.Span.Contains(root.Syntax.Span) && IsDirectlyIn(root.Syntax, declaration))
            .SelectMany(OperationDescriber.Flatten)
            .OfType<IDelegateCreationOperation>()
            .Where(creation => MayBeShared(creation) && !DelegateIdentity.IsPassedToEnumerable(creation));

    static bool IsDirectlyIn(SyntaxNode node, SyntaxNode declaration)
        => node == declaration || !node.Ancestors().TakeWhile(ancestor => ancestor != declaration).Any(ancestor => ancestor is BaseTypeDeclarationSyntax);

    static bool MayBeShared(IDelegateCreationOperation creation) => creation.Target switch
    {
        IAnonymousFunctionOperation lambda => !UsesVariableFromOutside(lambda),
        IMethodReferenceOperation method => method.Method.IsStatic,
        _ => false,
    };

    /// <summary>The variables that a lambda captures are in an object that belongs to the method around it, and moves with it.</summary>
    static bool UsesVariableFromOutside(IAnonymousFunctionOperation lambda)
        => lambda.Descendants().Any(operation => operation switch
        {
            IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance } => true,
            ILocalReferenceOperation { Local: { IsConst: false } local } => IsDeclaredOutside(local, lambda),
            IParameterReferenceOperation reference => IsDeclaredOutside(reference.Parameter, lambda),
            _ => false,
        });

    /// <summary>Compares symbols, because the lambda of a query clause has a parameter for a variable that is declared in another clause.</summary>
    static bool IsDeclaredOutside(ISymbol variable, IAnonymousFunctionOperation lambda)
    {
        for (var container = variable.ContainingSymbol; container is not null; container = container.ContainingSymbol)
        {
            if (SymbolEqualityComparer.Default.Equals(container, lambda.Symbol))
            {
                return false;
            }
        }

        return true;
    }
}

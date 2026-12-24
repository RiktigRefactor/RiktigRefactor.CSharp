using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Whether code could tell one delegate from another made from the same source.</summary>
public static class DelegateIdentity
{
    /// <summary>
    /// The LINQ to Objects operators use a delegate without comparing it or handing it out.
    /// A delegate that is an element, as in `Append`, or a default or an accumulated value, is handed out.
    /// </summary>
    public static bool IsPassedToEnumerable(IDelegateCreationOperation creation)
        => creation.Parent is IArgumentOperation { Parameter.OriginalDefinition.Type.TypeKind: TypeKind.Delegate, Parent: IInvocationOperation invocation }
            && invocation.TargetMethod.ContainingType.ToDisplayString() == "System.Linq.Enumerable";

    /// <summary>True if the delegate is only kept in a local variable that the code does nothing with but call it.</summary>
    public static bool IsOnlyCalled(IDelegateCreationOperation creation, SemanticModel model, CancellationToken cancellationToken)
        => creation.Parent is IVariableInitializerOperation { Parent: IVariableDeclaratorOperation { Symbol: { } variable, Syntax: { } declarator } }
            && declarator.Ancestors().OfType<BlockSyntax>().FirstOrDefault() is { } scope
            && scope.DescendantNodes().OfType<IdentifierNameSyntax>()
                .Where(name => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, variable))
                .All(name => name.Parent is InvocationExpressionSyntax call && call.Expression == name);
}

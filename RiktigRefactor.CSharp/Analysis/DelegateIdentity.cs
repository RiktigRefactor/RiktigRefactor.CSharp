using Microsoft.CodeAnalysis;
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
}

using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Whether code could tell one delegate from another made from the same source.</summary>
public static class DelegateIdentity
{
    /// <summary>The LINQ to Objects operators use a delegate without comparing it or handing it out.</summary>
    public static bool IsPassedToEnumerable(IDelegateCreationOperation creation)
        => creation.Parent is IArgumentOperation { Parent: IInvocationOperation invocation }
            && invocation.TargetMethod.ContainingType.ToDisplayString() == "System.Linq.Enumerable";
}

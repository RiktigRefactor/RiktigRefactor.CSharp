using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReplaceDuplicateMethod;

/// <summary>
/// Finds code in a method body whose behavior depends on which declaration it is in, so two bodies with the same code behave differently:
/// the reflected current method, and delegates the compiler caches per lambda or method group.
/// Caller information the body passes implicitly is compared by <see cref="CallerInfoChanges"/> instead, since an option allows it to change.
/// </summary>
public static class DeclarationDependence
{
    public static RefusalReason? Find(MethodSide side, CancellationToken cancellationToken)
    {
        var body = side.Model.GetOperation(side.Declaration, cancellationToken);
        foreach (var operation in body?.Descendants() ?? [])
        {
            var problem = operation switch
            {
                IInvocationOperation { TargetMethod: { Name: "GetCurrentMethod", ContainingType: var type } } when type.ToDisplayString() == "System.Reflection.MethodBase"
                    => "The body reflects on the method it is in.",
                IDelegateCreationOperation creation when MayBeCached(creation) && !IsPassedToEnumerable(creation)
                    => "The body creates a delegate that the compiler may cache for each method, so callers could see two delegates become one.",
                _ => null,
            };
            if (problem is not null)
            {
                return new RefusalReason(RefusalCodes.MethodIdentityObservable, problem, Ranges.FromLocation(operation.Syntax.GetLocation()), null);
            }
        }

        return null;
    }

    /// <summary>A lambda that captures nothing, and a static method group, are cached in a static field, so each evaluation gives the same delegate.</summary>
    static bool MayBeCached(IDelegateCreationOperation creation) => creation.Target switch
    {
        IAnonymousFunctionOperation lambda => !Captures(lambda),
        IMethodReferenceOperation reference => reference.Method.IsStatic || reference.Method.MethodKind == MethodKind.LocalFunction,
        _ => true,
    };

    static bool Captures(IAnonymousFunctionOperation lambda)
    {
        var span = lambda.Syntax.Span;
        return lambda.Body.DescendantsAndSelf().Any(operation => operation switch
        {
            IInstanceReferenceOperation => true,
            ILocalReferenceOperation local => !IsDeclaredInside(local.Local, span),
            IParameterReferenceOperation parameter => !IsDeclaredInside(parameter.Parameter, span),
            IInvocationOperation { TargetMethod.MethodKind: MethodKind.LocalFunction } => true,
            _ => false,
        });
    }

    static bool IsDeclaredInside(ISymbol symbol, Microsoft.CodeAnalysis.Text.TextSpan span)
        => symbol.Locations.All(location => location.IsInSource && span.Contains(location.SourceSpan));

    /// <summary>The LINQ to Objects operators use a delegate without comparing it or handing it out.</summary>
    static bool IsPassedToEnumerable(IDelegateCreationOperation creation)
        => creation.Parent is IArgumentOperation { Parent: IInvocationOperation invocation }
            && invocation.TargetMethod.ContainingType.ToDisplayString() == "System.Linq.Enumerable";
}

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>Tells whether a call can keep a reference to a variable that it is passed.</summary>
public static class ReferencesPassed
{
    /// <summary>
    /// A reference can outlive the call only in what the call returns or in a <c>ref struct</c> that it can write to,
    /// so false needs a call that returns neither a reference nor a <c>ref struct</c>, and that has no argument or receiver that is a <c>ref struct</c>.
    /// </summary>
    public static bool MayOutliveCall(IArgumentOperation argument) => argument.Parent switch
    {
        IInvocationOperation call => call.TargetMethod.ReturnsByRef
            || call.TargetMethod.ReturnsByRefReadonly
            || IsRefStruct(call.TargetMethod.ReturnType)
            || IsRefStruct(call.Instance?.Type)
            || call.Arguments.Any(HasRefStruct),
        IObjectCreationOperation creation => IsRefStruct(creation.Type) || creation.Arguments.Any(HasRefStruct),
        _ => true,
    };

    static bool HasRefStruct(IArgumentOperation argument) => IsRefStruct(argument.Parameter?.Type) || IsRefStruct(argument.Value.Type);

    static bool IsRefStruct(ITypeSymbol? type) => type is { IsRefLikeType: true } or ITypeParameterSymbol { AllowsRefLikeType: true };
}

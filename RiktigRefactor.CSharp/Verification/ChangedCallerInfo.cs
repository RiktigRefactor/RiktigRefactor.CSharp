using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>A value of caller information that is another one after a rename.</summary>
/// <param name="Call">The call, or the statement or expression for which the compiler calls a method.</param>
/// <param name="Parameter">The parameter that receives the value.</param>
/// <param name="Attribute">The attribute of the parameter, in brackets, such as <c>[CallerMemberName]</c>.</param>
/// <param name="NewValue">The value after the rename, or null when it is not known.</param>
public record ChangedCallerInfo(IOperation Call, IParameterSymbol Parameter, string Attribute, string? OldValue, string? NewValue);

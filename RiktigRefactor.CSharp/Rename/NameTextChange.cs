using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Rename;

/// <summary>A place where the compiler makes a string of a name, which a rename changes.</summary>
/// <param name="Operation">The <c>nameof</c> or the call that receives caller information, or null when the compiler does not describe the place.</param>
/// <param name="CallerInfoParameter">The parameter that receives the string as caller information, or null for a <c>nameof</c>.</param>
public record NameTextChange(FileRange Location, string Message, IOperation? Operation, IParameterSymbol? CallerInfoParameter);

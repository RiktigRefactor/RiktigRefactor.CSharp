using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.InlineFunction;

/// <summary>An argument of the inlined call, and the parameter that gets it.</summary>
public record BoundArgument(ArgumentSyntax Argument, IParameterSymbol Parameter);

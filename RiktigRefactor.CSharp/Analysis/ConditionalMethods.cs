using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Methods with <c>[Conditional]</c>, and partial methods without a body: a call of one is compiled only where its symbol or a body is defined, which can differ between configurations, and where it is left out, so are its arguments.
/// </summary>
public static class ConditionalMethods
{
    /// <summary>An override of a <c>[Conditional]</c> method is conditional too, and so is an extension method called as one.</summary>
    public static bool IsConditional(IMethodSymbol method)
    {
        for (var current = (method.ReducedFrom ?? method).OriginalDefinition; current is not null; current = current.OverriddenMethod?.OriginalDefinition)
        {
            if (HasNoBody(current) || current.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Diagnostics.ConditionalAttribute"))
            {
                return true;
            }
        }

        return false;
    }

    static bool HasNoBody(IMethodSymbol method) => method.IsPartialDefinition && method.PartialImplementationPart is null;
}

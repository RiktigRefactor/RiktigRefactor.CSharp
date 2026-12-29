using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

internal static class ExceptionTypes
{
    internal static bool IsException(INamedTypeSymbol type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (current.ToDisplayString() == "System.Exception")
            {
                return true;
            }
        }

        return false;
    }
}

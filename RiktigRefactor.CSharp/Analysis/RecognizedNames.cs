using Microsoft.CodeAnalysis;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Names the compiler or the runtime gives a meaning wherever they are declared, without any reference to them.
/// The compiler finds attributes such as <c>[Conditional]</c>, and types such as <c>System.Threading.Lock</c>, by their full name, also when the workspace declares them.
/// </summary>
public static class RecognizedNames
{
    static readonly string[] NamespacesWithRecognizedTypes = ["System", "Microsoft.CodeAnalysis", "Microsoft.CSharp", "Microsoft.VisualBasic"];

    /// <summary>The method that a destructor is compiled to, and that the destructors of derived types call.</summary>
    const string Finalizer = "Finalize";

    /// <summary>The method that the runtime calls to get the marshaler named in a `[MarshalAs]`.</summary>
    const string MarshalerFactory = "GetInstance";

    /// <summary>
    /// How the names of operators start when they are compiled.
    /// `dynamic` operations and expression trees look some of them up by name, and also find a method that is not an operator, such as `op_Equality` for `==`.
    /// </summary>
    const string OperatorPrefix = "op_";

    /// <summary>True if the compiler or the runtime may recognize a type with this qualified name, or a member of it.</summary>
    public static bool MayBeRecognized(string qualifiedName)
        => NamespacesWithRecognizedTypes.Any(recognized => qualifiedName == recognized || qualifiedName.StartsWith(recognized + ".", StringComparison.Ordinal));

    /// <summary>True if <paramref name="symbol"/> is a namespace, type or member that the compiler or the runtime may recognize by its full name, now or when it is named <paramref name="newName"/>.</summary>
    public static bool MayBeRecognized(ISymbol symbol, string newName)
    {
        if (symbol is not INamespaceOrTypeSymbol && symbol.ContainingType is null)
        {
            return false;
        }

        if (IsMemberFoundByName(symbol, symbol.Name) || IsMemberFoundByName(symbol, newName))
        {
            return true;
        }

        if (symbol is ITypeParameterSymbol)
        {
            return false;
        }

        var container = symbol.ContainingNamespace is { IsGlobalNamespace: false } containing ? containing.ToDisplayString() + "." : string.Empty;
        return MayBeRecognized(container + symbol.Name) || MayBeRecognized(container + newName);
    }

    /// <summary>True if the compiler or the runtime finds a member like <paramref name="symbol"/> in any type when it is named <paramref name="name"/>.</summary>
    static bool IsMemberFoundByName(ISymbol symbol, string name) => name switch
    {
        Finalizer => symbol is not INamespaceOrTypeSymbol,
        MarshalerFactory => CanBeMarshalerFactory(symbol),
        _ => name.StartsWith(OperatorPrefix, StringComparison.Ordinal) && symbol is IMethodSymbol { MethodKind: MethodKind.Ordinary, IsStatic: true },
    };

    static bool CanBeMarshalerFactory(ISymbol symbol)
        => symbol is IMethodSymbol { IsStatic: true, Parameters: [{ Type.SpecialType: SpecialType.System_String }] } method
            && method.ReturnType.ToDisplayString(SymbolDisplayFormat.CSharpErrorMessageFormat) == "System.Runtime.InteropServices.ICustomMarshaler";
}

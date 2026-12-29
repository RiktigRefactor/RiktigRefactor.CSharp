using System.Runtime.CompilerServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Tells whether a call can keep a reference to a variable that it gets, so that other code can change the variable after the call.</summary>
public static class References
{
    static readonly ConditionalWeakTable<Compilation, object> UnsafeProjects = [];

    /// <param name="call">A call of a method, a constructor or a property.</param>
    /// <param name="parameter">The parameter that gets the reference, or null for the receiver.</param>
    public static bool MayKeep(Compilation compilation, IOperation call, IParameterSymbol? parameter)
    {
        if (MemberOf(call) is not { } member || !IsSafeCode(compilation, member))
        {
            return true;
        }

        // A member of a struct can only return a reference to the struct, or keep it in one, when it says so.
        if (parameter is null)
        {
            return IsUnscoped(member) || (member is IPropertySymbol property && (IsUnscoped(property.GetMethod) || IsUnscoped(property.SetMethod)));
        }

        // Without unsafe code, any other reference can only be kept in what the call returns, or in a `ref struct` that it gets.
        return IsReference(member)
            || IsRefStruct(call.Type)
            || call.Type is IPointerTypeSymbol or IFunctionPointerTypeSymbol
            || IsRefStruct(member.ContainingType)
            || IsRefStruct(parameter.Type)
            || ParametersOf(member).Any(other => IsRefStruct(other.Type));
    }

    static bool IsUnscoped(ISymbol? member)
        => member?.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Diagnostics.CodeAnalysis.UnscopedRefAttribute") == true;

    public static ISymbol? MemberOf(IOperation call) => call switch
    {
        IInvocationOperation invocation => invocation.TargetMethod,
        IObjectCreationOperation creation => creation.Constructor,
        IPropertyReferenceOperation property => property.Property,
        _ => null,
    };

    /// <summary>The runtime's own code does not keep pointers to variables that it gets as references, and neither can this project's, when nothing in it is unsafe.</summary>
    static bool IsSafeCode(Compilation compilation, ISymbol member)
        => SymbolEqualityComparer.Default.Equals(member.ContainingAssembly, compilation.Assembly)
            ? !HasUnsafeCode(compilation)
            : member.DeclaringSyntaxReferences.IsEmpty && IsOfRuntime(member.ContainingAssembly) && !IsForUnsafeCode(member.ContainingType);

    /// <summary>The members of these give a pointer, or a reference of another type, to what they get a reference to.</summary>
    static bool IsForUnsafeCode(INamedTypeSymbol? type) => type?.ToDisplayString() is "System.Runtime.CompilerServices.Unsafe" or "System.Runtime.InteropServices.MemoryMarshal";

    static bool IsOfRuntime(IAssemblySymbol? assembly)
        => assembly is not null && (assembly.Name is "mscorlib" or "netstandard" or "System" || assembly.Name.StartsWith("System.", StringComparison.Ordinal))
            && !assembly.Identity.PublicKeyToken.IsEmpty;

    static bool HasUnsafeCode(Compilation compilation)
        => (bool)UnsafeProjects.GetValue(compilation, project => project.SyntaxTrees.Any(tree => UnsafeCode.IsIn(tree.GetRoot())));

    static bool IsReference(ISymbol member) => member switch
    {
        IMethodSymbol method => method.ReturnsByRef || method.ReturnsByRefReadonly,
        IPropertySymbol property => property.ReturnsByRef || property.ReturnsByRefReadonly,
        _ => true,
    };

    static IEnumerable<IParameterSymbol> ParametersOf(ISymbol member) => member switch
    {
        IMethodSymbol method => method.Parameters,
        IPropertySymbol property => property.Parameters,
        _ => [],
    };

    internal static bool IsRefStruct(ITypeSymbol? type) => type is { IsRefLikeType: true } or ITypeParameterSymbol { AllowsRefLikeType: true };
}

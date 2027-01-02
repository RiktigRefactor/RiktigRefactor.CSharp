using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Answers whether the code of an assembly, or of any assembly it references, may turn a reference into a pointer that outlives the call it was passed to:
/// through <c>unsafe</c> code, <c>extern</c> (native) methods, or the methods of <c>Unsafe</c> and <c>MemoryMarshal</c>.
/// It answers for the code that is there, and not for what such an assembly calls through an interface, a delegate or an override that another one implements.
/// The .NET libraries and the C# compiler's are trusted not to, except <c>Unsafe</c> and <c>MemoryMarshal</c>, which callers check by name; other compiled assemblies can't be read, so they may.
/// </summary>
public class UnsafeCodeReach(Compilation compilation, CancellationToken cancellationToken)
{
    readonly Dictionary<AssemblyIdentity, bool> _answers = [];

    public bool MayUseUnsafeCode(IAssemblySymbol? assembly) => MayUseUnsafeCode(assembly, compilation);

    /// <summary>
    /// Whether a struct may have members that keep a reference to it, going only by where it comes from.
    /// That its assembly has no unsafe code proves nothing: a member can pass <c>this</c> or a field by reference to code of the caller, through an interface, a delegate, an override or a type argument.
    /// The structs of .NET and of the C# compiler do that only to call a member of a type argument on a field, as a tuple does, so their type arguments have to be looked at too.
    /// </summary>
    public bool MayKeepReferenceToItself(INamedTypeSymbol type)
        => MayUseUnsafeCode(compilation.Assembly) && !(type.ContainingAssembly is { } assembly && IsTrusted(assembly));

    bool MayUseUnsafeCode(IAssemblySymbol? assembly, Compilation referencingCompilation)
    {
        if (assembly is null)
        {
            return true;
        }

        if (IsTrusted(assembly))
        {
            return false;
        }

        if (this._answers.TryGetValue(assembly.Identity, out var known))
        {
            return known;
        }

        this._answers[assembly.Identity] = true;
        var source = SourceCompilationOf(assembly, referencingCompilation);
        var answer = source is null
            || UsesUnsafeCode(source)
            || source.SourceModule.ReferencedAssemblySymbols.Any(referenced => MayUseUnsafeCode(referenced, source));
        this._answers[assembly.Identity] = answer;
        return answer;
    }

    public static Compilation? SourceCompilationOf(IAssemblySymbol assembly, Compilation referencingCompilation)
    {
        if (SymbolEqualityComparer.Default.Equals(assembly, referencingCompilation.Assembly))
        {
            return referencingCompilation;
        }

        return (referencingCompilation.GetMetadataReference(assembly) as CompilationReference)?.Compilation;
    }

    bool UsesUnsafeCode(Compilation source)
        => source.SyntaxTrees.Any(tree => UnsafeCode.IsIn(tree.GetRoot(cancellationToken)));

    public static bool IsTrusted(IAssemblySymbol assembly)
        => assembly.Name is "mscorlib" or "netstandard" or "System" or "Microsoft.CSharp" or "Microsoft.VisualBasic" or "Microsoft.VisualBasic.Core" or "WindowsBase" or "Microsoft.CodeAnalysis"
            || assembly.Name.StartsWith("System.", StringComparison.Ordinal)
            || assembly.Name.StartsWith("Microsoft.Win32.", StringComparison.Ordinal)
            || assembly.Name.StartsWith("Microsoft.Extensions.", StringComparison.Ordinal)
            || assembly.Name.StartsWith("Microsoft.CodeAnalysis.", StringComparison.Ordinal);
}

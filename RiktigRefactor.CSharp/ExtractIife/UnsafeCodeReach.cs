using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace RiktigRefactor.CSharp.ExtractIife;

/// <summary>
/// Answers whether the code of an assembly, or of any assembly it references, may turn a reference into a pointer that outlives the call it was passed to:
/// through <c>unsafe</c> code, <c>extern</c> (native) methods, or the methods of <c>Unsafe</c> and <c>MemoryMarshal</c>.
/// The .NET libraries are trusted not to, except <c>Unsafe</c> and <c>MemoryMarshal</c>, which callers check by name; other compiled assemblies can't be read, so they may.
/// </summary>
public class UnsafeCodeReach(Compilation compilation, CancellationToken cancellationToken)
{
    readonly Dictionary<AssemblyIdentity, bool> _answers = [];

    public bool MayUseUnsafeCode(IAssemblySymbol? assembly) => MayUseUnsafeCode(assembly, compilation);

    bool MayUseUnsafeCode(IAssemblySymbol? assembly, Compilation referencingCompilation)
    {
        if (assembly is null)
        {
            return true;
        }

        if (IsDotNetLibrary(assembly))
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

    static Compilation? SourceCompilationOf(IAssemblySymbol assembly, Compilation referencingCompilation)
    {
        if (SymbolEqualityComparer.Default.Equals(assembly, referencingCompilation.Assembly))
        {
            return referencingCompilation;
        }

        return (referencingCompilation.GetMetadataReference(assembly) as CompilationReference)?.Compilation;
    }

    bool UsesUnsafeCode(Compilation source)
        => source.SyntaxTrees.Any(tree => tree.GetRoot(cancellationToken).DescendantTokens().Any(IsUnsafeCodeToken));

    static bool IsUnsafeCodeToken(SyntaxToken token)
        => token.IsKind(SyntaxKind.UnsafeKeyword)
            || token.IsKind(SyntaxKind.ExternKeyword)
            || (token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText is "Unsafe" or "MemoryMarshal");

    static bool IsDotNetLibrary(IAssemblySymbol assembly)
        => assembly.Name is "mscorlib" or "netstandard" or "System" or "Microsoft.CSharp" or "Microsoft.VisualBasic" or "Microsoft.VisualBasic.Core" or "WindowsBase"
            || assembly.Name.StartsWith("System.", StringComparison.Ordinal)
            || assembly.Name.StartsWith("Microsoft.Win32.", StringComparison.Ordinal)
            || assembly.Name.StartsWith("Microsoft.Extensions.", StringComparison.Ordinal);
}

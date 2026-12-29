using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Takes each reason to refuse out of the library in turn, and checks that a test fails without it.
/// The reasons that no test needs are compared with the approved ones in <c>Mutations</c>: those for which another check refuses the same, or that guard against a bug of the tool.
/// It takes hours, so it runs only with <c>RIKTIG_MUTATIONS=1</c>, or for one directory of the library, such as <c>RIKTIG_MUTATIONS=InlineVariable</c>.
/// </summary>
public partial class MutationTests(ITestOutputHelper output)
{
    const string GlobalUsings = "global using System; global using System.Collections.Generic; global using System.IO; global using System.Linq; global using System.Threading; global using System.Threading.Tasks;";

    /// <summary>In hexadecimal, 8 GB: without the check that ends a recursion, the tests would take all the memory of the machine, and stop it.</summary>
    const string MostMemory = "200000000";

    static readonly string? Selected = Environment.GetEnvironmentVariable("RIKTIG_MUTATIONS");

    /// <summary>Tests that take long, or that are not about what is refused.</summary>
    static readonly string[] KindsOfTestsLeftOut = ["CommandTests", "CommitTests", "CoverageTests", "FuzzTests", "CorpusTests", "EveryPlaceTests", "MutationTests", "AdversarialPassTests", "NpmLauncherTests", "NpmNewerVersionTests", "HazardAnswersTests", "HelpOutputTests", "CodeExplanationsTests"];

    /// <summary>Tests of what several refactorings share, which their own test classes leave to these.</summary>
    static readonly string[] TestsOfSeveralRefactorings = ["EditedFiles", "ConditionalSourceFiles", "SharedFile", "OtherConfigurations", "InputErrors"];

    /// <summary>What the names of the test classes have for a directory whose name they do not have, or not all; the files of any other directory are tried on all tests.</summary>
    static readonly Dictionary<string, string[]> CasesOfSharedCode = new(StringComparer.Ordinal)
    {
        ["Extraction"] = ["ExtractIife", "ExtractMethod", "ExtractionVerifier"],
        ["ExtractMethod"] = ["ExtractMethod", "ExtractionVerifier"],
        ["IfStatements"] = ["IfStatement", "RestructuringVerifier", "SplitAndCondition", "JoinNestedIfs", "ChainExclusiveIfs", "ConsolidateConditionalFragments", "MoveStatementIntoBranches", "SimplifyConstantCondition", "IntroduceEmptyConditional"],
        ["ChangeComment"] = ["ChangeComment", "RemoveComment"],
        ["ReorderParameters"] = ["ReorderParameters", "ArgumentCheck"],
        ["MoveStaticMember"] = ["MoveStaticMember", "NewFileBuildInclusion"],
    };

    public static TheoryData<string> Directories
        => [.. Directory.EnumerateDirectories(LibraryDirectory()).Select(path => Path.GetFileName(path)).Where(name => name is not ("bin" or "obj" or "Protocol")).Order(StringComparer.Ordinal)];

    [Theory]
    [MemberData(nameof(Directories))]
    public async Task EveryReasonToRefuseIsNeededByATest(string directoryOfLibrary)
    {
        Assert.SkipUnless(Selected == "1" || Selected == directoryOfLibrary, "Set RIKTIG_MUTATIONS=1, or to the directory, to run it.");
        var library = LibraryDirectory();
        var sources = Directory.EnumerateFiles(library, "*.cs", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(library, path).Replace('\\', '/'))
            .Where(file => !file.StartsWith("obj/", StringComparison.Ordinal) && !file.StartsWith("bin/", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToDictionary(file => file, file => File.ReadAllText(Path.Combine(library, file)), StringComparer.Ordinal);
        var mutants = sources.Where(source => source.Key.StartsWith(directoryOfLibrary + "/", StringComparison.Ordinal)).SelectMany(source => Mutant.Of(source.Key, source.Value)).ToList();
        var compilation = CSharpCompilation.Create(
            "RiktigRefactor.CSharp",
            sources.Select(source => Parse(source.Key, source.Value)).Append(Parse("GlobalUsings.cs", GlobalUsings)),
            References(),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

        var directory = Directory.CreateTempSubdirectory("riktig-mutants-").FullName;
        try
        {
            CopyTests(directory);
            var failureBefore = await FindFailureAsync(directory, compilation, mutants[0].File);
            Assert.True(failureBefore is null, $"The cases must pass before anything is taken out:\n{failureBefore}");

            var survivors = new List<string>();
            foreach (var mutant in mutants)
            {
                var mutated = compilation.ReplaceSyntaxTree(compilation.SyntaxTrees.Single(tree => tree.FilePath == mutant.File), Parse(mutant.File, mutant.Text));
                var survives = await FindFailureAsync(directory, mutated, mutant.File) is null;
                output.WriteLine($"{(survives ? "SURVIVES" : "noticed ")} {mutant.File} {mutant.Rule}");
                if (survives)
                {
                    survivors.Add($"{mutant.File} {mutant.Rule}");
                }
            }

            await Verify(string.Join('\n', survivors)).UseDirectory("Mutations").UseFileName(directoryOfLibrary);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    /// <summary>No source generator runs here, so what one would write for <c>[GeneratedRegex]</c> is written out.</summary>
    static SyntaxTree Parse(string file, string text)
        => CSharpSyntaxTree.ParseText(GeneratedRegex().Replace(text, "static Regex ${name}() => new(${arguments});"), path: file);

    [GeneratedRegex(@"\[GeneratedRegex\((?<arguments>.*)\)\]\s+(private )?static partial Regex (?<name>\w+)\(\);")]
    private static partial Regex GeneratedRegex();

    static IEnumerable<MetadataReference> References()
        => ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
            .Where(path => !Path.GetFileName(path).StartsWith("RiktigRefactor.", StringComparison.Ordinal))
            .Select(path => MetadataReference.CreateFromFile(path));

    static void CopyTests(string directory)
    {
        foreach (var file in Directory.EnumerateFiles(AppContext.BaseDirectory, "*", SearchOption.AllDirectories))
        {
            var copy = Path.Combine(directory, Path.GetRelativePath(AppContext.BaseDirectory, file));
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            File.Copy(file, copy);
        }
    }

    /// <summary>A library that does not compile without the check needs it, so it counts as noticed.</summary>
    static async Task<string?> FindFailureAsync(string directory, CSharpCompilation library, string changedFile)
    {
        var emitted = library.Emit(Path.Combine(directory, "RiktigRefactor.CSharp.dll"), cancellationToken: TestContext.Current.CancellationToken);
        if (!emitted.Success)
        {
            return string.Join('\n', emitted.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error));
        }

        var start = new ProcessStartInfo("dotnet", [Path.Combine(directory, "RiktigRefactor.CSharp.Tests.dll"), .. ClassesFor(changedFile).SelectMany(name => new[] { "-class", name }), "-stopOnFail"]) { RedirectStandardOutput = true, RedirectStandardError = true };
        start.Environment.Remove("RIKTIG_MUTATIONS");
        start.Environment["DOTNET_GCHeapHardLimit"] = MostMemory;
        using var process = Process.Start(start)!;
        var printed = await Task.WhenAll(process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken), process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken));
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        return process.ExitCode == 0 ? null : string.Concat(printed);
    }

    static IReadOnlyList<string> ClassesFor(string changedFile)
    {
        var directory = changedFile.Split('/')[0];
        var classes = typeof(MutationTests).Assembly.GetTypes()
            .Where(type => type is { IsNested: false, IsAbstract: false } && type.Name.EndsWith("Tests", StringComparison.Ordinal) && !KindsOfTestsLeftOut.Any(kind => type.Name.EndsWith(kind, StringComparison.Ordinal)))
            .Select(type => type.FullName!)
            .ToList();
        var ofRefactoring = classes.Where(name => (CasesOfSharedCode.GetValueOrDefault(directory) ?? [directory]).Any(part => name.Contains(part, StringComparison.Ordinal))).ToList();
        return ofRefactoring.Count > 0 ? [.. ofRefactoring.Union(classes.Where(name => TestsOfSeveralRefactorings.Any(part => name.Contains(part, StringComparison.Ordinal))))] : classes;
    }

    static string LibraryDirectory([CallerFilePath] string thisFile = "") => Path.Combine(Path.GetDirectoryName(thisFile)!, "..", "RiktigRefactor.CSharp");
}

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Takes each reason to refuse out of the library in turn, and checks that a test case fails without it.
/// The reasons that no case needs are compared with the approved ones: those for which another check refuses the same, or that guard against a bug of the tool.
/// It takes hours, so it runs only with <c>RIKTIG_MUTATIONS=1</c>, or with a part of the path of the files to change, such as <c>RIKTIG_MUTATIONS=InlineVariable/</c>, which compares nothing.
/// </summary>
public partial class MutationTests(ITestOutputHelper output)
{
    const string GlobalUsings = "global using System; global using System.Collections.Generic; global using System.IO; global using System.Linq; global using System.Threading; global using System.Threading.Tasks;";

    static readonly string? Selected = Environment.GetEnvironmentVariable("RIKTIG_MUTATIONS");

    /// <summary>The classes of cases for the files of a directory whose name is not a refactoring's; those of any other directory are tried on all cases.</summary>
    static readonly Dictionary<string, string[]> CasesOfSharedCode = new(StringComparer.Ordinal)
    {
        ["Extraction"] = ["ExtractIife", "ExtractMethod"],
        ["IfStatements"] = ["SplitAndCondition", "JoinNestedIfs", "ChainExclusiveIfs", "ConsolidateConditionalFragments", "MoveStatementIntoBranches"],
    };

    [Fact]
    public async Task EveryReasonToRefuseIsNeededByACase()
    {
        Assert.SkipUnless(Selected is not null, "Set RIKTIG_MUTATIONS=1, or to a part of a path, to run it.");
        var library = Path.Combine(TestsDirectory(), "..", "RiktigRefactor.CSharp");
        var sources = Directory.EnumerateFiles(library, "*.cs", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(library, path).Replace('\\', '/'))
            .Where(file => !file.StartsWith("obj/", StringComparison.Ordinal) && !file.StartsWith("bin/", StringComparison.Ordinal))
            .Order(StringComparer.Ordinal)
            .ToDictionary(file => file, file => File.ReadAllText(Path.Combine(library, file)), StringComparer.Ordinal);
        var mutants = sources.Where(source => Selected == "1" || source.Key.Contains(Selected!, StringComparison.Ordinal)).SelectMany(source => Mutant.Of(source.Key, source.Value)).ToList();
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

            if (Selected == "1")
            {
                await Verify(string.Join('\n', survivors));
            }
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
        using var process = Process.Start(start)!;
        var printed = await Task.WhenAll(process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken), process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken));
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        return process.ExitCode == 0 ? null : string.Concat(printed);
    }

    static IReadOnlyList<string> ClassesFor(string changedFile)
    {
        var directory = changedFile.Split('/')[0];
        var classes = typeof(MutationTests).Assembly.GetTypes().Select(type => type.FullName!).Where(name => name.EndsWith("CaseTests", StringComparison.Ordinal)).ToList();
        var ofRefactoring = classes.Where(name => (CasesOfSharedCode.GetValueOrDefault(directory) ?? [directory]).Any(refactoring => name.EndsWith(refactoring + "CaseTests", StringComparison.Ordinal))).ToList();
        return ofRefactoring.Count > 0 ? ofRefactoring : classes;
    }

    static string TestsDirectory([CallerFilePath] string thisFile = "") => Path.GetDirectoryName(thisFile)!;
}

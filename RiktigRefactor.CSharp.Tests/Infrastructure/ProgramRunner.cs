using System.Reflection;
using System.Runtime.Loader;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Compiles C# source files into a program and runs it, reporting everything a user could see.</summary>
public static class ProgramRunner
{
    public static readonly CSharpParseOptions ParseOptions = new(LanguageVersion.Latest);

    public static readonly IReadOnlyList<MetadataReference> References = LoadRuntimeReferences();

    /// <returns>Null if the program compiled and ran without throwing; otherwise a description of the failure.</returns>
    public static string? CompileAndRun(IReadOnlyDictionary<string, string> files, IReadOnlyDictionary<string, IReadOnlyList<string>>? projects = null)
        => Run(files, projects).Failure;

    public static ProgramRun Run(IReadOnlyDictionary<string, string> files, IReadOnlyDictionary<string, IReadOnlyList<string>>? projects = null)
    {
        var context = new AssemblyLoadContext("TestProgram", isCollectible: true);
        try
        {
            var compiledProjects = new Dictionary<string, MetadataReference>(StringComparer.Ordinal);
            var projectOrder = projects?.Keys.ToList() ?? [TestWorkspace.SingleProjectName];
            Assembly? entryAssembly = null;
            foreach (var project in projectOrder)
            {
                var isEntry = project == projectOrder[^1];
                var projectFiles = projects is null ? files : files.Where(file => file.Key.StartsWith(project + "/", StringComparison.Ordinal));
                var trees = projectFiles.OrderBy(file => file.Key, StringComparer.Ordinal).Select(file => CSharpSyntaxTree.ParseText(file.Value, ParseOptions, file.Key));
                var referencedProjects = projects?[project].Select(name => compiledProjects[name]) ?? [];
                var compilation = CSharpCompilation.Create(
                    project,
                    trees,
                    [.. References, .. referencedProjects],
                    new CSharpCompilationOptions(isEntry ? OutputKind.ConsoleApplication : OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable, allowUnsafe: true));

                var image = new MemoryStream();
                var emit = compilation.Emit(image);
                if (!emit.Success)
                {
                    var errors = emit.Diagnostics.Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error);
                    return new ProgramRun($"Compile failed ({project}):\n" + string.Join("\n", errors), string.Empty, 0, null);
                }

                compiledProjects[project] = MetadataReference.CreateFromImage(image.ToArray());
                image.Position = 0;
                var assembly = context.LoadFromStream(image);
                if (isEntry)
                {
                    entryAssembly = assembly;
                }
            }

            var entryPoint = entryAssembly!.EntryPoint
                ?? throw new InvalidOperationException("The program has no entry point.");
            return Run(entryPoint);
        }
        finally
        {
            context.Unload();
        }
    }

    static ProgramRun Run(MethodInfo entryPoint)
    {
        object?[]? arguments = entryPoint.GetParameters().Length == 0 ? null : [Array.Empty<string>()];
        var exitCode = 0;
        string? exceptionText = null;
        var output = ConsoleCapture.Run(() =>
        {
            try
            {
                exitCode = entryPoint.Invoke(null, arguments) is int returned ? returned : 0;
            }
            catch (TargetInvocationException exception) when (exception.InnerException is { } thrown)
            {
                exceptionText = $"{thrown.GetType()}: {thrown.Message}";
            }
        });
        return new ProgramRun(null, output, exitCode, exceptionText);
    }

    static List<MetadataReference> LoadRuntimeReferences()
    {
        var runtimeDirectory = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
        var trustedAssemblies = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator);
        return
        [
            .. trustedAssemblies
                .Where(path => Path.GetDirectoryName(path) == runtimeDirectory)
                .Select(path => MetadataReference.CreateFromFile(path)),
        ];
    }
}

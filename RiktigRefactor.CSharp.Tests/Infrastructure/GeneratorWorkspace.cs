using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Workspaces the case format can't express: files linked into two projects, and projects with the test source generators.</summary>
public static class GeneratorWorkspace
{
    public static Solution LinkedIntoTwoProjects(string text)
    {
        var solution = new AdhocWorkspace().CurrentSolution;
        foreach (var name in new[] { "First", "Second" })
        {
            var project = AddProject(ref solution, name);
            solution = solution.AddDocument(DocumentId.CreateNewId(project), "Shared.cs", SourceText.From(text), filePath: "/src/Shared.cs");
        }

        return solution;
    }

    /// <summary>A project with the test generators, each of which a marker file among the additional files turns on.</summary>
    public static Solution ProjectWithGenerator(string additionalFile, string additionalText)
    {
        var solution = new AdhocWorkspace().CurrentSolution;
        var project = AddProject(ref solution, "App", OutputKind.ConsoleApplication);
        solution = solution.AddAnalyzerReference(project, TestGenerators(typeof(TypeNamesSourceGenerator).Assembly.Location));
        return solution.AddAdditionalDocument(DocumentId.CreateNewId(project), additionalFile, SourceText.From(additionalText), filePath: additionalFile);
    }

    /// <param name="path">The assembly of the tests, or a copy of it.</param>
    public static AnalyzerReference TestGenerators(string path) => new AnalyzerFileReference(path, new TestAssemblyLoader());

    public static Solution AddDocument(Solution solution, string name, string text)
    {
        var project = solution.Projects.Single().Id;
        return solution.AddDocument(DocumentId.CreateNewId(project), name, SourceText.From(text), filePath: name);
    }

    static ProjectId AddProject(ref Solution solution, string name, OutputKind kind = OutputKind.DynamicallyLinkedLibrary)
    {
        var id = ProjectId.CreateNewId();
        solution = solution.AddProject(ProjectInfo.Create(
            id,
            VersionStamp.Create(),
            name,
            name,
            LanguageNames.CSharp,
            compilationOptions: new CSharpCompilationOptions(kind),
            parseOptions: ProgramRunner.ParseOptions,
            metadataReferences: ProgramRunner.References));
        return id;
    }

    class TestAssemblyLoader : IAnalyzerAssemblyLoader
    {
        public void AddDependencyLocation(string fullPath)
        {
        }

        public System.Reflection.Assembly LoadFromPath(string fullPath) => typeof(TestAssemblyLoader).Assembly;
    }
}

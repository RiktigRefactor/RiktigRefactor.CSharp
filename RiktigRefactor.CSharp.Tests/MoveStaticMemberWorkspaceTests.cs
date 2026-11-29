using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Move static member in workspaces the case format can't express: linked files and source generators.</summary>
public class MoveStaticMemberWorkspaceTests
{
    const string Shared = """
        public static class Order
        {
            public static int Tax(int amount) => amount / 4;

            public static int Total(int amount) => amount + Tax(amount);
        }

        public static class Pricing
        {
        }
        """;

    // Each project has its own copy of the file's text, so editing one copy would change the other project's code, unverified, once the file is written.
    [Fact]
    public async Task RefusesToCreateTheTargetFromAFileLinkedIntoTwoProjects()
    {
        var solution = LinkedIntoTwoProjects(Shared);

        var result = await MoveAsync(solution, "Shared.cs", "Tax", "Billing", createTarget: true);

        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task RefusesToMoveWithinAFileLinkedIntoTwoProjects()
    {
        var solution = LinkedIntoTwoProjects(Shared);

        var result = await MoveAsync(solution, "Shared.cs", "Tax", "Pricing", createTarget: false);

        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    // The generator lists every class, so a new class changes the generated `TypeNames.All`.
    [Fact]
    public async Task RefusesToCreateATargetThatChangesGeneratedCode()
    {
        var solution = ProjectWithGenerator("TypeNames.marker", string.Empty);
        solution = AddDocument(solution, "Order.cs", "public static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (TypeNames.All != \"Order,Program\" || Order.Tax(8) != 2) throw new System.Exception(); } }");

        var result = await MoveAsync(solution, "Order.cs", "Tax", "Pricing", createTarget: true);

        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task RefusesToCreateATargetForAMemberDeclaredInGeneratedCode()
    {
        var solution = ProjectWithGenerator("Generated.txt", "public static class Order { public static int Tax(int amount) => amount / 4; }");
        solution = AddDocument(solution, "Program.cs", "class Program { static void Main() { if (Order.Tax(8) != 2) throw new System.Exception(); } }");

        var result = await MoveAsync(solution, "Program.cs", "Tax", "Pricing", createTarget: true);

        Assert.Equal(RefactoringStatus.Refused, result.Status);
    }

    static async Task<RefactoringResult> MoveAsync(Solution solution, string documentName, string name, string target, bool createTarget)
    {
        var document = solution.Projects.SelectMany(project => project.Documents).First(document => document.Name == documentName);
        var text = (await document.GetTextAsync(TestContext.Current.CancellationToken)).ToString();
        var position = text.IndexOf(" " + name + "(", StringComparison.Ordinal) + 1;
        return await MoveStaticMemberRefactoring.MoveAsync(solution, document.Id, position, target, createTarget: createTarget, cancellationToken: TestContext.Current.CancellationToken);
    }

    static Solution LinkedIntoTwoProjects(string text)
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
    static Solution ProjectWithGenerator(string additionalFile, string additionalText)
    {
        var solution = new AdhocWorkspace().CurrentSolution;
        var project = AddProject(ref solution, "App", OutputKind.ConsoleApplication);
        solution = solution.AddAnalyzerReference(project, new AnalyzerFileReference(typeof(TypeNamesSourceGenerator).Assembly.Location, new TestAssemblyLoader()));
        return solution.AddAdditionalDocument(DocumentId.CreateNewId(project), additionalFile, SourceText.From(additionalText), filePath: additionalFile);
    }

    static Solution AddDocument(Solution solution, string name, string text)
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

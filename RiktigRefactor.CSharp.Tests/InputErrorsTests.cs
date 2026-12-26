using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>What every refactoring refuses because the tool can't know what the code means.</summary>
public class InputErrorsTests
{
    const string Program = "class Program { static void Main() { } }";
    const string Broken = "class Broken { int number = missing; }";

    [Fact]
    public async Task EveryRefactoringRefusesAProjectThatDoesNotCompile()
        => await AssertEveryRefactoringRefusesAsync(TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Program, ["Broken.cs"] = Broken }));

    [Fact]
    public async Task EveryRefactoringRefusesAProjectWhoseGeneratorIsMissing()
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = Program });
        await AssertEveryRefactoringRefusesAsync(solution.AddAnalyzerReference(solution.ProjectIds[0], new UnresolvedAnalyzerReference("NotBuilt.dll")));
    }

    [Fact]
    public async Task EveryRefactoringRefusesAProjectWhoseGeneratorThrows()
        => await AssertEveryRefactoringRefusesAsync(GeneratorWorkspace.AddDocument(GeneratorWorkspace.ProjectWithGenerator("Throws.marker", string.Empty), "Program.cs", Program));

    static async Task AssertEveryRefactoringRefusesAsync(Solution solution)
    {
        var document = TestWorkspace.FindDocument(solution, "Program.cs");
        var refactorings = typeof(RefactoringResult).Assembly.GetTypes()
            .Where(type => type.Name.EndsWith("Refactoring", StringComparison.Ordinal))
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.ReturnType == typeof(Task<RefactoringResult>))
            .ToList();

        Assert.Equal(27, refactorings.Count);
        foreach (var refactoring in refactorings)
        {
            object?[] arguments = [.. refactoring.GetParameters().Select(parameter => parameter switch
            {
                { Name: "experimental" } => true,
                { HasDefaultValue: true } => parameter.ParameterType.IsValueType && parameter.DefaultValue is null ? Activator.CreateInstance(parameter.ParameterType) : parameter.DefaultValue,
                _ when parameter.ParameterType == typeof(Solution) => solution,
                _ when parameter.ParameterType == typeof(IReadOnlyDictionary<string, string>) => new Dictionary<string, string>(),
                _ when parameter.ParameterType == typeof(DocumentId) => document,
                _ when parameter.ParameterType == typeof(string) => "name",
                _ when parameter.ParameterType == typeof(IReadOnlyList<string>) => Array.Empty<string>(),
                _ => Activator.CreateInstance(parameter.ParameterType),
            })];
            var result = await (Task<RefactoringResult>)refactoring.Invoke(null, arguments)!;

            Assert.True(result.Reasons is [{ Code: RefusalCodes.InputHasErrors }], $"{refactoring.DeclaringType!.Name} ran: {string.Join(", ", result.Reasons)}");
        }
    }

    [Fact]
    public async Task TheRefusalNamesTheErrorAndSaysToRestore()
    {
        var reason = Assert.Single((await RenameInAppAsync(broken: "App")).Reasons);

        Assert.Contains("CS0103", reason.Message, StringComparison.Ordinal);
        Assert.Equal("App/Broken.cs", reason.Location?.File);
        Assert.Contains("dotnet restore", reason.Suggestion, StringComparison.Ordinal);
    }

    // A project that the renamed one uses decides what its code binds to, and one that uses it can have a reference that binds to nothing.
    [Theory]
    [InlineData("Used", true)]
    [InlineData("User", true)]
    [InlineData("Unrelated", false)]
    public async Task OnlyAnErrorThatCanMatterIsAReason(string broken, bool refused)
    {
        var result = await RenameInAppAsync(broken);

        Assert.Equal(refused ? [RefusalCodes.InputHasErrors] : [], result.Reasons.Select(reason => reason.Code));
    }

    [Fact]
    public async Task AnErrorInAProjectThatCompilesTheSameFileIsAReason()
    {
        const string Shared = "public class Order { }";
        var solution = GeneratorWorkspace.LinkedIntoTwoProjects(Shared);
        var second = solution.Projects.Single(project => project.Name == "Second").Id;
        solution = solution.AddDocument(DocumentId.CreateNewId(second), "Broken.cs", SourceText.From(Broken), filePath: "/src/Broken.cs");
        var document = solution.Projects.Single(project => project.Name == "First").DocumentIds[0];

        var result = await RenameRefactoring.RenameAsync(solution, document, Shared.IndexOf("Order", StringComparison.Ordinal), "Purchase", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefusalCodes.InputHasErrors, Assert.Single(result.Reasons).Code);
    }

    [Fact]
    public async Task AWarningThatTheProjectMakesAnErrorIsNoReason()
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = "class Program { static void Main() { int unused; } }" });
        var project = solution.Projects.Single();
        solution = solution.WithProjectCompilationOptions(project.Id, project.CompilationOptions!.WithGeneralDiagnosticOption(ReportDiagnostic.Error));

        var result = await RenameRefactoring.RenameAsync(solution, project.DocumentIds[0], "class ".Length, "Application", cancellationToken: TestContext.Current.CancellationToken);

        Assert.Empty(result.Reasons);
    }

    /// <summary>Renames a class of `App`, which uses `Used`, is used by `User`, and has nothing to do with `Unrelated`.</summary>
    static Task<RefactoringResult> RenameInAppAsync(string broken)
    {
        const string Order = "public class Order { }";
        var projects = new Dictionary<string, IReadOnlyList<string>> { ["Unrelated"] = [], ["Used"] = [], ["App"] = ["Used"], ["User"] = ["App"] };
        var files = new Dictionary<string, string> { ["App/Order.cs"] = Order, ["User/Program.cs"] = Program, [$"{broken}/Broken.cs"] = Broken };
        var solution = TestWorkspace.CreateSolution(files, projects);
        return RenameRefactoring.RenameAsync(solution, TestWorkspace.FindDocument(solution, "App/Order.cs"), Order.IndexOf("Order", StringComparison.Ordinal), "Purchase", cancellationToken: TestContext.Current.CancellationToken);
    }
}

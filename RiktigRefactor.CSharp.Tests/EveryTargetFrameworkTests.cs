using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ConvertToInstanceMethod;
using RiktigRefactor.CSharp.ExtractObjectFromArguments;
using RiktigRefactor.CSharp.IntroduceParameter;
using RiktigRefactor.CSharp.MakeMethodStatic;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.ReplaceDuplicateMethod;
using RiktigRefactor.CSharp.ReplaceParameterWithValue;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// The refactorings that can change several files, in a library and an application that both have two target frameworks, each of which is loaded as a project.
/// The application for each framework uses the library for that framework.
/// </summary>
public class EveryTargetFrameworkTests
{
    const string Library = """
        namespace Lib;

        public class Order
        {
            public int Price = 2;
            public int Total(int count, int size) => Price * count + size;
            public static int Tax(Order order, int rate) => order.Price * rate;
            public static int Area(int width, int height) => width * height;
            public static int Surface(int width, int height) => width * height;
            public static int Scale(int factor) { return factor * 3; }
        }

        public static class Pricing
        {
        }

        """;

    const string App = """
        using Lib;

        class Program
        {
            static void Main()
            {
                var order = new Order();
                if (order.Total(1, 5) + Order.Tax(order, 3) + Order.Area(4, 5) + Order.Surface(1, 2) + Order.Scale(7) != 56)
                {
                    throw new System.Exception();
                }
            }
        }

        """;

    static readonly Dictionary<string, (Func<Solution, DocumentId, int, Task<RefactoringResult>> Refactor, string Cursor, string InLibrary, string InApp)> Changes = new(StringComparer.Ordinal)
    {
        ["rename"] = ((solution, document, position) => RenameRefactoring.RenameAsync(solution, document, position, "Levy"), "Tax(", "int Levy(Order", "Order.Levy(order, 3)"),
        ["move-static-member"] = ((solution, document, position) => MoveStaticMemberRefactoring.MoveAsync(solution, document, position, "Lib.Pricing"), "Area(", "class Pricing\n{\n    public static int Area(", "Pricing.Area(4, 5)"),
        ["make-method-static"] = ((solution, document, position) => MakeMethodStaticRefactoring.MakeStaticAsync(solution, document, position, experimental: true), "Total(", "static int Total(Order order, int count", "Order.Total(order, 1, 5)"),
        ["convert-to-instance-method"] = ((solution, document, position) => ConvertToInstanceMethodRefactoring.MoveAsync(solution, document, position, "order", experimental: true), "Tax(", "public int Tax(int rate) =>", "order.Tax(3)"),
        ["reorder-parameters"] = ((solution, document, position) => ReorderParametersRefactoring.ReorderAsync(solution, document, position, ["height", "width"], experimental: true), "Area(", "Area(int height, int width)", "Order.Area(5, 4)"),
        ["extract-object-from-arguments"] = ((solution, document, position) => ExtractObjectFromArgumentsRefactoring.ExtractAsync(solution, document, position, ["width", "height"], "Size", experimental: true), "Area(", "Area(Size size)", "Order.Area(new Size(4, 5))"),
        ["introduce-parameter"] = ((solution, document, position) => IntroduceParameterRefactoring.IntroduceAsync(solution, document, new TextSpan(position + "Scale(int factor) { return factor * ".Length, 1), "times", experimental: true), "Scale(", "Scale(int factor, int times) { return factor * times; }", "Order.Scale(7, 3)"),
        ["replace-parameter-with-value"] = ((solution, document, position) => ReplaceParameterWithValueRefactoring.ReplaceAsync(solution, document, position + "Scale(int ".Length, experimental: true), "Scale(", "Scale()", "Order.Scale()"),
        ["replace-duplicate-method"] = ((solution, document, position) => ReplaceDuplicateMethodRefactoring.ReplaceAsync(solution, document, position, document, Library.IndexOf("Surface(", StringComparison.Ordinal), experimental: true), "Area(", "height) => width * height;\n    public static int Scale", "Order.Area(1, 2)"),
    };

    public static TheoryData<string> Refactorings { get; } = [.. Changes.Keys];

    [Theory]
    [MemberData(nameof(Refactorings))]
    public async Task EveryFileIsChangedOnceForAllTargetFrameworks(string refactoring)
    {
        var (_, _, inLibrary, inApp) = Changes[refactoring];

        var result = await RefactorAsync(refactoring, TwoTargetFrameworks(Library, App));

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.Single(result.Warnings, warning => warning.Code == WarningCodes.VisibleOutsideWorkspace);
        var libraries = await TextsAsync(result.NewSolution!, "Order.cs");
        var apps = await TextsAsync(result.NewSolution!, "Program.cs");
        Assert.Contains(inLibrary, libraries[0], StringComparison.Ordinal);
        Assert.Contains(inApp, apps[0], StringComparison.Ordinal);
        Assert.Equal(libraries[0], libraries[1]);
        Assert.Equal(apps[0], apps[1]);
        Assert.Equal(libraries[0], CaseFiles.ApplyEdits(Library, [.. result.Edits.Where(edit => edit.File == "/src/Lib/Order.cs")]));
        Assert.Equal(apps[0], CaseFiles.ApplyEdits(App, [.. result.Edits.Where(edit => edit.File == "/src/App/Program.cs")]));
        Assert.Null(ProgramRunner.Run(new Dictionary<string, string> { ["Order.cs"] = libraries[0], ["Program.cs"] = apps[0] }).Failure);
    }

    [Theory]
    [MemberData(nameof(Refactorings))]
    public async Task AUseThatOneTargetFrameworkLeavesOutIsRefused(string refactoring)
    {
        // `NET8_0` is defined for the second target framework only.
        var app = App.Replace("        var order", "#if NET8_0\n        var unused = new Order().Total(1, 1) + Order.Tax(new Order(), 1) + Order.Area(1, 1) + Order.Surface(1, 1) + Order.Scale(1);\n#endif\n        var order", StringComparison.Ordinal);

        var result = await RefactorAsync(refactoring, TwoTargetFrameworks(Library, app));

        Assert.Equal(RefactoringStatus.Refused, result.Status);
    }

    [Theory]
    [MemberData(nameof(Refactorings))]
    public async Task ACodeFileThatOnlyOneTargetFrameworkCompilesIsChanged(string refactoring)
    {
        var solution = TwoTargetFrameworks(Library, App);
        var second = solution.Projects.Single(project => project.Name == "App(net8.0)").Id;
        const string Extra = "using Lib; class Extra { static int Run() => new Order().Total(1, 2) + Order.Tax(new Order(), 1) + Order.Area(1, 2) + Order.Surface(1, 2) + Order.Scale(7); }";
        solution = solution.AddDocument(DocumentId.CreateNewId(second), "Extra.cs", SourceText.From(Extra), filePath: "/src/App/Extra.cs");

        var result = await RefactorAsync(refactoring, solution);

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.NotEqual(Extra, Assert.Single(await TextsAsync(result.NewSolution!, "Extra.cs")));
        Assert.Contains(result.Edits, edit => edit.File == "/src/App/Extra.cs");
    }

    [Fact]
    public async Task ARenameThatOnlyTheOtherTargetFrameworkCannotHaveIsRefused()
    {
        var solution = TwoTargetFrameworks(Library.Replace("public class Order", "public partial class Order", StringComparison.Ordinal), App);
        var second = solution.Projects.Single(project => project.Name == "Lib(net8.0)").Id;
        solution = solution.AddDocument(DocumentId.CreateNewId(second), "Extra.cs", SourceText.From("namespace Lib; public partial class Order { public static int Levy(Order order, int rate) => 0; }"), filePath: "/src/Lib/Extra.cs");

        var result = await RefactorAsync("rename", solution);

        Assert.Equal(RefactoringStatus.Refused, result.Status);
        Assert.All(result.Reasons, reason => Assert.DoesNotContain("/./", reason.Location?.File ?? string.Empty, StringComparison.Ordinal));
    }

    [Fact]
    public async Task AWarningAboutAFileIsGivenOnce()
    {
        var result = await RefactorAsync("move-static-member", TwoTargetFrameworks(Library, App));

        var warning = Assert.Single(result.Warnings);
        Assert.Equal(WarningCodes.VisibleOutsideWorkspace, warning.Code);
        Assert.Equal("/src/Lib/Order.cs", warning.Location?.File);
    }

    [Fact]
    public async Task ARenameFromAUseInAFileWithCopiesChangesTheDeclarationInAFileWithoutThem()
    {
        var solution = TwoTargetFrameworks("namespace Lib; class Unused;", App);
        var shared = AddProject(ref solution, "Shared", OutputKind.DynamicallyLinkedLibrary, "net7.0", "Shared");
        solution = solution.AddDocument(DocumentId.CreateNewId(shared), "Order.cs", SourceText.From(Library), filePath: "/src/Shared/Order.cs");
        foreach (var app in solution.Projects.Where(project => project.Name.StartsWith("App", StringComparison.Ordinal)).ToList())
        {
            solution = solution.AddProjectReference(app.Id, new ProjectReference(shared));
        }

        var document = solution.Projects.First(project => project.Name == "App(net7.0)").Documents.Single().Id;
        var result = await RenameRefactoring.RenameAsync(solution, document, App.IndexOf("Tax(", StringComparison.Ordinal), "Levy", cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(result.Status == RefactoringStatus.Success, string.Join("\n", result.Reasons));
        Assert.Equal(["/src/App/Program.cs", "/src/Shared/Order.cs"], result.Edits.Select(edit => edit.File).Order(StringComparer.Ordinal));
        Assert.All(await TextsAsync(result.NewSolution!, "Program.cs"), text => Assert.Contains("Order.Levy(order, 3)", text, StringComparison.Ordinal));
    }

    [Fact]
    public async Task ANewFileIsRefusedBecauseEveryTargetFrameworkWouldCompileIt()
    {
        var solution = TwoTargetFrameworks(Library, App);
        var document = solution.Projects.First().Documents.Single().Id;

        var result = await MoveStaticMemberRefactoring.MoveAsync(solution, document, Library.IndexOf("Area(", StringComparison.Ordinal), "Lib.Geometry", createTarget: true, cancellationToken: TestContext.Current.CancellationToken);

        Assert.Equal(RefusalCodes.BindingWouldChange, Assert.Single(result.Reasons).Code);
    }

    static Task<RefactoringResult> RefactorAsync(string refactoring, Solution solution)
    {
        var (refactor, cursor, _, _) = Changes[refactoring];
        var document = solution.Projects.First().Documents.Single();
        var text = document.GetTextAsync(TestContext.Current.CancellationToken).Result.ToString();
        return refactor(solution, document.Id, text.IndexOf(cursor, StringComparison.Ordinal));
    }

    static async Task<string[]> TextsAsync(Solution solution, string document)
        => await Task.WhenAll(solution.Projects.SelectMany(project => project.Documents).Where(candidate => candidate.Name == document)
            .Select(async candidate => (await candidate.GetTextAsync(TestContext.Current.CancellationToken)).ToString()));

    static Solution TwoTargetFrameworks(string library, string app)
    {
        var solution = new AdhocWorkspace().CurrentSolution;
        foreach (var framework in new[] { "net7.0", "net8.0" })
        {
            var libraryProject = AddProject(ref solution, "Lib", OutputKind.DynamicallyLinkedLibrary, framework, "Lib");
            var appProject = AddProject(ref solution, "App", OutputKind.ConsoleApplication, framework, "App");
            solution = solution.AddProjectReference(appProject, new ProjectReference(libraryProject))
                .AddDocument(DocumentId.CreateNewId(libraryProject), "Order.cs", SourceText.From(library), filePath: "/src/Lib/Order.cs")
                .AddDocument(DocumentId.CreateNewId(appProject), "Program.cs", SourceText.From(app), filePath: "/src/App/Program.cs");
        }

        return solution;
    }

    static ProjectId AddProject(ref Solution solution, string name, OutputKind kind, string framework, string assembly)
    {
        var id = ProjectId.CreateNewId();
        solution = solution.AddProject(ProjectInfo.Create(
            id,
            VersionStamp.Create(),
            $"{name}({framework})",
            assembly,
            LanguageNames.CSharp,
            compilationOptions: new CSharpCompilationOptions(kind),
            parseOptions: ProgramRunner.ParseOptions.WithPreprocessorSymbols(framework.ToUpperInvariant().Replace('.', '_')),
            metadataReferences: ProgramRunner.References));
        return id;
    }
}

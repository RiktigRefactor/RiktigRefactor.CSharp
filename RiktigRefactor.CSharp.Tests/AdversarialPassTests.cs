namespace RiktigRefactor.CSharp.Tests;

/// <summary>The commands that run an adversarial pass, on a pass and a corpus in a temporary directory.</summary>
public class AdversarialPassTests : IDisposable
{
    const string Holds = """
        // ATTACK a Added
        using System;
        class P { static void Main() { var x = 1; Console.WriteLine(/*[a*/x + 1/*]a*/); } }

        """;

    const string ChangesCallerInfo = """
        // ATTACK a Added --allow-caller-info-changes
        using System;
        using System.Runtime.CompilerServices;
        class P
        {
            static string Caller([CallerMemberName] string name = "") => name;
            static void Main() { Console.WriteLine(/*[a*/Caller()/*]a*/); }
        }

        """;

    readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("riktig-pass-");

    PassDirectory Pass => new(Path.Combine(this._directory.FullName, "method-7"));

    string Corpus => Path.Combine(this._directory.FullName, "Corpus");

    public void Dispose()
    {
        this._directory.Delete(recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task CheckWritesTheVerdictOfEveryAttack()
    {
        Write("holds", Holds);
        Write("refused", Holds.Replace("ATTACK a Added", "ATTACK a class", StringComparison.Ordinal));

        var (exitCode, _) = await CheckAsync();

        Assert.Equal(0, exitCode);
        Assert.Equal(["holds a: accepted", "refused a: refused, invalid-identifier"], await File.ReadAllLinesAsync(Pass.Verdicts(AttackedRefactoring.ExtractMethod), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task CheckReportsAnAttackThatChangesBehavior()
    {
        Write("caller", ChangesCallerInfo);

        var (exitCode, output) = await CheckAsync();

        Assert.Equal(1, exitCode);
        Assert.Contains("caller a: CHANGED", output, StringComparison.Ordinal);
        var details = await File.ReadAllTextAsync(Path.Combine(Pass.Details, "ExtractMethod", "caller.a.txt"), TestContext.Current.CancellationToken);
        Assert.Contains("Output = Main", details, StringComparison.Ordinal);
        Assert.Contains("Output = Added", details, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("class P { static void Main() { } }", "is not in the corpus format")]
    [InlineData("// ATTACK a Added\nclass P { static void Main() { } }", "is not in the corpus format")]
    [InlineData("// ATTACK a Added\nclass P { static void Main() { Missing(/*[a*/1/*]a*/); } }", "does not compile")]
    [InlineData("// ATTACK a Added\nclass P { static void Main() { System.Console.Write(/*[a*/System.Guid.NewGuid()/*]a*/); } }", "does something else each time")]
    public async Task CheckReportsAProgramThatProvesNothing(string program, string verdict)
    {
        Write("unusable", program);

        var (_, output) = await CheckAsync();

        Assert.Contains($"unusable (original): {verdict}", output, StringComparison.Ordinal);
        Assert.Contains(": 0 attacks", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ImportAddsThePassToTheCorpusUnderItsName()
    {
        Write("holds", Holds);

        var (exitCode, output) = await ImportAsync();

        Assert.Equal(0, exitCode);
        Assert.Equal(["method-7-holds.cs"], CorpusFiles());
        Assert.Contains("| 1, by MODEL, on Extract Method only | FOUND. What held: HELD |", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ImportLeavesOutProgramsThatAddNothing()
    {
        Write("holds", Holds);
        Write("same", Holds);
        Write("broken", Holds.Replace("var x", "var y", StringComparison.Ordinal));

        var (_, output) = await ImportAsync();

        Assert.Equal(["method-7-holds.cs"], CorpusFiles());
        Assert.Contains("ExtractMethod/same: is in the corpus already", output, StringComparison.Ordinal);
        Assert.Contains("ExtractMethod/broken: does not compile", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ImportKeepsProgramsThatDifferOnlyInLayout()
    {
        Write("holds", Holds);
        Write("layout", Holds.Replace("class P {", "class P\r\n{", StringComparison.Ordinal));

        await ImportAsync();

        Assert.Equal(["method-7-holds.cs", "method-7-layout.cs"], CorpusFiles().Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task ImportAddsNothingWhileAnAttackChangesBehavior()
    {
        Write("holds", Holds);
        Write("caller", ChangesCallerInfo);

        var (exitCode, output) = await ImportAsync();

        Assert.Equal(1, exitCode);
        Assert.Empty(CorpusFiles());
        Assert.Contains("caller a: CHANGED", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ImportLeavesOutLimitations()
    {
        Write("holds", Holds);
        Write("caller", ChangesCallerInfo);

        var (exitCode, output) = await ImportAsync("caller/a");

        Assert.Equal(0, exitCode);
        Assert.Equal(["method-7-holds.cs"], CorpusFiles());
        Assert.Contains("ExtractMethod/caller: only has limitations", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task StartRefusesADirectoryInTheRepo()
    {
        var output = new StringWriter();
        var repository = this._directory.FullName;

        var exitCode = await StartCommand.RunAsync(AttackedRefactoring.Rename, Pass, repository, "Spec", output, TestContext.Current.CancellationToken);

        Assert.Equal(2, exitCode);
        Assert.Contains("is in the repo", output.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void WhatHeldIsReadFromThePassesOnTheRefactoringAndOnAll()
    {
        const string Hazards = """
            | Date | Attacks | Result |
            | --- | --- | --- |
            | 2026-01-01 | 100 by Fable | Two changes. What held: everything (100) |
            | 2026-01-02 | 200, by Fable, on Rename only | Nothing. What held: partial types (200) |
            | 2026-01-03 | 300, by Fable, on Extract Method only | Nothing. What held: loops (300) |
            | 2026-01-04 | 400 by Fable | Nothing was recorded. |
            """;

        Assert.Equal(
            """
            - 2026-01-03: loops (300)
            - 2026-01-01: everything (100)
            """,
            PassHistory.WhatHeld(Hazards, "Extract Method"),
            ignoreLineEndingDifferences: true);
    }

    [Theory]
    [InlineData("Rename", "- 2026-01-05: partial types (200)")]
    [InlineData("Join Nested Ifs", "- Nothing is recorded.")]
    public void APassOnTheCoreRefactoringsSaysNothingAboutTheOthers(string title, string whatHeld)
    {
        const string Hazards = "| 2026-01-05 | 400, by Fable, on all four core refactorings | Nothing. What held: partial types (200) |";

        Assert.Equal(whatHeld, PassHistory.WhatHeld(Hazards, title));
    }

    [Fact]
    public void EveryBriefIsComplete()
    {
        foreach (var refactoring in AttackedRefactoring.All)
        {
            var brief = Brief.Write(refactoring, Pass, "- Held.", "- Idea.");

            Assert.Contains($"# Attack {refactoring.Title}", brief, StringComparison.Ordinal);
            Assert.DoesNotMatch(@"\{[A-Z_]+\}", brief);
        }
    }

    [Theory]
    [InlineData("SplitAndCondition")]
    [InlineData("JoinNestedIfs")]
    [InlineData("ChainExclusiveIfs")]
    [InlineData("ConsolidateDuplicateConditionalFragments")]
    [InlineData("MoveStatementIntoBranches")]
    public async Task TheExampleInTheBriefOfACursorRefactoringIsAccepted(string name)
    {
        var refactoring = AttackedRefactoring.All.Single(candidate => candidate.Name == name);
        var brief = Brief.Write(refactoring, Pass, "- Held.", "- Idea.").ReplaceLineEndings("\n");
        var example = brief.Split("```csharp\n")[1].Split("```")[0];
        Write("example", example, refactoring);

        var (exitCode, output) = await CheckAsync();

        Assert.Equal(0, exitCode);
        Assert.Contains("1 accepted", output, StringComparison.Ordinal);
    }

    void Write(string name, string program)
        => Write(name, program, AttackedRefactoring.ExtractMethod);

    void Write(string name, string program, AttackedRefactoring refactoring)
    {
        var directory = Directory.CreateDirectory(Pass.Programs(refactoring));
        File.WriteAllText(Path.Combine(directory.FullName, name + ".cs"), program);
    }

    async Task<(int ExitCode, string Output)> CheckAsync()
    {
        var output = new StringWriter();
        var exitCode = await CheckCommand.RunAsync(Pass, string.Empty, output, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString());
    }

    async Task<(int ExitCode, string Output)> ImportAsync(params string[] limitations)
    {
        var output = new StringWriter();
        var exitCode = await ImportCommand.RunAsync(Pass, Corpus, limitations, output, TestContext.Current.CancellationToken);
        return (exitCode, output.ToString());
    }

    IEnumerable<string?> CorpusFiles()
        => Directory.Exists(Corpus) ? Directory.EnumerateFiles(Corpus, "*", SearchOption.AllDirectories).Select(Path.GetFileName) : [];
}

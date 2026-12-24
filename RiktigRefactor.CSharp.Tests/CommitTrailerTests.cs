using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>The <c>Refactor:</c> trailer ends with the options of the request, as commit-message-generation.md describes.</summary>
public class CommitTrailerTests : IDisposable
{
    const string Source = """
        class Program
        {
            static void Main()
            {
                var total = 2 * 3;
                System.Console.WriteLine(Quote(total, 1));
            }

            static int Quote(int price, int qty) => price * qty;

            static int Cost(int price, int qty) => price * qty;
        }
        """;

    readonly SampleProject _project = new(Source);

    public void Dispose()
    {
        this._project.Dispose();
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task WithoutOptionsTheTrailerEndsWithTheSelection()
    {
        var trailer = await TrailerAsync("""
            "refactoring": "extract-iife", "location": { "file": "Program.cs", "start": { "line": 6, "column": 34 }, "end": { "line": 6, "column": 49 } }
            """);

        Assert.Equal("Refactor: extract-iife csharp Program.cs:6:34-6:49", trailer);
    }

    [Fact]
    public async Task AnOptionIsWrittenAsJsonAndCharactersOutsideAsciiStayAsTheyAre()
    {
        var trailer = await TrailerAsync("""
            "refactoring": "rename", "location": { "file": "Program.cs", "start": { "line": 9, "column": 16 } }, "options": { "newName": "Prisé" }
            """);

        Assert.Equal("""Refactor: rename csharp Program.cs:9:16 {"newName":"Prisé"}""", trailer);
    }

    [Fact]
    public async Task OptionsAreSortedAndExperimentalIsLeftOut()
    {
        var trailer = await TrailerAsync("""
            "refactoring": "reorder-parameters", "location": { "file": "Program.cs", "start": { "line": 9, "column": 16 } },
            "options": { "parameters": ["qty", "price"], "experimental": true, "allowEvaluationOrderChanges": true }
            """);

        Assert.Equal("""Refactor: reorder-parameters csharp Program.cs:9:16 {"allowEvaluationOrderChanges":true,"parameters":["qty","price"]}""", trailer);
    }

    [Fact]
    public async Task ExperimentalAloneIsNoOptions()
    {
        var trailer = await TrailerAsync("""
            "refactoring": "inline-variable", "location": { "file": "Program.cs", "start": { "line": 5, "column": 13 } }, "options": { "experimental": true }
            """);

        Assert.Equal("Refactor: inline-variable csharp Program.cs:5:13", trailer);
    }

    [Fact]
    public async Task AFileInTheOptionsIsRelativeToTheWorkspaceAndAFalseOptionStays()
    {
        var keptFile = System.Text.Json.JsonSerializer.Serialize(this._project.PathOf("Program.cs"));
        var trailer = await TrailerAsync($$"""
            "refactoring": "replace-duplicate-method", "location": { "file": "Program.cs", "start": { "line": 11, "column": 16 } },
            "options": { "widenAccessibility": false, "keep": { "file": {{keptFile}}, "start": { "line": 9, "column": 16 } }, "experimental": true }
            """);

        Assert.Equal("""Refactor: replace-duplicate-method csharp Program.cs:11:16 {"keep":{"file":"Program.cs","start":{"column":16,"line":9}},"widenAccessibility":false}""", trailer);
    }

    [Fact]
    public void ALocationInTheOptionsHasSortedKeysAndOnlyWhatWasGiven()
    {
        var options = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["keep"] = new RequestedLocation("Kept.cs", new(3, 5), null, "(Sum<T>)\n\\("),
            ["additionalOccurrences"] = (IReadOnlyList<RequestedLocation>)[new RequestedLocation(null, new(1, 2), new(1, 4), null)],
        };

        Assert.Equal(
            """{"additionalOccurrences":[{"end":{"column":4,"line":1},"start":{"column":2,"line":1}}],"keep":{"file":"Kept.cs","selectionPattern":"(Sum<T>)\n\\(","start":{"column":5,"line":3}}}""",
            TrailerOptions.ToJson(options));
    }

    [Theory]
    [InlineData("é<'+&>😀\u2028\u007f", "é<'+&>😀\u2028\u007f")]
    [InlineData("\"\\", "\\\"\\\\")]
    [InlineData("\b\t\n\f\r\u0001\u001f", "\\b\\t\\n\\f\\r\\u0001\\u001f")]
    public void OnlyWhatJsonRequiresIsEscaped(string value, string written)
    {
        var options = new Dictionary<string, object>(StringComparer.Ordinal) { ["newName"] = value };

        Assert.Equal($"{{\"newName\":\"{written}\"}}", TrailerOptions.ToJson(options));
    }

    async Task<string> TrailerAsync(string members)
    {
        var request = RequestParser.Parse($$"""{ "workspace": {{System.Text.Json.JsonSerializer.Serialize(this._project.Workspace)}}, {{members}} }""");
        request = request with { FileBaseDirectory = Path.GetDirectoryName(this._project.Workspace)! };

        var outcome = await RequestRunner.RunAsync(request, apply: false, CommitRequest.MessageOnly, TestContext.Current.CancellationToken);

        Assert.True(outcome.Result.Commit is not null, RefactoringCommand.ToJson(outcome.Result));
        return outcome.Result.Commit.Trailer.Split('\n')[0];
    }
}

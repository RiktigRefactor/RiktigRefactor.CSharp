using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Reading the selection markers of one file.</summary>
public class SelectionMarkersTests
{
    [Theory]
    [InlineData("class /*|*/A { }", "class A { }", "1:7")]
    [InlineData("class A { int B => /*[*/1 + 2/*]*/; }", "class A { int B => 1 + 2; }", "1:20-1:25")]
    [InlineData("class A\r\n{\r\n/*[*/    int B;\r\n/*]*/}", "class A\r\n{\r\n    int B;\r\n}", "3:1-4:1")]
    [InlineData("class /*|*/A { /*keep:|*/ int B; }", "class A {  int B; }", "1:7", "keep 1:11")]
    [InlineData("class A { int B => /*[*/1/*]*/ + /*also:[*/1/*also:]*/ + /*also:[*/1/*also:]*/; }", "class A { int B => 1 + 1 + 1; }", "1:20-1:21", "also 1:24-1:25", "also 1:28-1:29")]
    [InlineData("class A { string B = \"\U0001F600\"; int /*|*/C; }", "class A { string B = \"\U0001F600\"; int C; }", "1:31")]
    public void GivesTheTextWithoutThemAndWhatTheyMark(string source, string expected, params string[] selections)
    {
        var markers = Read(source)!;

        Assert.Equal(expected, markers.Text);
        Assert.Equal(selections, markers.Selections.Select(Describe));
    }

    [Theory]
    [InlineData("class A { }")]
    [InlineData("class A { string B = \"/*|*/\"; }")]
    [InlineData("class A { } // /*|*/")]
    [InlineData("class A { /* | */ /*[ ]*/ /**|*/ }")]
    [InlineData("class A { }\n#if X\n/*|*/\n#endif\n")]
    public void OnlyACommentIsAMarker(string source) => Assert.Null(Read(source));

    [Theory]
    [InlineData("class A { int B => /*[*/1; }")]
    [InlineData("class A { int B => 1/*]*/; }")]
    [InlineData("class A { int B => /*]*/1/*[*/; }")]
    [InlineData("class A { int B => /*[*/1/*also:]*/; }")]
    [InlineData("class A { int B => /*[*/1 + /*[*/1/*]*/; }")]
    public void ARangeNeedsBothMarkers(string source) => Assert.Contains("marker", Assert.Throws<ArgumentException>(() => Read(source)).Message);

    // Without the marker, the code would be `returnx;`, `- --1` and `count`.
    [Theory]
    [InlineData("class A { int B(int x) { return/*|*/x; } }")]
    [InlineData("class A { int B => 2 -/*|*/-1; }")]
    [InlineData("class A { int co/*|*/unt; }")]
    [InlineData("/*|*/#define X\nclass A { }")]
    public void AMarkerThatSeparatesTokensIsAMistake(string source) => Assert.Contains("would be other code", Assert.Throws<ArgumentException>(() => Read(source)).Message);

    [Fact]
    public void FindsPlacesInTheFileWithTheMarkers()
    {
        var markers = Read("class /*|*/A { /*keep:|*/int B; }")!;

        FileRange Of(int start, int end) => markers.InFile(new FileRange("A.cs", new Position(1, start), new Position(1, end)));

        Assert.Equal((12, 13), (Of(7, 8).Start.Column, Of(7, 8).End.Column));
        Assert.Equal((1, 6), (Of(1, 6).Start.Column, Of(1, 6).End.Column));
        Assert.Equal((26, 29), (Of(11, 14).Start.Column, Of(11, 14).End.Column));
        Assert.Equal((12, 12), (Of(7, 7).Start.Column, Of(7, 7).End.Column));
    }

    static SelectionMarkers? Read(string source)
        => SelectionMarkers.Read("A.cs", SourceText.From(source), CSharpSyntaxTree.ParseText(source, cancellationToken: TestContext.Current.CancellationToken).GetRoot(TestContext.Current.CancellationToken));

    static string Describe((string? Label, RequestedLocation Location) selection)
    {
        var (label, location) = selection;
        var end = location.End is null ? string.Empty : $"-{location.End.Line}:{location.End.Column}";
        return $"{(label is null ? string.Empty : label + " ")}{location.Start!.Line}:{location.Start.Column}{end}";
    }
}

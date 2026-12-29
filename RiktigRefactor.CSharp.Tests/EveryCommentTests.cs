using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ChangeComment;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Removes and replaces every comment of the case inputs, and compares the code before and after in another way than the refactoring does.
/// It does so with none of the symbols that the file tests and with all of them, though the refactoring sees only one of the two.
/// </summary>
public class EveryCommentTests
{
    static readonly string[] NewTexts = ["// a", "// a\n  // b", "/* a */", "/* a\n   b */", "/* a\n#else\n b */", "/// <a/>", "// a */ b", "/* a */ b"];

    static readonly LanguageVersion[] LanguageVersions = [.. Enum.GetValues<LanguageVersion>().Where(version => version == version.MapSpecifiedToEffectiveVersion())];

    [Theory]
    [InlineData("ChangeComment")]
    [InlineData("RemoveComment")]
    [InlineData("ExtractMethod")]
    [InlineData("SimplifyConstantCondition")]
    [InlineData("Rename")]
    public void RemovingOrReplacingItKeepsTheCode(string refactoring)
    {
        var accepted = 0;
        foreach (var (path, text) in TestCase.FindDirectories(refactoring).SelectMany(directory => TestCase.Load($"{refactoring}/{directory}").InputFiles.Where(file => file.Key.EndsWith(".cs", StringComparison.Ordinal)).Select(file => (Name: $"{directory}/{file.Key}", Text: file.Value))))
        {
            var symbols = SymbolsIn(text);
            foreach (var options in new[] { ProgramRunner.ParseOptions, ProgramRunner.ParseOptions.WithPreprocessorSymbols(symbols) }.Take(symbols.Length == 0 ? 1 : 2))
            {
                accepted += CountAccepted(path, text, options, symbols);
            }
        }

        Assert.True(accepted > 100, $"Only {accepted} edits were accepted.");
    }

    /// <summary>A line break in a string interpolation, an error before C# 11, is the one difference, which <see cref="ChangeCommentConditionalFilesTests"/> has.</summary>
    [Theory]
    [InlineData("ChangeComment")]
    [InlineData("RemoveComment")]
    public void EveryLanguageVersionReadsTheSameCodeAfterIt(string refactoring)
    {
        var accepted = 0;
        foreach (var text in TestCase.FindDirectories(refactoring).SelectMany(directory => TestCase.Load($"{refactoring}/{directory}").InputFiles.Values))
        {
            var root = CSharpSyntaxTree.ParseText(text, ProgramRunner.ParseOptions, cancellationToken: TestContext.Current.CancellationToken).GetRoot(TestContext.Current.CancellationToken);
            foreach (var edit in EditsOf("Program.cs", text, root).Where(edit => !IsInInterpolation(root, edit.Span)))
            {
                accepted++;
                Assert.All(LanguageVersions, version => Assert.Equal(CodeAndErrorsOf(text, version), CodeAndErrorsOf(edit.FileText, version)));
            }
        }

        Assert.True(accepted > 100, $"Only {accepted} edits were accepted.");
    }

    /// <summary>The compiler finds the end of a raw string in every version, though using one is an error before C# 11, so a line in it is no directive.</summary>
    [Fact]
    public void ATextThatGoesOnPastADirectiveIsFoundInEveryLanguageVersion()
    {
        const string Program = "class Program\n{\n#if NEW\n    string text = \"\"\"\n#else\n    /*\n#endif\n    \"\"\"; // */ one\n}\n";
        foreach (var version in LanguageVersions)
        {
            var root = CSharpSyntaxTree.ParseText(Program, ProgramRunner.ParseOptions.WithLanguageVersion(version).WithPreprocessorSymbols("NEW"), cancellationToken: TestContext.Current.CancellationToken).GetRoot(TestContext.Current.CancellationToken);
            var comment = Assert.Single(WholeComment.AllIn(root));

            Assert.Equal(RefusalCodes.PreprocessorRegion, CommentEdit.Plan(new CommentedFile("Program.cs", SourceText.From(Program)), [root], comment.Span, null).Refusal?.Code);
        }
    }

    static bool IsInInterpolation(SyntaxNode root, TextSpan edit)
        => root.DescendantNodes().OfType<InterpolatedStringExpressionSyntax>().Any(text => text.Span.Contains(edit));

    static string CodeAndErrorsOf(string text, LanguageVersion version)
    {
        var options = ProgramRunner.ParseOptions.WithLanguageVersion(version);
        var errors = CSharpSyntaxTree.ParseText(text, options).GetDiagnostics().Select(error => error.Id);
        return CodeOf(text, options) + string.Join(' ', errors);
    }

    static IEnumerable<CommentEdit> EditsOf(string path, string text, SyntaxNode root)
    {
        var file = new CommentedFile(path, SourceText.From(text));
        return WholeComment.AllIn(root).SelectMany(comment => NewTexts.Prepend(null).Select(newText => CommentEdit.Plan(file, [root], comment.Span, newText).Edit)).OfType<CommentEdit>();
    }

    static int CountAccepted(string path, string text, CSharpParseOptions options, string[] symbols)
    {
        var root = CSharpSyntaxTree.ParseText(text, options, path).GetRoot(TestContext.Current.CancellationToken);
        var accepted = 0;
        foreach (var edit in EditsOf(path, text, root))
        {
            accepted++;
            Assert.Equal(CodeOf(text, ProgramRunner.ParseOptions), CodeOf(edit.FileText, ProgramRunner.ParseOptions));
            Assert.Equal(CodeOf(text, ProgramRunner.ParseOptions.WithPreprocessorSymbols(symbols)), CodeOf(edit.FileText, ProgramRunner.ParseOptions.WithPreprocessorSymbols(symbols)));
        }

        return accepted;
    }

    /// <summary>
    /// The tokens, each with the kinds of the nodes around it, and after them the directives.
    /// <see cref="SyntaxFactory.AreEquivalent(SyntaxNode, SyntaxNode, bool)"/> won't do: it tells a block with one statement from the same one that is longer than 60 characters.
    /// </summary>
    static string CodeOf(string text, CSharpParseOptions options)
    {
        var root = CSharpSyntaxTree.ParseText(text, options).GetRoot();
        var tokens = root.DescendantTokens().Select(token => $"{token.Text} {string.Join(' ', token.Parent!.AncestorsAndSelf().Select(node => node.Kind()))}");
        var directives = root.DescendantTrivia().Where(trivia => trivia.IsDirective).Select(trivia => trivia.GetStructure()!.NormalizeWhitespace().ToFullString().Split("//")[0].Trim());
        return string.Join('\n', tokens.Concat(directives));
    }

    static string[] SymbolsIn(string text)
        => [.. CSharpSyntaxTree.ParseText(text).GetRoot().DescendantNodes(descendIntoTrivia: true).OfType<ConditionalDirectiveTriviaSyntax>()
            .SelectMany(directive => directive.Condition.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>())
            .Select(name => name.Identifier.ValueText).Distinct(StringComparer.Ordinal)];
}

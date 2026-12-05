using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Tests;

public class IdentifierTextTests
{
    [Theory]
    [InlineData("value.Name()")]
    [InlineData("@Name")]
    [InlineData(@"value.N\u0061me()")]
    [InlineData(@"value.\U0000004eame()")]
    [InlineData("value.Na\u200dme()")]
    [InlineData("Rename(Name)")]
    public void MentionsTheIdentifier(string text)
        => Assert.True(IdentifierText.Mentions(text, "Name"));

    [Theory]
    [InlineData("Rename")]
    [InlineData("Names")]
    [InlineData("Name_")]
    [InlineData("name")]
    [InlineData(@"N\u0061mes")]
    public void DoesNotMentionTheIdentifier(string text)
        => Assert.False(IdentifierText.Mentions(text, "Name"));
}

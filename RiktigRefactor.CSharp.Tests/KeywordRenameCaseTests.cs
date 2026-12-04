using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class KeywordRenameCaseTests
{
    // An explicit @ escape makes a keyword a valid identifier; the output keeps the escape.
    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    [Spec("C# spec §6.4.4 Keywords")]
    public Task EscapedKeyword()
        => RenameCase.InDirectory("keyword/escaped-keyword")
            .RenameTo("@class")
            .RunAsync();

    // The tool does not guess that the caller meant @class.
    [Fact]
    [Spec("C# spec §6.4.4 Keywords")]
    public Task UnescapedKeyword()
        => RenameCase.InDirectory("keyword/unescaped-keyword")
            .RenameTo("class")
            .ExpectRefusal("invalid-identifier")
            .NaiveShouldFail()
            .RunAsync();

    // In a property, `field` is the property's own field.
    [Fact]
    [Spec("C# feature: field-backed properties")]
    public Task Field()
        => RenameCase.InDirectory("keyword/field")
            .RenameTo("field")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // In a switch expression, `_` matches everything.
    [Fact]
    [Spec("C# spec §11.2.7 Discard pattern")]
    public Task Discard()
        => RenameCase.InDirectory("keyword/discard")
            .RenameTo("_")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // `is not lives` compares with the constant instead of declaring a variable of the type.
    [Fact]
    [Spec("C# feature: pattern combinators")]
    public Task Not()
        => RenameCase.InDirectory("keyword/not")
            .RenameTo("not")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // `global::` starts at the global namespace, whatever aliases there are.
    [Fact]
    [Spec("C# spec §14.9 Qualified alias member")]
    public Task Global()
        => RenameCase.InDirectory("keyword/global")
            .RenameTo("global")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();
}

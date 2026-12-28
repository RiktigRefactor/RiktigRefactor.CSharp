using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalExtractConstantCaseTests
{
    [Fact]
    [Spec("C# spec §12.8.17.5 Array creation expressions")]
    public Task ArrayLiteral()
        => ExtractConstantCase.InDirectory("refuse/array-literal", "Primes")
            .ExpectRefusal("mutable-literal-may-escape")
            .RunAsync();

    // The compiler passes the argument's text, which would become the constant's name.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfo()
        => ExtractConstantCase.InDirectory("refuse/caller-info", "Quantity")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §19.4 Interface members")]
    public Task InterfaceDefaultMethod()
        => ExtractConstantCase.InDirectory("refuse/interface-default-method", "Limit")
            .ExpectRefusal("invalid-target")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task InterpolatedString()
        => ExtractConstantCase.InDirectory("refuse/interpolated-string", "Message")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task KeywordName()
        => ExtractConstantCase.InDirectory("refuse/keyword-name", "class")
            .ExpectRefusal("invalid-identifier")
            .NaiveShouldFail()
            .RunAsync();

    // `60 * 60` is one constant the compiler computes once.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task LiteralInConstantExpression()
        => ExtractConstantCase.InDirectory("refuse/literal-in-constant-expression", "Minute")
            .ExpectRefusal("literal-in-constant-expression")
            .RunAsync();

    // The name in the expression would bind to the local `Limit`, not the new constant.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task LocalVariableShadowsConstant()
        => ExtractConstantCase.InDirectory("refuse/local-variable-shadows-constant", "Limit")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The class already declares `Limit`.
    [Fact]
    [Spec("C# spec §7.3 Declarations")]
    public Task NameAlreadyDeclared()
        => ExtractConstantCase.InDirectory("refuse/name-already-declared", "Limit")
            .ExpectRefusal("would-introduce-errors")
            .NaiveShouldFail()
            .RunAsync();

    // The `1` is part of the constant expression `-1`.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    [Spec("C# spec §12.9.3 Unary minus operator")]
    public Task NegativeLiteralInnerNumber()
        => ExtractConstantCase.InDirectory("refuse/negative-literal-inner-number", "One")
            .ExpectRefusal("literal-in-constant-expression")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.12.2 Binary operator overload resolution")]
    public Task NotASingleLiteral()
        => ExtractConstantCase.InDirectory("refuse/not-a-single-literal", "Three")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task NotAnIdentifier()
        => ExtractConstantCase.InDirectory("refuse/not-an-identifier", "my-name")
            .ExpectRefusal("invalid-identifier")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.4.5.8 The null literal")]
    public Task NullLiteral()
        => ExtractConstantCase.InDirectory("refuse/null-literal", "Nothing")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // `1` is an int and `1L` is a long.
    [Fact]
    [Spec("C# spec §8.3.5 Simple types")]
    [Spec("C# spec §6.4.5.3 Integer literals")]
    public Task OccurrenceDiffersType()
        => ExtractConstantCase.InDirectory("refuse/occurrence-differs-type", "Flag")
            .ExpectRefusal("occurrence-differs")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task OccurrenceDiffersValue()
        => ExtractConstantCase.InDirectory("refuse/occurrence-differs-value", "Fee")
            .ExpectRefusal("occurrence-differs")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.4.5.3 Integer literals")]
    public Task PartialToken()
        => ExtractConstantCase.InDirectory("refuse/partial-token", "Fee")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // Inside Checker, the new constant would hide the outer `Limit` that Cap reads.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task ShadowsOuterMember()
        => ExtractConstantCase.InDirectory("refuse/shadows-outer-member", "Limit")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# feature: top-level statements")]
    public Task TopLevelStatements()
        => ExtractConstantCase.InDirectory("refuse/top-level-statements", "Limit")
            .ExpectRefusal("invalid-target")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# feature: UTF-8 string literals")]
    public Task Utf8Literal()
        => ExtractConstantCase.InDirectory("refuse/utf8-literal", "Bytes")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // The lookup at run time would find the constant instead of the inherited field, and fail.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicAccess()
        => ExtractConstantCase.InDirectory("refuse/dynamic-access", "Limit")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection would find the constant, where it found no field.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task StringNamesSymbol()
        => ExtractConstantCase.InDirectory("refuse/string-names-symbol", "Factor")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // Another configuration may give the name another meaning.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task PreprocessorRegion()
        => ExtractConstantCase.InDirectory("refuse/preprocessor-region", "Factor")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The selection is also given as an additional occurrence.
    [Fact]
    [Spec("C# spec §15.4 Constants")]
    public Task SameOccurrenceTwice()
        => ExtractConstantCase.InDirectory("refuse/same-occurrence-twice", "Step")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // A method gives the string to reflection, which would find the new constant.
    [Fact]
    [Spec("C# spec §15.4 Constants")]
    public Task StringPassedOnToReflection()
        => ExtractConstantCase.InDirectory("refuse/string-passed-on-to-reflection", "Factor")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();
}

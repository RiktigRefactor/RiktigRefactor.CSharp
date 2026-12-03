using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessExtractConstantCaseTests
{
    [Fact]
    [Spec("C# spec §6.4.5.2 Boolean literals")]
    public Task BoolLiteral()
        => ExtractConstantCase.InDirectory("success/bool-literal", "Verbose")
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfoAllowed()
        => ExtractConstantCase.InDirectory("success/caller-info-allowed", "Quantity")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:9")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task CaseLabel()
        => ExtractConstantCase.InDirectory("success/case-label", "NotFound")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.4.5.5 Character literals")]
    public Task CharLiteral()
        => ExtractConstantCase.InDirectory("success/char-literal", "Separator")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.4.5.4 Real literals")]
    public Task DecimalLiteral()
        => ExtractConstantCase.InDirectory("success/decimal-literal", "Markup")
            .RunAsync();

    // The constant is read at the same positions, so the calls run in the same order.
    [Fact]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task EvaluationOrder()
        => ExtractConstantCase.InDirectory("success/evaluation-order", "Retries")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.3 Class members")]
    public Task ExistingMembers()
        => ExtractConstantCase.InDirectory("success/existing-members", "Rate")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.3.9 Nested types")]
    [Spec("C# spec §15.4 Constants")]
    public Task InnermostType()
        => ExtractConstantCase.InDirectory("success/innermost-type", "Limit")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    [Spec("C# spec §15.4 Constants")]
    public Task IntegerAdditionalOccurrences()
        => ExtractConstantCase.InDirectory("success/integer-additional-occurrences", "Fee")
            .RunAsync();

    // `return"x"` has no space, so the name needs one.
    [Fact]
    [Spec("C# spec §6.4.4 Tokens")]
    public Task KeywordAdjacent()
        => ExtractConstantCase.InDirectory("success/keyword-adjacent", "Mark")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.3.9 Nested types")]
    [Spec("C# spec §7.7 Scopes")]
    public Task OuterTypeForOccurrencesInTwoNestedTypes()
        => ExtractConstantCase.InDirectory("success/outer-type-for-occurrences-in-two-nested-types", "Width")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.9.3 Unary minus operator")]
    [Spec("C# spec §6.4.5.3 Integer literals")]
    public Task SignedNumber()
        => ExtractConstantCase.InDirectory("success/signed-number", "Reverse")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    public Task StringLiteral()
        => ExtractConstantCase.InDirectory("success/string-literal", "Greeting")
            .RunAsync();
}

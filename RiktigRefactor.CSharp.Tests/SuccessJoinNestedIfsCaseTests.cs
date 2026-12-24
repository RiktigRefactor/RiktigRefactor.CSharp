using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessJoinNestedIfsCaseTests
{
    // `&&` chains in both conditions become one chain.
    [Fact]
    [Spec("C# spec §12.17 Conditional logical operators")]
    public Task AndChains()
        => JoinNestedIfsCase.InDirectory("basic/and-chains")
            .RunAsync();

    // An assignment in either condition needs parentheses.
    [Fact]
    [Spec("C# spec §12.24.2 Simple assignment")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task Assignment()
        => JoinNestedIfsCase.InDirectory("basic/assignment")
            .NaiveShouldFail()
            .RunAsync();

    // The braces of the inner body stay as they are.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BracesOnHeaderLine()
        => JoinNestedIfsCase.InDirectory("basic/braces-on-header-line")
            .RunAsync();

    // With the option, the call whose argument text changes gets a warning.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpressionAllowed()
        => JoinNestedIfsCase.InDirectory("basic/caller-argument-expression-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:14")
            .RunAsync();

    // A `??` in either condition needs parentheses.
    [Fact]
    [Spec("C# spec §12.18 The null coalescing operator")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task Coalesce()
        => JoinNestedIfsCase.InDirectory("basic/coalesce")
            .NaiveShouldFail()
            .RunAsync();

    // A comment after the inner header stays right before the body.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentAfterInnerHeader()
        => JoinNestedIfsCase.InDirectory("basic/comment-after-inner-header")
            .RunAsync();

    // A `?:` in the inner condition needs parentheses.
    [Fact]
    [Spec("C# spec §12.21 Conditional operator")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task ConditionalInInner()
        => JoinNestedIfsCase.InDirectory("basic/conditional-in-inner")
            .NaiveShouldFail()
            .RunAsync();

    // A `?:` in the outer condition needs parentheses.
    [Fact]
    [Spec("C# spec §12.21 Conditional operator")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task ConditionalInOuter()
        => JoinNestedIfsCase.InDirectory("basic/conditional-in-outer")
            .NaiveShouldFail()
            .RunAsync();

    // The last `else if` of a chain without `else` joins with the `if` in it.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseIf()
        => JoinNestedIfsCase.InDirectory("basic/else-if")
            .RunAsync();

    // A condition that has parentheses keeps them, and gets no more.
    [Fact]
    [Spec("C# spec §12.17 Conditional logical operators")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task GroupedCondition()
        => JoinNestedIfsCase.InDirectory("basic/grouped-condition")
            .RunAsync();

    // The `else` of the `if` around it still belongs to that one.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task InsideIfWithElse()
        => JoinNestedIfsCase.InDirectory("basic/inside-if-with-else")
            .RunAsync();

    // Lines that begin inside a string keep their indentation, so its value stays the same.
    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task MultilineStrings()
        => JoinNestedIfsCase.InDirectory("basic/multiline-strings")
            .NaiveShouldFail()
            .RunAsync();

    // Neither body has braces.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task NoBraces()
        => JoinNestedIfsCase.InDirectory("basic/no-braces")
            .RunAsync();

    // An `||` in the inner condition needs parentheses.
    [Fact]
    [Spec("C# spec §12.17.2 Boolean conditional logical operators")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task OrInInner()
        => JoinNestedIfsCase.InDirectory("basic/or-in-inner")
            .NaiveShouldFail()
            .RunAsync();

    // An `||` in the outer condition needs parentheses.
    [Fact]
    [Spec("C# spec §12.17.2 Boolean conditional logical operators")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task OrInOuter()
        => JoinNestedIfsCase.InDirectory("basic/or-in-outer")
            .NaiveShouldFail()
            .RunAsync();

    // An `out var` of the inner condition is used only in its body.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task OutVariableInBody()
        => JoinNestedIfsCase.InDirectory("basic/out-variable-in-body")
            .RunAsync();

    // The inner condition uses a variable of the outer one.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    public Task OuterVariableUsedInside()
        => JoinNestedIfsCase.InDirectory("basic/outer-variable-used-inside")
            .RunAsync();

    // A variable that the inner condition declares gets a larger scope, in which nothing else has its name.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §11.2.2 Declaration pattern")]
    public Task PatternVariableInBody()
        => JoinNestedIfsCase.InDirectory("basic/pattern-variable-in-body")
            .RunAsync();

    // A query takes everything after it into its last clause, so it needs parentheses.
    [Fact]
    [Spec("C# spec §12.23 Query expressions")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task QueryAsCondition()
        => JoinNestedIfsCase.InDirectory("basic/query-as-condition")
            .RunAsync();

    // The trace shows that the inner condition is still evaluated only when the outer one is true.
    [Fact]
    [Spec("C# spec §12.17 Conditional logical operators")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task TwoConditions()
        => JoinNestedIfsCase.InDirectory("basic/two-conditions")
            .RunAsync();

    // A comment after the inner `if` has no place, so it is dropped, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentAfterInnerIf()
        => JoinNestedIfsCase.InDirectory("basic/comment-after-inner-if")
            .RunAsync();

    // A comment between the headers has no place, so it is dropped, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentBetweenHeaders()
        => JoinNestedIfsCase.InDirectory("basic/comment-between-headers")
            .RunAsync();

    // Only the comments outside the operands are dropped.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentsInsideOperands()
        => JoinNestedIfsCase.InDirectory("basic/comments-inside-operands")
            .RunAsync();
}

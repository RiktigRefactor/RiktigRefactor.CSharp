using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessInlineVariableCaseTests
{
    // A literal can be copied to every use.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task LiteralManyUses()
        => InlineVariableCase.InDirectory("success/literal-many-uses")
            .RunAsync();

    // The sum becomes the operand of a multiplication, so it gets parentheses.
    [Fact]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task ParenthesizedArithmetic()
        => InlineVariableCase.InDirectory("success/parenthesized-arithmetic")
            .NaiveShouldFail()
            .RunAsync();

    // A call with one use in the next statement moves there, and still runs once.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task CallInNextStatement()
        => InlineVariableCase.InDirectory("success/call-in-next-statement")
            .RunAsync();

    // A local that nothing writes is evaluated before the moved call without being affected by it.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task AfterStableOperand()
        => InlineVariableCase.InDirectory("success/after-stable-operand")
            .RunAsync();

    // The cursor may be on a use instead of the declaration.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task CursorOnUse()
        => InlineVariableCase.InDirectory("success/cursor-on-use")
            .RunAsync();

    // This is stable, so each use gets a copy.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    public Task ThisReference()
        => InlineVariableCase.InDirectory("success/this-reference")
            .RunAsync();

    // A signed literal is parenthesized as the receiver of a member access, or the minus would apply to the call result.
    [Fact]
    [Spec("C# spec §12.9.3 Unary minus operator")]
    [Spec("C# spec §12.8.7 Member access")]
    public Task SignedLiteralMemberAccess()
        => InlineVariableCase.InDirectory("success/signed-literal-member-access")
            .NaiveShouldFail()
            .RunAsync();

    // A constant is stable.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task Constant()
        => InlineVariableCase.InDirectory("success/constant")
            .RunAsync();

    // A literal in a loop condition changes nothing when it is copied there.
    [Fact]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task LiteralInLoopCondition()
        => InlineVariableCase.InDirectory("success/literal-in-loop-condition")
            .RunAsync();

    // With the option, the changed argument text is reported at the call.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfoAllowed()
        => InlineVariableCase.InDirectory("success/caller-info-allowed")
            .AllowingCallerInfoChanges()
            .ExpectCallerInfoWarningsAt("Program.cs:15")
            .RunAsync();

    // The comment goes away with the line of the declaration, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentInDeclaration()
        => InlineVariableCase.InDirectory("success/comment-in-declaration")
            .RunAsync();

    // The lambda still captures another variable of the same block, so its delegates stay different.
    [Fact]
    [Spec("C# spec §12.21.6 Anonymous function expressions")]
    public Task CapturedWithAnotherVariable()
        => InlineVariableCase.InDirectory("success/captured-with-another-variable")
            .RunAsync();

    // LINQ to Objects does not compare the delegates it gets.
    [Fact]
    [Spec("C# spec §12.21.6 Anonymous function expressions")]
    public Task CapturedByLambdaForLinq()
        => InlineVariableCase.InDirectory("success/captured-by-lambda-for-linq")
            .RunAsync();

    // The collection of a `foreach` is evaluated once, before the loop.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task ForeachCollection()
        => InlineVariableCase.InDirectory("success/foreach-collection")
            .RunAsync();

    // Entering a block runs nothing, so the use is still evaluated right after the declaration.
    [Fact]
    [Spec("C# spec §13.3.1 Blocks")]
    public Task FirstStatementOfBlock()
        => InlineVariableCase.InDirectory("success/first-statement-of-block")
            .RunAsync();

    // What another method does in another configuration changes nothing that the initializer binds to.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalStatementInAnotherMember()
        => InlineVariableCase.InDirectory("success/conditional-statement-in-another-member")
            .RunAsync();

    // `unchecked` has no meaning of its own for the compiler, only what is in it.
    [Fact]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task UncheckedInitializer()
        => InlineVariableCase.InDirectory("success/unchecked-initializer")
            .RunAsync();
}

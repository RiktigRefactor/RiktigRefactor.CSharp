using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessChainExclusiveIfsCaseTests
{
    // Assignments outside the first statement don't matter, also those of a loop around it.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.24.3 Deconstructing assignment")]
    public Task AssignedBeforeAndAfter()
        => ChainExclusiveIfsCase.InDirectory("basic/assigned-before-and-after")
            .RunAsync();

    // `TryParse` can not keep the reference to its `out` argument.
    [Fact]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    public Task AssignedByOutArgument()
        => ChainExclusiveIfsCase.InDirectory("basic/assigned-by-out-argument")
            .RunAsync();

    // The variable of an `async` method keeps its value across an `await`.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task AwaitInBody()
        => ChainExclusiveIfsCase.InDirectory("basic/await-in-body")
            .RunAsync();

    // A body that leaves with `continue` or `return` never reached the second statement.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §13.10.3 The continue statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task BodyThatLeaves()
        => ChainExclusiveIfsCase.InDirectory("basic/body-that-leaves")
            .RunAsync();

    // A `byte` is compared as an `int`.
    [Fact]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    [Spec("C# spec §12.4.7 Numeric promotions")]
    public Task Byte()
        => ChainExclusiveIfsCase.InDirectory("basic/byte")
            .RunAsync();

    // The result of the previous case, chained again with the cursor on the same `if`; a blank line between the statements stays.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    public Task ChainedTwice()
        => ChainExclusiveIfsCase.InDirectory("basic/chained-twice")
            .RunAsync();

    // A `char` and its code would be the same number, but these differ.
    [Fact]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    public Task CharAndBool()
        => ChainExclusiveIfsCase.InDirectory("basic/char-and-bool")
            .RunAsync();

    // A lambda that only reads the variable can be called from the body.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ClosureThatReads()
        => ChainExclusiveIfsCase.InDirectory("basic/closure-that-reads")
            .RunAsync();

    // Comments between the statements stay where they are.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task CommentBetween()
        => ChainExclusiveIfsCase.InDirectory("basic/comment-between")
            .RunAsync();

    // The constant may come first, and may have a sign; parentheses are looked through.
    [Fact]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    [Spec("C# spec §12.9.3 Unary minus operator")]
    public Task ConstantFirstAndNegative()
        => ChainExclusiveIfsCase.InDirectory("basic/constant-first-and-negative")
            .RunAsync();

    // The variable is declared by an `out var` argument.
    [Fact]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    public Task DeclaredByOutArgument()
        => ChainExclusiveIfsCase.InDirectory("basic/declared-by-out-argument")
            .RunAsync();

    // The members have different values.
    [Fact]
    [Spec("C# spec §12.15.6 Enumeration comparison operators")]
    [Spec("C# spec §20.4 Enum members")]
    public Task Enumeration()
        => ChainExclusiveIfsCase.InDirectory("basic/enumeration")
            .RunAsync();

    // A predicate that Entity Framework would translate reads the variable in an expression tree.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task ExpressionTreeThatReads()
        => ChainExclusiveIfsCase.InDirectory("basic/expression-tree-that-reads")
            .RunAsync();

    // The first statement is already a chain.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    public Task FirstHasElseIf()
        => ChainExclusiveIfsCase.InDirectory("basic/first-has-else-if")
            .RunAsync();

    // Operators, patterns and loops that get a copy of the variable can't change it.
    [Fact]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    public Task MembersThatTakeTheValue()
        => ChainExclusiveIfsCase.InDirectory("basic/members-that-take-the-value")
            .RunAsync();

    // The next statement is chained, not the `if` in the body.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task NestedIfInBody()
        => ChainExclusiveIfsCase.InDirectory("basic/nested-if-in-body")
            .RunAsync();

    // A nullable value is compared with null and with a number.
    [Fact]
    [Spec("C# spec §12.15.10 Equality operators between nullable value types and the null literal")]
    [Spec("C# spec §8.3.12 Nullable value types")]
    public Task NullableAndNull()
        => ChainExclusiveIfsCase.InDirectory("basic/nullable-and-null")
            .RunAsync();

    // A directive that is not conditional stays in its body.
    [Fact]
    [Spec("C# spec §6.5.9 Nullable directive")]
    public Task PragmaInBody()
        => ChainExclusiveIfsCase.InDirectory("basic/pragma-in-body")
            .RunAsync();

    // The clauses of a query over an `IQueryable` are expression trees, which may read the variable.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    [Spec("C# spec §12.23 Query expressions")]
    public Task QueryAsExpressionTree()
        => ChainExclusiveIfsCase.InDirectory("basic/query-as-expression-tree")
            .RunAsync();

    // The clauses of a query are lambdas, which may read the variable.
    [Fact]
    [Spec("C# spec §12.23 Query expressions")]
    public Task QueryThatReads()
        => ChainExclusiveIfsCase.InDirectory("basic/query-that-reads")
            .RunAsync();

    // Reads of the value in many forms, also in the first body, can not change the variable.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.2 Expression classifications")]
    public Task ReadsOfManyKinds()
        => ChainExclusiveIfsCase.InDirectory("basic/reads-of-many-kinds")
            .RunAsync();

    // The second statement brings its `else if` clauses along.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    public Task SecondHasElseIf()
        => ChainExclusiveIfsCase.InDirectory("basic/second-has-else-if")
            .RunAsync();

    // A string is compared by value, and with null.
    [Fact]
    [Spec("C# spec §12.15.8 String equality operators")]
    public Task StringAndNull()
        => ChainExclusiveIfsCase.InDirectory("basic/string-and-null")
            .RunAsync();

    // Both statements are in a `switch` section.
    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task SwitchSection()
        => ChainExclusiveIfsCase.InDirectory("basic/switch-section")
            .RunAsync();

    // Exactly one body still runs for each value.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    public Task TwoStatements()
        => ChainExclusiveIfsCase.InDirectory("basic/two-statements")
            .RunAsync();

    // The `Deconstruct` of a record gets the variable as an `out` argument, and has nothing to keep a reference in.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    public Task PositionalPattern()
        => ChainExclusiveIfsCase.InDirectory("basic/positional-pattern")
            .RunAsync();
}

using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessSplitVariableCaseTests
{
    // Everything after the assignment reads the new variable.
    [Fact]
    [Spec("C# spec §12.23.2 Simple assignment")]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task SecondAssignment()
        => SplitVariableCase.InDirectory("basic/second-assignment")
            .RunAsync();

    // The value of the next assignment still reads the new variable, and what follows reads the old one.
    [Fact]
    [Spec("C# spec §12.23.2 Simple assignment")]
    public Task StopsAtNextAssignment()
        => SplitVariableCase.InDirectory("basic/stops-at-next-assignment")
            .RunAsync();

    // The value of the assignment is computed before it.
    [Fact]
    [Spec("C# spec §12.23.2 Simple assignment")]
    public Task ValueReadsOldVariable()
        => SplitVariableCase.InDirectory("basic/value-reads-old-variable")
            .RunAsync();

    // What Unroll Loop leaves, with reads in nested statements.
    [Fact]
    [Spec("C# spec §12.23.2 Simple assignment")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task UnrolledLoop()
        => SplitVariableCase.InDirectory("basic/unrolled-loop")
            .RunAsync();

    // The variable is a `long`, and the value an `int`, which has another overload.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task DeclaredTypeStays()
        => SplitVariableCase.InDirectory("basic/declared-type-stays")
            .NaiveShouldFail()
            .RunAsync();

    // The value has no type of its own.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task TargetTypedValue()
        => SplitVariableCase.InDirectory("basic/target-typed-value")
            .NaiveShouldFail()
            .RunAsync();

    // Each round assigns the variable before it reads it.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task InsideLoop()
        => SplitVariableCase.InDirectory("basic/inside-loop")
            .RunAsync();

    // Nothing after the statement can read the variable when an exception skips its next assignment.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task ReadAfterTryWithoutCatch()
        => SplitVariableCase.InDirectory("basic/read-after-try-without-catch")
            .RunAsync();

    // A parameter is a variable too, whose type is written in another place.
    [Fact]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    public Task Parameter()
        => SplitVariableCase.InDirectory("basic/parameter")
            .RunAsync();

    // The section is the list of statements that the declaration joins.
    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task SwitchSection()
        => SplitVariableCase.InDirectory("basic/switch-section")
            .RunAsync();

    // The variable keeps its value while the iterator waits.
    [Fact]
    [Spec("C# spec §15.15 Synchronous and asynchronous iterators")]
    public Task Iterator()
        => SplitVariableCase.InDirectory("basic/iterator")
            .RunAsync();

    // The variables of top-level statements are locals.
    [Fact]
    [Spec("C# spec §7.1.3 Using top-level statements")]
    public Task TopLevelStatements()
        => SplitVariableCase.InDirectory("basic/top-level-statements")
            .RunAsync();
}

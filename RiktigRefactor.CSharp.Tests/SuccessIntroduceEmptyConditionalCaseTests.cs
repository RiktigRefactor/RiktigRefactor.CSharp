using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessIntroduceEmptyConditionalCaseTests
{
    // The specification's example: the comment stays above, and both branches are empty.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §11.2.3 Constant pattern")]
    public Task BeforeAnIf()
        => IntroduceEmptyConditionalCase.InDirectory("basic/before-an-if", "kind is null")
            .RunAsync();

    // A `bool`, comparisons of numbers, strings and members of an enumeration, and a nullable number, with `!`, `&&` and `||`.
    [Fact]
    [Spec("C# spec §12.12 Relational and type-testing operators")]
    [Spec("C# spec §12.14 Conditional logical operators")]
    public Task AllKindsOfTests()
        => IntroduceEmptyConditionalCase.InDirectory("basic/all-kinds-of-tests", "!isNew && (count == 1 || count != -2) && (kind == \"a\" || day == System.DayOfWeek.Monday) && limit != 5 && limit is not null")
            .RunAsync();

    // The statement is in a section of a `switch` in a loop.
    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task InALoopAndASwitch()
        => IntroduceEmptyConditionalCase.InDirectory("basic/in-a-loop-and-a-switch", "number == 0")
            .RunAsync();

    // A lambda assigns the variable, which one more read does not notice.
    [Fact]
    [Spec("C# spec §12.19.6.2 Captured outer variables")]
    public Task CapturedVariable()
        => IntroduceEmptyConditionalCase.InDirectory("basic/captured-variable", "isDone")
            .RunAsync();
}

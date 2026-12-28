using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalIntroduceEmptyConditionalCaseTests
{
    // A property runs code.
    [Fact]
    [Spec("C# spec §15.7 Properties")]
    public Task Property()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/property", "IsNew")
            .ExpectRefusal(RefusalCodes.UnsupportedCondition)
            .NaiveShouldFail()
            .RunAsync();

    // A call runs code.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task Call()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/call", "Next()")
            .ExpectRefusal(RefusalCodes.UnsupportedCondition)
            .NaiveShouldFail()
            .RunAsync();

    // Another thread can change a field, and `Extract Variable` gives it a local first.
    [Fact]
    [Spec("C# spec §15.5 Fields")]
    public Task Field()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/field", "IsNew")
            .ExpectRefusal(RefusalCodes.UnsupportedCondition)
            .RunAsync();

    // The type of the variable has an `==` that counts.
    [Fact]
    [Spec("C# spec §12.12.8 User-defined comparison operators")]
    public Task OperatorOfTheProgram()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/operator-of-the-program", "price == null")
            .ExpectRefusal(RefusalCodes.UnsupportedCondition)
            .NaiveShouldFail()
            .RunAsync();

    // An operator converts the variable to `bool`.
    [Fact]
    [Spec("C# spec §10.5 User-defined conversions")]
    public Task ConversionOfTheProgram()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/conversion-of-the-program", "flag")
            .ExpectRefusal(RefusalCodes.UnsupportedCondition)
            .NaiveShouldFail()
            .RunAsync();

    // A dynamic comparison calls what the object has.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task Dynamic()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/dynamic", "price == 1")
            .ExpectRefusal(RefusalCodes.UnsupportedCondition)
            .NaiveShouldFail()
            .RunAsync();

    // The condition would change the variable.
    [Fact]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task Assignment()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/assignment", "isNew = true")
            .ExpectRefusal(RefusalCodes.UnsupportedCondition)
            .NaiveShouldFail()
            .RunAsync();

    // Reading a reference can fail.
    [Fact]
    [Spec("C# spec §9.7 Reference variables and returns")]
    public Task Reference()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/reference", "isNew")
            .ExpectRefusal(RefusalCodes.UnsupportedCondition)
            .NaiveShouldFail()
            .RunAsync();

    // The variable is assigned on one path only.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task MaybeUnassigned()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/maybe-unassigned", "isNew")
            .ExpectRefusal(RefusalCodes.WouldIntroduceErrors)
            .RunAsync();

    // The name means a field here, and the variable that comes later hides it.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task VariableDeclaredLater()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/variable-declared-later", "isNew")
            .ExpectRefusal(RefusalCodes.WouldIntroduceErrors)
            .RunAsync();

    // Nothing has the name.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task UnknownName()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/unknown-name", "isOld")
            .ExpectRefusal(RefusalCodes.UnsupportedCondition)
            .RunAsync();

    // The text would end the condition, and add a statement.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task NotOneExpression()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/not-one-expression", "isNew) return 2; if (isNew")
            .ExpectRefusal(RefusalCodes.UnsupportedCondition)
            .NaiveShouldFail()
            .RunAsync();

    // The statement is the whole body of the `if`, and the new one would take its place.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BodyWithoutBraces()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/body-without-braces", "isNew")
            .ExpectRefusal(RefusalCodes.NoSymbol)
            .NaiveShouldFail()
            .RunAsync();

    // An `else if` is a part of the `if` before it.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseIf()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/else-if", "isNew")
            .ExpectRefusal(RefusalCodes.NoSymbol)
            .RunAsync();

    // In another configuration, the statement is the body of a loop.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task OtherConfiguration()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/other-configuration", "isNew")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // Other code is before the statement on its line.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task SharesItsLine()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/shares-its-line", "isNew")
            .ExpectRefusal(RefusalCodes.UnsupportedLayout)
            .RunAsync();

    // An interceptor names the call it replaces by its position, which the edit changes.
    [Fact]
    [Spec("C# feature: interceptors")]
    public Task Interceptor()
        => IntroduceEmptyConditionalCase.InDirectory("refuse/interceptor", "isNew")
            .ExpectRefusal(RefusalCodes.UnsupportedConstruct)
            .RunAsync();
}

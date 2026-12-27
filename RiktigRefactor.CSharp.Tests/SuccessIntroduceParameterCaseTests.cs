using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessIntroduceParameterCaseTests
{
    // The specification's example: the literal goes to every call, as the last argument, with the type that it is converted to.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task ALiteral()
        => IntroduceParameterCase.InDirectory("constant/a-literal")
            .RunAsync();

    // A constant gives the same value however often the function reads it, and also where it does not.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task InALoopAndABranch()
        => IntroduceParameterCase.InDirectory("constant/in-a-loop-and-a-branch")
            .RunAsync();

    // The name of a constant is bound at the call too, here in another type.
    [Fact]
    [Spec("C# spec §15.4 Constants")]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task NamedConstant()
        => IntroduceParameterCase.InDirectory("constant/named-constant")
            .RunAsync();

    // `null` has no type, so the parameter gets the type that it is converted to.
    [Fact]
    [Spec("C# spec §10.2.7 Null literal conversions")]
    public Task Null()
        => IntroduceParameterCase.InDirectory("constant/null")
            .RunAsync();

    // A number that is used as an object keeps its own type, and is boxed in the function as before.
    [Fact]
    [Spec("C# spec §10.2.9 Boxing conversions")]
    public Task BoxedNumber()
        => IntroduceParameterCase.InDirectory("constant/boxed-number")
            .RunAsync();

    // The body of an iterator runs later than the call, which makes no difference for a constant.
    [Fact]
    [Spec("C# spec §15.15 Iterators")]
    public Task InAnIterator()
        => IntroduceParameterCase.InDirectory("constant/in-an-iterator")
            .RunAsync();

    // The function calls itself, and its own call passes the constant as well.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task Recursive()
        => IntroduceParameterCase.InDirectory("constant/recursive")
            .RunAsync();

    // The selection is inside an argument of a call of the function itself.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task CallAroundTheSelection()
        => IntroduceParameterCase.InDirectory("constant/call-around-the-selection")
            .RunAsync();

    // The selection is a whole argument, and `out` and named ones are around it.
    [Fact]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    public Task AnArgument()
        => IntroduceParameterCase.InDirectory("constant/an-argument")
            .RunAsync();

    // The name must not run into the keyword before it.
    [Fact]
    [Spec("C# spec §6.4 Tokens")]
    public Task KeywordBefore()
        => IntroduceParameterCase.InDirectory("constant/keyword-before")
            .RunAsync();

    // What the function evaluates first can be anything that runs code: it is evaluated just before the call instead.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.8.10.1 General")]
    public Task Clock()
        => IntroduceParameterCase.InDirectory("first/clock")
            .RunAsync();

    // The first statement gives a local of the new name the value: the parameter takes the place of the local, which is the exact inverse of Replace Parameter with Value.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task FirstAssignmentBecomesTheParameter()
        => IntroduceParameterCase.InDirectory("first/first-assignment-becomes-the-parameter")
            .RunAsync();

    // A parameter in the expression stands for what the call passes: a local, a negative number, which needs parentheses, and an argument with a name.
    [Fact]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    public Task ReadsAParameter()
        => IntroduceParameterCase.InDirectory("first/reads-a-parameter")
            .RunAsync();

    // What the expression throws reaches the same handler, after the other argument has run.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task ExceptionInTheCallerTry()
        => IntroduceParameterCase.InDirectory("first/exception-in-the-caller-try")
            .RunAsync();

    // The function reads a field of its object, and is called on the same one.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    public Task OnTheSameObject()
        => IntroduceParameterCase.InDirectory("first/on-the-same-object")
            .RunAsync();

    // A parameter that every call passes has to come before the optional one, so it does in the calls.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    public Task OptionalParameter()
        => IntroduceParameterCase.InDirectory("signature/optional-parameter")
            .RunAsync();

    // The new parameter comes before `params`, and the elements stay elements.
    [Fact]
    [Spec("C# spec §15.6.2.4 Parameter collections")]
    public Task Params()
        => IntroduceParameterCase.InDirectory("signature/params")
            .RunAsync();

    // The receiver of an extension method is a parameter, and is not in the argument list.
    [Fact]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task ExtensionMethod()
        => IntroduceParameterCase.InDirectory("signature/extension-method")
            .RunAsync();

    // A local function gets the parameter, and not the method around it.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunction()
        => IntroduceParameterCase.InDirectory("signature/local-function")
            .RunAsync();

    // A list with a line for each item gets one more line, and comments stay with their items.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task ListOverSeveralLines()
        => IntroduceParameterCase.InDirectory("signature/list-over-several-lines")
            .RunAsync();

    // A call in another file is changed too.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task CallInAnotherFile()
        => IntroduceParameterCase.InDirectory("signature/call-in-another-file")
            .RunAsync();

    // With `useDefaultValue` no call changes, and the parameter comes last.
    [Fact]
    [Spec("C# spec §15.6.2.1 General")]
    public Task DefaultValue()
        => IntroduceParameterCase.InDirectory("signature/default-value")
            .UsingADefaultValue()
            .RunAsync();

    // The type of the expression names a type parameter of the function, and the call infers it as before.
    [Fact]
    [Spec("C# spec §12.6.3 Type inference")]
    public Task GenericFunction()
        => IntroduceParameterCase.InDirectory("signature/generic-function")
            .RunAsync();
}

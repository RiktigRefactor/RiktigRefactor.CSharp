using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Methods with statements before their `return`, and the options of Inline Function.</summary>
public class StatementsInlineFunctionCaseTests
{
    // The statements of the body run where the call ran, and the returned expression takes its place.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task StatementsBeforeReturn()
        => InlineFunctionCase.InDirectory("success/statements-before-return")
            .RunAsync();

    // Jumps that stay in the body do what they did.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §13.10 Jump statements")]
    public Task BodyWithLoopSwitchAndTry()
        => InlineFunctionCase.InDirectory("success/body-with-loop-switch-and-try")
            .RunAsync();

    // The caller's variables have the names and types of the parameters, and nothing changes them, so they need no copies.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    public Task ArgumentsUsedAsTheyAre()
        => InlineFunctionCase.InDirectory("success/arguments-used-as-they-are")
            .RunAsync();

    // An expression alone is no statement, so the value is discarded.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §13.7 Expression statements")]
    public Task ResultNotUsed()
        => InlineFunctionCase.InDirectory("success/result-not-used")
            .RunAsync();

    // Each run of the loop makes the variables anew, as each call did.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §9.2.9 Local variables")]
    public Task CallInLoop()
        => InlineFunctionCase.InDirectory("success/call-in-loop")
            .RunAsync();

    // LINQ runs the lambda later, and nothing changes the new variable that it captures.
    [Fact]
    [Spec("C# spec §12.21.6 Outer variables")]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task LambdaForLinq()
        => InlineFunctionCase.InDirectory("success/lambda-for-linq")
            .RunAsync();

    // The caller uses the names already, so the new variables get others.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task NewLocalNames()
        => InlineFunctionCase.InDirectory("success/new-local-names")
            .WithNewName("size", "newSize")
            .WithNewName("factor", "newFactor")
            .RunAsync();

    // Every call goes, and then the method, with its comment.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task InlineAll()
        => InlineFunctionCase.InDirectory("success/inline-all")
            .InliningAll()
            .RunAsync();

    // The caller would go on where the method returned.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task EarlyReturn()
        => InlineFunctionCase.InDirectory("refuse/early-return")
            .ExpectRefusal("unsupported-body")
            .RunAsync();

    // The resource would be disposed when the caller ends.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingDeclarationInBody()
        => InlineFunctionCase.InDirectory("refuse/using-declaration-in-body")
            .ExpectRefusal("unsupported-body")
            .RunAsync();

    // The method changes its own copy, and the caller's variable would change with it.
    [Fact]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    public Task ParameterAssignedAndNamedLikeArgument()
        => InlineFunctionCase.InDirectory("refuse/parameter-assigned-and-named-like-argument")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // `Grow` changes the method's own copy of the struct.
    [Fact]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    [Spec("C# spec §16.4.4 Assignment")]
    public Task StructParameterChangedAndNamedLikeArgument()
        => InlineFunctionCase.InDirectory("refuse/struct-parameter-changed-and-named-like-argument")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // The method calls the lambda, which changes the caller's variable but not the parameter.
    [Fact]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    [Spec("C# spec §12.21.6 Outer variables")]
    public Task ArgumentThatALambdaChanges()
        => InlineFunctionCase.InDirectory("refuse/argument-that-a-lambda-changes")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // The first argument is the value before the second one changes the variable.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task LaterArgumentChangesVariable()
        => InlineFunctionCase.InDirectory("refuse/later-argument-changes-variable")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // The caller uses the field `total` after the call.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task LocalOfBodyHidesField()
        => InlineFunctionCase.InDirectory("refuse/local-of-body-hides-field")
            .ExpectRefusal("binding-would-change")
            .RunAsync();

    // `nameof` gives the name of the variable as text.
    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task NewNameInNameof()
        => InlineFunctionCase.InDirectory("refuse/new-name-in-nameof")
            .WithNewName("size", "newSize")
            .ExpectRefusal("name-spelled-by-code")
            .RunAsync();

    // The method has no variable with that name.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task NewNameOfNothing()
        => InlineFunctionCase.InDirectory("refuse/new-name-of-nothing")
            .WithNewName("size", "newSize")
            .ExpectRefusal("no-such-parameter")
            .RunAsync();

    // A delegate needs the method.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task InlineAllWithMethodGroup()
        => InlineFunctionCase.InDirectory("refuse/inline-all-with-method-group")
            .InliningAll()
            .ExpectRefusal("method-group-reference")
            .RunAsync();

    // The method calls itself, so a call would always be left.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task InlineAllWithRecursion()
        => InlineFunctionCase.InDirectory("refuse/inline-all-with-recursion")
            .InliningAll()
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // The names of the elements are declared in the type of the parameter.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task NamedTupleParameter()
        => InlineFunctionCase.InDirectory("success/named-tuple-parameter")
            .RunAsync();

    // The names of the elements are declared in the type of the local.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task NamedTupleLocal()
        => InlineFunctionCase.InDirectory("success/named-tuple-local")
            .RunAsync();

    // The names in a literal are both uses and declarations, which the copy does not write.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task TupleLiteralWithNames()
        => InlineFunctionCase.InDirectory("refuse/tuple-literal-with-names")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // The parameter gets no variable, so its type is not copied.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task NamedTupleArgumentUsedAsItIs()
        => InlineFunctionCase.InDirectory("success/named-tuple-argument-used-as-it-is")
            .RunAsync();

    // Another configuration has another statement in the method.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task MethodInOtherConfiguration()
        => InlineFunctionCase.InDirectory("refuse/method-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The copy of the body would hold the call again.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task CallInTheMethodItself()
        => InlineFunctionCase.InDirectory("refuse/call-in-the-method-itself")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // Only the file of the method defines the symbol that the call of `Record` depends on.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallWithSymbolOfOneFile()
        => InlineFunctionCase.InDirectory("refuse/conditional-call-with-symbol-of-one-file")
            .ExpectRefusal("conditional-call")
            .RunAsync();

    // Each call has a variable of its own for the lambda, and the jump back would use one for all.
    [Fact]
    [Spec("C# spec §12.21.6.3 Instantiation of local variables")]
    public Task LambdaAndGoto()
        => InlineFunctionCase.InDirectory("refuse/lambda-and-goto")
            .ExpectRefusal("captured-variable")
            .RunAsync();

    // Both branches return, so there is no expression at the end.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task NoReturnAtTheEnd()
        => InlineFunctionCase.InDirectory("refuse/no-return-at-the-end")
            .ExpectRefusal("unsupported-body")
            .RunAsync();

    // What a dynamic operation can use depends on the type that it is in.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicOperationInBody()
        => InlineFunctionCase.InDirectory("refuse/dynamic-operation-in-body")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // Only a static method is inlined.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task InlineAllOfInstanceMethod()
        => InlineFunctionCase.InDirectory("refuse/inline-all-of-instance-method")
            .InliningAll()
            .ExpectRefusal("not-static-method")
            .RunAsync();

    // Without the method, the default one of the interface would run.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task InlineAllOfInterfaceMember()
        => InlineFunctionCase.InDirectory("refuse/inline-all-of-interface-member")
            .InliningAll()
            .ExpectRefusal("dynamic-dispatch")
            .RunAsync();

    // Reflection needs the method.
    [Fact]
    [Spec(".NET API System.Type.GetMethod")]
    public Task InlineAllWithNameInReflection()
        => InlineFunctionCase.InDirectory("refuse/inline-all-with-name-in-reflection")
            .InliningAll()
            .ExpectRefusal("string-names-symbol")
            .RunAsync();

    // One of the calls can't be inlined, so the method stays, and all calls.
    [Fact]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task InlineAllWithCallInLoopCondition()
        => InlineFunctionCase.InDirectory("refuse/inline-all-with-call-in-loop-condition")
            .InliningAll()
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // The start of the region would go with the method, and its end would stay.
    [Fact]
    [Spec("C# spec §6.5.7 Region directives")]
    public Task InlineAllNextToDirective()
        => InlineFunctionCase.InDirectory("refuse/inline-all-next-to-directive")
            .InliningAll()
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The program starts at the method.
    [Fact]
    [Spec("C# spec §7.1 Application startup")]
    public Task InlineAllOfMain()
        => InlineFunctionCase.InDirectory("refuse/inline-all-of-main")
            .InliningAll()
            .ExpectRefusal("would-introduce-errors")
            .RunAsync();
}

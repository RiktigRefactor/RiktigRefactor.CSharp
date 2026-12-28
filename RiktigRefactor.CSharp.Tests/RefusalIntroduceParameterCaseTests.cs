using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalIntroduceParameterCaseTests
{
    // The function does not always evaluate the expression, and the caller would.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluatedInABranch()
        => IntroduceParameterCase.InDirectory("refuse/evaluated-in-a-branch")
            .ExpectRefusal(RefusalCodes.EvaluationOrder)
            .NaiveShouldFail()
            .RunAsync();

    // Each round evaluates the expression again.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluatedInALoop()
        => IntroduceParameterCase.InDirectory("refuse/evaluated-in-a-loop")
            .ExpectRefusal(RefusalCodes.EvaluationOrder)
            .NaiveShouldFail()
            .RunAsync();

    // A statement before it changes what the expression reads.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task AfterAnotherEffect()
        => IntroduceParameterCase.InDirectory("refuse/after-another-effect")
            .ExpectRefusal(RefusalCodes.EvaluationOrder)
            .NaiveShouldFail()
            .RunAsync();

    // The statement calls something before it evaluates the expression.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task AfterACallInTheStatement()
        => IntroduceParameterCase.InDirectory("refuse/after-a-call-in-the-statement")
            .ExpectRefusal(RefusalCodes.EvaluationOrder)
            .NaiveShouldFail()
            .RunAsync();

    // `&&` does not always evaluate its right side.
    [Fact]
    [Spec("C# spec §12.16 Conditional logical operators")]
    public Task NotAlwaysEvaluated()
        => IntroduceParameterCase.InDirectory("refuse/not-always-evaluated")
            .ExpectRefusal(RefusalCodes.EvaluationOrder)
            .NaiveShouldFail()
            .RunAsync();

    // The body of an async method that throws puts the exception in the task, and the caller would throw it.
    [Fact]
    [Spec("C# spec §15.14.2 Evaluation of a task-returning async function")]
    public Task Async()
        => IntroduceParameterCase.InDirectory("refuse/async")
            .ExpectRefusal(RefusalCodes.EvaluationOrder)
            .NaiveShouldFail()
            .RunAsync();

    // The expression reads a parameter, and the call passes something that would run twice.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task ArgumentWithAnEffect()
        => IntroduceParameterCase.InDirectory("refuse/argument-with-an-effect")
            .ExpectRefusal(RefusalCodes.ArgumentNotRepeatable)
            .RunAsync();

    // Another argument assigns the variable after it was passed.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task ArgumentThatAnotherChanges()
        => IntroduceParameterCase.InDirectory("refuse/argument-that-another-changes")
            .ExpectRefusal(RefusalCodes.ArgumentNotRepeatable)
            .NaiveShouldFail()
            .RunAsync();

    // The call converts an `int` to the `long` of the parameter, and the multiplication of two `int` overflows.
    [Fact]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task ArgumentThatIsConverted()
        => IntroduceParameterCase.InDirectory("refuse/argument-that-is-converted")
            .ExpectRefusal(RefusalCodes.ArgumentNotRepeatable)
            .NaiveShouldFail()
            .RunAsync();

    // The call would change the variable of the caller, and not the copy that the function gets.
    [Fact]
    [Spec("C# spec §16.4.4 Assignment")]
    public Task StructParameter()
        => IntroduceParameterCase.InDirectory("refuse/struct-parameter")
            .ExpectRefusal(RefusalCodes.SelectionIsVariable)
            .NaiveShouldFail()
            .RunAsync();

    // A local of the function does not exist at the calls, where a field has its name.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task ReadsALocal()
        => IntroduceParameterCase.InDirectory("refuse/reads-a-local")
            .ExpectRefusal(RefusalCodes.UsesLocalDeclaration)
            .NaiveShouldFail()
            .RunAsync();

    // A local of the caller hides the field that the expression names.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task NameMeansSomethingElseAtACall()
        => IntroduceParameterCase.InDirectory("refuse/name-means-something-else-at-a-call")
            .ExpectRefusal(RefusalCodes.BindingWouldChange)
            .NaiveShouldFail()
            .RunAsync();

    // The expression reads a field of the object that the function is called on, which is not the object of the caller.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    public Task OnAnotherObject()
        => IntroduceParameterCase.InDirectory("refuse/on-another-object")
            .ExpectRefusal(RefusalCodes.ReceiverNotVariable)
            .NaiveShouldFail()
            .RunAsync();

    // The call throws before the body runs, and the caller would run the expression first.
    [Fact]
    [Spec("C# spec §12.8.10.1 General")]
    public Task ReceiverMayBeNull()
        => IntroduceParameterCase.InDirectory("refuse/receiver-may-be-null")
            .ExpectRefusal(RefusalCodes.ReceiverMayBeNull)
            .NaiveShouldFail()
            .RunAsync();

    // The call starts the type of the function, and the caller would evaluate the expression before that.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    public Task StaticConstructor()
        => IntroduceParameterCase.InDirectory("refuse/static-constructor")
            .ExpectRefusal(RefusalCodes.InitializationOrder)
            .NaiveShouldFail()
            .RunAsync();

    // The call is in a `checked` block, which does not cover the body of the function.
    [Fact]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task CheckedCall()
        => IntroduceParameterCase.InDirectory("refuse/checked-call")
            .ExpectRefusal(RefusalCodes.ArithmeticContext)
            .NaiveShouldFail()
            .RunAsync();

    // The call evaluates the optional argument after the new one, and it changes what the expression reads.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task OptionalArgumentAfterIt()
        => IntroduceParameterCase.InDirectory("refuse/optional-argument-after-it")
            .ExpectRefusal(RefusalCodes.EvaluationOrder)
            .RunAsync();

    // The compiler passes the name of the function, which would be the name of the caller.
    [Fact]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerName()
        => IntroduceParameterCase.InDirectory("refuse/caller-name")
            .ExpectRefusal(RefusalCodes.MethodIdentityObservable)
            .NaiveShouldFail()
            .RunAsync();

    // The expression tells which method runs it.
    [Fact]
    [Spec("C# spec §15.6 Methods")]
    public Task CurrentMethod()
        => IntroduceParameterCase.InDirectory("refuse/current-method")
            .ExpectRefusal(RefusalCodes.MethodIdentityObservable)
            .NaiveShouldFail()
            .RunAsync();

    // A lambda that captures nothing is one delegate for all calls, and one that captures the parameter is a new one for each.
    [Fact]
    [Spec("C# spec §12.19.6 Evaluation of anonymous function expressions")]
    public Task InALambda()
        => IntroduceParameterCase.InDirectory("refuse/in-a-lambda")
            .ExpectRefusal(RefusalCodes.CapturedVariable)
            .NaiveShouldFail()
            .RunAsync();

    // The method is used as a delegate, whose calls pass no tax.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodGroup()
        => IntroduceParameterCase.InDirectory("refuse/method-group")
            .ExpectRefusal(RefusalCodes.MethodGroupReference)
            .NaiveShouldFail()
            .RunAsync();

    // An override would have to change too.
    [Fact]
    [Spec("C# spec §15.6.4 Virtual methods")]
    public Task Virtual()
        => IntroduceParameterCase.InDirectory("refuse/virtual")
            .ExpectRefusal(RefusalCodes.DynamicDispatch)
            .NaiveShouldFail()
            .RunAsync();

    // A class that implements an interface with this method no longer would, and the default implementation would run.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task ImplementsInterface()
        => IntroduceParameterCase.InDirectory("refuse/implements-interface")
            .ExpectRefusal(RefusalCodes.DynamicDispatch)
            .NaiveShouldFail()
            .RunAsync();

    // With the new argument, the call would choose another overload.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OtherOverload()
        => IntroduceParameterCase.InDirectory("refuse/other-overload")
            .ExpectRefusal(RefusalCodes.BindingWouldChange)
            .NaiveShouldFail()
            .RunAsync();

    // A call that chose another overload would find the function with its new optional parameter.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task DefaultValueChangesAnOverload()
        => IntroduceParameterCase.InDirectory("refuse/default-value-changes-an-overload")
            .UsingADefaultValue()
            .ExpectRefusal(RefusalCodes.BindingWouldChange)
            .RunAsync();

    // Only a literal can be the default value.
    [Fact]
    [Spec("C# spec §15.6.2.1 General")]
    public Task DefaultValueThatIsNoLiteral()
        => IntroduceParameterCase.InDirectory("refuse/default-value-that-is-no-literal")
            .UsingADefaultValue()
            .ExpectRefusal(RefusalCodes.ArgumentNotLiteral)
            .RunAsync();

    // The function reads a field with the new name, which the parameter would hide.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task NameThatTheFunctionUses()
        => IntroduceParameterCase.InDirectory("refuse/name-that-the-function-uses")
            .ExpectRefusal(RefusalCodes.BindingWouldChange)
            .NaiveShouldFail()
            .RunAsync();

    // A pattern takes a constant only.
    [Fact]
    [Spec("C# spec §11.2.3 Constant pattern")]
    public Task Pattern()
        => IntroduceParameterCase.InDirectory("refuse/pattern")
            .ExpectRefusal(RefusalCodes.InvalidSelection)
            .RunAsync();

    // A constant `int` converts to `byte` in a dynamic call, and a variable does not.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task NumberInADynamicOperation()
        => IntroduceParameterCase.InDirectory("refuse/number-in-a-dynamic-operation")
            .ExpectRefusal(RefusalCodes.BindingWouldChange)
            .NaiveShouldFail()
            .RunAsync();

    // A property has no parameters.
    [Fact]
    [Spec("C# spec §15.7 Properties")]
    public Task Property()
        => IntroduceParameterCase.InDirectory("refuse/property")
            .ExpectRefusal(RefusalCodes.UnsupportedFunction)
            .RunAsync();

    // A constructor can be called without its name, and by reflection.
    [Fact]
    [Spec("C# spec §15.11 Instance constructors")]
    public Task Constructor()
        => IntroduceParameterCase.InDirectory("refuse/constructor")
            .ExpectRefusal(RefusalCodes.UnsupportedFunction)
            .RunAsync();

    // A type parameter of the function means nothing at the calls.
    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task GenericTypeParameter()
        => IntroduceParameterCase.InDirectory("refuse/generic-type-parameter")
            .ExpectRefusal(RefusalCodes.UsesLocalDeclaration)
            .RunAsync();

    // The call is where the member that the expression names can't be used.
    [Fact]
    [Spec("C# spec §7.5 Member access")]
    public Task PrivateMember()
        => IntroduceParameterCase.InDirectory("refuse/private-member")
            .ExpectRefusal(RefusalCodes.WouldIntroduceErrors)
            .RunAsync();

    // The method returns a reference to the field, and a parameter would hold a copy.
    [Fact]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    public Task ReferenceToAField()
        => IntroduceParameterCase.InDirectory("refuse/reference-to-a-field")
            .ExpectRefusal(RefusalCodes.InvalidSelection)
            .RunAsync();

    // A `readonly` method calls the function on a copy of the struct, and the caller would count in another copy.
    [Fact]
    [Spec("C# spec §16.4.4 Assignment")]
    public Task CopyOfAStruct()
        => IntroduceParameterCase.InDirectory("refuse/copy-of-a-struct")
            .ExpectRefusal(RefusalCodes.StructThis)
            .NaiveShouldFail()
            .RunAsync();

    // The call starts the type of the function, whose static constructor sets what the expression reads.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    public Task StaticConstructorChangesWhatItReads()
        => IntroduceParameterCase.InDirectory("refuse/static-constructor-changes-what-it-reads")
            .ExpectRefusal(RefusalCodes.InitializationOrder)
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes the text of the expression to a method.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task TextOfTheExpression()
        => IntroduceParameterCase.InDirectory("refuse/text-of-the-expression")
            .ExpectRefusal(RefusalCodes.CallerInfo)
            .NaiveShouldFail()
            .RunAsync();

    // The constant overflows, which only the `unchecked` around it allows.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task UncheckedConstant()
        => IntroduceParameterCase.InDirectory("refuse/unchecked-constant")
            .ExpectRefusal(RefusalCodes.WouldIntroduceErrors)
            .RunAsync();

    // Another configuration gives the constant another type.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task TypeInAnotherConfiguration()
        => IntroduceParameterCase.InDirectory("refuse/type-in-another-configuration")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // Reflection finds the method by its name, and passes one argument.
    [Fact]
    [Spec("C# spec §15.6 Methods")]
    public Task NameInReflection()
        => IntroduceParameterCase.InDirectory("refuse/name-in-reflection")
            .ExpectRefusal(RefusalCodes.StringNamesSymbol)
            .NaiveShouldFail()
            .RunAsync();

    // A dynamic call looks the method up when it runs, and passes no tax.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicCall()
        => IntroduceParameterCase.InDirectory("refuse/dynamic-call")
            .ExpectRefusal(RefusalCodes.DynamicAccessPossible)
            .NaiveShouldFail()
            .RunAsync();

    // A collection initializer calls `Add` without a call in the code.
    [Fact]
    [Spec("C# spec §12.8.17.4 Collection initializers")]
    public Task FoundByTheCompiler()
        => IntroduceParameterCase.InDirectory("refuse/found-by-the-compiler")
            .ExpectRefusal(RefusalCodes.ImplicitReference)
            .RunAsync();

    // Code of the program can look for the attribute, and call the method.
    [Fact]
    [Spec("C# spec §23.2 Attribute classes")]
    public Task AttributeOfTheProgram()
        => IntroduceParameterCase.InDirectory("refuse/attribute-of-the-program")
            .ExpectRefusal(RefusalCodes.UnsupportedAttributeOrModifier)
            .NaiveShouldFail()
            .RunAsync();

    // A keyword is no name.
    [Fact]
    [Spec("C# spec §6.4.4 Keywords")]
    public Task NewNameIsKeyword()
        => IntroduceParameterCase.InDirectory("refuse/new-name-is-keyword")
            .Named("class")
            .ExpectRefusal(RefusalCodes.InvalidIdentifier)
            .NaiveShouldFail()
            .RunAsync();

    // An operation with the parameter would choose its operator when it runs.
    [Fact]
    [Spec("C# spec §8.7 The dynamic type")]
    public Task DynamicValue()
        => IntroduceParameterCase.InDirectory("refuse/dynamic-value")
            .ExpectRefusal(RefusalCodes.TargetTypedExpression)
            .RunAsync();

    // Another configuration has other code in the function.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task OtherConfiguration()
        => IntroduceParameterCase.InDirectory("refuse/other-configuration")
            .ExpectRefusal(RefusalCodes.PreprocessorRegion)
            .RunAsync();

    // The `params` parameter comes last, and an optional one after it is no C#.
    [Fact]
    [Spec("C# spec §15.6.2.4 Parameter arrays")]
    public Task DefaultValueBeforeParams()
        => IntroduceParameterCase.InDirectory("refuse/default-value-before-params")
            .UsingADefaultValue()
            .ExpectRefusal(RefusalCodes.UnsupportedFunction)
            .RunAsync();

    // What `default` means depends on where it is.
    [Fact]
    [Spec("C# spec §12.8.21 Default value expressions")]
    public Task DefaultExpression()
        => IntroduceParameterCase.InDirectory("refuse/default-expression")
            .ExpectRefusal(RefusalCodes.TargetTypedExpression)
            .RunAsync();

    // With its sign, the number is an `int`, and without it, it is not.
    [Fact]
    [Spec("C# spec §6.4.5.3 Integer literals")]
    public Task LowestNumberWithoutItsSign()
        => IntroduceParameterCase.InDirectory("refuse/lowest-number-without-its-sign")
            .ExpectRefusal(RefusalCodes.BindingWouldChange)
            .NaiveShouldFail()
            .RunAsync();

    // Only a constant is moved out of a body that is an expression.
    [Fact]
    [Spec("C# spec §15.6.11 Method body")]
    public Task ExpressionBody()
        => IntroduceParameterCase.InDirectory("refuse/expression-body")
            .ExpectRefusal(RefusalCodes.UnsupportedBody)
            .RunAsync();

    // The arithmetic would no longer be `unchecked` where the project checks it.
    [Fact]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task InsideCheckedExpression()
        => IntroduceParameterCase.InDirectory("refuse/inside-checked-expression")
            .ExpectRefusal(RefusalCodes.ArithmeticContext)
            .RunAsync();

    // An array is not among what is known to do the same at the calls.
    [Fact]
    [Spec("C# spec §12.8.17.4 Array creation expressions")]
    public Task Array()
        => IntroduceParameterCase.InDirectory("refuse/array")
            .ExpectRefusal(RefusalCodes.UnsupportedConstruct)
            .RunAsync();

    // Only the name of a member is no expression that the compiler evaluates.
    [Fact]
    [Spec("C# spec §12.8.7 Member access")]
    public Task NameOfMemberAlone()
        => IntroduceParameterCase.InDirectory("refuse/name-of-member-alone")
            .ExpectRefusal(RefusalCodes.UnsupportedConstruct)
            .NaiveShouldFail()
            .RunAsync();

    // The compiler leaves out the call with its argument, and the caller would evaluate it.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ArgumentOfACallThatIsLeftOut()
        => IntroduceParameterCase.InDirectory("refuse/argument-of-a-call-that-is-left-out")
            .ExpectRefusal(RefusalCodes.ConditionalCall)
            .NaiveShouldFail()
            .RunAsync();

    // With the new parameter, the method has the signature of a member of the interface, whose own body would no longer run.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task BecomesImplementationOfInterface()
        => IntroduceParameterCase.InDirectory("refuse/becomes-implementation-of-interface")
            .ExpectRefusal(RefusalCodes.BindingWouldChange)
            .NaiveShouldFail()
            .RunAsync();

    // A tool wrote the caller, and would write it again.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task GeneratedCaller()
        => IntroduceParameterCase.InDirectory("refuse/generated-caller")
            .ExpectRefusal(RefusalCodes.GeneratedCode)
            .RunAsync();

    // Compiled `async` methods call `Create` on the builder, which the compiler checks only when it writes the assembly.
    [Fact]
    [Spec("C# feature: async method builders")]
    public Task AsyncMethodBuilder()
        => IntroduceParameterCase.InDirectory("refuse/async-method-builder")
            .ExpectRefusal(RefusalCodes.WouldIntroduceErrors)
            .RunAsync();

    // Another project can have other options, such as whether arithmetic is checked.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task CallInAnotherProject()
        => IntroduceParameterCase.InDirectory("refuse/call-in-another-project")
            .InProjects(new Dictionary<string, IReadOnlyList<string>> { ["Shop"] = [], ["App"] = ["Shop"] })
            .ExpectRefusal(RefusalCodes.UnsupportedConstruct)
            .RunAsync();
}

using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class InlineFunctionCaseTests
{
    // The `!` after the returned call has no meaning of its own for the compiler.
    [Fact]
    [Spec("C# spec §12.8.9 Null-forgiving expressions")]
    public Task ReturnsSuppressedWarning()
        => InlineFunctionCase.InDirectory("success/returns-suppressed-warning")
            .RunAsync();

    // The specification's example: each argument becomes a local named after its parameter, and the product is parenthesized because the call is an operand of `*`.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task AreaExample()
        => InlineFunctionCase.InDirectory("success/area-example")
            .RunAsync();

    // The trace shows the arguments still run once each in written order, though the expression uses the parameters in the opposite order.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrder()
        => InlineFunctionCase.InDirectory("success/evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The argument has a side effect and the parameter is used twice, so substituting the text would run it twice.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task ParameterUsedTwice()
        => InlineFunctionCase.InDirectory("success/parameter-used-twice")
            .NaiveShouldFail()
            .RunAsync();

    // The parameter is never used, but the argument's side effect must still happen.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task ParameterUnused()
        => InlineFunctionCase.InDirectory("success/parameter-unused")
            .NaiveShouldFail()
            .RunAsync();

    // The local has the parameter's declared type, so the int argument is converted to long before the multiplication.
    [Fact]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    public Task ArgumentConvertedToParameterType()
        => InlineFunctionCase.InDirectory("success/argument-converted-to-parameter-type")
            .NaiveShouldFail()
            .RunAsync();

    // An expression-bodied method of another class, called through its type name, and a parenthesized sum inside a product.
    [Fact]
    [Spec("C# spec §15.6.1 Method declarations (expression bodies)")]
    [Spec("C# spec §12.8.7.2 Identical simple names and type names")]
    public Task ExpressionBodyInOtherClass()
        => InlineFunctionCase.InDirectory("success/expression-body-in-other-class")
            .RunAsync();

    // The condition of an if is always evaluated, so the locals go before the if.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task IfCondition()
        => InlineFunctionCase.InDirectory("success/if-condition")
            .RunAsync();

    // The call is a whole initializer, so the returned sum needs no parentheses.
    [Fact]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task NoParenthesesNeeded()
        => InlineFunctionCase.InDirectory("success/no-parentheses-needed")
            .RunAsync();

    // The returned sum is an operand of a multiplication, so it gets parentheses.
    [Fact]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task PrecedenceParentheses()
        => InlineFunctionCase.InDirectory("success/precedence-parentheses")
            .RunAsync();

    // The method is declared in another file of the same project.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task MultipleFiles()
        => InlineFunctionCase.InDirectory("success/multiple-files")
            .RunAsync();

    // The cursor is on an argument, not on the name of a call.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task NoSymbol()
        => InlineFunctionCase.InDirectory("refuse/no-symbol")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // The method is an instance method, so its body depends on the receiver.
    [Fact]
    [Spec("C# spec §15.6.1 Method declarations")]
    public Task InstanceMethod()
        => InlineFunctionCase.InDirectory("refuse/not-static-method-instance")
            .ExpectRefusal("not-static-method")
            .RunAsync();

    // A generic method's type parameters would need to be replaced.
    [Fact]
    [Spec("C# spec §15.6.3 Generic methods")]
    public Task GenericMethod()
        => InlineFunctionCase.InDirectory("refuse/not-static-method-generic")
            .ExpectRefusal("not-static-method")
            .RunAsync();

    // An extension method is called with its first argument as the receiver.
    [Fact]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task ExtensionMethod()
        => InlineFunctionCase.InDirectory("refuse/not-static-method-extension")
            .ExpectRefusal("not-static-method")
            .RunAsync();

    // An attribute on the method could change what a call means.
    [Fact]
    [Spec("C# spec §22.3 Attribute specification")]
    public Task AttributedMethod()
        => InlineFunctionCase.InDirectory("refuse/not-static-method-attribute")
            .ExpectRefusal("not-static-method")
            .RunAsync();

    // A ref parameter is an alias of the argument, not a copy.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task RefParameter()
        => InlineFunctionCase.InDirectory("refuse/not-ordinary-parameter-ref")
            .ExpectRefusal("not-ordinary-parameter")
            .RunAsync();

    // An optional parameter may be left to its default.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task OptionalParameter()
        => InlineFunctionCase.InDirectory("refuse/not-ordinary-parameter-optional")
            .ExpectRefusal("not-ordinary-parameter")
            .RunAsync();

    // A lambda in the expression would capture the caller's variables instead of the parameter.
    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task LambdaInExpression()
        => InlineFunctionCase.InDirectory("refuse/unsupported-construct-lambda")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // A checked expression in the method's body.
    [Fact]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task CheckedInExpression()
        => InlineFunctionCase.InDirectory("refuse/unsupported-construct-checked")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // The method is in another project, whose compiler options may differ.
    [Fact]
    [Spec("C# spec §8.1 Compilation units (project boundaries)")]
    public Task AnotherProject()
        => InlineFunctionCase.InDirectory("refuse/another-project")
            .InProjects(new Dictionary<string, IReadOnlyList<string>> { ["Lib"] = [], ["App"] = ["Lib"] })
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // GetCurrentMethod would name the caller after inlining.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task MethodIdentityObservable()
        => InlineFunctionCase.InDirectory("refuse/method-identity-observable")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The int division is converted to double by the return, so the inlined expression would be an int division.
    [Fact]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task TargetTypedExpression()
        => InlineFunctionCase.InDirectory("refuse/target-typed-expression")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // The call is in a checked block, where the expression's overflow behavior would change.
    [Fact]
    [Spec("C# spec §13.12 The checked and unchecked statements")]
    public Task InCheckedStatement()
        => InlineFunctionCase.InDirectory("refuse/expression-tree-or-query-checked")
            .ExpectRefusal("arithmetic-context")
            .RunAsync();

    // The call is in an expression tree, which can't hold locals.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task InExpressionTree()
        => InlineFunctionCase.InDirectory("refuse/expression-tree-or-query-expression-tree")
            .ExpectRefusal("expression-tree-or-query")
            .RunAsync();

    // Without a static constructor, only an access to a static field initializes a type, so the call does not.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task StaticInitializerInMethodType()
        => InlineFunctionCase.InDirectory("success/static-initializer-in-method-type")
            .RunAsync();

    // The call is what starts the type's initialization, which logs.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    public Task InitializationOrder()
        => InlineFunctionCase.InDirectory("refuse/initialization-order")
            .ExpectRefusal("initialization-order")
            .NaiveShouldFail()
            .RunAsync();

    // The caller already has a local named width, so the new local would collide.
    [Fact]
    [Spec("C# spec §7.7.1 General (declaration spaces)")]
    public Task NameCollision()
        => InlineFunctionCase.InDirectory("refuse/name-collision")
            .ExpectRefusal("name-collision")
            .ExpectSuggestion("--new-local-name")
            .RunAsync();

    // Margin names the callee's constant, but at the call it would name the caller's own constant.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task BindingWouldChange()
        => InlineFunctionCase.InDirectory("refuse/binding-would-change")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The expression uses a private member that the caller can't reach.
    [Fact]
    [Spec("C# spec §7.5 Member access")]
    public Task Inaccessible()
        => InlineFunctionCase.InDirectory("refuse/inaccessible")
            .ExpectRefusal("inaccessible")
            .NaiveShouldFail()
            .RunAsync();

    // The call is not always evaluated, so its locals can't go before the statement.
    [Fact]
    [Spec("C# spec §12.14.5 Conditional logical operators")]
    public Task ShortCircuit()
        => InlineFunctionCase.InDirectory("refuse/evaluation-order-short-circuit")
            .ExpectRefusal("evaluation-order")
            .RunAsync();

    // Next() changes Counter before the argument reads it.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task EarlierOperandWithEffect()
        => InlineFunctionCase.InDirectory("refuse/evaluation-order-earlier-operand-with-effect")
            .ExpectRefusal("evaluation-order")
            .RunAsync();

    // A while condition is evaluated again on every iteration.
    [Fact]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task WhileCondition()
        => InlineFunctionCase.InDirectory("refuse/invalid-selection-while-condition")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // A field initializer has no statement to put the locals before.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task FieldInitializer()
        => InlineFunctionCase.InDirectory("refuse/invalid-selection-field-initializer")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // With DEBUG, `Numbers.Big` returns an int, which `Wide` converts to long; inlined, `wide` would be an int.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalTypeElsewhere()
        => InlineFunctionCase.InDirectory("refuse/conditional-type-elsewhere")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The comment before the argument has no place, so it is dropped, with a warning.
    [Fact]
    [Spec("C# spec §6.4.4 Comments")]
    public Task CommentInCall()
        => InlineFunctionCase.InDirectory("success/comment-in-call")
            .RunAsync();

    // The method locks its type while it runs; the caller does not.
    [Fact]
    [Spec("C# spec §13.13 The lock statement")]
    public Task Synchronized()
        => InlineFunctionCase.InDirectory("refuse/synchronized")
            .ExpectRefusal("not-static-method")
            .NaiveShouldFail()
            .RunAsync();

    // The argument of a conditional method is not evaluated where the symbol is not defined.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallArgument()
        => InlineFunctionCase.InDirectory("refuse/conditional-call-argument")
            .ExpectRefusal("conditional-call")
            .RunAsync();

    // The handler says that it does not want the holes, so the argument of the call in one is never evaluated.
    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task EvaluationOrderInterpolatedStringHandler()
        => InlineFunctionCase.InDirectory("refuse/evaluation-order-interpolated-string-handler")
            .ExpectRefusal("evaluation-order")
            .RunAsync();

    // The method returns a copy of the struct in the field, which the member then changes.
    [Fact]
    [Spec("C# spec §16.4.4 Assignment")]
    public Task StructMutationPossible()
        => InlineFunctionCase.InDirectory("refuse/struct-mutation-possible")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The parameter would refer to the field, which the method changes, instead of the returned value.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task FieldPassedByIn()
        => InlineFunctionCase.InDirectory("refuse/field-passed-by-in")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The constant 5 converts to a byte, and the result of the call does not, so another constructor would be chosen.
    [Fact]
    [Spec("C# spec §10.2.11 Implicit constant expression conversions")]
    public Task ConstantConvertsToByte()
        => InlineFunctionCase.InDirectory("refuse/constant-converts-to-byte")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime would convert the constant 5 to a byte, but not the result of the call.
    [Fact]
    [Spec("C# spec §10.2.11 Implicit constant expression conversions")]
    public Task ConstantInDynamicCall()
        => InlineFunctionCase.InDirectory("refuse/constant-in-dynamic-call")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The call in the returned expression gets the name of the method around it.
    [Fact]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    public Task CallerInfoInReturnedExpression()
        => InlineFunctionCase.InDirectory("refuse/caller-info-in-returned-expression")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The variables for the arguments would need a line of their own.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task UnsupportedConstructSharesLine()
        => InlineFunctionCase.InDirectory("refuse/unsupported-construct-shares-line")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // Named arguments are evaluated in the order in which they are written, and so are the new variables.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task NamedArgumentsInAnotherOrder()
        => InlineFunctionCase.InDirectory("success/named-arguments-in-another-order")
            .RunAsync();

    // The object initializer waits for the task that the call completes, and only then writes the property.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task EvaluationOrderInitializerThatWaits()
        => InlineFunctionCase.InDirectory("refuse/evaluation-order-initializer-that-waits")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.4.4 Keywords")]
    public Task NewNameIsKeyword()
        => InlineFunctionCase.InDirectory("refuse/new-name-is-keyword")
            .WithNewName("size", "class")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // Another configuration has other code after the call.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task CallerInOtherConfiguration()
        => InlineFunctionCase.InDirectory("refuse/caller-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // With DEBUG, `Numbers.Big` returns an int, which `Wide` converts to long; the directive is in a file that has neither the call nor the method.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task TypeInOtherConfigurationOfAnotherFile()
        => InlineFunctionCase.InDirectory("refuse/type-in-other-configuration-of-another-file")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The query is refused as a whole, whatever else is around the call.
    [Fact]
    [Spec("C# spec §12.23 Query expressions")]
    public Task CallAfterAndInQuery()
        => InlineFunctionCase.InDirectory("refuse/call-after-and-in-query")
            .ExpectRefusal("expression-tree-or-query")
            .RunAsync();

    // The function changes the caller's `x` through a pointer that `: base(...)` keeps, so it can't use `x` in place of its parameter of that name.
    [Fact]
    [Spec("C# spec §15.11.2 Constructor initializers")]
    public Task AddressTakenInConstructorInitializer()
        => InlineFunctionCase.InDirectory("refuse/address-taken-in-constructor-initializer")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();
}

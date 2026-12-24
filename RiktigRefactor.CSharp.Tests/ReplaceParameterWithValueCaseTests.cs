using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class ReplaceParameterWithValueCaseTests
{
    // The body assigns the parameter, so the value becomes a local with the parameter's name and type, not a substitution; the specification's example.
    [Fact]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    [Spec("C# spec §12.21.4 Compound assignment")]
    public Task ReassignedParameter()
        => ReplaceParameterWithValueCase.InDirectory("basic/reassigned-parameter")
            .RunAsync();

    // The cursor on a use of the parameter in the body finds the same parameter.
    [Fact]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task CursorOnUse()
        => ReplaceParameterWithValueCase.InDirectory("basic/cursor-on-use")
            .RunAsync();

    // Other arguments written with names keep them, and the removed argument, written after them by position, goes with its comma.
    [Fact]
    [Spec("C# spec §12.6.2 Argument lists")]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    public Task NamedArguments()
        => ReplaceParameterWithValueCase.InDirectory("basic/named-arguments")
            .RunAsync();

    // Calls in other files are rewritten, and the local goes in the declaration's file.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task MultipleFiles()
        => ReplaceParameterWithValueCase.InDirectory("basic/multiple-files")
            .RunAsync();

    // A local function's parameter, with a call nested in another call's argument.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunction()
        => ReplaceParameterWithValueCase.InDirectory("basic/local-function")
            .RunAsync();

    // The recursive call, inside the body, loses its argument too.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task Recursive()
        => ReplaceParameterWithValueCase.InDirectory("basic/recursive")
            .RunAsync();

    // The trace shows the other arguments still run in the same order, and the body runs after them.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrder()
        => ReplaceParameterWithValueCase.InDirectory("basic/evaluation-order")
            .RunAsync();

    // A signed number is a literal, and the local has the parameter's type, so the int converts to long as before.
    [Fact]
    [Spec("C# spec §12.9.4 Unary minus operator")]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task NegativeNumberAndConversion()
        => ReplaceParameterWithValueCase.InDirectory("basic/negative-number-and-conversion")
            .RunAsync();

    // A body written on one line gets the local on the same line.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task OneLineBody()
        => ReplaceParameterWithValueCase.InDirectory("basic/one-line-body")
            .RunAsync();

    // A closure captures the new local the way it captured the parameter, one per call.
    [Fact]
    [Spec("C# spec §12.19 Anonymous function expressions")]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    public Task CapturedByLambda()
        => ReplaceParameterWithValueCase.InDirectory("basic/captured-by-lambda")
            .RunAsync();

    // The null literal; the local has the nullable string type.
    [Fact]
    [Spec("C# spec §12.8.1 Literals")]
    public Task NullLiteral()
        => ReplaceParameterWithValueCase.InDirectory("basic/null-literal")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task NotAParameter()
        => ReplaceParameterWithValueCase.InDirectory("refuse/not-a-parameter")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // The caller reads the value through the reference.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task RefParameter()
        => ReplaceParameterWithValueCase.InDirectory("refuse/ref-parameter")
            .ExpectRefusal("not-ordinary-parameter")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task OptionalParameter()
        => ReplaceParameterWithValueCase.InDirectory("refuse/optional-parameter")
            .ExpectRefusal("not-ordinary-parameter")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.2.4 Parameter arrays")]
    public Task ParamsParameter()
        => ReplaceParameterWithValueCase.InDirectory("refuse/params-parameter")
            .ExpectRefusal("not-ordinary-parameter")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.5.6 Caller-info attributes")]
    public Task CallerInfoParameter()
        => ReplaceParameterWithValueCase.InDirectory("refuse/caller-info-parameter")
            .ExpectRefusal("not-ordinary-parameter")
            .RunAsync();

    // There is no block to hold the local.
    [Fact]
    [Spec("C# spec §15.6.1 Methods")]
    public Task ExpressionBodied()
        => ReplaceParameterWithValueCase.InDirectory("refuse/expression-bodied")
            .ExpectRefusal("not-instance-method")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.9 Partial methods")]
    public Task PartialMethod()
        => ReplaceParameterWithValueCase.InDirectory("refuse/partial-method")
            .ExpectRefusal("not-instance-method")
            .RunAsync();

    // The override's calls through the base class are not found by name, and the override would keep the parameter.
    [Fact]
    [Spec("C# spec §15.6.4 Virtual methods")]
    public Task VirtualMethod()
        => ReplaceParameterWithValueCase.InDirectory("refuse/virtual-method")
            .ExpectRefusal("dynamic-dispatch")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §18.6.7 Interface mapping")]
    public Task InterfaceImplementation()
        => ReplaceParameterWithValueCase.InDirectory("refuse/interface-implementation")
            .ExpectRefusal("dynamic-dispatch")
            .NaiveShouldFail()
            .RunAsync();

    // `foreach` finds `GetEnumerator` by name, so the compiler's use of it is not a call to update.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task PatternName()
        => ReplaceParameterWithValueCase.InDirectory("refuse/pattern-name")
            .ExpectRefusal("implicit-reference")
            .RunAsync();

    // The delegate would be called with two arguments.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task MethodGroup()
        => ReplaceParameterWithValueCase.InDirectory("refuse/method-group")
            .ExpectRefusal("method-group-reference")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task NameOfReference()
        => ReplaceParameterWithValueCase.InDirectory("refuse/nameof-reference")
            .ExpectRefusal("method-group-reference")
            .RunAsync();

    // A constant is not a literal, even when it holds the same value.
    [Fact]
    [Spec("C# spec §12.8.1 Literals")]
    public Task ArgumentNotLiteral()
        => ReplaceParameterWithValueCase.InDirectory("refuse/argument-not-literal")
            .ExpectRefusal("argument-not-literal")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task ArgumentIsExpression()
        => ReplaceParameterWithValueCase.InDirectory("refuse/argument-is-expression")
            .ExpectRefusal("argument-not-literal")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task DifferentValues()
        => ReplaceParameterWithValueCase.InDirectory("refuse/different-values")
            .ExpectRefusal("arguments-differ")
            .NaiveShouldFail()
            .RunAsync();

    // `3` and `3L` are equal values of different types.
    [Fact]
    [Spec("C# spec §12.8.1 Literals")]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task DifferentTypes()
        => ReplaceParameterWithValueCase.InDirectory("refuse/different-types")
            .ExpectRefusal("arguments-differ")
            .RunAsync();

    // With no calls there is no value to move.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task NoCalls()
        => ReplaceParameterWithValueCase.InDirectory("refuse/no-calls")
            .ExpectRefusal("arguments-differ")
            .RunAsync();

    // After the change, `Show(1)` would bind to `Show(int)` instead of `Show(long)`.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task OverloadCaptured()
        => ReplaceParameterWithValueCase.InDirectory("refuse/overload-captured")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.3.3 Signatures and overloading")]
    public Task CollidingOverload()
        => ReplaceParameterWithValueCase.InDirectory("refuse/colliding-overload")
            .ExpectRefusal("would-introduce-errors")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime binds the call, so the tool can't update it.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicCall()
        => ReplaceParameterWithValueCase.InDirectory("refuse/dynamic-call")
            .ExpectRefusal("dynamic-access-possible")
            .RunAsync();

    // The comment goes away with the argument, with a warning.
    [Fact]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task CommentOnArgument()
        => ReplaceParameterWithValueCase.InDirectory("basic/comment-on-argument")
            .RunAsync();

    // A comment after the parameter stays.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task CommentOnParameter()
        => ReplaceParameterWithValueCase.InDirectory("basic/comment-on-parameter")
            .RunAsync();

    // The conversion of the argument runs before the next argument; in the body, it would run after it.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task UserDefinedConversion()
        => ReplaceParameterWithValueCase.InDirectory("refuse/user-defined-conversion")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // Without the parameter, the method would implement the interface member that has a default.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task InterfaceMemberWithDefault()
        => ReplaceParameterWithValueCase.InDirectory("refuse/interface-member-with-default")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection finds the method by its name and passes the argument that would go.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task StringNamesSymbol()
        => ReplaceParameterWithValueCase.InDirectory("refuse/string-names-symbol")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The tree has a node for the argument, which would go.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task ExpressionTreeOrQuery()
        => ReplaceParameterWithValueCase.InDirectory("refuse/expression-tree-or-query")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    // The call in the other configuration would keep its argument.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task PreprocessorRegionCall()
        => ReplaceParameterWithValueCase.InDirectory("refuse/preprocessor-region-call")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // A local variable can not have the attribute.
    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task NotOrdinaryParameterAttribute()
        => ReplaceParameterWithValueCase.InDirectory("refuse/not-ordinary-parameter-attribute")
            .ExpectRefusal("not-ordinary-parameter")
            .RunAsync();

    // The attribute makes something else call the method, as those of a test framework do.
    [Fact]
    [Spec("C# spec §23.1 General (attributes and reflection)")]
    public Task AttributeThatMayCall()
        => ReplaceParameterWithValueCase.InDirectory("refuse/attribute-that-may-call")
            .ExpectRefusal("unsupported-attribute-or-modifier")
            .NaiveShouldFail()
            .RunAsync();

    // 1.0 and 1.00 are equal, but have other text.
    [Fact]
    [Spec("C# spec §8.3.8 The Decimal type")]
    public Task ArgumentsDifferDecimalScale()
        => ReplaceParameterWithValueCase.InDirectory("refuse/arguments-differ-decimal-scale")
            .ExpectRefusal("arguments-differ")
            .NaiveShouldFail()
            .RunAsync();

    // 0.0 and -0.0 are equal, but have other text.
    [Fact]
    [Spec("C# spec §8.3.7 Floating-point types")]
    public Task ArgumentsDifferNegativeZero()
        => ReplaceParameterWithValueCase.InDirectory("refuse/arguments-differ-negative-zero")
            .ExpectRefusal("arguments-differ")
            .NaiveShouldFail()
            .RunAsync();

    // The directive between the arguments would go with the argument.
    [Fact]
    [Spec("C# spec §6.5.9 Pragma directives")]
    public Task PreprocessorRegionNextToArgument()
        => ReplaceParameterWithValueCase.InDirectory("refuse/preprocessor-region-next-to-argument")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The directive in the parameter list would go with the parameter.
    [Fact]
    [Spec("C# spec §6.5.9 Pragma directives")]
    public Task PreprocessorRegionInParameters()
        => ReplaceParameterWithValueCase.InDirectory("refuse/preprocessor-region-in-parameters")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The method has two declarations with the parameter.
    [Fact]
    [Spec("C# spec §15.6.9 Partial methods")]
    public Task NotInstanceMethodPartial()
        => ReplaceParameterWithValueCase.InDirectory("refuse/not-instance-method-partial")
            .ExpectRefusal("not-instance-method")
            .RunAsync();
}

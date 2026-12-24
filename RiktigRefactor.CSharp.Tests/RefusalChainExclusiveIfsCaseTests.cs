using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalChainExclusiveIfsCaseTests
{
    // `??=` in the body assigns the variable.
    [Fact]
    [Spec("C# spec §12.18 The null coalescing operator")]
    public Task BodyAssignsIfNull()
        => ChainExclusiveIfsCase.InDirectory("refuse/body-assigns-if-null")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The original runs both bodies.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BodyAssignsVariable()
        => ChainExclusiveIfsCase.InDirectory("refuse/body-assigns-variable")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // A deconstruction in the body assigns the variable.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.24.3 Deconstructing assignment")]
    public Task BodyDeconstructsIntoVariable()
        => ChainExclusiveIfsCase.InDirectory("refuse/body-deconstructs-into-variable")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The original runs both bodies.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task BodyIncrementsVariable()
        => ChainExclusiveIfsCase.InDirectory("refuse/body-increments-variable")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // A call in the body assigns the variable.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task BodyPassesOut()
        => ChainExclusiveIfsCase.InDirectory("refuse/body-passes-out")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // `'A'` is 65.
    [Fact]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task CharacterAndItsCode()
        => ChainExclusiveIfsCase.InDirectory("refuse/character-and-its-code")
            .ExpectRefusal("not-exclusive")
            .NaiveShouldFail()
            .RunAsync();

    // The body calls a lambda that assigns the variable.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task ClosureThatAssigns()
        => ChainExclusiveIfsCase.InDirectory("refuse/closure-that-assigns")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The compound assignment operator gets a reference to the value that is added.
    [Fact]
    [Spec("C# spec §12.21.4 Compound assignment")]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task CompoundOperatorWithInParameter()
        => ChainExclusiveIfsCase.InDirectory("refuse/compound-operator-with-in-parameter")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The conversion gets a reference to the variable, though nothing at the use says so.
    [Fact]
    [Spec("C# spec §15.10.4 Conversion operators")]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task ConversionWithInParameter()
        => ChainExclusiveIfsCase.InDirectory("refuse/conversion-with-in-parameter")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The cursor is not on the first `if`.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task CursorOnElseIf()
        => ChainExclusiveIfsCase.InDirectory("refuse/cursor-on-else-if")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // `decimal` compares with an operator of its own.
    [Fact]
    [Spec("C# spec §12.15.4 Decimal comparison operators")]
    public Task DecimalVariable()
        => ChainExclusiveIfsCase.InDirectory("refuse/decimal-variable")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // Both conditions can be true.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task DifferentVariables()
        => ChainExclusiveIfsCase.InDirectory("refuse/different-variables")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // Floating-point types are not accepted, because large integers round to the same value.
    [Fact]
    [Spec("C# spec §12.15.3 Floating-point comparison operators")]
    [Spec("C# spec §8.3.7 Floating-point types")]
    public Task DoubleVariable()
        => ChainExclusiveIfsCase.InDirectory("refuse/double-variable")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // The run-time binder chooses the operator, which logs.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task Dynamic()
        => ChainExclusiveIfsCase.InDirectory("refuse/dynamic")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // Another configuration has an `else`, which would not run any more when the first body does.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseInOtherConfiguration()
        => ChainExclusiveIfsCase.InDirectory("refuse/else-in-other-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Two members have the same value, so the original runs both bodies.
    [Fact]
    [Spec("C# spec §12.15.6 Enumeration comparison operators")]
    [Spec("C# spec §20.4 Enum members")]
    public Task EnumerationMembersWithOneValue()
        => ChainExclusiveIfsCase.InDirectory("refuse/enumeration-members-with-one-value")
            .ExpectRefusal("not-exclusive")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration, both members have the same value.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §20.4 Enum members")]
    public Task EnumerationValueDependsOnConfiguration()
        => ChainExclusiveIfsCase.InDirectory("refuse/enumeration-value-depends-on-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The body compiles and runs an expression tree that passes the variable by reference.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task ExpressionTreeThatPassesByReference()
        => ChainExclusiveIfsCase.InDirectory("refuse/expression-tree-that-passes-by-reference")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // A method of an extension block takes the variable by reference, and assigns it.
    [Fact]
    [Spec("C# feature: extension members (C# 14)")]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task ExtensionBlockWithRefReceiver()
        => ChainExclusiveIfsCase.InDirectory("refuse/extension-block-with-ref-receiver")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // An extension method takes the variable by reference, and assigns it.
    [Fact]
    [Spec("C# spec §15.6.10 Extension methods")]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task ExtensionWithRefThis()
        => ChainExclusiveIfsCase.InDirectory("refuse/extension-with-ref-this")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The body calls a method that assigns the field.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task Field()
        => ChainExclusiveIfsCase.InDirectory("refuse/field")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // The original runs the `else` for every value but the first.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task FirstHasElse()
        => ChainExclusiveIfsCase.InDirectory("refuse/first-has-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // The loop calls `GetEnumerator` with a reference to the variable.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task ForeachWithInReceiver()
        => ChainExclusiveIfsCase.InDirectory("refuse/foreach-with-in-receiver")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration, code between the statements may assign the variable.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task IfDirectiveBetween()
        => ChainExclusiveIfsCase.InDirectory("refuse/if-directive-between")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The `in` parameter is another name of a field that the body assigns.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task InParameter()
        => ChainExclusiveIfsCase.InDirectory("refuse/in-parameter")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // An `int` is compared with a `float` literal as a `float`, which rounds the variable.
    [Fact]
    [Spec("C# spec §12.15.3 Floating-point comparison operators")]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task IntComparedAsFloat()
        => ChainExclusiveIfsCase.InDirectory("refuse/int-compared-as-float")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // The body calls a local function that assigns the variable.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunctionThatAssigns()
        => ChainExclusiveIfsCase.InDirectory("refuse/local-function-that-assigns")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The value of a named constant can depend on the configuration.
    [Fact]
    [Spec("C# spec §13.6.3 Local constant declarations")]
    public Task NamedConstant()
        => ChainExclusiveIfsCase.InDirectory("refuse/named-constant")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // `object` compares references.
    [Fact]
    [Spec("C# spec §12.15.7 Reference type equality operators")]
    public Task ObjectVariable()
        => ChainExclusiveIfsCase.InDirectory("refuse/object-variable")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // The operator gets a reference to the variable.
    [Fact]
    [Spec("C# spec §15.10.3 Binary operators")]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task OperatorWithInParameter()
        => ChainExclusiveIfsCase.InDirectory("refuse/operator-with-in-parameter")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // Both conditions can be true.
    [Fact]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    public Task OtherOperator()
        => ChainExclusiveIfsCase.InDirectory("refuse/other-operator")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // The `out` parameter is another name of a field that the body assigns.
    [Fact]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task OutParameter()
        => ChainExclusiveIfsCase.InDirectory("refuse/out-parameter")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // A pointer made before the statements lets the body change the variable.
    [Fact]
    [Spec("C# spec §24.6.5 The address-of operator")]
    public Task PointerMadeBefore()
        => ChainExclusiveIfsCase.InDirectory("refuse/pointer-made-before")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern calls `Deconstruct` with a reference to the variable.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task PositionalPatternWithInReceiver()
        => ChainExclusiveIfsCase.InDirectory("refuse/positional-pattern-with-in-receiver")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler keeps the parameter in a field, which a call in the body assigns.
    [Fact]
    [Spec("C# spec §15.11.6 Primary constructors")]
    public Task PrimaryConstructorParameter()
        => ChainExclusiveIfsCase.InDirectory("refuse/primary-constructor-parameter")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler makes no copy of an element of a tuple that is matched at once.
    [Fact]
    [Spec("C# spec §11.2.6 Property pattern")]
    [Spec("C# spec §12.11 Switch expression")]
    public Task PropertyPatternInTuple()
        => ChainExclusiveIfsCase.InDirectory("refuse/property-pattern-in-tuple")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern reads an extension property whose receiver is a reference to the variable.
    [Fact]
    [Spec("C# spec §11.2.6 Property pattern")]
    public Task PropertyPatternWithRefReceiver()
        => ChainExclusiveIfsCase.InDirectory("refuse/property-pattern-with-ref-receiver")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The body runs a query whose `select` clause, which is a lambda, assigns the variable.
    [Fact]
    [Spec("C# spec §12.23 Query expressions")]
    public Task QueryThatAssigns()
        => ChainExclusiveIfsCase.InDirectory("refuse/query-that-assigns")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // A `ref` local made before the statements lets the body change the variable.
    [Fact]
    [Spec("C# spec §13.6.2.4 Explicitly typed ref local variable declarations")]
    public Task RefLocalMadeBefore()
        => ChainExclusiveIfsCase.InDirectory("refuse/ref-local-made-before")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The `ref` parameter is another name of a field that the body assigns.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task RefParameter()
        => ChainExclusiveIfsCase.InDirectory("refuse/ref-parameter")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // A call that declares the variable returns a `ref struct` that refers to it.
    [Fact]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task ReferenceKeptByOutCall()
        => ChainExclusiveIfsCase.InDirectory("refuse/reference-kept-by-out-call")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // A `#region` between the statements is a directive too.
    [Fact]
    [Spec("C# spec §6.5.7 Region directives")]
    public Task RegionBetween()
        => ChainExclusiveIfsCase.InDirectory("refuse/region-between")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The original runs both bodies.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    public Task SameConstant()
        => ChainExclusiveIfsCase.InDirectory("refuse/same-constant")
            .ExpectRefusal("not-exclusive")
            .NaiveShouldFail()
            .RunAsync();

    // An `else if` of the first statement has a constant of the second.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    public Task SameConstantInElseIf()
        => ChainExclusiveIfsCase.InDirectory("refuse/same-constant-in-else-if")
            .ExpectRefusal("not-exclusive")
            .NaiveShouldFail()
            .RunAsync();

    // The original runs the `else` after the first body too.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task SecondHasElse()
        => ChainExclusiveIfsCase.InDirectory("refuse/second-has-else")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // Another statement is between the two.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task StatementBetween()
        => ChainExclusiveIfsCase.InDirectory("refuse/statement-between")
            .ExpectRefusal("unsupported-if")
            .RunAsync();

    // `-1` is compared as a `long`, and `1` as a `uint`.
    [Fact]
    [Spec("C# spec §12.15.2 Integer comparison operators")]
    [Spec("C# spec §12.4.7 Numeric promotions")]
    public Task UintWithNegative()
        => ChainExclusiveIfsCase.InDirectory("refuse/uint-with-negative")
            .ExpectRefusal("unsupported-condition")
            .RunAsync();

    // An `else` after the first statement would belong to the `if` in its body.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task UnbracedFirstBody()
        => ChainExclusiveIfsCase.InDirectory("refuse/unbraced-first-body")
            .ExpectRefusal("unsupported-if")
            .NaiveShouldFail()
            .RunAsync();

    // The type converts to `int` with an operator that logs.
    [Fact]
    [Spec("C# spec §10.5.4 User-defined implicit conversions")]
    public Task UserDefinedConversion()
        => ChainExclusiveIfsCase.InDirectory("refuse/user-defined-conversion")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // The operator logs, and the chain would not call it for the second statement.
    [Fact]
    [Spec("C# spec §12.4.3 Operator overloading")]
    public Task UserDefinedEquality()
        => ChainExclusiveIfsCase.InDirectory("refuse/user-defined-equality")
            .ExpectRefusal("unsupported-condition")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration, a reference to the variable is made before the statements.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task VariableMentionedInLeftOutCode()
        => ChainExclusiveIfsCase.InDirectory("refuse/variable-mentioned-in-left-out-code")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The variable belongs to the method around the lambda, which another lambda assigns.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task VariableOfEnclosingFunction()
        => ChainExclusiveIfsCase.InDirectory("refuse/variable-of-enclosing-function")
            .ExpectRefusal("not-local-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern passes the variable itself as an `out` argument, and `Deconstruct` returns a span over it.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task ReferenceKeptByPositionalPattern()
        => ChainExclusiveIfsCase.InDirectory("refuse/reference-kept-by-positional-pattern")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The body assigns through the reference that the lambda returns, which unsafe code allows.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §9.7 Reference variables and returns")]
    public Task ReferenceReturnedByLambda()
        => ChainExclusiveIfsCase.InDirectory("refuse/reference-returned-by-lambda")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // The body assigns through the reference that the local function returns, which unsafe code allows.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §9.7 Reference variables and returns")]
    public Task ReferenceReturnedByLocalFunction()
        => ChainExclusiveIfsCase.InDirectory("refuse/reference-returned-by-local-function")
            .ExpectRefusal("variable-may-change")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration, the body has code that was not checked.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task IfDirectiveInFirstBody()
        => ChainExclusiveIfsCase.InDirectory("refuse/if-directive-in-first-body")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // In another configuration, the body has code that was not checked.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task IfDirectiveInSecondBody()
        => ChainExclusiveIfsCase.InDirectory("refuse/if-directive-in-second-body")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();
}

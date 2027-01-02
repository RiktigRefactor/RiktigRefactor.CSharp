using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalExtractIifeCaseTests
{
    [Fact]
    [Spec("C# spec §12.8.17.3 Anonymous object creation expressions")]
    public Task AnonymousType()
        => ExtractIifeCase.InDirectory("refuse/anonymous-type")
            .ExpectRefusal("type-not-nameable")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.15 Base access")]
    public Task BaseAccess()
        => ExtractIifeCase.InDirectory("refuse/base-access")
            .ExpectRefusal("base-access")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.10.2 The break statement")]
    public Task BreakInSelection()
        => ExtractIifeCase.InDirectory("refuse/break-in-selection")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    // Jumping back to a label in the same block runs the selection again without making a new `value`, so both lambdas share it; in the lambda each run would have its own.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task CapturedDeclarationRunAgainByGoto()
        => ExtractIifeCase.InDirectory("refuse/captured-declaration-run-again-by-goto")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The lambda stored in the list would capture the static lambda's parameter, a copy, instead of the outer `count`.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturedInsideSelection()
        => ExtractIifeCase.InDirectory("refuse/captured-inside-selection")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // `print` reads the outer `n`, which the lambda would only update when it returns, after `print` ran.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturedVariable()
        => ExtractIifeCase.InDirectory("refuse/captured-variable")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The nested lambda would capture the static lambda's parameter, a copy, and miss the later change to `factor`.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturedByEscapingLambda()
        => ExtractIifeCase.InDirectory("refuse/captured-by-escaping-lambda")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // Calling the local function reads and writes `total`, which it captures.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturingLocalFunction()
        => ExtractIifeCase.InDirectory("refuse/capturing-local-function")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §10.2.11 Implicit constant expression conversions")]
    public Task ConstantConversion()
        => ExtractIifeCase.InDirectory("refuse/constant-conversion")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task DeclaredButUnassigned()
        => ExtractIifeCase.InDirectory("refuse/declared-but-unassigned")
            .ExpectRefusal("declaration-escapes")
            .NaiveShouldFail()
            .RunAsync();

    // A lambda call inside an expression tree would become part of the tree.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task ExpressionTree()
        => ExtractIifeCase.InDirectory("refuse/expression-tree")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    // `x++` would increment the lambda's copy, and the `x` after it would read the old value.
    [Fact]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task ExpressionWritesVariable()
        => ExtractIifeCase.InDirectory("refuse/expression-writes-variable")
            .ExpectRefusal("expression-writes-variable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.5 Labeled statements")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task GotoLabel()
        => ExtractIifeCase.InDirectory("refuse/goto-label")
            .ExpectRefusal("non-local-control-flow")
            .RunAsync();

    // As a string, the lambda's result could not convert to FormattableString.
    [Fact]
    [Spec("C# spec §10.2.5 Implicit interpolated string conversions")]
    public Task InterpolatedStringTargetTyped()
        => ExtractIifeCase.InDirectory("refuse/interpolated-string-target-typed")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task LambdaTargetTyped()
        => ExtractIifeCase.InDirectory("refuse/lambda-target-typed")
            .ExpectRefusal("target-typed-expression")
            .RunAsync();

    [Fact]
    public Task PartialToken()
        => ExtractIifeCase.InDirectory("refuse/partial-token")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task PreprocessorDirective()
        => ExtractIifeCase.InDirectory("refuse/preprocessor-directive")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The lambda would copy `first` on entry and not see the write through the array.
    // `count` is shared with Bump like a field, so the lambda's copy would miss Bump's increment.
    [Fact]
    [Spec("C# spec §15.11.6 Primary constructors")]
    public Task PrimaryConstructorParameter()
        => ExtractIifeCase.InDirectory("refuse/primary-constructor-parameter")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.6.2.4 Explicitly typed ref local variable declarations")]
    public Task RefLocal()
        => ExtractIifeCase.InDirectory("refuse/ref-local")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturnInSelection()
        => ExtractIifeCase.InDirectory("refuse/return-in-selection")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    // Passing `this` of a struct copies it, so the increments would be lost.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    [Spec("C# spec §16.8 Class and struct differences")]
    public Task StructThis()
        => ExtractIifeCase.InDirectory("refuse/struct-this")
            .ExpectRefusal("struct-this")
            .NaiveShouldFail()
            .RunAsync();

    // Move would run on the copy the lambda returns.
    [Fact]
    [Spec("C# spec §12.2 Expression classifications")]
    public Task StructVariableReceiver()
        => ExtractIifeCase.InDirectory("refuse/struct-variable-receiver")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The resource would be disposed when the lambda returns, before "after" is logged.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingDeclaration()
        => ExtractIifeCase.InDirectory("refuse/using-declaration")
            .ExpectRefusal("disposal-would-move")
            .NaiveShouldFail()
            .RunAsync();

    // The lambda returns `step` only when it completes, so the exception would lose the assignment the catch block's code relies on.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task WritesLostOnException()
        => ExtractIifeCase.InDirectory("refuse/writes-lost-on-exception")
            .ExpectRefusal("writes-lost-on-exception")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes the argument's text, which would become the lambda call.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpression()
        => ExtractIifeCase.InDirectory("refuse/caller-argument-expression")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // The selected call's argument `count` would be written `@this.count`, so its text changes.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    [Spec("C# spec §12.8.14 This access")]
    public Task CallerArgumentExpressionThis()
        => ExtractIifeCase.InDirectory("refuse/caller-argument-expression-this")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // At run time a constant int converts to byte, and the int a lambda returns does not.
    [Fact]
    [Spec("C# spec §10.2.11 Implicit constant expression conversions")]
    public Task ConstantArgumentOfDynamicCall()
        => ExtractIifeCase.InDirectory("refuse/constant-argument-of-dynamic-call")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // The sum is a constant too.
    [Fact]
    [Spec("C# spec §12.26 Constant expressions")]
    public Task ConstantSumArgumentOfDynamicCall()
        => ExtractIifeCase.InDirectory("refuse/constant-sum-argument-of-dynamic-call")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler joins constant strings into one interned string, and a call's result is joined at run time into another object.
    [Fact]
    [Spec("C# spec §12.26 Constant expressions")]
    public Task ConstantStringInConstantConcatenation()
        => ExtractIifeCase.InDirectory("refuse/constant-string-in-constant-concatenation")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // A tuple literal converts each element as soon as it is evaluated, so `Read()` converts before `Count()` runs; the tuple the lambda returns would convert after both.
    [Fact]
    [Spec("C# spec §10.2.13 Implicit tuple conversions")]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task TupleLiteralConvertedToNullableTuple()
        => ExtractIifeCase.InDirectory("refuse/tuple-literal-converted-to-nullable-tuple")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // The tuple literal takes the element names of the parameter, and the tuple the lambda returns keeps its own; names change nothing at run time, but the check after the change would see them differ.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task TupleLiteralTakesParameterNames()
        => ExtractIifeCase.InDirectory("refuse/tuple-literal-takes-parameter-names")
            .ExpectRefusal("target-typed-expression")
            .RunAsync();

    // What a dynamic call binds to depends on the code around it, which the lambda would change.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicOperation()
        => ExtractIifeCase.InDirectory("refuse/dynamic-operation")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // The method changes the variable through a pointer, which the lambda's copy would not see.
    [Fact]
    [Spec("C# spec §24.6.5 The address-of operator")]
    public Task AddressStoredInField()
        => ExtractIifeCase.InDirectory("refuse/address-stored-in-field")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Unsafe.AsPointer` takes the address without an address-of operator.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.Unsafe.AsPointer")]
    public Task AddressFromUnsafeClass()
        => ExtractIifeCase.InDirectory("refuse/address-from-unsafe-class")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // Only the handler reads the assigned value, after an exception the lambda does not return from.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task WriteReadOnlyInCatch()
        => ExtractIifeCase.InDirectory("refuse/write-read-only-in-catch")
            .ExpectRefusal("writes-lost-on-exception")
            .NaiveShouldFail()
            .RunAsync();

    // In the configuration that compiles the region, the assignment would be lost.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task VariableReadInConditionalRegion()
        => ExtractIifeCase.InDirectory("refuse/variable-read-in-conditional-region")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The lambda would have two parameters with the same name.
    [Fact]
    [Spec("C# spec §12.22.2 Anonymous function signatures")]
    public Task VariableNamedThis()
        => ExtractIifeCase.InDirectory("refuse/variable-named-this")
            .ExpectRefusal("this-not-rewritable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.22.2 Anonymous function signatures")]
    [Spec("C# spec §7.7.2.2 Hiding through nesting")]
    public Task VariableInSelectionNamedThis()
        => ExtractIifeCase.InDirectory("refuse/variable-in-selection-named-this")
            .ExpectRefusal("this-not-rewritable")
            .NaiveShouldFail()
            .RunAsync();

    // As an ordinary variable it would no longer be joined with the literal at compile time.
    [Fact]
    [Spec("C# spec §13.6.3 Local constant declarations")]
    public Task ConstantLocalUsedAfter()
        => ExtractIifeCase.InDirectory("refuse/constant-local-used-after")
            .ExpectRefusal("declaration-escapes")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern calls a getter that changes the variable.
    [Fact]
    [Spec("C# spec §11.2.6 Property pattern")]
    public Task StructChangedByPropertyPattern()
        => ExtractIifeCase.InDirectory("refuse/struct-changed-by-property-pattern")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern calls a `Deconstruct` method that changes the variable.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    public Task StructChangedByPositionalPattern()
        => ExtractIifeCase.InDirectory("refuse/struct-changed-by-positional-pattern")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // `^1` calls `Length`, which changes the variable.
    [Fact]
    [Spec("C# feature: implicit index support")]
    public Task StructChangedByIndexFromEnd()
        => ExtractIifeCase.InDirectory("refuse/struct-changed-by-index-from-end")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The type argument can be a struct, whose getter changes the variable.
    [Fact]
    [Spec("C# spec §11.2.6 Property pattern")]
    public Task TypeParameterChangedByPattern()
        => ExtractIifeCase.InDirectory("refuse/type-parameter-changed-by-pattern")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Unsubscribing needs a delegate equal to the one that subscribed.
    [Fact]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task DelegateThatCapturesThis()
        => ExtractIifeCase.InDirectory("refuse/delegate-that-captures-this")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // Only a constructor calls the method on the field itself; a lambda in it calls it on a copy.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task ReadonlyStructFieldInConstructor()
        => ExtractIifeCase.InDirectory("refuse/readonly-struct-field-in-constructor")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Only a static constructor calls the method on the field itself; a lambda in it calls it on a copy.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task StaticReadonlyStructFieldInStaticConstructor()
        => ExtractIifeCase.InDirectory("refuse/static-readonly-struct-field-in-static-constructor")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The loop calls `GetEnumerator`, which changes the variable.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task StructChangedByForeach()
        => ExtractIifeCase.InDirectory("refuse/struct-changed-by-foreach")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The `ref struct` still refers to the variable that the lambda would only have a copy of.
    [Fact]
    [Spec("C# feature: ref fields")]
    public Task ReferenceKeptInRefStruct()
        => ExtractIifeCase.InDirectory("refuse/reference-kept-in-ref-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The variable is read only through another name for it.
    [Fact]
    [Spec("C# spec §13.6.2.4 Explicitly typed ref local variable declarations")]
    public Task VariableWithRefLocal()
        => ExtractIifeCase.InDirectory("refuse/variable-with-ref-local")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The caller is safe code, but the method it passes the variable to by `ref` keeps a pointer to it.
    [Fact]
    [Spec("C# spec §24.7 The fixed statement")]
    public Task AddressKeptByCallee()
        => ExtractIifeCase.InDirectory("refuse/address-kept-by-callee")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The method the variable is passed to by `ref` returns a pointer to it.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task AddressReturnedByCallee()
        => ExtractIifeCase.InDirectory("refuse/address-returned-by-callee")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // A fixed-size buffer read without an index is a pointer into the variable, with no address-of operator.
    [Fact]
    [Spec("C# spec §24.8.3 Fixed-size buffers in expressions")]
    public Task FixedSizeBufferReadAsPointer()
        => ExtractIifeCase.InDirectory("refuse/fixed-size-buffer-read-as-pointer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `fixed` pins the variable through its `GetPinnableReference`, with no address-of operator.
    [Fact]
    [Spec("C# feature: pattern-based fixed statement")]
    public Task AddressPinnedThroughGetPinnableReference()
        => ExtractIifeCase.InDirectory("refuse/address-pinned-through-get-pinnable-reference")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // A member of the struct keeps a pointer to `this`, which is the variable it is called on.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task AddressKeptByStructMember()
        => ExtractIifeCase.InDirectory("refuse/address-kept-by-struct-member")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The first read of `p.X`, before the selection, calls the getter, which keeps a pointer to `p`, and `Poke` writes through it between the reads in the selection.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task AddressKeptByStructGetter()
        => ExtractIifeCase.InDirectory("refuse/address-kept-by-struct-getter")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `number!` is the variable itself, so `ref number!` refers to it.
    [Fact]
    [Spec("C# spec §12.8.9 Null-forgiving expressions")]
    public Task AddressTakenThroughNullForgivingOperator()
        => ExtractIifeCase.InDirectory("refuse/address-taken-through-null-forgiving-operator")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `checked(number)` and `unchecked(number)` are the variable itself, also in parentheses.
    [Fact]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task AddressTakenThroughCheckedExpression()
        => ExtractIifeCase.InDirectory("refuse/address-taken-through-checked-expression")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // A user-defined operator takes the variable by `in` and keeps a pointer to it.
    [Fact]
    [Spec("C# spec §15.10 Operators")]
    public Task AddressKeptByOperator()
        => ExtractIifeCase.InDirectory("refuse/address-kept-by-operator")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The local is declared in the selection, so in the lambda it stops existing when the lambda returns, while the pointer `Unsafe.AsPointer` made is still used.
    [Fact]
    [Spec("C# spec §9.2.9 Local variables")]
    [Spec(".NET API System.Runtime.CompilerServices.Unsafe.AsPointer")]
    public Task AddressOfSelectionLocalKeptByUnsafe()
        => ExtractIifeCase.InDirectory("refuse/address-of-selection-local-kept-by-unsafe")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The local is passed by `in` without any syntax at the call, and the callee keeps a pointer to it, which outlives the lambda's frame.
    [Fact]
    [Spec("C# spec §9.2.9 Local variables")]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task AddressOfSelectionLocalKeptByCallee()
        => ExtractIifeCase.InDirectory("refuse/address-of-selection-local-kept-by-callee")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // Where the call is left out, data-flow analysis does not see its argument change `count`, so the lambda would not return it.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallWritesArgument()
        => ExtractIifeCase.InDirectory("refuse/conditional-call-writes-argument")
            .ExpectRefusal("conditional-call")
            .RunAsync();

    // The call after the selection is left out, so data-flow analysis does not see it read `count`, and the lambda would not return it.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallReadsAfter()
        => ExtractIifeCase.InDirectory("refuse/conditional-call-reads-after")
            .ExpectRefusal("conditional-call")
            .RunAsync();

    // With DEBUG, `Numbers.Big` returns a long, and the lambda would return a long where the code around it adds two ints.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalTypeOutsideMember()
        => ExtractIifeCase.InDirectory("refuse/conditional-type-outside-member")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // A static constructor makes a new delegate each time, but the compiler keeps the one that a lambda inside it makes.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    public Task DelegateInStaticConstructor()
        => ExtractIifeCase.InDirectory("refuse/delegate-in-static-constructor")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // Both lambdas capture variables of one scope, which the compiler keeps in one object, their `Target`.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task ClosureSharedWithCodeOutside()
        => ExtractIifeCase.InDirectory("refuse/closure-shared-with-code-outside")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The object that holds `offset` for the lambda in the selection holds `this` too, and the handler that uses only `this` is a method of it. Without that lambda it is a method of the button, and equal for all calls.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task DelegateOfThisLeftBehind()
        => ExtractIifeCase.InDirectory("refuse/delegate-of-this-left-behind")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // A binary expression can't be the body of a lambda that returns nothing, but the call of the new lambda can, and the instance method that takes an `Action` comes before the extension.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task LambdaExpressionBodyBecomesCall()
        => ExtractIifeCase.InDirectory("refuse/lambda-expression-body-becomes-call")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // A lambda whose end can't be reached fits a delegate that returns a value; after the call that replaces the `throw`, its end can be reached, and it fits only `Action`.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task LambdaThrowOnlyBody()
        => ExtractIifeCase.InDirectory("refuse/lambda-throw-only-body")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The new lambda's parameter has the type that `x` has under the extension, which also lets the outer lambda fit the instance method, which comes first.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    [Spec("C# spec §12.8.10.3 Extension method invocations")]
    public Task LambdaOverloadInstanceAndExtension()
        => ExtractIifeCase.InDirectory("refuse/lambda-overload-instance-and-extension")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes the variable by reference to the members of an `extension(ref int number)` block.
    [Fact]
    [Spec("C# feature: extension members (C# 14)")]
    public Task ExtensionBlockChangesReceiver()
        => ExtractIifeCase.InDirectory("refuse/extension-block-changes-receiver")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# feature: extension members (C# 14)")]
    public Task ExtensionBlockReturnsReference()
        => ExtractIifeCase.InDirectory("refuse/extension-block-returns-reference")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Nullable<T>.ToString` calls the method of the struct in it, and not of a copy.
    [Fact]
    [Spec("C# spec §8.3.12 Nullable value types")]
    public Task NullableCallsValueInPlace()
        => ExtractIifeCase.InDirectory("refuse/nullable-calls-value-in-place")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern calls the `Value` that the union declares.
    [Fact]
    [Spec("C# feature: unions (C# 15)")]
    public Task UnionChangedByPattern()
        => ExtractIifeCase.InDirectory("refuse/union-changed-by-pattern")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // `Append` hands its delegate out as an element, and in the lambda each run would capture another variable for `this`.
    [Fact]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task DelegateBecomesSequenceElement()
        => ExtractIifeCase.InDirectory("refuse/delegate-becomes-sequence-element")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes 1 and 2 to `Slice`, but has to read the length to do that for a value of type `Range`.
    [Fact]
    [Spec("C# spec §12.8.12.3 Indexer access")]
    public Task RangeOfImplicitIndexer()
        => ExtractIifeCase.InDirectory("refuse/range-of-implicit-indexer")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // Nothing in the source reads the variable after the selection, but `Dispose` does.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingVariableChangedBeforeDispose()
        => ExtractIifeCase.InDirectory("refuse/using-variable-changed-before-dispose")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The extension `GetEnumerator` gets a reference to the variable, which it changes; the copy would change instead.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task VariableChangedByForeachOverExtension()
        => ExtractIifeCase.InDirectory("refuse/variable-changed-by-foreach-over-extension")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The extension `Deconstruct` gets a reference to the variable, which it changes; the copy would change instead.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    public Task VariableChangedByExtensionDeconstruct()
        => ExtractIifeCase.InDirectory("refuse/variable-changed-by-extension-deconstruct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The property that the pattern reads has a `ref` receiver, which it changes; the copy would change instead.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task VariableChangedByExtensionProperty()
        => ExtractIifeCase.InDirectory("refuse/variable-changed-by-extension-property")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler does not make the tuple, and matches the variable itself.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task VariableChangedByExtensionPropertyInTuple()
        => ExtractIifeCase.InDirectory("refuse/variable-changed-by-extension-property-in-tuple")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The `Add` that the collection initializer calls gets a reference to the variable, which it changes; the copy would change instead.
    [Fact]
    [Spec("C# spec §12.8.17.2.3 Collection initializers")]
    public Task VariableChangedByCollectionInitializer()
        => ExtractIifeCase.InDirectory("refuse/variable-changed-by-collection-initializer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The call before the selection would find the method instead of the local function.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunctionUsedBeforeSelection()
        => ExtractIifeCase.InDirectory("refuse/local-function-used-before-selection")
            .ExpectRefusal("declaration-escapes")
            .NaiveShouldFail()
            .RunAsync();

    // The element is called `Length` after the member it reads, and a call would give it no name.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple literals")]
    public Task TupleElementNameInferred()
        => ExtractIifeCase.InDirectory("refuse/tuple-element-name-inferred")
            .ExpectRefusal("name-spelled-by-code")
            .NaiveShouldFail()
            .RunAsync();

    // In `Box<T>`, the name `Item` means `Box<T>.Item`, not the `Box<string>.Item` that the selection returns.
    [Fact]
    [Spec("C# spec §8.4 Constructed types")]
    public Task NestedTypeOfOtherConstruction()
        => ExtractIifeCase.InDirectory("refuse/nested-type-of-other-construction")
            .ExpectRefusal("type-not-nameable")
            .NaiveShouldFail()
            .RunAsync();

    // The field that the property keeps its value in has no name that a lambda could use.
    [Fact]
    [Spec("C# spec §15.7.4 Automatically implemented properties")]
    public Task FieldKeyword()
        => ExtractIifeCase.InDirectory("refuse/field-keyword")
            .ExpectRefusal("this-not-rewritable")
            .NaiveShouldFail()
            .RunAsync();

    // A type is not a value.
    [Fact]
    [Spec("C# spec §12.2 Expression classifications")]
    public Task TypeName()
        => ExtractIifeCase.InDirectory("refuse/type-name")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // The variable would be declared in the lambda.
    [Fact]
    [Spec("C# spec §12.17 Declaration expressions")]
    public Task ExpressionDeclaresVariableUsedAfter()
        => ExtractIifeCase.InDirectory("refuse/expression-declares-variable-used-after")
            .ExpectRefusal("declaration-escapes")
            .NaiveShouldFail()
            .RunAsync();

    // The variable of a query is a member of an object that the compiler makes.
    [Fact]
    [Spec("C# spec §12.20.1 General (query expressions)")]
    public Task RangeVariable()
        => ExtractIifeCase.InDirectory("refuse/range-variable")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // `Func` has at most 16 parameters.
    [Fact]
    [Spec("C# spec §20.1 General (delegates)")]
    public Task TooManyVariables()
        => ExtractIifeCase.InDirectory("refuse/too-many-variables")
            .ExpectRefusal("too-many-variables")
            .RunAsync();

    // The type argument may be a `ref struct`, which cannot be a type argument of `Func`.
    [Fact]
    [Spec("C# language reference: allows ref struct")]
    public Task TypeParameterThatAllowsRefStruct()
        => ExtractIifeCase.InDirectory("refuse/type-parameter-that-allows-ref-struct")
            .ExpectRefusal("type-not-nameable")
            .RunAsync();

    // The `goto` outside the selection could not reach the label in the lambda.
    [Fact]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task JumpIntoSelection()
        => ExtractIifeCase.InDirectory("refuse/jump-into-selection")
            .ExpectRefusal("non-local-control-flow")
            .RunAsync();

    // Both runs of the loop make a delegate that captures the same `limit`, so they are equal; in the lambda each would capture a copy of its own.
    [Fact]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task CapturedByLambdaInLoop()
        => ExtractIifeCase.InDirectory("refuse/captured-by-lambda-in-loop")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The variables are in two scopes, so the lambdas have different targets; as parameters of the lambda they would share one.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task CapturedByLambdasFromTwoScopes()
        => ExtractIifeCase.InDirectory("refuse/captured-by-lambdas-from-two-scopes")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The second run assigns the variable that the lambda of the first run captured, and the lambda would assign its own until it returns.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task DeclarationCapturedBeforeGoto()
        => ExtractIifeCase.InDirectory("refuse/declaration-captured-before-goto")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration `Size` returns a long, which the new function, written for this one, could not return.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DeclarationDependsOnConfiguration()
        => ExtractIifeCase.InDirectory("refuse/declaration-depends-on-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The selection declares both variables, but only `first` is captured in it, so only that one would be in an object of the lambda.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task ClosureSharedWithReturnedDeclaration()
        => ExtractIifeCase.InDirectory("refuse/closure-shared-with-returned-declaration")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The `value` of a setter has no declaration to compare the place of the lambda with, so this is refused conservatively.
    [Fact]
    [Spec("C# spec §15.7.3 Accessors")]
    public Task ValueOfSetterCapturedByLambda()
        => ExtractIifeCase.InDirectory("refuse/value-of-setter-captured-by-lambda")
            .ExpectRefusal("captured-variable")
            .RunAsync();

    // The variable keeps what the last iteration left in its place, and in the lambda it would have another place.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task SkippedInitialization()
        => ExtractIifeCase.InDirectory("refuse/skipped-initialization")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Add` gets a reference to the variable, without a word in the code, and would change the lambda's copy.
    [Fact]
    [Spec("C# feature: collection expressions")]
    public Task VariableChangedByCollectionExpression()
        => ExtractIifeCase.InDirectory("refuse/variable-changed-by-collection-expression")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // What a function pointer calls is unknown, and can change the variable that it gets a reference to.
    [Fact]
    [Spec("C# spec §23.3.1 General")]
    public Task VariableChangedThroughFunctionPointer()
        => ExtractIifeCase.InDirectory("refuse/variable-changed-through-function-pointer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .RunAsync();

    // The initializer of the field runs in the primary constructor, and keeps a pointer to the argument.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task AddressKeptByInitializerOfStruct()
        => ExtractIifeCase.InDirectory("refuse/address-kept-by-initializer-of-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `GetEnumerator` is called on the variable itself.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task AddressKeptByEnumeratorOfTypeParameter()
        => ExtractIifeCase.InDirectory("refuse/address-kept-by-enumerator-of-type-parameter")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler makes the struct in `p`, so the constructor keeps a pointer to `p`.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task AddressKeptByConstructor()
        => ExtractIifeCase.InDirectory("refuse/address-kept-by-constructor")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The pointer is made outside the body that holds the selection.
    [Fact]
    [Spec("C# spec §15.11.2 Constructor initializers")]
    public Task AddressTakenInConstructorInitializer()
        => ExtractIifeCase.InDirectory("refuse/address-taken-in-constructor-initializer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Read` passes its field by `in`, which the call doesn't show.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task AddressKeptByInArgumentInStruct()
        => ExtractIifeCase.InDirectory("refuse/address-kept-by-in-argument-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Dial` keeps no pointer, but the extension property that the initializer sets does.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task AddressKeptByExtensionPropertyInInitializer()
        => ExtractIifeCase.InDirectory("refuse/address-kept-by-extension-property-in-initializer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();
}

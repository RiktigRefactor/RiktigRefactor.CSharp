using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalExtractMethodCaseTests
{
    [Fact]
    [Spec("C# spec §12.8.17.3 Anonymous object creation expressions")]
    public Task AnonymousType()
        => ExtractMethodCase.InDirectory("refuse/anonymous-type")
            .ExpectRefusal("type-not-nameable")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.10.2 The break statement")]
    public Task BreakInSelection()
        => ExtractMethodCase.InDirectory("refuse/break-in-selection")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    // The lambda stored in the list would capture the new method's parameter, a copy, instead of the outer `count`.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturedInsideSelection()
        => ExtractMethodCase.InDirectory("refuse/captured-inside-selection")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // `print` reads the outer `n`, which the call would only update when the method returns, after `print` ran.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturedVariable()
        => ExtractMethodCase.InDirectory("refuse/captured-variable")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The nested lambda would capture the new method's parameter, a copy, and miss the later change to `factor`.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturedByEscapingLambda()
        => ExtractMethodCase.InDirectory("refuse/captured-by-escaping-lambda")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The `break` ends the `switch` section, and can't from inside a method.
    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    [Spec("C# spec §13.10.2 The break statement")]
    public Task BreakInSwitchSection()
        => ExtractMethodCase.InDirectory("refuse/break-in-switch-section")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    // A block that is the body of an `if` is selected by the statements in it, not by its braces.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task BracedIfBody()
        => ExtractMethodCase.InDirectory("refuse/braced-if-body")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // Jumping back to a label in the same block runs the selection again without making a new `value`, so both lambdas share it; in the new method each run would have its own.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task CapturedDeclarationRunAgainByGoto()
        => ExtractMethodCase.InDirectory("refuse/captured-declaration-run-again-by-goto")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // `goto case` runs the selection again in the same `switch`, without making a new `value`, so both lambdas share it; in the new method each run would have its own.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task CapturedDeclarationRunAgainByGotoCase()
        => ExtractMethodCase.InDirectory("refuse/captured-declaration-run-again-by-goto-case")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // Jumping back to the declaration assigns the same `limit` again, which the deferred query would not see in the method's copy.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task CapturedVariableDeclaredAgainByGoto()
        => ExtractMethodCase.InDirectory("refuse/captured-variable-declared-again-by-goto")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // `limit` never changes, but the lambda in the method would capture the method's copy, in another object than the one `below` captures.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task CapturedVariableNeverChangedByStoredLambda()
        => ExtractMethodCase.InDirectory("refuse/captured-variable-never-changed-by-stored-lambda")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // Calling the local function reads and writes `total`, which it captures.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturingLocalFunction()
        => ExtractMethodCase.InDirectory("refuse/capturing-local-function")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The lambda has a natural type, `Func<int>`, but the conversion to `Delegate` makes its delegate where it is used.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    public Task LambdaNaturalType()
        => ExtractMethodCase.InDirectory("refuse/lambda-natural-type")
            .ExpectRefusal("target-typed-expression")
            .RunAsync();

    [Fact]
    [Spec("C# spec §10.2.11 Implicit constant expression conversions")]
    public Task ConstantConversion()
        => ExtractMethodCase.InDirectory("refuse/constant-conversion")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task DeclaredButUnassigned()
        => ExtractMethodCase.InDirectory("refuse/declared-but-unassigned")
            .ExpectRefusal("declaration-escapes")
            .NaiveShouldFail()
            .RunAsync();

    // A method call inside an expression tree would become part of the tree.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task ExpressionTree()
        => ExtractMethodCase.InDirectory("refuse/expression-tree")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    // `x++` would increment the method's copy, and the `x` after it would read the old value.
    [Fact]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task ExpressionWritesVariable()
        => ExtractMethodCase.InDirectory("refuse/expression-writes-variable")
            .ExpectRefusal("expression-writes-variable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.5 Labeled statements")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task GotoLabel()
        => ExtractMethodCase.InDirectory("refuse/goto-label")
            .ExpectRefusal("non-local-control-flow")
            .RunAsync();

    // As a string, the method's result could not convert to FormattableString.
    [Fact]
    [Spec("C# spec §10.2.5 Implicit interpolated string conversions")]
    public Task InterpolatedStringTargetTyped()
        => ExtractMethodCase.InDirectory("refuse/interpolated-string-target-typed")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task LambdaTargetTyped()
        => ExtractMethodCase.InDirectory("refuse/lambda-target-typed")
            .ExpectRefusal("target-typed-expression")
            .RunAsync();

    [Fact]
    public Task PartialToken()
        => ExtractMethodCase.InDirectory("refuse/partial-token")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task PreprocessorDirective()
        => ExtractMethodCase.InDirectory("refuse/preprocessor-directive")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The method would copy `first` on entry and not see the write through the array.
    // `count` is shared with Bump like a field, so the method's copy would miss Bump's increment.
    [Fact]
    [Spec("C# spec §15.11.6 Primary constructors")]
    public Task PrimaryConstructorParameter()
        => ExtractMethodCase.InDirectory("refuse/primary-constructor-parameter")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.6.2.4 Explicitly typed ref local variable declarations")]
    public Task RefLocal()
        => ExtractMethodCase.InDirectory("refuse/ref-local")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ReturnInSelection()
        => ExtractMethodCase.InDirectory("refuse/return-in-selection")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    // Move would run on the copy the method returns.
    [Fact]
    [Spec("C# spec §12.2 Expression classifications")]
    public Task StructVariableReceiver()
        => ExtractMethodCase.InDirectory("refuse/struct-variable-receiver")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The resource would be disposed when the method returns, before "after" is logged.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingDeclaration()
        => ExtractMethodCase.InDirectory("refuse/using-declaration")
            .ExpectRefusal("disposal-would-move")
            .NaiveShouldFail()
            .RunAsync();

    // The method returns `step` only when it completes, so the exception would lose the assignment the catch block's code relies on.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task WritesLostOnException()
        => ExtractMethodCase.InDirectory("refuse/writes-lost-on-exception")
            .ExpectRefusal("writes-lost-on-exception")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes the argument's text, which would become the call.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpression()
        => ExtractMethodCase.InDirectory("refuse/caller-argument-expression")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // At run time a constant int converts to byte, and the int a method returns does not.
    [Fact]
    [Spec("C# spec §10.2.11 Implicit constant expression conversions")]
    public Task ConstantArgumentOfDynamicCall()
        => ExtractMethodCase.InDirectory("refuse/constant-argument-of-dynamic-call")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // The sum is a constant too.
    [Fact]
    [Spec("C# spec §12.26 Constant expressions")]
    public Task ConstantSumArgumentOfDynamicCall()
        => ExtractMethodCase.InDirectory("refuse/constant-sum-argument-of-dynamic-call")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler joins constant strings into one interned string, and a call's result is joined at run time into another object.
    [Fact]
    [Spec("C# spec §12.26 Constant expressions")]
    public Task ConstantStringInConstantConcatenation()
        => ExtractMethodCase.InDirectory("refuse/constant-string-in-constant-concatenation")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // A tuple literal converts each element as soon as it is evaluated, so `Read()` converts before `Count()` runs; the tuple the method returns would convert after both.
    [Fact]
    [Spec("C# spec §10.2.13 Implicit tuple conversions")]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task TupleLiteralConvertedToNullableTuple()
        => ExtractMethodCase.InDirectory("refuse/tuple-literal-converted-to-nullable-tuple")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // The tuple literal takes the element names of the parameter, and the tuple the method returns keeps its own; names change nothing at run time, but the check after the change would see them differ.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task TupleLiteralTakesParameterNames()
        => ExtractMethodCase.InDirectory("refuse/tuple-literal-takes-parameter-names")
            .ExpectRefusal("target-typed-expression")
            .RunAsync();

    // What a dynamic call binds to depends on the code around it, which the call would change.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicOperation()
        => ExtractMethodCase.InDirectory("refuse/dynamic-operation")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // `__makeref` keeps a reference to the variable, which would not see the method's copy.
    [Fact]
    [Spec(".NET API System.TypedReference")]
    public Task ReferenceKeptByMakeref()
        => ExtractMethodCase.InDirectory("refuse/reference-kept-by-makeref")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The method changes the variable through a pointer, which the method's copy would not see.
    [Fact]
    [Spec("C# spec §24.6.5 The address-of operator")]
    public Task AddressStoredInField()
        => ExtractMethodCase.InDirectory("refuse/address-stored-in-field")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Unsafe.AsPointer` takes the address without an address-of operator.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.Unsafe.AsPointer")]
    public Task AddressFromUnsafeClass()
        => ExtractMethodCase.InDirectory("refuse/address-from-unsafe-class")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // Only the handler reads the assigned value, after an exception the method does not return from.
    [Fact]
    [Spec("C# spec §13.11 The try statement")]
    public Task WriteReadOnlyInCatch()
        => ExtractMethodCase.InDirectory("refuse/write-read-only-in-catch")
            .ExpectRefusal("writes-lost-on-exception")
            .NaiveShouldFail()
            .RunAsync();

    // In the configuration that compiles the region, the assignment would be lost.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task VariableReadInConditionalRegion()
        => ExtractMethodCase.InDirectory("refuse/variable-read-in-conditional-region")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // As an ordinary variable it would no longer be joined with the literal at compile time.
    [Fact]
    [Spec("C# spec §13.6.3 Local constant declarations")]
    public Task ConstantLocalUsedAfter()
        => ExtractMethodCase.InDirectory("refuse/constant-local-used-after")
            .ExpectRefusal("declaration-escapes")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern calls a getter that changes the variable.
    [Fact]
    [Spec("C# spec §11.2.6 Property pattern")]
    public Task StructChangedByPropertyPattern()
        => ExtractMethodCase.InDirectory("refuse/struct-changed-by-property-pattern")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern calls a `Deconstruct` method that changes the variable.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    public Task StructChangedByPositionalPattern()
        => ExtractMethodCase.InDirectory("refuse/struct-changed-by-positional-pattern")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // `^1` calls `Length`, which changes the variable.
    [Fact]
    [Spec("C# feature: implicit index support")]
    public Task StructChangedByIndexFromEnd()
        => ExtractMethodCase.InDirectory("refuse/struct-changed-by-index-from-end")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The type argument can be a struct, whose getter changes the variable.
    [Fact]
    [Spec("C# spec §11.2.6 Property pattern")]
    public Task TypeParameterChangedByPattern()
        => ExtractMethodCase.InDirectory("refuse/type-parameter-changed-by-pattern")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Only a constructor calls the method on the field itself; a method it calls calls it on a copy.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task ReadonlyStructFieldInConstructor()
        => ExtractMethodCase.InDirectory("refuse/readonly-struct-field-in-constructor")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Only a static constructor calls the method on the field itself; a method it calls calls it on a copy.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task StaticReadonlyStructFieldInStaticConstructor()
        => ExtractMethodCase.InDirectory("refuse/static-readonly-struct-field-in-static-constructor")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The loop calls `GetEnumerator`, which changes the variable.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task StructChangedByForeach()
        => ExtractMethodCase.InDirectory("refuse/struct-changed-by-foreach")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The `ref struct` still refers to the variable that the method would only have a copy of.
    [Fact]
    [Spec("C# feature: ref fields")]
    public Task ReferenceKeptInRefStruct()
        => ExtractMethodCase.InDirectory("refuse/reference-kept-in-ref-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The variable is read only through another name for it.
    [Fact]
    [Spec("C# spec §13.6.2.4 Explicitly typed ref local variable declarations")]
    public Task VariableWithRefLocal()
        => ExtractMethodCase.InDirectory("refuse/variable-with-ref-local")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The caller is safe code, but the method it passes the variable to by `ref` keeps a pointer to it.
    [Fact]
    [Spec("C# spec §24.7 The fixed statement")]
    public Task AddressKeptByCallee()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-callee")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The method the variable is passed to by `ref` returns a pointer to it.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task AddressReturnedByCallee()
        => ExtractMethodCase.InDirectory("refuse/address-returned-by-callee")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // A fixed-size buffer read without an index is a pointer into the variable, with no address-of operator.
    [Fact]
    [Spec("C# spec §24.8.3 Fixed-size buffers in expressions")]
    public Task FixedSizeBufferReadAsPointer()
        => ExtractMethodCase.InDirectory("refuse/fixed-size-buffer-read-as-pointer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `fixed` pins the variable through its `GetPinnableReference`, with no address-of operator.
    [Fact]
    [Spec("C# feature: pattern-based fixed statement")]
    public Task AddressPinnedThroughGetPinnableReference()
        => ExtractMethodCase.InDirectory("refuse/address-pinned-through-get-pinnable-reference")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // A member of the struct keeps a pointer to `this`, which is the variable it is called on.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task AddressKeptByStructMember()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-struct-member")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The first read of `p.X`, before the selection, calls the getter, which keeps a pointer to `p`, and `Poke` writes through it between the reads in the selection.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task AddressKeptByStructGetter()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-struct-getter")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `number!` is the variable itself, so `ref number!` refers to it.
    [Fact]
    [Spec("C# spec §12.8.9 Null-forgiving expressions")]
    public Task AddressTakenThroughNullForgivingOperator()
        => ExtractMethodCase.InDirectory("refuse/address-taken-through-null-forgiving-operator")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `checked(number)` and `unchecked(number)` are the variable itself, also in parentheses.
    [Fact]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task AddressTakenThroughCheckedExpression()
        => ExtractMethodCase.InDirectory("refuse/address-taken-through-checked-expression")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The variable that the `out` argument declares is assigned through a reference, which the method keeps.
    [Fact]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task AddressOfNumberKeptByOutArgument()
        => ExtractMethodCase.InDirectory("refuse/address-of-number-kept-by-out-argument")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern passes `number` itself to `Deconstruct`, which keeps a pointer to it.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    public Task AddressOfNumberKeptByPositionalPattern()
        => ExtractMethodCase.InDirectory("refuse/address-of-number-kept-by-positional-pattern")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // So does the `var` form of the pattern.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    public Task AddressOfNumberKeptByVarPattern()
        => ExtractMethodCase.InDirectory("refuse/address-of-number-kept-by-var-pattern")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // Which method gets the `ref` argument, and keeps a pointer to it, is only known at run time.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task AddressOfNumberKeptByDynamicCall()
        => ExtractMethodCase.InDirectory("refuse/address-of-number-kept-by-dynamic-call")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The struct has no code, but the `ref` local refers to its field.
    [Fact]
    [Spec("C# spec §13.6.2.4 Explicitly typed ref local variable declarations")]
    public Task AddressOfStructWithoutCodeTakenByRefLocal()
        => ExtractMethodCase.InDirectory("refuse/address-of-struct-without-code-taken-by-ref-local")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The variable that the `out` argument declares is assigned through a reference, which the method keeps, although the struct has no code.
    [Fact]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task AddressKeptByOutArgument()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-out-argument")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern passes `start` itself to `Deconstruct`, which keeps a pointer to it, although the struct has no code.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    public Task AddressKeptByPositionalPattern()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-positional-pattern")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // A tuple calls the `ToString` of its elements in place, so a type argument counts like the type of a field.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task AddressKeptByToStringOfTupleField()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-to-string-of-tuple-field")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The part of the struct that is declared first has no code, and the other one has.
    [Fact]
    [Spec("C# spec §15.2.7 Partial type declarations")]
    public Task AddressKeptByOtherPartOfStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-other-part-of-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The property has a `set;` like an automatic one, but its getter passes the `field` by reference.
    [Fact]
    [Spec("C# feature: field-backed properties")]
    public Task AddressKeptByAccessorWithFieldKeyword()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-accessor-with-field-keyword")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The struct has no code, but a method that gets it by `in`, without any syntax at the call, keeps a pointer to it.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task AddressOfStructWithoutCodeKeptByCallee()
        => ExtractMethodCase.InDirectory("refuse/address-of-struct-without-code-kept-by-callee")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The struct has no code, but the extension that `foreach` calls gets it by `in` and keeps a pointer to it.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task AddressOfStructWithoutCodeKeptByForeach()
        => ExtractMethodCase.InDirectory("refuse/address-of-struct-without-code-kept-by-foreach")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The struct has no code, but a method that is chosen at run time gets its field by `ref` and keeps a pointer to it.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task AddressOfStructWithoutCodeKeptByDynamicCall()
        => ExtractMethodCase.InDirectory("refuse/address-of-struct-without-code-kept-by-dynamic-call")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Read` passes its field by `in`, which the call doesn't show.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task AddressKeptByInArgumentInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-in-argument-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Read` passes nothing by reference itself, but it calls a member that does.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task AddressKeptThroughOtherMemberOfStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-through-other-member-of-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // What assigns the field through `out` keeps a pointer to it.
    [Fact]
    [Spec("C# spec §15.6.2.3.4 Output parameters")]
    public Task AddressKeptByOutArgumentInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-out-argument-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The extension that `Read` calls on `this` takes it by `in`.
    [Fact]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task AddressKeptByExtensionInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-extension-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The operator takes the field by `in`.
    [Fact]
    [Spec("C# spec §15.10 Operators")]
    public Task AddressKeptByOperatorInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-operator-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The implicit conversion takes the field by `in`.
    [Fact]
    [Spec("C# spec §15.10.4 Conversion operators")]
    public Task AddressKeptByConversionInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-conversion-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The handler of the string takes what is in a hole by `in`.
    [Fact]
    [Spec("C# feature: interpolated string handlers")]
    public Task AddressKeptByInterpolatedStringHandlerInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-interpolated-string-handler-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Read` has no code, but the constructor of the handler in its argument gets the struct by `in`.
    [Fact]
    [Spec("C# feature: interpolated string handlers")]
    public Task AddressKeptByHandlerThatGetsTheStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-handler-that-gets-the-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The `Add` that the collection initializer calls takes the field by `in`.
    [Fact]
    [Spec("C# spec §12.8.17.2.3 Collection initializers")]
    public Task AddressKeptByCollectionInitializerInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-collection-initializer-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The extension that `foreach` calls takes `this` by `in`.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task AddressKeptByForeachInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-foreach-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Read` passes a `ref` local that refers to the field.
    [Fact]
    [Spec("C# spec §13.6.2.4 Explicitly typed ref local variable declarations")]
    public Task AddressKeptThroughRefLocalInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-through-ref-local-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Read` passes a span over the field.
    [Fact]
    [Spec("C# feature: ref fields")]
    public Task AddressKeptThroughSpanInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-through-span-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The delegate that `Read` calls takes the field by `ref`.
    [Fact]
    [Spec("C# spec §21.6 Delegate invocation")]
    public Task AddressKeptByDelegateInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-delegate-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // Which method gets the field by `ref` is only known at run time.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task AddressKeptByDynamicCallInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-dynamic-call-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The setter passes a field by `in`.
    [Fact]
    [Spec("C# spec §15.7.3 Accessors")]
    public Task AddressKeptBySetter()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-setter")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The indexer passes a field by `in`.
    [Fact]
    [Spec("C# spec §15.9 Indexers")]
    public Task AddressKeptByIndexer()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-indexer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // A parameter of the primary constructor that `Read` uses is a field of the struct.
    [Fact]
    [Spec("C# feature: primary constructors")]
    public Task AddressOfCapturedPrimaryConstructorParameterKept()
        => ExtractMethodCase.InDirectory("refuse/address-of-captured-primary-constructor-parameter-kept")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The member is called on the captured parameter in place, and keeps a pointer to what is a field of `Meter`.
    [Fact]
    [Spec("C# feature: primary constructors")]
    public Task AddressKeptByStructInCapturedParameter()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-struct-in-captured-parameter")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Meter` only calls a member of its field, which keeps a pointer to the field.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task AddressKeptByMemberOfFieldInStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-member-of-field-in-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Dial` keeps no pointer, but the extension property that the initializer sets does.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task AddressKeptByExtensionPropertyInInitializer()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-extension-property-in-initializer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Numbers` keeps no pointer, but the extension that the collection initializer calls takes it by `ref`, and does.
    [Fact]
    [Spec("C# spec §12.8.17.2.3 Collection initializers")]
    public Task AddressKeptByExtensionAddInCollectionInitializer()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-extension-add-in-collection-initializer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // A user-defined operator takes the variable by `in` and keeps a pointer to it.
    [Fact]
    [Spec("C# spec §15.10 Operators")]
    public Task AddressKeptByOperator()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-operator")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The local is declared in the selection, so in the method it stops existing when the method returns, while the pointer `Unsafe.AsPointer` made is still used.
    [Fact]
    [Spec("C# spec §9.2.9 Local variables")]
    [Spec(".NET API System.Runtime.CompilerServices.Unsafe.AsPointer")]
    public Task AddressOfSelectionLocalKeptByUnsafe()
        => ExtractMethodCase.InDirectory("refuse/address-of-selection-local-kept-by-unsafe")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The local is passed by `in` without any syntax at the call, and the callee keeps a pointer to it, which outlives the method's frame.
    [Fact]
    [Spec("C# spec §9.2.9 Local variables")]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task AddressOfSelectionLocalKeptByCallee()
        => ExtractMethodCase.InDirectory("refuse/address-of-selection-local-kept-by-callee")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // A span made over the local is passed to a method that keeps a pointer to what it spans, which outlives the method's frame.
    [Fact]
    [Spec("C# spec §9.2.9 Local variables")]
    [Spec(".NET API System.ReadOnlySpan<T>(in T)")]
    public Task AddressOfSelectionLocalKeptThroughSpan()
        => ExtractMethodCase.InDirectory("refuse/address-of-selection-local-kept-through-span")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // Where the call is left out, data-flow analysis does not see its argument change `count`, so the method would not return it. AUDIT is not defined here, so the call is left out before and after, and the change shows only in a configuration that defines it.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallWritesArgument()
        => ExtractMethodCase.InDirectory("refuse/conditional-call-writes-argument")
            .ExpectRefusal("conditional-call")
            .RunAsync();

    // A `ref` argument of a call that is left out here changes `count` in a configuration that compiles it.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallRefArgument()
        => ExtractMethodCase.InDirectory("refuse/conditional-call-ref-argument")
            .ExpectRefusal("conditional-call")
            .RunAsync();

    // The argument calls a member that changes the struct, which the method would change only in its copy.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallMutatesStruct()
        => ExtractMethodCase.InDirectory("refuse/conditional-call-mutates-struct")
            .ExpectRefusal("conditional-call")
            .RunAsync();

    // The call after the selection is left out, so data-flow analysis does not see it read `count`, and the method would not return it.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallReadsAfter()
        => ExtractMethodCase.InDirectory("refuse/conditional-call-reads-after")
            .ExpectRefusal("conditional-call")
            .RunAsync();

    // `Debug.Assert` is `[Conditional("DEBUG")]`, and its argument changes `checks`.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallDebugAssert()
        => ExtractMethodCase.InDirectory("refuse/conditional-call-debug-assert")
            .ExpectRefusal("conditional-call")
            .RunAsync();

    // With DEBUG, `Numbers.Big` returns a long, and the method would return a long where the code around it adds two ints. Only the loaded configuration can be checked, so code that another one compiles anywhere in the project is refused.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalTypeOutsideMember()
        => ExtractMethodCase.InDirectory("refuse/conditional-type-outside-member")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // With DEBUG, `Peek` only reads the struct, so data-flow analysis there would not return it, although here it changes it.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalStructMember()
        => ExtractMethodCase.InDirectory("refuse/conditional-struct-member")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // An overload in another file is compiled only without DEBUG, so the type the method returns would differ between configurations.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task ConditionalOverloadInOtherFile()
        => ExtractMethodCase.InDirectory("refuse/conditional-overload-in-other-file")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The compiler keeps a static method group's delegate for the method alone when it depends on the method's type parameter, so the conversion in the new method would get another one.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task MethodGroupSharedInGenericMethod()
        => ExtractMethodCase.InDirectory("refuse/method-group-shared-in-generic-method")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The rest of an async method runs in a type of its own, so on another thread it does not wait for the static constructor; a call of a static method of the class would.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    [Spec("C# spec §15.14 Async functions")]
    public Task StaticAsyncMethodInClassWithStaticConstructor()
        => ExtractMethodCase.InDirectory("refuse/static-async-method-in-class-with-static-constructor")
            .ExpectRefusal("initialization-order")
            .RunAsync();

    // The compiler keeps the lambdas of a generic method in an object for that method alone, the `Target` of their delegates.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    public Task LambdaSharedInGenericMethod()
        => ExtractMethodCase.InDirectory("refuse/lambda-shared-in-generic-method")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler gives a lambda in a generic local function a generic method, and makes a new delegate for it each time; in the new method it keeps one.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LambdaInGenericLocalFunction()
        => ExtractMethodCase.InDirectory("refuse/lambda-in-generic-local-function")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // A lambda passed on from a generic local function registers a new delegate each time; from the new method it would register the same one again.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LambdaArgumentInGenericLocalFunction()
        => ExtractMethodCase.InDirectory("refuse/lambda-argument-in-generic-local-function")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The lambda's method gets the type parameters of every local function around it, so a local function that is not generic does not make the compiler keep it.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LambdaInLocalFunctionInGenericLocalFunction()
        => ExtractMethodCase.InDirectory("refuse/lambda-in-local-function-in-generic-local-function")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // A `dynamic` call looks the name up when it runs; it would find the new private method, and fail with another message.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task NameUsedByDynamicCall()
        => ExtractMethodCase.InDirectory("refuse/name-used-by-dynamic-call")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // A static constructor makes a new delegate each time, but a method keeps the one it makes.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    public Task DelegateInStaticConstructor()
        => ExtractMethodCase.InDirectory("refuse/delegate-in-static-constructor")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // Both lambdas capture variables of one scope, which the compiler keeps in one object, their `Target`.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task ClosureSharedWithTheMethod()
        => ExtractMethodCase.InDirectory("refuse/closure-shared-with-the-method")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // Overload resolution chose Base.M because the lambda's body only binds with `x` as an `A`; with a parameter of type `A`, the new method would accept a `B` too, and Derived.M would be chosen.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task LambdaOverloadInBaseType()
        => ExtractMethodCase.InDirectory("refuse/lambda-overload-in-base-type")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // An applicable instance method hides every extension method, and the new method's parameter would make the instance method applicable.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    [Spec("C# spec §12.8.10.3 Extension method invocations")]
    public Task LambdaOverloadInstanceAndExtension()
        => ExtractMethodCase.InDirectory("refuse/lambda-overload-instance-and-extension")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The constructor that needs no default argument is better, and the new method's parameter would make it applicable.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task LambdaOverloadConstructor()
        => ExtractMethodCase.InDirectory("refuse/lambda-overload-constructor")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The indexer that needs no default argument is better, and the new method's parameter would make it applicable.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    [Spec("C# spec §12.8.12.3 Indexer access")]
    public Task LambdaOverloadIndexer()
        => ExtractMethodCase.InDirectory("refuse/lambda-overload-indexer")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The collection initializer calls `Add` by overload resolution, and the new method's parameter would make the better `Add` applicable.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    [Spec("C# spec §12.8.17.4 Collection initializers")]
    public Task LambdaOverloadCollectionInitializerAdd()
        => ExtractMethodCase.InDirectory("refuse/lambda-overload-collection-initializer-add")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // A property read can't be the body of a lambda that returns nothing, but a call can, and the instance method that takes an `Action` comes before the extension.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task LambdaExpressionBodyBecomesCall()
        => ExtractMethodCase.InDirectory("refuse/lambda-expression-body-becomes-call")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // A lambda whose end can't be reached fits a delegate that returns a value; after the call that replaces the `throw`, its end can be reached, and it fits only `Action`.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task LambdaThrowOnlyBody()
        => ExtractMethodCase.InDirectory("refuse/lambda-throw-only-body")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler chooses among the user-defined operators of both operands, and the new method's parameter would make the derived one applicable.
    [Fact]
    [Spec("C# spec §12.4.5 Binary operator overload resolution")]
    [Spec("C# spec §12.6.4 Overload resolution")]
    public Task LambdaOperandOfUserDefinedOperator()
        => ExtractMethodCase.InDirectory("refuse/lambda-operand-of-user-defined-operator")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes the variable by reference to the members of an `extension(ref int number)` block.
    [Fact]
    [Spec("C# feature: extension members (C# 14)")]
    public Task ExtensionBlockChangesReceiver()
        => ExtractMethodCase.InDirectory("refuse/extension-block-changes-receiver")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# feature: extension members (C# 14)")]
    public Task ExtensionBlockReturnsReference()
        => ExtractMethodCase.InDirectory("refuse/extension-block-returns-reference")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Nullable<T>.ToString` calls the method of the struct in it, and not of a copy.
    [Fact]
    [Spec("C# spec §8.3.12 Nullable value types")]
    public Task NullableCallsValueInPlace()
        => ExtractMethodCase.InDirectory("refuse/nullable-calls-value-in-place")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern calls the `Value` that the union declares.
    [Fact]
    [Spec("C# feature: unions (C# 15)")]
    public Task UnionChangedByPattern()
        => ExtractMethodCase.InDirectory("refuse/union-changed-by-pattern")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes 1 and 2 to `Slice`, but has to read the length to do that for a value of type `Range`.
    [Fact]
    [Spec("C# spec §12.8.12.3 Indexer access")]
    public Task RangeOfImplicitIndexer()
        => ExtractMethodCase.InDirectory("refuse/range-of-implicit-indexer")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // Nothing in the source reads the variable after the selection, but `Dispose` does.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingVariableChangedBeforeDispose()
        => ExtractMethodCase.InDirectory("refuse/using-variable-changed-before-dispose")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler makes a lambda of the `select` clause, which shares its target with the other lambda of the method.
    [Fact]
    [Spec("C# spec §12.23.3 Query expression translation")]
    public Task LambdaSharesWithQueryInGenericMethod()
        => ExtractMethodCase.InDirectory("refuse/lambda-shares-with-query-in-generic-method")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The extension `GetEnumerator` gets a reference to the variable, which it changes; the copy would change instead.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task VariableChangedByForeachOverExtension()
        => ExtractMethodCase.InDirectory("refuse/variable-changed-by-foreach-over-extension")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The extension `Deconstruct` gets a reference to the variable, which it changes; the copy would change instead.
    [Fact]
    [Spec("C# spec §11.2.5 Positional pattern")]
    public Task VariableChangedByExtensionDeconstruct()
        => ExtractMethodCase.InDirectory("refuse/variable-changed-by-extension-deconstruct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The property that the pattern reads has a `ref` receiver, which it changes; the copy would change instead.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task VariableChangedByExtensionProperty()
        => ExtractMethodCase.InDirectory("refuse/variable-changed-by-extension-property")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler does not make the tuple, and matches the variable itself.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task VariableChangedByExtensionPropertyInTuple()
        => ExtractMethodCase.InDirectory("refuse/variable-changed-by-extension-property-in-tuple")
            .ExpectRefusal("struct-mutation-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The `Add` that the collection initializer calls gets a reference to the variable, which it changes; the copy would change instead.
    [Fact]
    [Spec("C# spec §12.8.17.2.3 Collection initializers")]
    public Task VariableChangedByCollectionInitializer()
        => ExtractMethodCase.InDirectory("refuse/variable-changed-by-collection-initializer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The selection uses the range variable of a query, which is not a variable that a method could take.
    [Fact]
    [Spec("C# spec §12.23.2 Ambiguities in query expressions")]
    public Task RangeVariableInGenericMethod()
        => ExtractMethodCase.InDirectory("refuse/range-variable-in-generic-method")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // The call before the selection would find the method instead of the local function.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunctionUsedBeforeSelection()
        => ExtractMethodCase.InDirectory("refuse/local-function-used-before-selection")
            .ExpectRefusal("declaration-escapes")
            .NaiveShouldFail()
            .RunAsync();

    // The element is called `Length` after the member it reads, and a call would give it no name.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple literals")]
    public Task TupleElementNameInferred()
        => ExtractMethodCase.InDirectory("refuse/tuple-element-name-inferred")
            .ExpectRefusal("name-spelled-by-code")
            .NaiveShouldFail()
            .RunAsync();

    // In `Box<T>`, the name `Item` means `Box<T>.Item`, not the `Box<string>.Item` that the selection returns.
    [Fact]
    [Spec("C# spec §8.4 Constructed types")]
    public Task NestedTypeOfOtherConstruction()
        => ExtractMethodCase.InDirectory("refuse/nested-type-of-other-construction")
            .ExpectRefusal("type-not-nameable")
            .NaiveShouldFail()
            .RunAsync();

    // Without a space, the keyword and the name of the new method would be one name.
    [Fact]
    [Spec("C# spec §6.4.1 General")]
    public Task SelectionTouchesKeyword()
        => ExtractMethodCase.InDirectory("refuse/selection-touches-keyword")
            .ExpectRefusal("unsupported-layout")
            .NaiveShouldFail()
            .RunAsync();

    // Both runs of the loop make a delegate that captures the same `limit`, so they are equal; in the method each would capture a copy of its own.
    [Fact]
    [Spec("C# spec §12.15.9 Delegate equality operators")]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task CapturedByLambdaInLoop()
        => ExtractMethodCase.InDirectory("refuse/captured-by-lambda-in-loop")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The variables are in two scopes, so the lambdas have different targets; as parameters of the method they would share one.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task CapturedByLambdasFromTwoScopes()
        => ExtractMethodCase.InDirectory("refuse/captured-by-lambdas-from-two-scopes")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The second run assigns the variable that the lambda of the first run captured, and the method would assign its own until it returns.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task DeclarationCapturedBeforeGoto()
        => ExtractMethodCase.InDirectory("refuse/declaration-captured-before-goto")
            .ExpectRefusal("captured-variable")
            .NaiveShouldFail()
            .RunAsync();

    // In another configuration `Size` returns a long, which the new function, written for this one, could not return.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task DeclarationDependsOnConfiguration()
        => ExtractMethodCase.InDirectory("refuse/declaration-depends-on-configuration")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // The selection declares both variables, but only `first` is captured in it, so only that one would be in an object of the method.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task ClosureSharedWithReturnedDeclaration()
        => ExtractMethodCase.InDirectory("refuse/closure-shared-with-returned-declaration")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The `value` of a setter has no declaration to compare the place of the lambda with, so this is refused conservatively.
    [Fact]
    [Spec("C# spec §15.7.3 Accessors")]
    public Task ValueOfSetterCapturedByLambda()
        => ExtractMethodCase.InDirectory("refuse/value-of-setter-captured-by-lambda")
            .ExpectRefusal("captured-variable")
            .RunAsync();

    // The variable keeps what the last iteration left in its place, and in the method it would have another place.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task SkippedInitialization()
        => ExtractMethodCase.InDirectory("refuse/skipped-initialization")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Add` gets a reference to the variable, without a word in the code, and would change the method's copy.
    [Fact]
    [Spec("C# feature: collection expressions")]
    public Task VariableChangedByCollectionExpression()
        => ExtractMethodCase.InDirectory("refuse/variable-changed-by-collection-expression")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // What a function pointer calls is unknown, and can change the variable that it gets a reference to.
    [Fact]
    [Spec("C# spec §23.3.1 General")]
    public Task VariableChangedThroughFunctionPointer()
        => ExtractMethodCase.InDirectory("refuse/variable-changed-through-function-pointer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .RunAsync();

    // The object that holds `offset` for the lambda in the selection holds `this` too, and the handler that uses only `this` is a method of it. Without that lambda it is a method of the button, and equal for all calls.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task DelegateOfThisLeftBehind()
        => ExtractMethodCase.InDirectory("refuse/delegate-of-this-left-behind")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // `offset` is in a loop, so the handler that uses only `this` is a method of the button. In the new method, `offset` would be an outermost local, and the handler a method of the object that holds it.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task DelegateOfThisBesideCapturedLocal()
        => ExtractMethodCase.InDirectory("refuse/delegate-of-this-beside-captured-local")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The lambda that captures `offset` does not use `this`, but the object that holds `offset` holds `this` for the handler.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task DelegateOfThisWithoutCapturedParameter()
        => ExtractMethodCase.InDirectory("refuse/delegate-of-this-without-captured-parameter")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The object that holds `offset` holds `this` too, so the lambda that uses only `this` is a method of it as well.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task ClosureSharedThroughThis()
        => ExtractMethodCase.InDirectory("refuse/closure-shared-through-this")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // The selected lambda uses only `this`, and is a method of the object that holds `offset` for the other one.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task ClosureSharedThroughThisByTheSelection()
        => ExtractMethodCase.InDirectory("refuse/closure-shared-through-this-by-the-selection")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // An element of an array is a variable, also when it is counted from the end.
    [Fact]
    [Spec("C# spec §12.8.12 Element access")]
    public Task IndexFromEndOfArray()
        => ExtractMethodCase.InDirectory("refuse/index-from-end-of-array")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // This `Slice` returns a reference, so the range is a variable.
    [Fact]
    [Spec("C# spec §12.8.12 Element access")]
    public Task RangeThatGivesReference()
        => ExtractMethodCase.InDirectory("refuse/range-that-gives-reference")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The initializer of the field runs in the primary constructor, and keeps a pointer to the argument.
    [Fact]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task AddressKeptByInitializerOfStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-initializer-of-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `GetEnumerator` is called on the variable itself, and the struct that keeps a pointer there is in a project that the generic method knows nothing of.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task AddressKeptByEnumeratorOfTypeParameter()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-enumerator-of-type-parameter")
            .InProjects(new Dictionary<string, IReadOnlyList<string>> { ["Lib"] = [], ["App"] = ["Lib"] })
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `Slot` has no type parameter of its own, but it holds the struct that is the type argument of the type around it, and calls its `ToString` in place.
    [Fact]
    [Spec("C# spec §8.4 Constructed types")]
    public Task AddressKeptByStructNestedInGenericType()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-struct-nested-in-generic-type")
            .InProjects(new Dictionary<string, IReadOnlyList<string>> { ["Lib"] = [], ["App"] = ["Lib"] })
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // `counter?.Keep()` calls the method on the variable itself when it is a struct.
    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task AddressKeptByConditionalCallOnTypeParameter()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-conditional-call-on-type-parameter")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The `ToString` of a tuple calls that of its elements in place.
    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task AddressKeptByToStringOfTypeParameterInTuple()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-to-string-of-type-parameter-in-tuple")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler makes the struct in `p`, so the constructor keeps a pointer to `p`.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task AddressKeptByConstructor()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-constructor")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // An assignment also makes the struct in `p`.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task AddressKeptByConstructorOfAssignedStruct()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-constructor-of-assigned-struct")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The struct waits in a temporary variable, where it was made, while the other argument changes it.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task AddressOfArgumentKeptByConstructor()
        => ExtractMethodCase.InDirectory("refuse/address-of-argument-kept-by-constructor")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The method gets a reference to the variable in which the object initializer ran.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task AddressOfArgumentKeptByInitAccessor()
        => ExtractMethodCase.InDirectory("refuse/address-of-argument-kept-by-init-accessor")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern variable is where the struct was made.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task AddressKeptByConstructorInSwitchExpression()
        => ExtractMethodCase.InDirectory("refuse/address-kept-by-constructor-in-switch-expression")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // Nothing names `p`, but the constructor keeps a pointer to it, and in the new method it would stop existing.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task AddressOfSelectionLocalKeptByConstructor()
        => ExtractMethodCase.InDirectory("refuse/address-of-selection-local-kept-by-constructor")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The pointer is made outside the body that holds the selection.
    [Fact]
    [Spec("C# spec §15.11.2 Constructor initializers")]
    public Task AddressTakenInConstructorInitializer()
        => ExtractMethodCase.InDirectory("refuse/address-taken-in-constructor-initializer")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();
}

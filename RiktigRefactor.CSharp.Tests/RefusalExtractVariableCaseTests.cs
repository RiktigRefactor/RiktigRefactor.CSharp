using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class RefusalExtractVariableCaseTests
{
    // The element being assigned is not a value; a local would receive the write instead.
    [Fact]
    [Spec("C# spec §12.24.2 Simple assignment")]
    public Task AssignmentTarget()
        => ExtractVariableCase.InDirectory("refuse/assignment-target")
            .Named("slot")
            .ExpectRefusal("invalid-selection")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes the argument's text, which would become the new name.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerArgumentExpression()
        => ExtractVariableCase.InDirectory("refuse/caller-argument-expression")
            .Named("value")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // Taken out of checked(...), the multiplication would no longer be checked for overflow.
    [Fact]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task CheckedExpression()
        => ExtractVariableCase.InDirectory("refuse/checked-expression")
            .Named("product")
            .ExpectRefusal("would-introduce-errors")
            .NaiveShouldFail()
            .RunAsync();

    // A default literal takes its type from where it is used.
    [Fact]
    [Spec("C# spec §12.8.21 Default value expressions")]
    public Task DefaultLiteral()
        => ExtractVariableCase.InDirectory("refuse/default-literal")
            .Named("nothing")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // No statement can go between else and if, and the condition must not run when the first condition is true.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task ElseIfCondition()
        => ExtractVariableCase.InDirectory("refuse/else-if-condition")
            .Named("computed")
            .ExpectRefusal("invalid-selection")
            .NaiveShouldFail()
            .RunAsync();

    // The target of += is read before the right side runs.
    [Fact]
    [Spec("C# spec §12.24.5 Compound assignment")]
    public Task EvaluationOrderCompoundAssignmentTarget()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-compound-assignment-target")
            .Named("bumped")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // Only the chosen branch of a conditional expression runs.
    [Fact]
    [Spec("C# spec §12.21 Conditional operator")]
    public Task EvaluationOrderConditionalBranch()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-conditional-branch")
            .Named("computed")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The delegate field is read before its argument, and the argument replaces it.
    [Fact]
    [Spec("C# spec §12.8.10.4 Delegate invocations")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrderDelegateReadBeforeArgument()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-delegate-read-before-argument")
            .Named("replaced")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The first call has an effect, so the second must not run before it.
    [Fact]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrderEarlierOperandWithEffect()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-earlier-operand-with-effect")
            .Named("second")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The field is read before Bump changes it.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §15.5.2 Static and instance fields")]
    public Task EvaluationOrderFieldChangedBySelection()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-field-changed-by-selection")
            .Named("bumped")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // An object initializer runs after the constructor, which logs first.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task EvaluationOrderInitializer()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-initializer")
            .Named("computed")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The lambda the selection calls assigns the local that is read first.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrderLocalAssignedByClosure()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-local-assigned-by-closure")
            .Named("stepped")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // A clause of the query, which the call runs, assigns the local that is read before the call.
    [Fact]
    [Spec("C# spec §12.23 Query expressions")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrderLocalAssignedByQuery()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-local-assigned-by-query")
            .Named("stepped")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The right operand runs only when the left is null.
    [Fact]
    [Spec("C# spec §12.18 The null coalescing operator")]
    public Task EvaluationOrderNullCoalescing()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-null-coalescing")
            .Named("fallback")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The arguments of a null-conditional call are not evaluated when the receiver is null.
    [Fact]
    [Spec("C# spec §12.8.8 Null conditional member access")]
    public Task EvaluationOrderNullConditional()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-null-conditional")
            .Named("argument")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The receiver field is read before the argument, and the argument replaces it.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task EvaluationOrderReceiverBeforeArgument()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-receiver-before-argument")
            .Named("replaced")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The right operand runs only when the left is true.
    [Fact]
    [Spec("C# spec §12.17.2 Boolean conditional logical operators")]
    public Task EvaluationOrderShortCircuit()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-short-circuit")
            .Named("called")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The condition of a for loop is evaluated before every iteration.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task ForCondition()
        => ExtractVariableCase.InDirectory("refuse/for-condition")
            .Named("bound")
            .ExpectRefusal("invalid-selection")
            .NaiveShouldFail()
            .RunAsync();

    // As a var local it would be a string, which does not convert to FormattableString the way the interpolated string does.
    [Fact]
    [Spec("C# spec §10.2.5 Implicit interpolated string conversions")]
    public Task InterpolatedStringTargetTyped()
        => ExtractVariableCase.InDirectory("refuse/interpolated-string-target-typed")
            .Named("text")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // A keyword can't name a variable.
    [Fact]
    [Spec("C# spec §6.4.4 Keywords")]
    public Task KeywordName()
        => ExtractVariableCase.InDirectory("refuse/keyword-name")
            .Named("class")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // The lambda body runs when the lambda is called, which can be never or many times, and it reads the lambda's parameter.
    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task LambdaBody()
        => ExtractVariableCase.InDirectory("refuse/lambda-body")
            .Named("incremented")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    // A lambda has no type of its own; its delegate type comes from where it is used.
    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    public Task LambdaTargetTyped()
        => ExtractVariableCase.InDirectory("refuse/lambda-target-typed")
            .Named("function")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // The name is already a local in the block.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    public Task NameAlreadyDeclared()
        => ExtractVariableCase.InDirectory("refuse/name-already-declared")
            .Named("existing")
            .ExpectRefusal("would-introduce-errors")
            .NaiveShouldFail()
            .RunAsync();

    // A local named total would hide the field of that name that the statement reads.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task NameCapturesField()
        => ExtractVariableCase.InDirectory("refuse/name-captures-field")
            .Named("Total")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The operands b and c of a + b + c are not an expression, because addition groups to the left.
    [Fact]
    [Spec("C# spec §12.4.2 Operator precedence and associativity")]
    public Task PartialExpression()
        => ExtractVariableCase.InDirectory("refuse/partial-expression")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // A query clause runs once per element and reads the range variable.
    [Fact]
    [Spec("C# spec §12.23 Query expressions")]
    [Spec("C# spec §12.23.3 Query expression translation")]
    public Task QueryExpression()
        => ExtractVariableCase.InDirectory("refuse/query-expression")
            .Named("doubled")
            .ExpectRefusal("expression-tree-or-query")
            .NaiveShouldFail()
            .RunAsync();

    // The call returns a reference, and a local would copy the value it refers to.
    [Fact]
    [Spec("C# spec §15.6.1 Methods")]
    [Spec("C# spec §13.6.2.4 Explicitly typed ref local variable declarations")]
    public Task RefReturn()
        => ExtractVariableCase.InDirectory("refuse/ref-return")
            .Named("slot")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // Move would run on the copy a local holds.
    [Fact]
    [Spec("C# spec §12.2 Expression classifications")]
    [Spec("C# spec §16.8 Class and struct differences")]
    public Task StructVariableReceiver()
        => ExtractVariableCase.InDirectory("refuse/struct-variable-receiver")
            .Named("copy")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The condition is evaluated before every iteration, so one evaluation before the loop would not do.
    [Fact]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task WhileCondition()
        => ExtractVariableCase.InDirectory("refuse/while-condition")
            .Named("bound")
            .ExpectRefusal("invalid-selection")
            .NaiveShouldFail()
            .RunAsync();

    // Replacing a whole statement expression leaves the local's name alone on its line, which is not a statement.
    [Fact]
    [Spec("C# spec §13.7 Expression statements")]
    public Task WholeExpressionStatement()
        => ExtractVariableCase.InDirectory("refuse/whole-expression-statement")
            .Named("called")
            .ExpectRefusal("would-introduce-errors")
            .NaiveShouldFail()
            .RunAsync();

    // The call is left out with its argument, so `Next` is not called; before the statement, it would be.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallArgument()
        => ExtractVariableCase.InDirectory("refuse/conditional-call-argument")
            .Named("next")
            .ExpectRefusal("conditional-call")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes 1 and 2 to `Slice`, but has to read the length to do that for a value of type `Range`.
    [Fact]
    [Spec("C# spec §12.8.12.3 Indexer access")]
    public Task RangeOfImplicitIndexer()
        => ExtractVariableCase.InDirectory("refuse/range-of-implicit-indexer")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // The call changes the struct that the pointer refers to, and would change the copy in the local instead.
    [Fact]
    [Spec("C# spec §24.6.2 Pointer indirection")]
    public Task DereferencedPointer()
        => ExtractVariableCase.InDirectory("refuse/dereferenced-pointer")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // Parentheses around an array element do not make it a value, so the call changes the element.
    [Fact]
    [Spec("C# spec §12.8.5 Parenthesized expressions")]
    public Task ParenthesizedStructVariable()
        => ExtractVariableCase.InDirectory("refuse/parenthesized-struct-variable")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The type parameter stands for a struct here, which the call changes in place.
    [Fact]
    [Spec("C# spec §8.5 Type parameters")]
    public Task VariableOfTypeParameter()
        => ExtractVariableCase.InDirectory("refuse/variable-of-type-parameter")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The property that the pattern reads has a `ref` receiver, so it changes the variable that is read before it.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task EvaluationOrderVariableChangedByPattern()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-variable-changed-by-pattern")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The handler says that it does not want the holes, so the call in one never runs.
    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task EvaluationOrderInterpolatedStringHandler()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-interpolated-string-handler")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The first hole is made into text before the second one is evaluated, which changes the object in the first.
    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task EvaluationOrderEarlierHoleFormatted()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-earlier-hole-formatted")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // An argument of `nameof` is not evaluated, so its receiver can be null.
    [Fact]
    [Spec("C# spec §12.8.23 The nameof operator")]
    public Task EvaluationOrderNameOf()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-nameof")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The method sees its own change to the field through the reference; a local would not show it.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task VariablePassedByIn()
        => ExtractVariableCase.InDirectory("refuse/variable-passed-by-in")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // A member of a value type gets a reference to the field, and reads it after the argument changed it.
    [Fact]
    [Spec("C# spec §12.6.6 Function member invocation")]
    public Task VariableReceiverReadAfterArgument()
        => ExtractVariableCase.InDirectory("refuse/variable-receiver-read-after-argument")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The extension takes its receiver by reference and changes it.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task VariableReceiverOfRefExtension()
        => ExtractVariableCase.InDirectory("refuse/variable-receiver-of-ref-extension")
            .ExpectRefusal("selection-is-variable")
            .NaiveShouldFail()
            .RunAsync();

    // The runtime converts the constant 5 to a byte, but not a variable that holds it.
    [Fact]
    [Spec("C# spec §10.2.11 Implicit constant expression conversions")]
    public Task ConstantInDynamicCall()
        => ExtractVariableCase.InDirectory("refuse/constant-in-dynamic-call")
            .ExpectRefusal("binding-would-change")
            .NaiveShouldFail()
            .RunAsync();

    // The new variable has no line to go on.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task StatementSharesLine()
        => ExtractVariableCase.InDirectory("refuse/statement-shares-line")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // A span may refer to memory that does not outlive the statement, so the tool makes no variable for one.
    [Fact]
    [Spec("C# spec §16.2.3 Ref modifier")]
    public Task RefStruct()
        => ExtractVariableCase.InDirectory("refuse/ref-struct")
            .ExpectRefusal("target-typed-expression")
            .RunAsync();

    // The selection is a type, not a value.
    [Fact]
    [Spec("C# spec §12.8.7 Member access")]
    public Task TypeName()
        => ExtractVariableCase.InDirectory("refuse/type-name")
            .ExpectRefusal("invalid-selection")
            .NaiveShouldFail()
            .RunAsync();

    // The argument is a copy of the struct, taken before the call that changes it.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    public Task EvaluationOrderStructThisReadBefore()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-struct-this-read-before")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The parameter is a reference to the field that the call changes.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task EvaluationOrderInParameterReadBefore()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-in-parameter-read-before")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // A constant int converts to byte if it fits, and a local of type int does not convert at all.
    [Fact]
    [Spec("C# spec §10.2.11 Implicit constant expression conversions")]
    public Task ConstantConversion()
        => ExtractVariableCase.InDirectory("refuse/constant-conversion")
            .Named("three")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // A user-defined conversion runs code of the program, so this is refused conservatively.
    [Fact]
    [Spec("C# spec §10.5.4 User-defined implicit conversions")]
    public Task UserDefinedConversion()
        => ExtractVariableCase.InDirectory("refuse/user-defined-conversion")
            .Named("three")
            .ExpectRefusal("target-typed-expression")
            .RunAsync();

    // A tuple literal converts each element right after evaluating it; a tuple in a local would be converted after both.
    [Fact]
    [Spec("C# spec §10.2.13 Implicit tuple conversions")]
    public Task TupleLiteralConverted()
        => ExtractVariableCase.InDirectory("refuse/tuple-literal-converted")
            .Named("steps")
            .ExpectRefusal("target-typed-expression")
            .NaiveShouldFail()
            .RunAsync();

    // A `foreach` calls `GetEnumerator` on a struct variable itself, and not on a copy, so a struct is refused conservatively.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task ForeachOverStruct()
        => ExtractVariableCase.InDirectory("refuse/foreach-over-struct")
            .Named("numbers")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // The right side of `??=` is evaluated only when the variable is null.
    [Fact]
    [Spec("C# spec §12.21.4 Compound assignment")]
    public Task EvaluationOrderCoalesceAssignment()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-coalesce-assignment")
            .Named("extracted")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The first argument is a literal, but converting it runs code before the second is evaluated.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §10.5.4 User-defined implicit conversions")]
    public Task EvaluationOrderConvertedArgument()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-converted-argument")
            .Named("extracted")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The left operand is converted by the program before the right one is evaluated.
    [Fact]
    [Spec("C# spec §12.4.1 General")]
    [Spec("C# spec §10.5.4 User-defined implicit conversions")]
    public Task EvaluationOrderConvertedOperand()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-converted-operand")
            .Named("extracted")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // A tuple literal converts its first element before it evaluates the second.
    [Fact]
    [Spec("C# spec §10.2.13 Implicit tuple conversions")]
    public Task EvaluationOrderConvertedTupleElement()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-converted-tuple-element")
            .Named("extracted")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // Making the delegate fails for a null object before the second argument is evaluated.
    [Fact]
    [Spec("C# spec §10.8 Method group conversions")]
    public Task EvaluationOrderMethodGroupOfNull()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-method-group-of-null")
            .Named("extracted")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // No part of the class gives the method a body, so its call is left out with its argument.
    [Fact]
    [Spec("C# spec §15.6.9 Partial methods")]
    public Task PartialMethodArgument()
        => ExtractVariableCase.InDirectory("refuse/partial-method-argument")
            .Named("extracted")
            .ExpectRefusal("conditional-call")
            .NaiveShouldFail()
            .RunAsync();

    // The deconstruction writes to the element, and would write to the local instead.
    [Fact]
    [Spec("C# spec §12.7 Deconstruction")]
    public Task DeconstructionTarget()
        => ExtractVariableCase.InDirectory("refuse/deconstruction-target")
            .Named("first")
            .ExpectRefusal("invalid-selection")
            .NaiveShouldFail()
            .RunAsync();

    // The conditional chooses a variable, which is assigned through the parentheses.
    [Fact]
    [Spec("C# spec §12.20 Conditional operator")]
    public Task RefConditionalTarget()
        => ExtractVariableCase.InDirectory("refuse/ref-conditional-target")
            .Named("chosen")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The method changes the struct that the conditional chooses, and would change a copy.
    [Fact]
    [Spec("C# spec §12.20 Conditional operator")]
    public Task RefConditionalReceiver()
        => ExtractVariableCase.InDirectory("refuse/ref-conditional-receiver")
            .Named("chosen")
            .ExpectRefusal("ref-or-pointer-across-boundary")
            .NaiveShouldFail()
            .RunAsync();

    // The sizes of an array are evaluated from left to right, and both read the same input.
    [Fact]
    [Spec("C# spec §12.8.17.5 Array creation expressions")]
    public Task EvaluationOrderEarlierArraySize()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-earlier-array-size")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The left operand of a concatenation is made into text before the right one is evaluated.
    [Fact]
    [Spec("C# spec §12.10.5 Addition operator")]
    public Task EvaluationOrderEarlierOperandMadeIntoText()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-earlier-operand-made-into-text")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The text of a number depends on the current culture, which the right operand changes.
    [Fact]
    [Spec("C# spec §12.10.5 Addition operator")]
    public Task EvaluationOrderEarlierNumberMadeIntoText()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-earlier-number-made-into-text")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The collection for the `params` parameter is made before its elements are evaluated.
    [Fact]
    [Spec("C# spec §15.6.2.4 Parameter arrays")]
    public Task EvaluationOrderParamsCollectionMade()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-params-collection-made")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The conversion of the tuple converts an element with an operator of the program, before the next argument.
    [Fact]
    [Spec("C# spec §10.2.13 Implicit tuple conversions")]
    public Task EvaluationOrderConvertedTupleVariable()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-converted-tuple-variable")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The type parameter is a struct, and the call changes the variable, of which the first argument is a copy.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task EvaluationOrderTypeParameterChangedByMember()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-type-parameter-changed-by-member")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The span refers to the inline array, of which the first argument is a copy.
    [Fact]
    [Spec("C# spec §10.2.8 Implicit reference conversions")]
    public Task EvaluationOrderInlineArrayChangedThroughSpan()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-inline-array-changed-through-span")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The pattern calls a getter that changes the struct, of which the first argument is a copy.
    [Fact]
    [Spec("C# spec §11.2.6 Property pattern")]
    public Task EvaluationOrderStructChangedByPattern()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-struct-changed-by-pattern")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // Another configuration has an argument before the selection, which is evaluated first.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ArgumentInOtherConfiguration()
        => ExtractVariableCase.InDirectory("refuse/argument-in-other-configuration")
            .Named("next")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // A deconstruction finds its targets first, so the index fails before the call runs.
    [Fact]
    [Spec("C# spec §12.24.3 Deconstructing assignment")]
    public Task EvaluationOrderDeconstructionIntoElement()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-deconstruction-into-element")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The constructor calls the method, and assigns the field while the method waits.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task EvaluationOrderReadonlyFieldBeforeAwait()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-readonly-field-before-await")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The constructor keeps a reference to the readonly field, which the selection writes through.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task EvaluationOrderReadonlyFieldWithReference()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-readonly-field-with-reference")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // Both arguments fail, and the first one decides with which exception.
    [Fact]
    [Spec("C# spec §12.10.3 Division operator")]
    public Task EvaluationOrderBothMayFail()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-both-may-fail")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The property is written like one that only reads a field, but another class overrides it.
    [Fact]
    [Spec("C# spec §15.7.6 Virtual, sealed, override, and abstract accessors")]
    public Task EvaluationOrderOverriddenProperty()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-overridden-property")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The operator belongs to the program, though it adds a string and returns one.
    [Fact]
    [Spec("C# spec §12.4.5 Binary operator overload resolution")]
    public Task EvaluationOrderOperatorThatReturnsString()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-operator-that-returns-string")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The method could change the readonly field, so it gets a copy, which is made before the argument is evaluated.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task EvaluationOrderCopiedStructReceiver()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-copied-struct-receiver")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The object initializer waits for the task that the call completes, and only then writes the property.
    [Fact]
    [Spec("C# spec §12.9.9 Await expressions")]
    public Task EvaluationOrderInitializerThatWaits()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-initializer-that-waits")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // `HasFlag` is inherited and not virtual, so the value is boxed before the argument is evaluated.
    [Fact]
    [Spec("C# spec §12.8.10.2.2 Invocations on boxed instances")]
    public Task EvaluationOrderBoxedReceiver()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-boxed-receiver")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // A call of a base member of a struct boxes the struct before the argument is evaluated.
    [Fact]
    [Spec("C# spec §12.8.10.2.2 Invocations on boxed instances")]
    public Task EvaluationOrderBaseCallInStruct()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-base-call-in-struct")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The constructor passes the readonly field by reference, and the call writes it while the constructor waits.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task EvaluationOrderReadonlyFieldLentByConstructor()
        => ExtractVariableCase.InDirectory("refuse/evaluation-order-readonly-field-lent-by-constructor")
            .Named("value")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();

    // The SDK does not define `LINUX`, so the project does, and may do it in one configuration only.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ArgumentOnAnotherPlatform()
        => ExtractVariableCase.InDirectory("refuse/argument-on-another-platform")
            .Named("value")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Only the name of a member is no expression that the compiler evaluates.
    [Fact]
    [Spec("C# spec §12.8.7 Member access")]
    public Task NameOfMemberAlone()
        => ExtractVariableCase.InDirectory("refuse/name-of-member-alone")
            .ExpectRefusal("evaluation-order")
            .NaiveShouldFail()
            .RunAsync();
}

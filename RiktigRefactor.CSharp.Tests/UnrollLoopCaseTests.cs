using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class UnrollLoopCaseTests
{
    // Each element becomes one block that declares the iteration variable afresh, in order.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §12.8.17.5 Array creation expressions")]
    public Task ForeachLiteralInts()
        => UnrollLoopCase.InDirectory("foreach/literal-ints")
            .RunAsync();

    // The elements keep their order and their type.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task ForeachStringsInOrder()
        => UnrollLoopCase.InDirectory("foreach/strings-in-order")
            .RunAsync();

    // `new int[] { ... }` and an explicitly typed loop variable, with a negative literal.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §12.8.17.5 Array creation expressions")]
    public Task ForeachExplicitArrayType()
        => UnrollLoopCase.InDirectory("foreach/explicit-array-type")
            .RunAsync();

    // Each copy is a block, so the local the body declares is declared once per block; pasting the copies side by side would declare it twice.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §7.7 Scopes")]
    public Task ForeachBodyDeclaresLocals()
        => UnrollLoopCase.InDirectory("foreach/body-declares-locals")
            .NaiveShouldFail()
            .RunAsync();

    // Each iteration has its own variable, so each lambda keeps its own number.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task ForeachClosuresCaptureEachVariable()
        => UnrollLoopCase.InDirectory("foreach/closures-capture-each-variable")
            .RunAsync();

    // A body that is not a block is wrapped in one.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task ForeachStatementBody()
        => UnrollLoopCase.InDirectory("foreach/statement-body")
            .RunAsync();

    // A `break` of a loop or switch nested in the body doesn't leave the unrolled loop, so it is copied as it is.
    [Fact]
    [Spec("C# spec §13.10.2 The break statement")]
    [Spec("C# spec §13.8.3 The switch statement")]
    public Task ForeachBreakInNestedLoop()
        => UnrollLoopCase.InDirectory("foreach/break-in-nested-loop")
            .RunAsync();

    // A `return` in the body still returns from the method on the iteration that reaches it.
    [Fact]
    [Spec("C# spec §13.10.5 The return statement")]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task ForeachReturnInBody()
        => UnrollLoopCase.InDirectory("foreach/return-in-body")
            .RunAsync();

    // The variable is declared once before the first copy, and each later copy is preceded by an assignment of its value.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task ForAscending()
        => UnrollLoopCase.InDirectory("for/ascending")
            .RunAsync();

    // `var`, `>=` and `-= 5`: the values are 10, 5 and 0.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task ForDescendingWithStep()
        => UnrollLoopCase.InDirectory("for/descending-with-step")
            .RunAsync();

    // `<=` includes the bound, and `++i` steps like `i++`.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    [Spec("C# spec §12.9.6 Prefix increment and decrement operators")]
    public Task ForInclusiveBoundPrefixIncrement()
        => UnrollLoopCase.InDirectory("for/inclusive-bound-prefix-increment")
            .RunAsync();

    // `>` excludes the bound, and `i--` counts down.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task ForGreaterThanDecrement()
        => UnrollLoopCase.InDirectory("for/greater-than-decrement")
            .RunAsync();

    // Each copy is in a nested block, so the local the body declares is declared once per block.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    [Spec("C# spec §7.7 Scopes")]
    public Task ForBodyDeclaresLocals()
        => UnrollLoopCase.InDirectory("for/body-declares-locals")
            .NaiveShouldFail()
            .RunAsync();

    // A `for` variable is one variable shared by all iterations (the specification page says each iteration has its own), so every lambda sees the value the loop ended with, 3; the unrolled code assigns 3 after the last copy. LINQ to Objects never compares the delegates.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task ForClosuresShareTheVariable()
        => UnrollLoopCase.InDirectory("for/closures-share-the-variable")
            .NaiveShouldFail()
            .RunAsync();

    // A body that is not a block is wrapped in one.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task ForStatementBody()
        => UnrollLoopCase.InDirectory("for/statement-body")
            .RunAsync();

    // The trace shows the body runs once per iteration, in order, before the code after the loop.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task ForEvaluationOrder()
        => UnrollLoopCase.InDirectory("for/evaluation-order")
            .RunAsync();

    // The cursor may be anywhere in the header, not only on the keyword.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task ForCursorInsideHeader()
        => UnrollLoopCase.InDirectory("for/cursor-inside-header")
            .RunAsync();

    // A `return` in the body still returns on the iteration that reaches it, and no later copy runs.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    [Spec("C# spec §13.10.5 The return statement")]
    public Task ForReturnInBody()
        => UnrollLoopCase.InDirectory("for/return-in-body")
            .RunAsync();

    // Only `for` and `foreach` are unrolled.
    [Fact]
    [Spec("C# spec §13.9.2 The while statement")]
    public Task NoSymbolWhileLoop()
        => UnrollLoopCase.InDirectory("refuse/no-symbol-while-loop")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.7 Expression statements")]
    public Task NoSymbolNotALoop()
        => UnrollLoopCase.InDirectory("refuse/no-symbol-not-a-loop")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // The cursor must be on the header, not in the body.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task NoSymbolCursorInBody()
        => UnrollLoopCase.InDirectory("refuse/no-symbol-cursor-in-body")
            .ExpectRefusal("no-symbol")
            .RunAsync();

    // The array's elements are calls, which run before the body starts; one copy per element with the call inside would interleave them with the body (the trace shows the order).
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §12.8.17.5 Array creation expressions")]
    public Task UnsupportedLoopNonLiteralElements()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-non-literal-elements")
            .ExpectRefusal("unsupported-loop")
            .NaiveShouldFail()
            .RunAsync();

    // The elements are not written out in the loop.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task UnsupportedLoopVariableArray()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-variable-array")
            .ExpectRefusal("unsupported-loop")
            .RunAsync();

    // Only arrays are unrolled.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task UnsupportedLoopList()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-list")
            .ExpectRefusal("unsupported-loop")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task UnsupportedLoopAwaitForeach()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-await-foreach")
            .ExpectRefusal("unsupported-loop")
            .RunAsync();

    // The loop variable is `long` but the elements are `int`, so each element is converted; a declaration with the literal's text would multiply as `int`.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    public Task UnsupportedLoopConversionToWiderType()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-conversion-to-wider-type")
            .ExpectRefusal("unsupported-loop")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task UnsupportedLoopNonLiteralBound()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-non-literal-bound")
            .ExpectRefusal("unsupported-loop")
            .RunAsync();

    // A named constant is not a literal, so the count isn't known from the loop's text alone.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task UnsupportedLoopConstantBoundName()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-constant-bound-name")
            .ExpectRefusal("unsupported-loop")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task UnsupportedLoopOtherIncrement()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-other-increment")
            .ExpectRefusal("unsupported-loop")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task UnsupportedLoopTwoVariables()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-two-variables")
            .ExpectRefusal("unsupported-loop")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task UnsupportedLoopVariableDeclaredBeforeLoop()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-variable-declared-before-loop")
            .ExpectRefusal("unsupported-loop")
            .RunAsync();

    // A `goto` may target the label, which is on the loop.
    [Fact]
    [Spec("C# spec §13.5 Labeled statements")]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task UnsupportedLoopLabeledLoop()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-labeled-loop")
            .ExpectRefusal("unsupported-loop")
            .RunAsync();

    // A loop that never runs is refused rather than deleted.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task IterationCountZeroIterations()
        => UnrollLoopCase.InDirectory("refuse/iteration-count-zero-iterations")
            .ExpectRefusal("iteration-count")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task IterationCountMoreThanTen()
        => UnrollLoopCase.InDirectory("refuse/iteration-count-more-than-ten")
            .ExpectRefusal("iteration-count")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task IterationCountElevenElements()
        => UnrollLoopCase.InDirectory("refuse/iteration-count-eleven-elements")
            .ExpectRefusal("iteration-count")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task IterationCountEmptyArray()
        => UnrollLoopCase.InDirectory("refuse/iteration-count-empty-array")
            .ExpectRefusal("iteration-count")
            .RunAsync();

    // The body's `i++` changes which values the later iterations see.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    [Spec("C# spec §12.24.2 Simple assignment")]
    public Task LoopVariableAssignedSkipsAValue()
        => UnrollLoopCase.InDirectory("refuse/loop-variable-assigned-skips-a-value")
            .ExpectRefusal("loop-variable-assigned")
            .NaiveShouldFail()
            .RunAsync();

    // Passing the variable by `ref` lets the callee assign it.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    [Spec("C# spec §15.6.2.3.3 Reference parameters")]
    public Task LoopVariableAssignedPassedByRef()
        => UnrollLoopCase.InDirectory("refuse/loop-variable-assigned-passed-by-ref")
            .ExpectRefusal("loop-variable-assigned")
            .NaiveShouldFail()
            .RunAsync();

    // The `break` leaves the loop; copies in separate blocks would not stop.
    [Fact]
    [Spec("C# spec §13.10.2 The break statement")]
    public Task NonLocalControlFlowBreak()
        => UnrollLoopCase.InDirectory("refuse/non-local-control-flow-break")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.10.3 The continue statement")]
    public Task NonLocalControlFlowContinue()
        => UnrollLoopCase.InDirectory("refuse/non-local-control-flow-continue")
            .ExpectRefusal("non-local-control-flow")
            .NaiveShouldFail()
            .RunAsync();

    // The `goto` targets a label that each copy of the body would declare. The implementation refuses it as an unsupported construct, because the label is not copied (see the report).
    [Fact]
    [Spec("C# spec §13.10.4 The goto statement")]
    [Spec("C# spec §13.5 Labeled statements")]
    public Task NonLocalControlFlowGotoInBody()
        => UnrollLoopCase.InDirectory("refuse/non-local-control-flow-goto-in-body")
            .ExpectRefusal("non-local-control-flow")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.20 Query expressions")]
    public Task UnsupportedConstructQueryExpression()
        => UnrollLoopCase.InDirectory("refuse/unsupported-construct-query-expression")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.8.17.7 Anonymous object creation expressions")]
    public Task UnsupportedConstructAnonymousType()
        => UnrollLoopCase.InDirectory("refuse/unsupported-construct-anonymous-type")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.5 Pre-processing directives")]
    public Task UnsupportedConstructPreprocessorDirective()
        => UnrollLoopCase.InDirectory("refuse/unsupported-construct-preprocessor-directive")
            .ExpectRefusal("unsupported-construct")
            .RunAsync();

    // The comment goes away with the header, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentInHeader()
        => UnrollLoopCase.InDirectory("for/comment-in-header")
            .RunAsync();

    // The compiler makes one delegate for the lambda, and would make one for each copy.
    [Fact]
    [Spec("C# spec §12.21.6 Evaluation of anonymous function conversions to delegate types")]
    public Task LambdaIdentity()
        => UnrollLoopCase.InDirectory("refuse/method-identity-observable-lambda")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // Delegates of one lambda with the same target are equal, so the second one removes the first.
    [Fact]
    [Spec("C# spec §21.9.1 Delegate equality operators")]
    public Task LambdaCapturingThis()
        => UnrollLoopCase.InDirectory("refuse/method-identity-observable-lambda-capturing-this")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // All iterations of a `for` loop share its variable, so their delegates have the same target and are equal.
    [Fact]
    [Spec("C# spec §21.9.1 Delegate equality operators")]
    public Task LambdaCapturingForVariable()
        => UnrollLoopCase.InDirectory("refuse/method-identity-observable-lambda-capturing-for-variable")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // Each copy of the body would have a local function of its own.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunctionIdentity()
        => UnrollLoopCase.InDirectory("refuse/method-identity-observable-local-function")
            .ExpectRefusal("method-identity-observable")
            .NaiveShouldFail()
            .RunAsync();

    // Each iteration has a variable of its own, so the delegates are different already.
    [Fact]
    [Spec("C# spec §12.21.6 Evaluation of anonymous function conversions to delegate types")]
    public Task LambdaCapturingLoopVariable()
        => UnrollLoopCase.InDirectory("foreach/lambda-capturing-loop-variable")
            .RunAsync();

    // The extension changes the loop variable, so the loop runs only twice.
    [Fact]
    [Spec("C# feature: extension members")]
    public Task LoopVariableAssignedByRefExtension()
        => UnrollLoopCase.InDirectory("refuse/loop-variable-assigned-by-ref-extension")
            .ExpectRefusal("loop-variable-assigned")
            .NaiveShouldFail()
            .RunAsync();

    // A variable whose initialization is skipped still has what the iteration before left in it.
    [Fact]
    [Spec("C# spec §9.2.9.1 General (local variables)")]
    public Task UnsupportedConstructSkippedInitialization()
        => UnrollLoopCase.InDirectory("refuse/unsupported-construct-skipped-initialization")
            .ExpectRefusal("unsupported-construct")
            .NaiveShouldFail()
            .RunAsync();

    // The directive in the header would go with it.
    [Fact]
    [Spec("C# spec §6.5.6 Conditional compilation directives")]
    public Task PreprocessorRegionInHeader()
        => UnrollLoopCase.InDirectory("refuse/preprocessor-region-in-header")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // Only the first copy would be the body of the `if`.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task UnsupportedLoopBodyWithoutBraces()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-body-without-braces")
            .ExpectRefusal("unsupported-loop")
            .NaiveShouldFail()
            .RunAsync();

    // The text of the argument has the indentation of its second line, which would change.
    [Fact]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfoArgumentSpansLines()
        => UnrollLoopCase.InDirectory("refuse/caller-info-argument-spans-lines")
            .ExpectRefusal("caller-info")
            .NaiveShouldFail()
            .RunAsync();

    // A condition with `!=` is not one that the tool counts.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task UnsupportedLoopNotEqual()
        => UnrollLoopCase.InDirectory("refuse/unsupported-loop-not-equal")
            .ExpectRefusal("unsupported-loop")
            .RunAsync();
}

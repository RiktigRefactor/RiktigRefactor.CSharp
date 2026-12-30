using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Extract Variable with <c>allOccurrences</c>, <c>additionalOccurrences</c> and <c>allowFewerEvaluations</c>.</summary>
public class OccurrencesExtractVariableCaseTests
{
    // The selection is not the first, and formatting, comments and parentheses make no difference.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task EveryOccurrence()
        => ExtractVariableCase.InDirectory("success/every-occurrence")
            .ReplacingAll(4)
            .RunAsync();

    // One is a success too.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task OnlyOccurrence()
        => ExtractVariableCase.InDirectory("success/only-occurrence")
            .ReplacingAll(1)
            .RunAsync();

    // Only what runs between the occurrences matters; an assignment runs after its value.
    [Fact]
    [Spec("C# spec §12.21 Assignment operators")]
    public Task ChangedBeforeFirstAndAfterLast()
        => ExtractVariableCase.InDirectory("success/changed-before-first-and-after-last")
            .ReplacingAll(2)
            .RunAsync();

    // The lambda has a parameter of that name, another object a member, and a string only the text.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task SameTextWithAnotherMeaning()
        => ExtractVariableCase.InDirectory("success/same-text-with-another-meaning")
            .ReplacingAll(2)
            .ExpectSimilarAt("Program.cs:13")
            .RunAsync();

    // A written `this.` or name of a type makes no difference.
    [Fact]
    [Spec("C# spec §12.8.7 Member access")]
    public Task MembersWithAndWithoutQualifier()
        => ExtractVariableCase.InDirectory("success/members-with-and-without-qualifier")
            .AllowingFewerEvaluations()
            .ReplacingAll(2)
            .RunAsync();

    // It is no occurrence, but the result says where it is.
    [Fact]
    [Spec("C# spec §12.10.2 Multiplication operator")]
    public Task OperandsTheOtherWayAround()
        => ExtractVariableCase.InDirectory("success/operands-the-other-way-around")
            .ReplacingAll(2)
            .ExpectSimilarAt("Program.cs:9")
            .RunAsync();

    // Nothing writes it once the class is initialized.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task StaticReadonlyField()
        => ExtractVariableCase.InDirectory("success/static-readonly-field")
            .ReplacingAll(2)
            .RunAsync();

    // No call can change a local variable that nothing captures.
    [Fact]
    [Spec("C# spec §9.2.9 Local variables")]
    public Task CallsBetweenReadsOfVariables()
        => ExtractVariableCase.InDirectory("success/calls-between-reads-of-variables")
            .ReplacingAll(2)
            .RunAsync();

    // Assignments of locals, arithmetic and code that leaves the function change no object.
    [Fact]
    [Spec("C# spec §15.7.4 Automatically implemented properties")]
    public Task PropertyWithHarmlessCodeBetween()
        => ExtractVariableCase.InDirectory("success/property-with-harmless-code-between")
            .ReplacingAll(2)
            .RunAsync();

    // Only one of the branches runs, so the call runs after every occurrence that does.
    [Fact]
    [Spec("C# spec §12.18 Conditional operator")]
    public Task CallInOtherBranchOfConditional()
        => ExtractVariableCase.InDirectory("success/call-in-other-branch-of-conditional")
            .ReplacingAll(2)
            .RunAsync();

    // The call is in a branch of both, and an occurrence in the other of each.
    [Fact]
    [Spec("C# spec §12.18 Conditional operator")]
    public Task CallInInnerBranchOfNestedConditional()
        => ExtractVariableCase.InDirectory("success/call-in-inner-branch-of-nested-conditional")
            .ReplacingAll(3)
            .RunAsync();

    // Each call runs after its own argument, and the other argument is not evaluated.
    [Fact]
    [Spec("C# spec §12.18 Conditional operator")]
    public Task CallsWithOccurrencesInBothBranches()
        => ExtractVariableCase.InDirectory("success/calls-with-occurrences-in-both-branches")
            .ReplacingAll(3)
            .RunAsync();

    // The change is in the branch without an occurrence.
    [Fact]
    [Spec("C# spec §12.18 Conditional operator")]
    public Task VariableChangedInOtherBranchOfConditional()
        => ExtractVariableCase.InDirectory("success/variable-changed-in-other-branch-of-conditional")
            .ReplacingAll(2)
            .RunAsync();

    // The condition of an `else if` is in the other branch too.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task CallInOtherBranchOfIf()
        => ExtractVariableCase.InDirectory("success/call-in-other-branch-of-if")
            .ReplacingAll(3)
            .RunAsync();

    // Nothing ever assigns the variable again, so when the lambda runs makes no difference.
    [Fact]
    [Spec("C# spec §12.21.6 Outer variables")]
    public Task OccurrenceInLambda()
        => ExtractVariableCase.InDirectory("success/occurrence-in-lambda")
            .ReplacingAll(2)
            .RunAsync();

    // They are the same number.
    [Fact]
    [Spec("C# spec §6.4.5.3 Integer literals")]
    public Task LiteralSpelledInOtherWays()
        => ExtractVariableCase.InDirectory("success/literal-spelled-in-other-ways")
            .ReplacingAll(3)
            .RunAsync();

    // Without the parentheses, the name would join the keyword.
    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task ParenthesesNextToKeyword()
        => ExtractVariableCase.InDirectory("success/parentheses-next-to-keyword")
            .ReplacingAll(2)
            .RunAsync();

    // `method` is a keyword only between `[` and `:`, where no expression can stand.
    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task NameThatIsAttributeTarget()
        => ExtractVariableCase.InDirectory("success/name-that-is-attribute-target")
            .Named("method")
            .ReplacingAll(7)
            .RunAsync();

    // The caller names them, and the others stay.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task AdditionalOccurrences()
        => ExtractVariableCase.InDirectory("success/additional-occurrences")
            .RunAsync();

    // The option accepts it, with a warning.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task AdditionalOccurrenceOfCallAllowed()
        => ExtractVariableCase.InDirectory("success/additional-occurrence-of-call-allowed")
            .AllowingFewerEvaluations()
            .RunAsync();

    // Nothing between them runs that could change what the call gives.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task EveryOccurrenceOfCallAllowed()
        => ExtractVariableCase.InDirectory("success/every-occurrence-of-call-allowed")
            .AllowingFewerEvaluations()
            .ReplacingAll(2)
            .RunAsync();

    // The first in the text is evaluated only sometimes, so the variable takes the value at the second.
    [Fact]
    [Spec("C# spec §12.14 Conditional logical operators")]
    public Task FirstOccurrenceNotAlwaysEvaluated()
        => ExtractVariableCase.InDirectory("refuse/first-occurrence-not-always-evaluated")
            .ExpectRefusal("evaluation-order")
            .RunAsync();

    // The last occurrence would get the old value. The first two can be replaced.
    [Fact]
    [Spec("C# spec §12.21 Assignment operators")]
    public Task VariableChangedBetween()
        => ExtractVariableCase.InDirectory("refuse/variable-changed-between")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:10")
            .ExpectSuggestion("--also 9:15-9:23`")
            .RunAsync();

    // The index is evaluated, and changes the variable, before the value on the right.
    [Fact]
    [Spec("C# spec §12.21.2 Simple assignment")]
    public Task VariableChangedInIndexOfTarget()
        => ExtractVariableCase.InDirectory("refuse/variable-changed-in-index-of-target")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:10")
            .RunAsync();

    // The change runs before the occurrence of the next iteration.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task VariableChangedLaterInLoop()
        => ExtractVariableCase.InDirectory("refuse/variable-changed-later-in-loop")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:13")
            .ExpectNoSuggestion()
            .RunAsync();

    // The function can run anywhere.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task VariableChangedByLocalFunction()
        => ExtractVariableCase.InDirectory("refuse/variable-changed-by-local-function")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:10")
            .RunAsync();

    // The variable has another name.
    [Fact]
    [Spec("C# spec §9.2.9 Local variables")]
    public Task VariableChangedThroughReference()
        => ExtractVariableCase.InDirectory("refuse/variable-changed-through-reference")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:9")
            .RunAsync();

    // The jump runs the second occurrence again, after the change below it.
    [Fact]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task VariableChangedBeforeJumpBack()
        => ExtractVariableCase.InDirectory("refuse/variable-changed-before-jump-back")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:13")
            .RunAsync();

    // Another thread writes it, which ends the loop.
    [Fact]
    [Spec("C# spec §15.5.4 Volatile fields")]
    public Task VolatileFieldInLoop()
        => ExtractVariableCase.InDirectory("refuse/volatile-field-in-loop")
            .AllowingFewerEvaluations()
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:10", "Program.cs:11")
            .RunAsync();

    // The function runs while the class is initialized, and the lambda after it.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task StaticReadonlyFieldInLambda()
        => ExtractVariableCase.InDirectory("refuse/static-readonly-field-in-lambda")
            .ReplacingAll()
            .ExpectRefusalAt("occurrence-not-supported", "Program.cs:12")
            .RunAsync();

    // The variable is not assigned in the other branch.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task OccurrenceInOtherBranch()
        => ExtractVariableCase.InDirectory("refuse/occurrence-in-other-branch")
            .ReplacingAll()
            .ExpectRefusalAt("occurrence-not-supported", "Program.cs:13")
            .RunAsync();

    // `+=` reads it, so it would stay behind.
    [Fact]
    [Spec("C# spec §12.21.4 Compound assignment")]
    public Task OccurrenceIsCompoundTarget()
        => ExtractVariableCase.InDirectory("refuse/occurrence-is-compound-target")
            .ReplacingAll()
            .ExpectRefusalAt("occurrence-not-supported", "Program.cs:9")
            .RunAsync();

    // Only constants can stand in a label, and `nameof` gives the text.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    public Task OccurrenceInPatternLabelAndNameof()
        => ExtractVariableCase.InDirectory("refuse/occurrence-in-pattern-label-and-nameof")
            .ReplacingAll()
            .ExpectRefusalAt("occurrence-not-supported", "Program.cs:12", "Program.cs:17", "Program.cs:18")
            .RunAsync();

    // The lambda runs after the change.
    [Fact]
    [Spec("C# spec §12.21.6 Outer variables")]
    public Task OccurrenceInLambdaOfChangedVariable()
        => ExtractVariableCase.InDirectory("refuse/occurrence-in-lambda-of-changed-variable")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:10")
            .RunAsync();

    // A field can change before the lambda runs.
    [Fact]
    [Spec("C# spec §15.5 Fields")]
    public Task OccurrenceOfFieldInLambda()
        => ExtractVariableCase.InDirectory("refuse/occurrence-of-field-in-lambda")
            .ReplacingAll()
            .ExpectRefusalAt("occurrence-not-supported", "Program.cs:10")
            .RunAsync();

    // No call is known to leave the object alone, and the option does not change that.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task CallBetweenReadsOfProperty()
        => ExtractVariableCase.InDirectory("refuse/call-between-reads-of-property")
            .AllowingFewerEvaluations()
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:16")
            .RunAsync();

    // The two variables hold one object.
    [Fact]
    [Spec("C# spec §8.2.1 Reference types: General")]
    public Task PropertyChangedThroughOtherName()
        => ExtractVariableCase.InDirectory("refuse/property-changed-through-other-name")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:15")
            .RunAsync();

    // The indices can be equal.
    [Fact]
    [Spec("C# spec §12.8.12.2 Array access")]
    public Task ElementChangedBetween()
        => ExtractVariableCase.InDirectory("refuse/element-changed-between")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:10")
            .RunAsync();

    // The branch that has the call has an occurrence after it.
    [Fact]
    [Spec("C# spec §12.18 Conditional operator")]
    public Task CallBeforeOccurrenceInSameBranch()
        => ExtractVariableCase.InDirectory("refuse/call-before-occurrence-in-same-branch")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:13")
            .RunAsync();

    // The last occurrence is evaluated after either branch.
    [Fact]
    [Spec("C# spec §12.18 Conditional operator")]
    public Task CallInBranchBeforeOccurrenceAfterConditional()
        => ExtractVariableCase.InDirectory("refuse/call-in-branch-before-occurrence-after-conditional")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:13")
            .RunAsync();

    // The condition runs before both branches.
    [Fact]
    [Spec("C# spec §12.18 Conditional operator")]
    public Task CallInConditionBeforeOccurrenceInBranch()
        => ExtractVariableCase.InDirectory("refuse/call-in-condition-before-occurrence-in-branch")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:13")
            .RunAsync();

    // The next iteration takes the other branch.
    [Fact]
    [Spec("C# spec §12.18 Conditional operator")]
    public Task CallInOtherBranchInLoop()
        => ExtractVariableCase.InDirectory("refuse/call-in-other-branch-in-loop")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:16")
            .RunAsync();

    // The jump goes back to the conditional, which then takes the other branch.
    [Fact]
    [Spec("C# spec §12.18 Conditional operator")]
    public Task VariableChangedInOtherBranchBeforeJumpBack()
        => ExtractVariableCase.InDirectory("refuse/variable-changed-in-other-branch-before-jump-back")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:12")
            .RunAsync();

    // The last occurrence runs after either branch.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task CallInBranchOfIfBeforeLaterOccurrence()
        => ExtractVariableCase.InDirectory("refuse/call-in-branch-of-if-before-later-occurrence")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:15")
            .RunAsync();

    // The program declares the operator.
    [Fact]
    [Spec("C# spec §15.10 Operators")]
    public Task OperatorBetweenReadsOfProperty()
        => ExtractVariableCase.InDirectory("refuse/operator-between-reads-of-property")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:26")
            .RunAsync();

    // Making the hole into text calls `ToString`.
    [Fact]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task StringMadeBetweenReadsOfProperty()
        => ExtractVariableCase.InDirectory("refuse/string-made-between-reads-of-property")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:16")
            .RunAsync();

    // Other code runs while the function waits.
    [Fact]
    [Spec("C# spec §15.14 Async functions")]
    public Task AwaitBetweenReadsOfField()
        => ExtractVariableCase.InDirectory("refuse/await-between-reads-of-field")
            .ReplacingAll()
            .ExpectRefusalAt("variable-may-change", "Program.cs:12")
            .RunAsync();

    // Each makes an array of its own.
    [Fact]
    [Spec("C# spec §12.8.17.4 Array creation expressions")]
    public Task OccurrencesThatMakeObjects()
        => ExtractVariableCase.InDirectory("refuse/occurrences-that-make-objects")
            .ReplacingAll()
            .ExpectRefusalAt("value-not-stable", "Program.cs:7")
            .ExpectSuggestion("--allow-fewer-evaluations")
            .RunAsync();

    // Each makes a string of its own, though with the same text.
    [Fact]
    [Spec("C# spec §12.10.5 Addition operator")]
    public Task OccurrencesThatMakeStrings()
        => ExtractVariableCase.InDirectory("refuse/occurrences-that-make-strings")
            .ReplacingAll()
            .ExpectRefusalAt("value-not-stable", "Program.cs:7")
            .ExpectSuggestion("--allow-fewer-evaluations")
            .RunAsync();

    // Each call gives another number.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task OccurrencesOfCall()
        => ExtractVariableCase.InDirectory("refuse/occurrences-of-call")
            .ReplacingAll()
            .ExpectRefusalAt("value-not-stable", "Program.cs:11")
            .ExpectSuggestion("--allow-fewer-evaluations")
            .RunAsync();

    // Each use changes a copy of its own.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task StructChangedByOneUse()
        => ExtractVariableCase.InDirectory("refuse/struct-changed-by-one-use")
            .ReplacingAll()
            .ExpectRefusalAt("occurrence-not-supported", "Program.cs:21")
            .RunAsync();

    // The names mean the same, but the numbers are not.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task AdditionalOccurrenceDiffers()
        => ExtractVariableCase.InDirectory("refuse/additional-occurrence-differs")
            .ExpectRefusal("occurrence-differs")
            .RunAsync();

    // The option accepts what may change an object, but not a change of a variable.
    [Fact]
    [Spec("C# spec §12.21 Assignment operators")]
    public Task AdditionalOccurrenceAfterChangeAllowed()
        => ExtractVariableCase.InDirectory("refuse/additional-occurrence-after-change-allowed")
            .AllowingFewerEvaluations()
            .ExpectRefusalAt("variable-may-change", "Program.cs:9")
            .RunAsync();

    // An occurrence can be replaced only once.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task AdditionalOccurrenceTwice()
        => ExtractVariableCase.InDirectory("refuse/additional-occurrence-twice")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // Nothing in a query is replaced, as its provider may see the code.
    [Fact]
    [Spec("C# spec §12.23 Query expressions")]
    public Task OccurrenceInQuery()
        => ExtractVariableCase.InDirectory("refuse/occurrence-in-query")
            .ReplacingAll()
            .ExpectRefusalAt("occurrence-not-supported", "Program.cs:10")
            .RunAsync();

    // The sum fails in the `checked` block, and wraps around outside.
    [Fact]
    [Spec("C# spec §12.8.20 The checked and unchecked operators")]
    public Task OccurrenceWithCheckedArithmetic()
        => ExtractVariableCase.InDirectory("refuse/occurrence-with-checked-arithmetic")
            .ReplacingAll()
            .ExpectRefusalAt("occurrence-not-supported", "Program.cs:14")
            .RunAsync();

    // There is no line for the variable, so no occurrence is replaced.
    [Fact]
    [Spec("C# spec §13.6.2 Local variable declarations")]
    public Task EveryOccurrenceInStatementsOnOneLine()
        => ExtractVariableCase.InDirectory("refuse/every-occurrence-in-statements-on-one-line")
            .ReplacingAll()
            .ExpectRefusal("invalid-selection")
            .RunAsync();
}

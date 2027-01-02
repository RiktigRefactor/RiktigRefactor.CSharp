using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class StatementsExtractMethodCaseTests
{
    // A `goto` forward can't run the selection again, so the lambda's `value` is made once either way.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task CapturedDeclarationBeforeForwardGoto()
        => ExtractMethodCase.InDirectory("statements/captured-declaration-before-forward-goto").RunAsync();

    // The label is outside the block that declares `value`, so jumping back enters the block again and makes a new `value`, as each call of the new method does.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task CapturedDeclarationInBlockEnteredAgainByGoto()
        => ExtractMethodCase.InDirectory("statements/captured-declaration-in-block-entered-again-by-goto").RunAsync();

    // Variables the selection declares and the code after it uses are declared at the call site.
    [Fact]
    [Spec("C# spec §12.24.3 Deconstructing assignment")]
    [Spec("C# spec §7.6 Scopes")]
    public Task DeclaredVariableUsedAfter()
        => ExtractMethodCase.InDirectory("statements/declared-variable-used-after").RunAsync();

    // The instance method calls run in an instance method, on the same object.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    public Task InstanceMembers()
        => ExtractMethodCase.InDirectory("statements/instance-members").RunAsync();

    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task KeywordNamedVariable()
        => ExtractMethodCase.InDirectory("statements/keyword-named-variable").RunAsync();

    // The code gets the indentation of its new place, and the text of the strings stays as it is.
    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    [Spec("C# spec §12.8.3 Interpolated string expressions")]
    public Task MultiLineStringsInDeeperBlock()
        => ExtractMethodCase.InDirectory("statements/multi-line-strings-in-deeper-block").RunAsync();

    // The value written in one iteration is read by the next, so it must be returned.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    [Spec("C# spec §12.24.5 Compound assignment")]
    public Task LoopCarriedWrite()
        => ExtractMethodCase.InDirectory("statements/loop-carried-write").RunAsync();

    // An assigned outer variable and a newly declared one are returned together and deconstructed.
    [Fact]
    [Spec("C# spec §12.24.3 Deconstructing assignment")]
    public Task MixedAssignedAndDeclared()
        => ExtractMethodCase.InDirectory("statements/mixed-assigned-and-declared").RunAsync();

    // Indenting the second line of a verbatim string would change the string, so the body keeps its indentation.
    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    public Task MultiLineVerbatimString()
        => ExtractMethodCase.InDirectory("statements/multi-line-verbatim-string").RunAsync();

    // The nested lambda captures only `scale`, which is declared inside the selection, so the capture moves with it.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task NestedLambdaDeclaredInside()
        => ExtractMethodCase.InDirectory("statements/nested-lambda-declared-inside").RunAsync();

    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task NoOutputs()
        => ExtractMethodCase.InDirectory("statements/no-outputs").RunAsync();

    // Roslyn's data flow counts calling a mutating method on a struct local as a write, so the method returns the changed struct.
    [Fact]
    [Spec("C# spec §16.8 Class and struct differences")]
    public Task StructLocalMutatedByMethod()
        => ExtractMethodCase.InDirectory("statements/struct-local-mutated-by-method").RunAsync();

    // A local declared in a `switch` section is in scope in the whole `switch` block, so the one that the next section assigns is declared at the call.
    [Fact]
    [Spec("C# spec §13.8.3 The switch statement")]
    [Spec("C# spec §7.6 Scopes")]
    public Task SwitchSection()
        => ExtractMethodCase.InDirectory("statements/switch-section").RunAsync();

    // A call statement can be the body of an `if` or an `else` without braces, as the selected statement was.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    public Task UnbracedIfBody()
        => ExtractMethodCase.InDirectory("statements/unbraced-if-body").RunAsync();

    // A pattern variable in an unbraced body is scoped to that statement, so it moves with it, and the call declares none.
    [Fact]
    [Spec("C# spec §13.8.2 The if statement")]
    [Spec("C# spec §7.7.1 Scopes")]
    public Task UnbracedIfBodyWithPatternVariable()
        => ExtractMethodCase.InDirectory("statements/unbraced-if-body-with-pattern-variable").RunAsync();

    // The call runs once for each time the loop ran its body.
    [Fact]
    [Spec("C# spec §13.9.4 The for statement")]
    public Task UnbracedLoopBody()
        => ExtractMethodCase.InDirectory("statements/unbraced-loop-body").RunAsync();

    // `result` is not definitely assigned before the selection, so it can't be passed in; the method declares its own and returns it.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task UnassignedVariableAssignedInside()
        => ExtractMethodCase.InDirectory("statements/unassigned-variable-assigned-inside").RunAsync();

    // The spec's example: assigned variables that are read afterwards come back in a tuple.
    [Fact]
    [Spec("C# spec §12.24.3 Deconstructing assignment")]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task WritesReturnedInTuple()
        => ExtractMethodCase.InDirectory("statements/writes-returned-in-tuple").RunAsync();

    // `scratch` is written and used only inside, so the method declares its own and returns nothing.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task WriteNotReadAfter()
        => ExtractMethodCase.InDirectory("statements/write-not-read-after").RunAsync();

    // The names of the elements are part of the type the method returns.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task TupleUsedAfter()
        => ExtractMethodCase.InDirectory("statements/tuple-used-after").RunAsync();

    // The argument of the `[Conditional]` call only reads `count`, so the method is the same whether the call is compiled or not.
    [Fact]
    [Spec("C# spec §23.5.3.2 Conditional methods")]
    public Task ConditionalCallReadsOnly()
        => ExtractMethodCase.InDirectory("statements/conditional-call-reads-only").RunAsync();

    // A target framework's symbols are the same in every configuration, and every target framework is loaded, so code under them is checked.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task FrameworkConditionalElsewhere()
        => ExtractMethodCase.InDirectory("statements/framework-conditional-elsewhere").RunAsync();

    // A symbol that the file defines itself is the same in every configuration.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task FileDefinedSymbolElsewhere()
        => ExtractMethodCase.InDirectory("statements/file-defined-symbol-elsewhere").RunAsync();

    // The tuple local is returned, and `var` at the call binds to the tuple type that the method's return type declares.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task NamedTupleLiteralDeclared()
        => ExtractMethodCase.InDirectory("statements/named-tuple-literal-declared").RunAsync();

    // The selected text is copied whole, and what surrounds it stays, so no comment is lost.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentsEverywhere()
        => ExtractMethodCase.InDirectory("statements/comments-everywhere")
            .RunAsync();

    // `limit` never changes, and no other lambda captures a variable, so nothing can tell that `above` captures the method's copy.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturedByOnlyLambda()
        => ExtractMethodCase.InDirectory("statements/captured-by-only-lambda")
            .RunAsync();

    // Every lambda that shares the object moves, and the new method makes one for each run too.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task DelegatesThatShareAnObject()
        => ExtractMethodCase.InDirectory("statements/delegates-that-share-an-object")
            .RunAsync();

    // The lambda captures the `count` that is declared with what the method returns, and the method's own is gone by then.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task DeclarationCapturedAfterSelection()
        => ExtractMethodCase.InDirectory("statements/declaration-captured-after-selection")
            .RunAsync();

    // Each iteration of a `foreach` has a variable of its own, which nothing can assign.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task CapturedLoopVariable()
        => ExtractMethodCase.InDirectory("statements/captured-loop-variable")
            .RunAsync();

    // What another method does in another configuration changes nothing that the selection binds to.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalStatementInAnotherMember()
        => ExtractMethodCase.InDirectory("statements/conditional-statement-in-another-member")
            .RunAsync();

    // The project has code that keeps pointers, but the structs have only fields, automatic properties and what the compiler generates, and nothing else gets a reference to the variables.
    [Fact]
    [Spec("C# feature: record structs")]
    [Spec("C# spec §15.7.4 Automatically implemented properties")]
    public Task StructWithoutCodeBesideUnsafeCode()
        => ExtractMethodCase.InDirectory("statements/struct-without-code-beside-unsafe-code")
            .RunAsync();

    // The members of the structs have code, which only copies `this` and its fields, and calls members on them that do the same.
    [Fact]
    [Spec("C# spec §16.4.1 General (struct and class differences)")]
    [Spec("C# feature: primary constructors")]
    public Task StructWithCodeBesideUnsafeCode()
        => ExtractMethodCase.InDirectory("statements/struct-with-code-beside-unsafe-code")
            .RunAsync();

    // The end of the new method disposes the inner resource where the end of the block did, before the outer one, and after the total is read.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingDeclarationToEndOfBlock()
        => ExtractMethodCase.InDirectory("statements/using-declaration-to-end-of-block").RunAsync();

    // The end of the new method disposes the resource where the end of the method did.
    [Fact]
    [Spec("C# spec §13.14 The using statement")]
    public Task UsingDeclarationToEndOfMethod()
        => ExtractMethodCase.InDirectory("statements/using-declaration-to-end-of-method").RunAsync();

    // A struct could be in `item`, but every use copies it; `items` holds an object.
    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    [Spec("C# spec §15.2.5 Type parameter constraints")]
    public Task TypeParameterBesideUnsafeCode()
        => ExtractMethodCase.InDirectory("statements/type-parameter-beside-unsafe-code")
            .RunAsync();
}

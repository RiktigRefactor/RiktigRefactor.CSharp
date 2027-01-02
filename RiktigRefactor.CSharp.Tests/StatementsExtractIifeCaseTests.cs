using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class StatementsExtractIifeCaseTests
{
    // A `goto` forward can't run the selection again, so the lambda's `value` is made once either way.
    [Fact]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    [Spec("C# spec §13.10.4 The goto statement")]
    public Task CapturedDeclarationBeforeForwardGoto()
        => ExtractIifeCase.InDirectory("statements/captured-declaration-before-forward-goto").RunAsync();

    // Variables the selection declares and the code after it uses are declared at the call site.
    [Fact]
    [Spec("C# spec §12.24.3 Deconstructing assignment")]
    [Spec("C# spec §7.6 Scopes")]
    public Task DeclaredVariableUsedAfter()
        => ExtractIifeCase.InDirectory("statements/declared-variable-used-after").RunAsync();

    // The instance method calls go through the `@this` parameter, so they change the original object.
    [Fact]
    [Spec("C# spec §12.8.14 This access")]
    public Task InstanceMembers()
        => ExtractIifeCase.InDirectory("statements/instance-members").RunAsync();

    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task KeywordNamedVariable()
        => ExtractIifeCase.InDirectory("statements/keyword-named-variable").RunAsync();

    // The lambda stays in the generic local function, inside the new one, so the compiler still makes a new delegate for it each time.
    [Fact]
    [Spec("C# spec §10.7 Anonymous function conversions")]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LambdaInGenericLocalFunction()
        => ExtractIifeCase.InDirectory("statements/lambda-in-generic-local-function").RunAsync();

    // The value written in one iteration is read by the next, so it must be returned.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    [Spec("C# spec §12.24.5 Compound assignment")]
    public Task LoopCarriedWrite()
        => ExtractIifeCase.InDirectory("statements/loop-carried-write").RunAsync();

    // An assigned outer variable and a newly declared one are returned together and deconstructed.
    [Fact]
    [Spec("C# spec §12.24.3 Deconstructing assignment")]
    public Task MixedAssignedAndDeclared()
        => ExtractIifeCase.InDirectory("statements/mixed-assigned-and-declared").RunAsync();

    // Indenting the second line of a verbatim string would change the string, so the body keeps its indentation.
    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    public Task MultiLineVerbatimString()
        => ExtractIifeCase.InDirectory("statements/multi-line-verbatim-string").RunAsync();

    // The nested lambda captures only `scale`, which is declared inside the selection, so the capture moves with it.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task NestedLambdaDeclaredInside()
        => ExtractIifeCase.InDirectory("statements/nested-lambda-declared-inside").RunAsync();

    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task NoOutputs()
        => ExtractIifeCase.InDirectory("statements/no-outputs").RunAsync();

    // Roslyn's data flow counts calling a mutating method on a struct local as a write, so the lambda returns the changed struct.
    [Fact]
    [Spec("C# spec §16.8 Class and struct differences")]
    public Task StructLocalMutatedByMethod()
        => ExtractIifeCase.InDirectory("statements/struct-local-mutated-by-method").RunAsync();

    // `result` is not definitely assigned before the selection, so it can't be passed in; the lambda declares its own and returns it.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task UnassignedVariableAssignedInside()
        => ExtractIifeCase.InDirectory("statements/unassigned-variable-assigned-inside").RunAsync();

    // The spec's example: assigned variables that are read afterwards come back in a tuple.
    [Fact]
    [Spec("C# spec §12.24.3 Deconstructing assignment")]
    [Spec("C# spec §12.8.16 Postfix increment and decrement operators")]
    public Task WritesReturnedInTuple()
        => ExtractIifeCase.InDirectory("statements/writes-returned-in-tuple").RunAsync();

    // `scratch` is written and used only inside, so the lambda declares its own and returns nothing.
    [Fact]
    [Spec("C# spec §9.4 Definite assignment")]
    public Task WriteNotReadAfter()
        => ExtractIifeCase.InDirectory("statements/write-not-read-after").RunAsync();

    // A lambda has no member name of its own, so `[CallerMemberName]` still passes `Run`; the file and argument text are the same, and the line is not compared.
    [Fact]
    [Spec("C# spec §23.5.6.2 The CallerLineNumber attribute")]
    [Spec("C# spec §23.5.6.3 The CallerFilePath attribute")]
    [Spec("C# spec §23.5.6.4 The CallerMemberName attribute")]
    [Spec("C# spec §23.5.6.5 The CallerArgumentExpression attribute")]
    public Task CallerInfoUnchanged()
        => ExtractIifeCase.InDirectory("statements/caller-info-unchanged").RunAsync();

    // The local stays a constant in the lambda, so the compiler still joins the strings into the interned one.
    [Fact]
    [Spec("C# spec §12.26 Constant expressions")]
    public Task ConstantLocalUsedInside()
        => ExtractIifeCase.InDirectory("statements/constant-local-used-inside")

            .RunAsync();

    // The names of the elements are part of the type the lambda returns.
    [Fact]
    [Spec("C# spec §8.3.11 Tuple types")]
    public Task TupleUsedAfter()
        => ExtractIifeCase.InDirectory("statements/tuple-used-after")

            .RunAsync();

    // The `var` local is a nullable `StringBuilder?`, but not null at the end of the selection, so the lambda returns `StringBuilder`.
    [Fact]
    [Spec("C# spec §8.9 Reference types and nullability")]
    public Task NotNullVarReturned()
        => ExtractIifeCase.InDirectory("statements/not-null-var-returned").RunAsync();

    // The tuple local is returned, and `var` at the call binds to the tuple type that the lambda's return type declares.
    [Fact]
    [Spec("C# spec §12.8.6 Tuple expressions")]
    public Task NamedTupleLiteralDeclared()
        => ExtractIifeCase.InDirectory("statements/named-tuple-literal-declared").RunAsync();

    // The attribute and the default value are not part of the operations of the statements, and are compared by themselves.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task LocalFunctionWithAttribute()
        => ExtractIifeCase.InDirectory("statements/local-function-with-attribute")
            .RunAsync();

    // The selected text is copied whole, and what surrounds it stays, so no comment is lost.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentsEverywhere()
        => ExtractIifeCase.InDirectory("statements/comments-everywhere")
            .RunAsync();

    // `limit` never changes, and no other lambda captures a variable, so nothing can tell that `above` captures the lambda's copy.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task CapturedByOnlyLambda()
        => ExtractIifeCase.InDirectory("statements/captured-by-only-lambda")
            .RunAsync();

    // The lambda captures the `count` that is declared with what the lambda returns, and the lambda's own is gone by then.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    public Task DeclarationCapturedAfterSelection()
        => ExtractIifeCase.InDirectory("statements/declaration-captured-after-selection")
            .RunAsync();

    // Each iteration of a `foreach` has a variable of its own, which nothing can assign.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    [Spec("C# spec §12.22.6.3 Instantiation of local variables")]
    public Task CapturedLoopVariable()
        => ExtractIifeCase.InDirectory("statements/captured-loop-variable")
            .RunAsync();

    // The project has code that keeps pointers, but the structs have only fields, automatic properties and what the compiler generates, and nothing else gets a reference to the variables.
    [Fact]
    [Spec("C# feature: record structs")]
    [Spec("C# spec §15.7.4 Automatically implemented properties")]
    public Task StructWithoutCodeBesideUnsafeCode()
        => ExtractIifeCase.InDirectory("statements/struct-without-code-beside-unsafe-code")
            .RunAsync();

    // The members of the structs have code, which only copies `this` and its fields, and calls members on them that do the same.
    [Fact]
    [Spec("C# spec §16.4.1 General (struct and class differences)")]
    [Spec("C# feature: primary constructors")]
    public Task StructWithCodeBesideUnsafeCode()
        => ExtractIifeCase.InDirectory("statements/struct-with-code-beside-unsafe-code")
            .RunAsync();

    // What another method does in another configuration changes nothing that the selection binds to.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionalStatementInAnotherMember()
        => ExtractIifeCase.InDirectory("statements/conditional-statement-in-another-member")
            .RunAsync();
}

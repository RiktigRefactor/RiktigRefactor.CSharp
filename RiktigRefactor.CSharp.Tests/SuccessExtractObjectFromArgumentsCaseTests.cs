using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class SuccessExtractObjectFromArgumentsCaseTests
{
    // The simplest grouping: both parameters become a record, and the body reads its members.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task TwoParameters()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/two-parameters", "Point", "x", "y")
            .RunAsync();

    // The cursor on a call finds the same method.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task CursorOnCall()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/cursor-on-call", "Point", "x", "y")
            .RunAsync();

    // Parameters in the middle of the list keep their neighbours, and the new parameter takes the first grouped one's position under the chosen name.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task MiddleParametersCustomName()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/middle-parameters-custom-name", "Size", "width", "height")
            .NamingTheParameter("size")
            .RunAsync();

    // Named arguments keep their names and written order as the record's member names; a textual rewrite would leave them lower case.
    [Fact]
    [Spec("C# spec §12.6.2.2 Corresponding parameters")]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task NamedArguments()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/named-arguments", "Line", "price", "qty")
            .NaiveShouldFail()
            .RunAsync();

    // The trace shows the arguments still run in written order, including when named in another order, and the body runs after them.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task EvaluationOrder()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/evaluation-order", "Triple", "first", "second", "third")
            .RunAsync();

    // Arguments outside the group keep their place around the construction, so the order of evaluation stays.
    [Fact]
    [Spec("C# spec §12.6.2.3 Run-time evaluation of argument lists")]
    public Task NonGroupedArgumentBeforeAndAfter()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/non-grouped-argument-before-and-after", "Pair", "x", "y")
            .RunAsync();

    // The recursive call, inside the body, builds the record too.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task Recursive()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/recursive", "Range", "low", "high")
            .RunAsync();

    // Calls in other files are rewritten, and the record goes after the method's type in the declaration's file.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    [Spec("C# spec §15.3.9 Nested types")]
    public Task MultipleFiles()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/multiple-files", "Size", "width", "height")
            .RunAsync();

    // A lambda capturing a grouped parameter reads the member of the captured record instead; it is immutable and the parameters were never assigned, so the value is the same.
    [Fact]
    [Spec("C# spec §12.19.6 Outer variables")]
    [Spec("C# spec §15.6.2.2 Value parameters")]
    public Task CapturedByLambda()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/captured-by-lambda", "Point", "x", "y")
            .RunAsync();

    // Arguments convert to the record's member types the way they converted to the parameters', including int to long, char to long and null.
    [Fact]
    [Spec("C# spec §10.2.3 Implicit numeric conversions")]
    [Spec("C# spec §12.8.1 Literals")]
    public Task ConversionsAndTargetTyped()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/conversions-and-target-typed", "Payment", "amount", "ratio", "note")
            .RunAsync();

    // An optional parameter outside the group is untouched, whether a call omits it, passes it by position or by name.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task OptionalParameterElsewhere()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/optional-parameter-elsewhere", "Point", "x", "y")
            .RunAsync();

    // An expression-bodied instance method; the parameter types, constructed generics, are copied into the record.
    [Fact]
    [Spec("C# spec §15.6.1 Methods")]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task ExpressionBodiedGenericTypes()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/expression-bodied-generic-types", "Inputs", "names", "weights")
            .RunAsync();

    // The comment has no place in the shorter parameter list, so it is dropped, with a warning.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentBetweenParameters()
        => ExtractObjectFromArgumentsCase.InDirectory("basic/comment-between-parameters", "Point", "x", "y")
            .RunAsync();
}

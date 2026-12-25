using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class CallerInfoRenameCaseTests
{
    // The attribute names the parameter in a string, which Roslyn does not update.
    // The expression would silently stop being captured.
    [Fact]
    [Spec("C# spec §23.5.6 Caller-info attributes")]
    public Task CallerArgumentExpressionParameterName()
        => RenameCase.InDirectory("caller-info/caller-argument-expression-parameter-name")
            .RenameTo("candidate")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler passes the new name, and nothing tells what the called method does with it.
    [Fact]
    [Spec("C# spec §23.5.6 Caller-info attributes")]
    public Task CallerMemberName()
        => RenameCase.InDirectory("caller-info/caller-member-name")
            .RenameTo("Invoke")
            .ExpectRefusal("name-may-be-data")
            .RunAsync();
}

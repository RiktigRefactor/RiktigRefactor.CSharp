using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Runs a refactoring's command in this process, as <c>riktig-cs</c> does, so that its flags make the request.</summary>
static class CommandLineRun
{
    public static async Task<(int ExitCode, string Output, string Error)> RunAsync(string refactoring, params string[] arguments)
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var command = CommandLineRefactorings.CommandOf(RefactoringCatalog.Find(refactoring)!, CommandLineRefactorings.CreateResultOptions(), output, error);
        var exitCode = await command.Parse(arguments).InvokeAsync(cancellationToken: TestContext.Current.CancellationToken);
        return (exitCode, output.ToString(), error.ToString());
    }
}

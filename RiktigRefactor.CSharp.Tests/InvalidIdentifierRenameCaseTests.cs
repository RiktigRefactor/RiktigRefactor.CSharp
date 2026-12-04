using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class InvalidIdentifierRenameCaseTests
{
    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task Space()
        => RenameCase.InDirectory("invalid-identifier/space")
            .RenameTo("not valid")
            .ExpectRefusal("invalid-identifier")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler ignores the zero-width joiner, so the name would be `Dispose`.
    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task FormattingCharacter()
        => RenameCase.InDirectory("invalid-identifier/formatting-character")
            .RenameTo("Dis\u200Dpose")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();
}

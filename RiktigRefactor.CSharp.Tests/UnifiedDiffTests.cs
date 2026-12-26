using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

public class UnifiedDiffTests
{
    [Fact]
    public void ALineWhoseIndentationChangesIsShown()
    {
        var diff = UnifiedDiff.Format("Program.cs", "{\n    Log();\n}\n", "Log();\n");

        Assert.Contains("-    Log();", diff, StringComparison.Ordinal);
        Assert.Contains("+Log();", diff, StringComparison.Ordinal);
    }
}

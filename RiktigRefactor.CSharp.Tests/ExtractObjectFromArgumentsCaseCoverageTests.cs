using System.Runtime.CompilerServices;
using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class ExtractObjectFromArgumentsCaseCoverageTests
{
    [Fact]
    public void EveryExtractObjectFromArgumentsCaseDirectoryHasATest()
    {
        var testSource = string.Concat(Directory.EnumerateFiles(TestsDirectory(), "*ExtractObjectFromArgumentsCaseTests.cs").Select(File.ReadAllText));

        var untested = TestCase.FindDirectories("ExtractObjectFromArguments")
            .Where(directory => !testSource.Contains($"InDirectory(\"{directory}\",", StringComparison.Ordinal))
            .ToList();

        Assert.Empty(untested);
    }

    static string TestsDirectory([CallerFilePath] string thisFile = "") => Path.GetDirectoryName(thisFile)!;
}

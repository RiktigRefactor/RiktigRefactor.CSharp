using System.Diagnostics;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>The npm package's launcher, which finds a .NET SDK and runs riktig-cs with it.</summary>
public class NpmLauncherTests
{
    static readonly string Repository = FindRepository();

    [Fact]
    public async Task SkillPrintsTheSkillWithoutNeedingDotnet()
    {
        var (exitCode, output, error) = await RunLauncherAsync("no-such-dotnet", "skill");

        Assert.Equal(0, exitCode);
        Assert.Empty(error);
        Assert.Equal(File.ReadAllText(Path.Combine(Repository, "RiktigRefactor.CSharp.Tool", "SKILL.md")), output);
    }

    [Fact]
    public async Task WithoutDotnetItSaysWhatItNeedsAndExitsWith2()
    {
        var (exitCode, _, error) = await RunLauncherAsync("no-such-dotnet", "--help");

        Assert.Equal(2, exitCode);
        Assert.Contains("riktig-cs needs the .NET SDK 11 or later", error);
        Assert.Contains("no-such-dotnet: not found", error);
    }

    static async Task<(int ExitCode, string Output, string Error)> RunLauncherAsync(string dotnet, params string[] arguments)
    {
        var start = new ProcessStartInfo("node", [Path.Combine(Repository, "npm", "riktig-cs.js"), .. arguments]) { RedirectStandardOutput = true, RedirectStandardError = true };
        start.Environment["RIKTIG_DOTNET"] = dotnet;
        start.Environment["RIKTIG_NO_UPDATE_CHECK"] = "1";
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var error = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        return (process.ExitCode, await output, await error);
    }

    internal static string FindRepository()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(directory.FullName, "package.json")))
        {
            directory = directory.Parent!;
        }

        return directory.FullName;
    }
}

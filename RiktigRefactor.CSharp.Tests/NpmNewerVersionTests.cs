using System.Diagnostics;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// The npm launcher's notice that npm has a newer version of riktig-cs, told from the cached answer of the registry.
/// RiktigRefactor.Python tests asking the registry, with the same npm/newer-version.js.
/// </summary>
public class NpmNewerVersionTests : IDisposable
{
    const string UnreachableRegistry = "http://127.0.0.1:1/";

    static readonly string Repository = FindRepository();

    readonly string _cacheDirectory = Directory.CreateTempSubdirectory("riktig-cs-cache-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._cacheDirectory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task ItNamesANewerRelease()
    {
        WriteCache("""{"latest": "0.2.0", "next": "0.2.1-main.5"}""");

        var notice = await CheckAsync("0.1.1");

        Assert.Equal("riktig-cs 0.2.0 is available; this is 0.1.1. Update with: npm install --global riktig-cs@latest\n", notice);
    }

    [Fact]
    public async Task APrereleaseHearsOfANewerPrerelease()
    {
        WriteCache("""{"latest": "0.1.1", "next": "0.1.2-main.7"}""");

        var notice = await CheckAsync("0.1.2-main.5");

        Assert.Equal("riktig-cs 0.1.2-main.7 is available; this is 0.1.2-main.5. Update with: npm install --global riktig-cs@next\n", notice);
    }

    [Fact]
    public async Task ItSaysNothingWhenThisIsTheNewest()
    {
        WriteCache("""{"latest": "0.1.1", "next": "0.1.2-main.7"}""");

        var notice = await CheckAsync("0.1.1");

        Assert.Equal("", notice);
    }

    [Fact]
    public async Task AnUnreachableRegistryIsSilent()
    {
        var notice = await CheckAsync("0.1.1");

        Assert.Equal("", notice);
    }

    [Theory]
    [InlineData("CI")]
    [InlineData("NO_UPDATE_NOTIFIER")]
    [InlineData("RIKTIG_NO_UPDATE_CHECK")]
    public async Task ItSaysNothingWhenTurnedOff(string optOut)
    {
        WriteCache("""{"latest": "0.2.0"}""");

        var notice = await CheckAsync("0.1.1", optOut);

        Assert.Equal("", notice);
    }

    void WriteCache(string distTags)
    {
        var cacheFile = Path.Combine(this._cacheDirectory, "riktigrefactor", "riktig-cs-dist-tags.json");
        Directory.CreateDirectory(Path.GetDirectoryName(cacheFile)!);
        var checkedAt = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        File.WriteAllText(cacheFile, $$"""{"checkedAt": {{checkedAt}}, "distTags": {{distTags}}}""");
    }

    async Task<string> CheckAsync(string installedVersion, string? optOut = null)
    {
        const string checkTheWayTheLauncherDoes = """
            const [modulePath, installedVersion] = process.argv.slice(1);
            require(modulePath).startCheckingForNewerVersion("riktig-cs", installedVersion)();
            """;
        var start = new ProcessStartInfo("node", ["-e", checkTheWayTheLauncherDoes, Path.Combine(Repository, "npm", "newer-version.js"), installedVersion])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var turnedOff in new[] { "CI", "NO_UPDATE_NOTIFIER", "RIKTIG_NO_UPDATE_CHECK" })
        {
            start.Environment.Remove(turnedOff);
        }

        start.Environment["XDG_CACHE_HOME"] = this._cacheDirectory;
        start.Environment["npm_config_registry"] = UnreachableRegistry;
        if (optOut is not null)
        {
            start.Environment[optOut] = "1";
        }

        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        var error = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.Equal(0, process.ExitCode);
        Assert.Equal("", await output);
        return await error;
    }

    static string FindRepository()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(directory.FullName, "package.json")))
        {
            directory = directory.Parent!;
        }

        return directory.FullName;
    }
}

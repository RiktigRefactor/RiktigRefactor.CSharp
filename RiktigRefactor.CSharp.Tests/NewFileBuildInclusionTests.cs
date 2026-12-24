using System.Diagnostics;
using System.IO.Compression;
using System.Text.Json;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// Checks, against real MSBuild, the decision whether a project's build would compile the file that `--create-target` adds.
/// Each test sets up a restored project, asks the tool to create `Billing.cs`, then writes that file and asks MSBuild whether it compiles it.
/// The tool must refuse whenever MSBuild would not compile the file.
/// </summary>
public class NewFileBuildInclusionTests : IDisposable
{
    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    const string ProgramSource = "class Order\n{\n    public static int Total(int qty) => 2 * qty;\n\n    static void Main()\n    {\n        System.Console.WriteLine(Order.Total(3));\n    }\n}\n";

    const string RemovesBilling = """
        <Project>
          <ItemGroup>
            <Compile Remove="**/Billing.cs" />
          </ItemGroup>
        </Project>
        """;

    const string ListsItsFiles = """
        <Project>
          <PropertyGroup>
            <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
          </PropertyGroup>
          <ItemGroup>
            <Compile Include="Program.cs" />
          </ItemGroup>
        </Project>
        """;

    readonly string _root = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    string ProjectDirectory => Path.Combine(this._root, "src");

    public void Dispose()
    {
        try
        {
            Directory.Delete(this._root, recursive: true);
        }
        catch (UnauthorizedAccessException)
        {
            // On Windows this process keeps the analyzers of a restored targeting pack loaded; the temp folder is left behind.
        }
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task APlainProjectCompilesTheNewFile()
    {
        WriteProject();

        await ExpectAsync(compiled: true);
    }

    // The build would compile the file, and name the resource `Billing.resources` after the class in it instead of `Sample.Billing.resources`.
    [Fact]
    public async Task RefusesWhenAResourceFileHasTheNameOfTheNewFile()
    {
        WriteProject();
        File.WriteAllText(Path.Combine(ProjectDirectory, "Billing.resx"), "<root />");
        await RestoreAsync();

        var (status, output) = await CreateTargetAsync();

        Assert.Equal("refused", status);
        Assert.Contains("embedded resource", output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CompileRemoveInTheProjectFile()
    {
        WriteProject(ProjectFile.Replace("</Project>", "  <ItemGroup>\n    <Compile Remove=\"Billing.cs\" />\n  </ItemGroup>\n</Project>", StringComparison.Ordinal));

        await ExpectAsync(compiled: false);
    }

    [Fact]
    public async Task CompileRemoveInADirectoryBuildTargetsAbove()
    {
        WriteProject();
        File.WriteAllText(Path.Combine(this._root, "Directory.Build.targets"), RemovesBilling);

        await ExpectAsync(compiled: false);
    }

    // The import's path mentions `Directory.Build.`, but it is not one of the files MSBuild finds above the project.
    [Fact]
    public async Task CompileRemoveInAFileThatDirectoryBuildTargetsImports()
    {
        WriteProject();
        Directory.CreateDirectory(Path.Combine(this._root, "build"));
        File.WriteAllText(Path.Combine(this._root, "build", "Directory.Build.Shared.targets"), RemovesBilling);
        File.WriteAllText(Path.Combine(this._root, "Directory.Build.targets"), """
            <Project>
              <Import Project="build/Directory.Build.Shared.targets" />
            </Project>
            """);

        await ExpectAsync(compiled: false);
    }

    // The SDK reads it before the project file's body, so only a file imported earlier can set it.
    [Fact]
    public async Task DefaultItemExcludesInProjectFolder()
    {
        WriteProject();
        File.WriteAllText(Path.Combine(this._root, "Directory.Build.props"), """
            <Project>
              <PropertyGroup>
                <DefaultItemExcludesInProjectFolder>**/Billing.cs</DefaultItemExcludesInProjectFolder>
              </PropertyGroup>
            </Project>
            """);

        await ExpectAsync(compiled: false);
    }

    // Microsoft.Common.targets imports the project's `.user` file.
    [Fact]
    public async Task CompileRemoveInTheProjectUserFile()
    {
        WriteProject();
        File.WriteAllText(Path.Combine(ProjectDirectory, "Sample.csproj.user"), RemovesBilling);

        await ExpectAsync(compiled: false);
    }

    // NuGet imports `Directory.Packages.props` whether or not the project manages its package versions centrally.
    [Fact]
    public async Task DefaultCompileItemsOffInDirectoryPackagesProps()
    {
        WriteProject();
        File.WriteAllText(Path.Combine(this._root, "Directory.Packages.props"), ListsItsFiles);

        await ExpectAsync(compiled: false);
    }

    // Microsoft.Common.props imports every `obj/<project file>.*.props`, not only NuGet's.
    [Fact]
    public async Task DefaultCompileItemsOffInAProjectExtensionFile()
    {
        WriteProject();
        await RestoreAsync();
        File.WriteAllText(Path.Combine(ProjectDirectory, "obj", "Sample.csproj.tool.props"), ListsItsFiles);

        await ExpectAsync(compiled: false, restore: false);
    }

    [Fact]
    public async Task CompileRemoveInAFileNamedByACustomImportProperty()
    {
        WriteProject();
        File.WriteAllText(Path.Combine(this._root, "Extra.targets"), RemovesBilling);
        File.WriteAllText(Path.Combine(this._root, "Directory.Build.props"), """
            <Project>
              <PropertyGroup>
                <CustomAfterMicrosoftCommonTargets>$(MSBuildThisFileDirectory)Extra.targets</CustomAfterMicrosoftCommonTargets>
              </PropertyGroup>
            </Project>
            """);

        await ExpectAsync(compiled: false);
    }

    [Fact]
    public async Task CompileRemoveInAPackagesBuildTargets()
    {
        WriteProject(ProjectFile.Replace("</Project>", "  <ItemGroup>\n    <PackageReference Include=\"Riktig.Build\" Version=\"1.0.0\" />\n  </ItemGroup>\n</Project>", StringComparison.Ordinal));
        WritePackage("build/Riktig.Build.targets", RemovesBilling);

        await ExpectAsync(compiled: false, reason: "Riktig.Build.targets");
    }

    [Fact]
    public async Task DefaultCompileItemsOffInAPackagesBuildProps()
    {
        WriteProject(ProjectFile.Replace("</Project>", "  <ItemGroup>\n    <PackageReference Include=\"Riktig.Build\" Version=\"1.0.0\" />\n  </ItemGroup>\n</Project>", StringComparison.Ordinal));
        WritePackage("build/Riktig.Build.props", ListsItsFiles);

        await ExpectAsync(compiled: false, reason: "Riktig.Build.props");
    }

    // Like xunit.v3, which adds its own source files, a package that only adds compile items leaves the new file in the build.
    [Fact]
    public async Task APackageThatAddsCompileItemsCompilesTheNewFile()
    {
        WriteProject(ProjectFile.Replace("</Project>", "  <ItemGroup>\n    <PackageReference Include=\"Riktig.Build\" Version=\"1.0.0\" />\n  </ItemGroup>\n</Project>", StringComparison.Ordinal));
        WritePackage("build/Riktig.Build.targets", """
            <Project>
              <ItemGroup>
                <Compile Include="$(MSBuildThisFileDirectory)../content/Added.cs" />
              </ItemGroup>
            </Project>
            """, ("content/Added.cs", "static class Added { }"));

        await ExpectAsync(compiled: true);
    }

    // Like MinVer, whose `buildMultiTargeting` file imports its `build` file.
    [Fact]
    public async Task APackageWhoseFilesImportEachOtherCompilesTheNewFile()
    {
        WriteProject(ProjectFile.Replace("</Project>", "  <ItemGroup>\n    <PackageReference Include=\"Riktig.Build\" Version=\"1.0.0\" />\n  </ItemGroup>\n</Project>", StringComparison.Ordinal));
        WritePackage("build/Riktig.Build.targets", """
            <Project>
              <Import Project="../buildMultiTargeting/Riktig.Build.targets" />
            </Project>
            """, ("buildMultiTargeting/Riktig.Build.targets", "<Project />"));

        await ExpectAsync(compiled: true);
    }

    // Like SourceLink, whose `buildTransitive` file imports the file of its own name in `build`.
    [Fact]
    public async Task APackageWhoseFileImportsTheOneOfItsNameCompilesTheNewFile()
    {
        WriteProject(ProjectFile.Replace("</Project>", "  <ItemGroup>\n    <PackageReference Include=\"Riktig.Build\" Version=\"1.0.0\" />\n  </ItemGroup>\n</Project>", StringComparison.Ordinal));
        WritePackage("build/Riktig.Build.props", """
            <Project>
              <Import Project="..\buildMultiTargeting\$(MSBuildThisFileName).props" />
            </Project>
            """, ("buildMultiTargeting/Riktig.Build.props", "<Project />"));

        await ExpectAsync(compiled: true);
    }

    // The package's file imports one four directories up, outside the package, which removes the file.
    [Fact]
    public async Task APackageThatImportsAFileOutsideItself()
    {
        WriteProject(ProjectFile.Replace("</Project>", "  <ItemGroup>\n    <PackageReference Include=\"Riktig.Build\" Version=\"1.0.0\" />\n  </ItemGroup>\n</Project>", StringComparison.Ordinal));
        WritePackage("build/Riktig.Build.targets", """
            <Project>
              <Import Project="$(MSBuildThisFileDirectory)../../../../Extra.targets" />
            </Project>
            """);
        File.WriteAllText(Path.Combine(this._root, "Extra.targets"), RemovesBilling);

        await ExpectAsync(compiled: false, reason: "Riktig.Build.targets");
    }

    // MSBuild reads `Directory.Build.rsp` for its command line, which can set properties, but the workspace doesn't.
    [Fact]
    public async Task DirectoryBuildRsp()
    {
        WriteProject();
        File.WriteAllText(Path.Combine(this._root, "Directory.Build.rsp"), "-p:DefaultItemExcludes=**/Billing.cs");

        await ExpectAsync(compiled: false);
    }

    /// <summary>Asks the tool, then MSBuild, and checks that they agree with <paramref name="compiled"/>: the tool succeeds exactly when MSBuild compiles the new file.</summary>
    /// <param name="reason">Text the refusal's message must contain, to show it was refused for the right reason.</param>
    async Task ExpectAsync(bool compiled, bool restore = true, string? reason = null)
    {
        if (restore)
        {
            await RestoreAsync();
        }

        var (status, output) = await CreateTargetAsync();
        var isCompiled = await MSBuildCompilesAsync(Path.Combine(ProjectDirectory, "Billing.cs"));

        Assert.True(isCompiled == compiled, $"MSBuild {(isCompiled ? "compiles" : "does not compile")} the new file, so the test doesn't set up what it means to.");
        Assert.True(status == (compiled ? "success" : "refused"), output);
        if (reason is not null)
        {
            Assert.Contains(reason, output, StringComparison.Ordinal);
        }
    }

    void WriteProject(string projectFile = ProjectFile)
    {
        Directory.CreateDirectory(ProjectDirectory);
        File.WriteAllText(Path.Combine(ProjectDirectory, "Sample.csproj"), projectFile);
        File.WriteAllText(Path.Combine(ProjectDirectory, "Program.cs"), ProgramSource);
    }

    /// <summary>Writes a package `Riktig.Build` to a local feed, and a `nuget.config` that restores from it and nuget.org (for the targeting packs a clean machine lacks), into a packages folder of its own.</summary>
    void WritePackage(string buildFile, string buildFileText, params (string Path, string Text)[] otherFiles)
    {
        var feed = Directory.CreateDirectory(Path.Combine(this._root, "feed")).FullName;
        using (var package = ZipFile.Open(Path.Combine(feed, "riktig.build.1.0.0.nupkg"), ZipArchiveMode.Create))
        {
            (string Path, string Text)[] files =
            [
                ("Riktig.Build.nuspec", """
                    <?xml version="1.0" encoding="utf-8"?>
                    <package xmlns="http://schemas.microsoft.com/packaging/2013/05/nuspec.xsd">
                      <metadata>
                        <id>Riktig.Build</id>
                        <version>1.0.0</version>
                        <authors>test</authors>
                        <description>A package with build files, for tests.</description>
                      </metadata>
                    </package>
                    """),
                (buildFile, buildFileText),
                .. otherFiles,
            ];
            foreach (var (path, text) in files)
            {
                using var writer = new StreamWriter(package.CreateEntry(path).Open());
                writer.Write(text);
            }
        }

        File.WriteAllText(Path.Combine(this._root, "nuget.config"), """
            <?xml version="1.0" encoding="utf-8"?>
            <configuration>
              <config>
                <add key="globalPackagesFolder" value="packages" />
              </config>
              <packageSources>
                <clear />
                <add key="local" value="feed" />
                <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
              </packageSources>
            </configuration>
            """);
    }

    async Task RestoreAsync()
    {
        var (exitCode, output) = await DotnetAsync("restore", Path.Combine(ProjectDirectory, "Sample.csproj"));
        Assert.True(exitCode == 0, output);
    }

    async Task<(string Status, string Output)> CreateTargetAsync()
    {
        using var output = new StringWriter();
        using var error = new StringWriter();
        var arguments = new MoveStaticMemberArguments(Path.Combine(ProjectDirectory, "Sample.csproj"), Path.Combine(ProjectDirectory, "Program.cs"), "3:23", "Billing", Apply: false, Json: true, CreateTarget: true);
        var exitCode = await MoveStaticMemberCommand.RunAsync(arguments, output, error, TestContext.Current.CancellationToken);
        Assert.True(exitCode is RefactoringCommand.ExitSuccess or RefactoringCommand.ExitRefused, error.ToString());
        using var document = JsonDocument.Parse(output.ToString());
        return (document.RootElement.GetProperty("status").GetString()!, output.ToString());
    }

    /// <summary>Writes the file and asks MSBuild, which reads `Directory.Build.rsp` as the build would, whether its evaluated compile items include it.</summary>
    async Task<bool> MSBuildCompilesAsync(string newFile)
    {
        File.WriteAllText(newFile, "static class Billing { }\n");
        var (exitCode, output) = await DotnetAsync("msbuild", Path.Combine(ProjectDirectory, "Sample.csproj"), "-getItem:Compile");
        Assert.True(exitCode == 0, output);
        using var items = JsonDocument.Parse(output);
        return items.RootElement.GetProperty("Items").GetProperty("Compile").EnumerateArray()
            .Any(item => string.Equals(item.GetProperty("FullPath").GetString(), newFile, StringComparison.OrdinalIgnoreCase));
    }

    async Task<(int ExitCode, string Output)> DotnetAsync(params string[] arguments)
    {
        var dotnet = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet";
        var startInfo = new ProcessStartInfo(dotnet, arguments)
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            WorkingDirectory = ProjectDirectory,
        };
        using var process = Process.Start(startInfo)!;
        var output = await process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        return (process.ExitCode, output);
    }
}

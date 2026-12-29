using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Which `#if` can change the meaning of code outside the member that has it.</summary>
public class ConfigurationDependentCodeTests
{
    [Theory]
    [InlineData("class A\n{\n    void M()\n    {\n#if FOO\n        M();\n#endif\n    }\n}")]
    [InlineData("class A\n{\n    int P\n    {\n        get\n        {\n#if FOO\n            return 1;\n#else\n            return 2;\n#endif\n        }\n    }\n}")]
    [InlineData("class A\n{\n    int M() =>\n#if FOO\n        1;\n#else\n        2;\n#endif\n}")]
    [InlineData("class A\n{\n    void M()\n    {\n#if NET8_0_OR_GREATER\n        M();\n#endif\n    }\n    int Old;\n}")]
    [InlineData("#if !NO_MARKER\nnamespace System.Runtime.CompilerServices\n{\n    using System.Diagnostics;\n#if !COVERED\n    [DebuggerNonUserCode]\n#endif\n    internal static class IsExternalInit { }\n}\n#endif")]
    [InlineData("#if FOO && !BAR\n#error Define BAR too.\n#endif\nclass A { }")]
    public async Task DeclaresTheSame(string code)
        => Assert.Null(await FindAsync(code));

    [Theory]
    [InlineData("class A\n{\n#if FOO\n    void M() { }\n#endif\n}")]
    [InlineData("class A\n{\n    void M()\n    {\n#if FOO\n    }\n    void N()\n    {\n#endif\n    }\n}")]
    [InlineData("#if FOO\nusing System;\n#endif\nclass A { }")]
    [InlineData("class A\n#if FOO\n    : System.IDisposable\n#endif\n{\n    public void Dispose() { }\n}")]
    [InlineData("class A\n{\n    const int Size =\n#if FOO\n        1;\n#else\n        2;\n#endif\n}")]
    [InlineData("class A\n{\n    static A()\n    {\n#if FOO\n        System.Console.Write(1);\n#endif\n    }\n}")]
    [InlineData("class A\n{\n    void M(ref int x)\n    {\n#if FOO\n        System.Runtime.CompilerServices.Unsafe.Add(ref x, 1);\n#endif\n    }\n}")]
    [InlineData("#if FOO\nSystem.Console.Write(1);\n#endif\nSystem.Console.Write(2);")]
    [InlineData("#if FOO\nnamespace System.Runtime.CompilerServices { class IsExternalInit { public static int Value; } }\n#endif\nclass A { }")]
    [InlineData("class A\n{\n    void M()\n    {\n#if A1 || A2 || A3 || A4 || A5 || A6 || A7\n        M();\n#endif\n    }\n}")]
    public async Task MayDeclareSomethingElse(string code)
        => Assert.Equal("preprocessor-region", (await FindAsync(code))?.Code);

    [Theory]
    [InlineData("NET8_0_OR_GREATER", "", "NET")]
    [InlineData("NETFRAMEWORK", "<PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><DefineConstants>$(DefineConstants);FOO</DefineConstants></PropertyGroup>", "NET")]
    [InlineData("WINDOWS", "", "NET WINDOWS WINDOWS7_0")]
    [InlineData("WINDOWS10_0_19041_0_OR_GREATER", "", "NET WINDOWS WINDOWS7_0")]
    public async Task TheSdkDefinesTheSymbolInEveryConfiguration(string symbol, string projectContent, string definedHere)
        => Assert.Null(await FindInProjectAsync(symbol, projectContent, definedHere));

    [Theory]
    [InlineData("WINDOWS", "", "NET")]
    [InlineData("WINDOWS7_0_OR_GREATER", "", "NET")]
    [InlineData("LINUX", "", "NET")]
    [InlineData("TRACE", "", "NET TRACE")]
    [InlineData("WINDOWS", "<PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><DefineConstants>$(DefineConstants);WINDOWS</DefineConstants></PropertyGroup>", "NET WINDOWS")]
    [InlineData("WINDOWS", "<PropertyGroup Condition=\"'$(OS)' == 'Windows_NT'\"><DefineConstants>$(DefineConstants);WINDOWS</DefineConstants></PropertyGroup>", "NET WINDOWS")]
    [InlineData("NETFRAMEWORK", "<PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><DefineConstants>$(DefineConstants);NETFRAMEWORK</DefineConstants></PropertyGroup>", "NET")]
    [InlineData("NET8_0_OR_GREATER", "<PropertyGroup><DefineConstants>$(DefineConstants);$(ExtraConstants)</DefineConstants></PropertyGroup>", "NET")]
    [InlineData("NET8_0_OR_GREATER", "<PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><DisableImplicitFrameworkDefines>true</DisableImplicitFrameworkDefines></PropertyGroup>", "NET NET8_0_OR_GREATER")]
    public async Task AConfigurationCanDefineTheSymbol(string symbol, string projectContent, string definedHere)
        => Assert.Equal("preprocessor-region", (await FindInProjectAsync(symbol, projectContent, definedHere))?.Code);

    [Theory]
    [InlineData("TASKS", "<PropertyGroup><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"'$(TargetFramework)' == 'net10.0'\"><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"$([MSBuild]::IsTargetFrameworkCompatible('$(TargetFramework)', 'net8.0'))\"><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)' == 'Debug'\"><DefineConstants>$(DefineConstants);CHECKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'\"><DefineConstants>DEBUG;TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Release|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("DEBUG", "<PropertyGroup><DefineConstants>$(DefineConstants);DEBUG</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<Choose><When Condition=\"'$(TargetFramework)' == 'net10.0'\"><PropertyGroup><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup></When></Choose>")]
    [InlineData("TASKS", "<PropertyGroup><Platforms>AnyCPU;x64</Platforms></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Release|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|x64'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Release|x64'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup><Platforms>AnyCPU;x64</Platforms></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)' == 'Debug'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup>")]
    public async Task TheProjectDefinesTheSymbolInEveryConfiguration(string symbol, string projectContent)
        => Assert.Null(await FindInProjectAsync(symbol, projectContent, "NET"));

    [Theory]
    [InlineData("TASKS", "<PropertyGroup Condition=\"'$(Configuration)' == 'Debug'\"><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"'$(OS)' == 'Windows_NT'\"><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"'$(EnableTasks)' != 'false'\"><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup><EnableTasks>true</EnableTasks></PropertyGroup><PropertyGroup Condition=\"'$(EnableTasks)' == 'true'\"><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><DefineConstants>TRACE</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'\"><DefineConstants>DEBUG;TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Release|AnyCPU'\"><DefineConstants>TRACE</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'\"><DefineConstants>DEBUG;TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup><Configurations>Debug;Release;Profile</Configurations></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)' == 'Debug'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("DEBUG", "<PropertyGroup Condition=\"'$(TargetFramework)' == 'net10.0'\"><DefineConstants>$(DefineConstants);DEBUG</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<Target Name=\"Add\" BeforeTargets=\"CoreCompile\"><PropertyGroup><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup></Target>")]
    [InlineData("TASKS", "<PropertyGroup><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup><Import Project=\"$(Shared)/Shared.props\" />")]
    [InlineData("TASKS", "<Choose><When Condition=\"'$(Configuration)' == 'Debug'\" /><Otherwise><PropertyGroup><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup></Otherwise></Choose>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"Exists('tasks.txt')\"><DefineConstants>$(DefineConstants);TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup><Platforms>AnyCPU;x64</Platforms></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Release|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Release|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|x64'\"><Optimize>false</Optimize></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Release|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Platform)' == 'x64'\"><Optimize>false</Optimize></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Release|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"$(Configuration.StartsWith('Release'))\"><Optimize>true</Optimize></PropertyGroup>")]
    [InlineData("TASKS", "<PropertyGroup><Configurations>Debug;Release;$(More)</Configurations></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Release|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup>")]
    public async Task TheProjectDefinesTheSymbolInSomeConfigurations(string symbol, string projectContent)
        => Assert.Equal("preprocessor-region", (await FindInProjectAsync(symbol, projectContent, "NET"))?.Code);

    /// <summary>The project defines the symbol for `Debug` and `Release`, and the solution can have more.</summary>
    [Theory]
    [InlineData("All.slnx", "<Solution><Project Path=\"App.csproj\" /></Solution>", true)]
    [InlineData("All.slnx", "<Solution><Configurations><BuildType Name=\"Debug\" /><BuildType Name=\"Staging\" /></Configurations><Project Path=\"App.csproj\" /></Solution>", false)]
    [InlineData("All.slnx", "<Solution><Project Path=\"App.csproj\"><BuildType Solution=\"Debug|*\" Project=\"Staging\" /></Project></Solution>", false)]
    [InlineData("All.sln", "\t\t{5C2E}.Debug|x64.ActiveCfg = Debug|Any CPU\r\n\t\t{5C2E}.Release|x64.ActiveCfg = Release|Any CPU\r\n", true)]
    [InlineData("All.sln", "\t\t{5C2E}.Debug|Any CPU.ActiveCfg = Debug|Any CPU\r\n\t\t{5C2E}.Staging|Any CPU.ActiveCfg = Staging|Any CPU\r\n", false)]
    [InlineData("All.slnf", "{}", false)]
    public async Task TheSolutionCanHaveOtherConfigurations(string fileName, string content, bool isAccepted)
    {
        const string ProjectContent = "<PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Debug|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)|$(Platform)' == 'Release|AnyCPU'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup>";
        Assert.Equal(isAccepted, await FindInProjectAsync("TASKS", ProjectContent, "NET", (fileName, content)) is null);
    }

    /// <summary>The project defines the symbol for `Debug` and `Release`, and the file of central package versions can name more.</summary>
    [Theory]
    [InlineData("""<ItemGroup><PackageVersion Include="Humanizer.Core" Version="2.14.1" /></ItemGroup>""", true)]
    [InlineData("""<ItemGroup Condition="'$(Configuration)' == 'Staging'"><PackageVersion Include="Humanizer.Core" Version="2.14.1" /></ItemGroup>""", false)]
    public async Task TheFileOfCentralPackageVersionsCanNameOtherConfigurations(string content, bool isAccepted)
    {
        const string ProjectContent = "<PropertyGroup Condition=\"'$(Configuration)' == 'Debug'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup><PropertyGroup Condition=\"'$(Configuration)' == 'Release'\"><DefineConstants>TASKS</DefineConstants></PropertyGroup>";
        Assert.Equal(isAccepted, await FindInProjectAsync("TASKS", ProjectContent, "NET", centralPackageVersions: content) is null);
    }

    static async Task<Protocol.RefusalReason?> FindInProjectAsync(string symbol, string projectContent, string definedHere, (string Name, string Content)? solutionFile = null, string centralPackageVersions = "")
    {
        var directory = Directory.CreateTempSubdirectory("riktig-cs-");
        try
        {
            var path = Path.Combine(directory.FullName, "App.csproj");
            await File.WriteAllTextAsync(path, $"""<Project Sdk="Microsoft.NET.Sdk">{projectContent}</Project>""", TestContext.Current.CancellationToken);
            await File.WriteAllTextAsync(Path.Combine(directory.FullName, "Directory.Packages.props"), $"<Project>{centralPackageVersions}</Project>", TestContext.Current.CancellationToken);
            var solutionPath = solutionFile is null ? null : Path.Combine(directory.FullName, solutionFile.Value.Name);
            if (solutionPath is not null)
            {
                await File.WriteAllTextAsync(solutionPath, solutionFile!.Value.Content, TestContext.Current.CancellationToken);
            }

            var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = $"class A\n{{\n#if {symbol}\n    int F;\n#endif\n}}" }, solutionPath: solutionPath);
            var project = solution.Projects.Single();
            solution = solution.WithProjectFilePath(project.Id, path)
                .WithProjectParseOptions(project.Id, ((CSharpParseOptions)project.ParseOptions!).WithPreprocessorSymbols(definedHere.Split(' ')));
            return await ConfigurationDependentCode.FindRefusalAsync(solution.Projects.Single(), "something might happen there", TestContext.Current.CancellationToken);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    static Task<Protocol.RefusalReason?> FindAsync(string code)
    {
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = code });
        return ConfigurationDependentCode.FindRefusalAsync(solution.Projects.Single(), "something might happen there", TestContext.Current.CancellationToken);
    }
}

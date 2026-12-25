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

    static async Task<Protocol.RefusalReason?> FindInProjectAsync(string symbol, string projectContent, string definedHere)
    {
        var directory = Directory.CreateTempSubdirectory("riktig-cs-");
        try
        {
            var path = Path.Combine(directory.FullName, "App.csproj");
            await File.WriteAllTextAsync(path, $"""<Project Sdk="Microsoft.NET.Sdk">{projectContent}</Project>""", TestContext.Current.CancellationToken);
            var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { ["Program.cs"] = $"class A\n{{\n#if {symbol}\n    int F;\n#endif\n}}" });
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

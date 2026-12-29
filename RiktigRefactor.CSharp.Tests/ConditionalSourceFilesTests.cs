using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.ChainExclusiveIfs;
using RiktigRefactor.CSharp.ConsolidateConditionalFragments;
using RiktigRefactor.CSharp.ConvertToInstanceMethod;
using RiktigRefactor.CSharp.ExtractConstant;
using RiktigRefactor.CSharp.ExtractIife;
using RiktigRefactor.CSharp.ExtractMethod;
using RiktigRefactor.CSharp.ExtractObjectFromArguments;
using RiktigRefactor.CSharp.ExtractVariable;
using RiktigRefactor.CSharp.InlineFunction;
using RiktigRefactor.CSharp.InlineVariable;
using RiktigRefactor.CSharp.IntroduceEmptyConditional;
using RiktigRefactor.CSharp.IntroduceGuardClause;
using RiktigRefactor.CSharp.IntroduceParameter;
using RiktigRefactor.CSharp.JoinNestedIfs;
using RiktigRefactor.CSharp.MakeMethodStatic;
using RiktigRefactor.CSharp.MoveStatementIntoBranches;
using RiktigRefactor.CSharp.MoveStaticMember;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.RemoveDeadAssignment;
using RiktigRefactor.CSharp.RemoveUnusedReturnedValue;
using RiktigRefactor.CSharp.Rename;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.ReplaceConditionWithKnownValue;
using RiktigRefactor.CSharp.ReplaceDuplicateMethod;
using RiktigRefactor.CSharp.ReplaceParameterWithValue;
using RiktigRefactor.CSharp.ReturnFromEachBranch;
using RiktigRefactor.CSharp.SimplifyConstantCondition;
using RiktigRefactor.CSharp.SplitAndCondition;
using RiktigRefactor.CSharp.SplitVariable;
using RiktigRefactor.CSharp.UnrollLoop;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Only the files of one configuration are loaded, so a project that compiles others in another configuration can't be checked.</summary>
public class ConditionalSourceFilesTests : IDisposable
{
    static readonly Dictionary<string, Func<Solution, DocumentId, int, Task<RefactoringResult>>> Refactorings = new(StringComparer.Ordinal)
    {
        ["Chain Exclusive Ifs"] = (solution, document, position) => ChainExclusiveIfsRefactoring.ChainAsync(solution, document, position, experimental: true),
        ["Consolidate Duplicate Conditional Fragments"] = (solution, document, position) => ConsolidateConditionalFragmentsRefactoring.ConsolidateAsync(solution, document, position, experimental: true),
        ["Convert Static Method to Instance Method"] = (solution, document, position) => ConvertToInstanceMethodRefactoring.MoveAsync(solution, document, position, "order", experimental: true),
        ["Extract Constant"] = (solution, document, position) => ExtractConstantRefactoring.ExtractAsync(solution, document, new TextSpan(position, 1), "Limit", experimental: true),
        ["Extract Object from Arguments"] = (solution, document, position) => ExtractObjectFromArgumentsRefactoring.ExtractAsync(solution, document, position, ["count", "size"], "Dimensions", experimental: true),
        ["Extract Variable"] = (solution, document, position) => ExtractVariableRefactoring.ExtractAsync(solution, document, new TextSpan(position, "count + 1".Length), "next", experimental: true),
        ["Inline Function"] = (solution, document, position) => InlineFunctionRefactoring.InlineAsync(solution, document, position, experimental: true),
        ["Inline Variable"] = (solution, document, position) => InlineVariableRefactoring.InlineAsync(solution, document, position, experimental: true),
        ["Introduce Empty Conditional"] = (solution, document, position) => IntroduceEmptyConditionalRefactoring.IntroduceAsync(solution, document, position, "isOpen", experimental: true),
        ["Introduce Guard Clause"] = (solution, document, position) => IntroduceGuardClauseRefactoring.IntroduceAsync(solution, document, position, experimental: true),
        ["Introduce Parameter"] = (solution, document, position) => IntroduceParameterRefactoring.IntroduceAsync(solution, document, new TextSpan(position, 1), "factor", experimental: true),
        ["Join Nested Ifs"] = (solution, document, position) => JoinNestedIfsRefactoring.JoinAsync(solution, document, position, experimental: true),
        ["Make Method Static"] = (solution, document, position) => MakeMethodStaticRefactoring.MakeStaticAsync(solution, document, position, experimental: true),
        ["Move Statement into Branches"] = (solution, document, position) => MoveStatementIntoBranchesRefactoring.MoveAsync(solution, document, position, experimental: true),
        ["Remove Dead Assignment"] = (solution, document, position) => RemoveDeadAssignmentRefactoring.RemoveAsync(solution, document, position, experimental: true),
        ["Remove Unused Returned Value"] = (solution, document, position) => RemoveUnusedReturnedValueRefactoring.RemoveAsync(solution, document, position, experimental: true),
        ["Reorder Parameters"] = (solution, document, position) => ReorderParametersRefactoring.ReorderAsync(solution, document, position, ["size", "count"], experimental: true),
        ["Replace Condition with Known Value"] = (solution, document, position) => ReplaceConditionWithKnownValueRefactoring.ReplaceAsync(solution, document, new TextSpan(position, "!isOpen".Length), experimental: true),
        ["Replace Duplicate Method with Call"] = (solution, document, position) => ReplaceDuplicateMethodRefactoring.ReplaceAsync(solution, document, position, document, position + "First() => 5; static int ".Length, experimental: true),
        ["Replace Parameter with Value"] = (solution, document, position) => ReplaceParameterWithValueRefactoring.ReplaceAsync(solution, document, position, experimental: true),
        ["Return from Each Branch"] = (solution, document, position) => ReturnFromEachBranchRefactoring.ReturnAsync(solution, document, position, experimental: true),
        ["Simplify Constant Condition"] = (solution, document, position) => SimplifyConstantConditionRefactoring.SimplifyAsync(solution, document, position, experimental: true),
        ["Split And-Condition"] = (solution, document, position) => SplitAndConditionRefactoring.SplitAsync(solution, document, position, experimental: true),
        ["Split Variable"] = (solution, document, position) => SplitVariableRefactoring.SplitAsync(solution, document, position, "second", experimental: true),
        ["Unroll Loop"] = (solution, document, position) => UnrollLoopRefactoring.UnrollAsync(solution, document, position, experimental: true),
    };

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public static TheoryData<string, string> OtherRefactorings { get; } = new()
    {
        { "Chain Exclusive Ifs", "static void Run(Order order, bool isOpen, int count)\n{\n|if (count == 1) { Log(1); }\nif (count == 2) { Log(2); }\n}" },
        { "Consolidate Duplicate Conditional Fragments", "static void Run(Order order, bool isOpen, int count)\n{\n|if (isOpen)\n{\nLog(1);\n}\nelse\n{\nLog(1);\n}\n}" },
        { "Convert Static Method to Instance Method", "static void Run(Order order, bool isOpen, int count) => Total(new Order()); public static int |Total(Order order) => order.Count;" },
        { "Extract Constant", "static void Run(Order order, bool isOpen, int count)\n{\nLog(|5);\n}" },
        { "Extract Object from Arguments", "static void Run(Order order, bool isOpen, int count)\n{\nArea(1, 2);\n} static int |Area(int count, int size) => count * size;" },
        { "Extract Variable", "static void Run(Order order, bool isOpen, int count)\n{\nLog(|count + 1);\n}" },
        { "Inline Function", "static void Run(Order order, bool isOpen, int count)\n{\nLog(|Two());\n} static int Two() => 2;" },
        { "Inline Variable", "static void Run(Order order, bool isOpen, int count)\n{\nvar |two = 2;\nLog(two);\n}" },
        { "Introduce Empty Conditional", "static void Run(Order order, bool isOpen, int count)\n{\n|Log(1);\n}" },
        { "Introduce Guard Clause", "static void Run(Order order, bool isOpen, int count)\n{\n|if (isOpen)\n{\nLog(1);\n}\n}" },
        { "Introduce Parameter", "static void Run(Order order, bool isOpen, int count)\n{\nLog(Twice(1));\n} static int Twice(int value) => value * |2;" },
        { "Join Nested Ifs", "static void Run(Order order, bool isOpen, int count)\n{\n|if (isOpen) { if (count == 1) { Log(1); } }\n}" },
        { "Make Method Static", "static void Run(Order order, bool isOpen, int count)\n{\nnew Program().Work();\n} void |Work() => Log(1);" },
        { "Move Statement into Branches", "static void Run(Order order, bool isOpen, int count)\n{\nif (isOpen)\n{\nLog(1);\n}\nelse\n{\nLog(2);\n}\n|Log(3);\n}" },
        { "Remove Dead Assignment", "static void Run(Order order, bool isOpen, int count)\n{\nint two;\n|two = 2;\nLog(1);\n}" },
        { "Remove Unused Returned Value", "static void Run(Order order, bool isOpen, int count)\n{\nvar (_, second) = Both(1);\nLog(second);\n} static (int, int) Both(int value) { return (|value, 2); }" },
        { "Reorder Parameters", "static void Run(Order order, bool isOpen, int count)\n{\nArea(1, 2);\n} static int |Area(int count, int size) => count * size;" },
        { "Replace Condition with Known Value", "static void Run(Order order, bool isOpen, int count)\n{\nif (isOpen)\n{\nif (|!isOpen) { Log(1); }\n}\n}" },
        { "Replace Duplicate Method with Call", "static void Run(Order order, bool isOpen, int count)\n{\nLog(First() + Second());\n} static int |First() => 5; static int Second() => 5;" },
        { "Replace Parameter with Value", "static void Run(Order order, bool isOpen, int count)\n{\nPrint(5);\n} static void Print(int |value) { Log(value); }" },
        { "Return from Each Branch", "static void Run(Order order, bool isOpen, int count)\n{\nPick(isOpen);\n} static int Pick(bool isOpen)\n{\nint result;\nif (isOpen)\n{\nresult = 1;\n}\nelse\n{\nresult = 2;\n}\nreturn |result;\n}" },
        { "Simplify Constant Condition", "static void Run(Order order, bool isOpen, int count)\n{\n|if (1 == 1) { Log(1); }\n}" },
        { "Split And-Condition", "static void Run(Order order, bool isOpen, int count)\n{\n|if (isOpen && count == 1) { Log(1); }\n}" },
        { "Split Variable", "static void Run(Order order, bool isOpen, int count)\n{\n|count = 2;\nLog(count);\n}" },
        { "Unroll Loop", "static void Run(Order order, bool isOpen, int count)\n{\n|for (int i = 0; i < 2; i++)\n{\nLog(i);\n}\n}" },
    };

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Theory]
    [InlineData("""<ItemGroup><Compile Remove="Debug.cs" Condition="'$(Configuration)' != 'Debug'" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="'$(OS)' == 'Windows_NT'"><Compile Include="../Windows.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="$([MSBuild]::IsOSPlatform('Windows'))"><Compile Include="../Windows.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup><Compile Include="../$(Configuration)/Settings.cs" /></ItemGroup>""")]
    [InlineData("""<PropertyGroup><Extra Condition="'$(Configuration)' == 'Debug'">true</Extra></PropertyGroup><ItemGroup Condition="'$(Extra)' == 'true'"><Compile Include="../Extra.cs" /></ItemGroup>""")]
    [InlineData("""<Choose><When Condition="'$(Configuration)' == 'Debug'" /><Otherwise><ItemGroup><Compile Include="../Release.cs" /></ItemGroup></Otherwise></Choose>""")]
    [InlineData("""<ItemGroup><Compile Remove="Debug.cs" Condition="'$(Optimize)' != 'true'" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="'$(DebugSymbols)' == 'true'"><Compile Remove="Debug.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="$(DefineConstants.Contains('DEBUG'))"><Compile Remove="Debug.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup><Compile Remove="Debug.cs" /></ItemGroup><Target Name="Add" BeforeTargets="CoreCompile" Condition="'$(Optimize)' == 'true'"><ItemGroup><Compile Include="Debug.cs" /></ItemGroup></Target>""")]
    [InlineData("""<ItemGroup><Extra Include="Debug.cs" Condition="'$(Optimize)' == 'true'" /><Compile Include="@(Extra)" /></ItemGroup>""")]
    [InlineData("""<Target Name="Add"><CreateItem Include="$(Configuration).cs"><Output TaskParameter="Include" ItemName="Compile" /></CreateItem></Target>""")]
    [InlineData("""<ItemGroup Condition="'$([System.Environment]::GetEnvironmentVariable(CI))' == ''"><Compile Remove="Debug.cs" /></ItemGroup>""")]
    [InlineData("""<Target Name="Add" BeforeTargets="BeforeBuild"><ItemGroup><Compile Include="Extra.txt" /></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Add" BeforeTargets="BeforeBuild"><ItemGroup><Compile Remove="Program.cs" /></ItemGroup></Target>""")]
    [InlineData("""<Target Name="Define" BeforeTargets="BeforeBuild"><PropertyGroup><DefineConstants>$(DefineConstants);FOO</DefineConstants></PropertyGroup></Target>""")]
    [InlineData("""<PropertyGroup><CompilerResponseFile>extra.rsp</CompilerResponseFile></PropertyGroup>""")]
    [InlineData("""<Import Project="$(BuildDirectory)common.targets" />""")]
    [InlineData("""<ItemGroup><compile Include="../Release.cs" Condition="'$(Configuration)' == 'Release'" /></ItemGroup>""")]
    [InlineData("""<PropertyGroup><enableDefaultCompileItems Condition="'$(Configuration)' == 'Release'">false</enableDefaultCompileItems></PropertyGroup>""")]
    [InlineData("""<PropertyGroup><compilerResponseFile>extra.rsp</compilerResponseFile></PropertyGroup>""")]
    [InlineData("""<Target Name="CompileMore"><csc Sources="Extra.cs" /></Target>""")]
    public void Refuses(string content)
        => Assert.Equal("conditional-source-file", FindProblemInProject(content)?.Code);

    [Theory]
    [InlineData("")]
    [InlineData("""<ItemGroup><Compile Include="../Shared.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="'$(TargetFramework)' == 'net8.0'"><Compile Include="../Old.cs" /></ItemGroup>""")]
    [InlineData("""<PropertyGroup Condition="'$(Configuration)' == 'Release'"><Optimize>true</Optimize></PropertyGroup>""")]
    [InlineData("""<PropertyGroup><Shared>../Shared</Shared></PropertyGroup><ItemGroup><Compile Include="$(Shared)/*.cs" /></ItemGroup>""")]
    [InlineData("""<ItemGroup Condition="$([MSBuild]::IsTargetFrameworkCompatible('$(TargetFramework)', 'net8.0'))"><Compile Remove="Old.cs" /></ItemGroup>""")]
    [InlineData("""<PropertyGroup><DefaultItemExcludes>$(DefaultItemExcludes);samples/**</DefaultItemExcludes></PropertyGroup>""")]
    [InlineData("""<Target Name="Add"><ItemGroup><Compile Include="$(IntermediateOutputPath)Program.cs" /></ItemGroup></Target>""")]
    [InlineData("""<Import Project="$([MSBuild]::GetPathOfFileAbove('Directory.Build.props', '$(MSBuildThisFileDirectory)../'))" />""")]
    [InlineData("""<Import Project="missing.props" Condition="Exists('missing.props')" />""")]
    public void Accepts(string content)
        => Assert.Null(FindProblemInProject(content));

    [Fact]
    public void RefusesWhenABuildFileAboveTheProjectHasTheCondition()
    {
        File.WriteAllText(Path.Combine(this._directory, "Directory.Build.props"), """<Project><Import Project="Files.props" /></Project>""");
        File.WriteAllText(Path.Combine(this._directory, "Files.props"), """<Project><ItemGroup><Compile Remove="Debug.cs" Condition="'$(Configuration)' != 'Debug'" /></ItemGroup></Project>""");

        Assert.Equal("conditional-source-file", FindProblemInProject(string.Empty)?.Code);
    }

    [Fact]
    public void RefusesWhenTheFileOfCentralPackageVersionsHasTheCondition()
    {
        File.WriteAllText(Path.Combine(this._directory, "Directory.Packages.props"), """<Project><ItemGroup><Compile Include="../Release.cs" Condition="'$(Configuration)' == 'Release'" /></ItemGroup></Project>""");

        Assert.Equal("conditional-source-file", FindProblemInProject(string.Empty)?.Code);
    }

    [Fact]
    public void AcceptsCentralPackageVersions()
    {
        File.WriteAllText(Path.Combine(this._directory, "Directory.Packages.props"), """<Project><PropertyGroup><ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally></PropertyGroup><ItemGroup><PackageVersion Include="Humanizer.Core" Version="2.14.1" /></ItemGroup></Project>""");

        Assert.Null(FindProblemInProject("""<ItemGroup><PackageReference Include="Humanizer.Core" /></ItemGroup>"""));
    }

    [Theory]
    [InlineData("Files.props")]
    [InlineData("*.props")]
    public void RefusesWhenAFileIsImportedInOneConfiguration(string imported)
    {
        Directory.CreateDirectory(Path.Combine(this._directory, "App"));
        File.WriteAllText(Path.Combine(this._directory, "App", "Files.props"), """<Project><ItemGroup><Compile Remove="Debug.cs" /></ItemGroup></Project>""");

        Assert.Equal("conditional-source-file", FindProblemInProject($"""<Import Project="{imported}" Condition="'$(Optimize)' == 'true'" />""")?.Code);
    }

    [Theory]
    [InlineData("""<DirectoryBuildPropsPath>$(MSBuildThisFileDirectory)Files.props</DirectoryBuildPropsPath>""")]
    [InlineData("""<directoryBuildTargetsPath>$(MSBuildProjectDirectory)/Files.props</directoryBuildTargetsPath>""")]
    [InlineData("""<DirectoryPackagesPropsPath>$(MSBuildThisFileDirectory)..\App\Files.props</DirectoryPackagesPropsPath>""")]
    [InlineData("""<CustomBeforeMicrosoftCommonTargets>$(MSBuildThisFileDirectory)Files.props</CustomBeforeMicrosoftCommonTargets>""")]
    [InlineData("""<AfterMicrosoftNETSdkTargets>$(MSBuildThisFileDirectory)Files.props</AfterMicrosoftNETSdkTargets>""")]
    [InlineData("""<CustomAfterMicrosoftCSharpTargets>$(SharedDirectory)Shared.targets</CustomAfterMicrosoftCSharpTargets>""")]
    public void RefusesWhenAFileThatAPropertyMakesTheSdkImportMayHaveTheCondition(string property)
    {
        WriteNextToProject("Files.props", """<Project><ItemGroup><Compile Include="../Release.cs" Condition="'$(Configuration)' == 'Release'" /></ItemGroup></Project>""");

        Assert.Equal("conditional-source-file", FindProblemInProject($"<PropertyGroup>{property}</PropertyGroup>")?.Code);
    }

    [Fact]
    public void RefusesWhenAPropertyMakesTheSdkImportAFileInOneConfiguration()
    {
        WriteNextToProject("Files.props", """<Project><ItemGroup><Compile Remove="Debug.cs" /></ItemGroup></Project>""");

        Assert.Equal("conditional-source-file", FindProblemInProject("""<PropertyGroup Condition="'$(Configuration)' == 'Release'"><CustomAfterMicrosoftCommonTargets>$(MSBuildThisFileDirectory)Files.props</CustomAfterMicrosoftCommonTargets></PropertyGroup>""")?.Code);
    }

    [Theory]
    [InlineData("""<DirectoryBuildPropsPath>$(MSBuildThisFileDirectory)Files.props</DirectoryBuildPropsPath>""")]
    [InlineData("""<DirectoryBuildPropsPath />""")]
    [InlineData("""<LanguageTargets>$(MSBuildToolsPath)\Microsoft.CSharp.targets</LanguageTargets>""")]
    public void AcceptsAPropertyThatMakesTheSdkImportAnOrdinaryFile(string property)
    {
        WriteNextToProject("Files.props", """<Project><PropertyGroup Condition="'$(Configuration)' == 'Release'"><Optimize>true</Optimize></PropertyGroup></Project>""");

        Assert.Null(FindProblemInProject($"<PropertyGroup>{property}</PropertyGroup>"));
    }

    [Theory]
    [InlineData("<Project><ItemGroup></Project>")]
    [InlineData("<Project><PropertyGroup><Separator>&#x1;</Separator></PropertyGroup></Project>")]
    public void RefusesWhenABuildFileIsNotValidXml(string content)
    {
        WriteNextToProject("Files.props", content);

        Assert.Contains("Files.props", FindProblemInProject("""<Import Project="Files.props" Condition="'$(Configuration)' == 'Release'" />""")?.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RefusesWhenAnImportedFileImportsAFileThatCannotBeFound()
    {
        WriteNextToProject("Files.props", """<Project><Import Project="$(BuildDirectory)common.targets" /></Project>""");

        Assert.Equal("conditional-source-file", FindProblemInProject("""<Import Project="Files.props" />""")?.Code);
    }

    [Fact]
    public void RefusesWhenABuildFileCannotBeRead()
    {
        WriteNextToProject("App.csproj.user", "<Project />");
        using var locked = new FileStream(Path.Combine(this._directory, "App", "App.csproj.user"), FileMode.Open, FileAccess.Read, FileShare.None);

        Assert.Equal("conditional-source-file", FindProblemInProject(string.Empty)?.Code);
    }

    // MSBuild ignores the encoding that the file names, and replaces what is not valid in UTF-8.
    [Theory]
    [InlineData("<Project><!-- caf\u00e9 -->")]
    [InlineData("<?xml version=\"1.0\" encoding=\"windows-1252\"?><Project><!-- caf\u00e9 -->")]
    public void ReadsABuildFileInAnotherEncoding(string start)
    {
        Assert.Null(FindProblemWith("<PropertyGroup><Optimize>true</Optimize></PropertyGroup>"));
        Assert.Equal("conditional-source-file", FindProblemWith("<ItemGroup><Compile Include=\"../$(Configuration).cs\" /></ItemGroup>")?.Code);

        RefusalReason? FindProblemWith(string content)
        {
            File.WriteAllText(Path.Combine(this._directory, "Directory.Build.props"), $"{start}{content}</Project>", Encoding.Latin1);
            return FindProblemInProject(string.Empty);
        }
    }

    // MSBuild imports `obj/<project file>.*.props` and `.targets`, which NuGet and other tools write, or a person.
    [Theory]
    [InlineData("App.csproj.mine.props")]
    [InlineData("App.csproj.mine.targets")]
    public void RefusesWhenAFileInTheObjDirectoryHasTheCondition(string fileName)
    {
        WriteNextToProject(Path.Combine("obj", fileName), """<Project><ItemGroup><Compile Remove="Debug.cs" Condition="'$(Configuration)' != 'Debug'" /></ItemGroup></Project>""");

        Assert.Equal("conditional-source-file", FindProblemInProject(string.Empty)?.Code);
    }

    [Theory]
    [InlineData("App.csproj.nuget.g.props", """<Import Project="/fallback/humanizer.core/build/Humanizer.Core.props" /><Import Project="$(OtherRoot)more.props" />""")]
    [InlineData("App.csproj.nuget.g.targets", """<Import Project="$(OtherRoot)more.targets" />""")]
    [InlineData("App.csproj.EntityFrameworkCore.targets", """<Target Name="GetEFProjectMetadata"><ItemGroup><EFProjectMetadata Include="AssemblyName: $(AssemblyName)" /></ItemGroup><WriteLinesToFile File="$(EFProjectMetadataFile)" Lines="@(EFProjectMetadata)" /></Target>""")]
    [InlineData("Other.csproj.mine.props", """<ItemGroup><Compile Include="../$(Configuration).cs" /></ItemGroup>""")]
    public void AcceptsWhatToolsWriteInTheObjDirectory(string fileName, string content)
    {
        WriteNextToProject(Path.Combine("obj", fileName), $"<Project>{content}</Project>");

        Assert.Null(FindProblemInProject(string.Empty));
    }

    [Theory]
    [InlineData("""<ItemGroup><Compile Include="../$(Configuration).cs" /></ItemGroup>""", true)]
    [InlineData("<ItemGroup />", false)]
    public void FindsTheObjDirectoryInAnotherPlaceThroughTheGeneratedSources(string content, bool isRefused)
    {
        var solution = CreateSolution("<PropertyGroup><UseArtifactsOutput>true</UseArtifactsOutput></PropertyGroup>", "class Program;", Path.Combine(this._directory, "artifacts", "obj", "App", "debug", "App.AssemblyInfo.cs"));
        WriteNextToProject("../artifacts/obj/App/project.assets.json", "{}");
        WriteNextToProject("../artifacts/obj/App/App.csproj.mine.props", $"<Project>{content}</Project>");

        Assert.Equal(isRefused, ConditionalSourceFiles.FindProblem(solution) is not null);
    }

    [Fact]
    public void RefusesWhenTheObjDirectoryIsInAPlaceThatCannotBeFound()
        => Assert.Equal("conditional-source-file", FindProblemInProject("<PropertyGroup><BaseIntermediateOutputPath>$(Elsewhere)</BaseIntermediateOutputPath></PropertyGroup>")?.Code);

    [Fact]
    public void AcceptsAPropertyThatLeavesTheObjDirectoryWhereItIs()
    {
        WriteNextToProject("obj/project.assets.json", "{}");

        Assert.Null(FindProblemInProject("<PropertyGroup><BaseIntermediateOutputPath>$(MSBuildProjectDirectory)/obj/</BaseIntermediateOutputPath></PropertyGroup>"));
    }

    // The SDK imports the profile in every build, not only when it publishes.
    [Theory]
    [InlineData("<PublishProfile>Folder</PublishProfile>", "Properties/PublishProfiles/Folder.pubxml")]
    [InlineData("<publishProfile>Folder.pubxml</publishProfile>", "Properties/PublishProfiles/Folder.pubxml")]
    [InlineData("""<PublishProfile>Properties\PublishProfiles\Folder.pubxml</PublishProfile>""", "Properties/PublishProfiles/Folder.pubxml")]
    [InlineData("<PublishProfileName>To.Folder</PublishProfileName>", "Properties/PublishProfiles/To.Folder.pubxml")]
    [InlineData("<PublishProfile>Folder</PublishProfile>", "Properties/PublishProfiles/Folder.pubxml.user")]
    [InlineData("<PublishProfileFullPath>$(MSBuildProjectDirectory)/Folder.pubxml</PublishProfileFullPath>", "Folder.pubxml.user")]
    [InlineData("<PublishProfile>Folder</PublishProfile><AppDesignerFolder>Mine</AppDesignerFolder>", "Mine/PublishProfiles/Folder.pubxml")]
    [InlineData("<PublishProfile>$(Profile)</PublishProfile>", "Properties/PublishProfiles/Folder.pubxml")]
    [InlineData("<PublishProfile>Folder</PublishProfile><_PublishProfileRootFolder>$(MSBuildProjectDirectory)/Mine/</_PublishProfileRootFolder>", "Mine/Folder.pubxml")]
    public void RefusesWhenAPublishProfileMayHaveTheCondition(string properties, string profile)
    {
        WriteNextToProject(profile, """<Project><ItemGroup><Compile Include="../$(Configuration).cs" /></ItemGroup></Project>""");

        Assert.Equal("conditional-source-file", FindProblemInProject($"<PropertyGroup>{properties}</PropertyGroup>")?.Code);
    }

    [Theory]
    [InlineData("<PublishProfile>Folder</PublishProfile>")]
    [InlineData("<PublishProfile>DefaultContainer</PublishProfile>")]
    [InlineData("<PublishProfile />")]
    [InlineData("<PublishProfile>Folder</PublishProfile><AppDesignerFolder>Properties</AppDesignerFolder>")]
    public void AcceptsAnOrdinaryPublishProfile(string properties)
    {
        WriteNextToProject("Properties/PublishProfiles/Folder.pubxml", "<Project><PropertyGroup><Configuration>Release</Configuration><PublishDir>bin/publish/</PublishDir></PropertyGroup></Project>");
        WriteNextToProject("Properties/PublishProfiles/Other.pubxml", """<Project><ItemGroup><Compile Include="../$(Configuration).cs" /></ItemGroup></Project>""");

        Assert.Null(FindProblemInProject($"<PropertyGroup>{properties}</PropertyGroup>"));
    }

    // The SDK imports files from these directories, or with these names.
    [Theory]
    [InlineData("MSBuildUserExtensionsPath", "$(MSBuildProjectDirectory)/extensions")]
    [InlineData("msbuildUserExtensionsPath", "../extensions")]
    [InlineData("MSBuildExtensionsPath", "$(MSBuildProjectDirectory)/extensions")]
    [InlineData("MSBuildExtensionsPath32", "$(MSBuildProjectDirectory)/extensions")]
    [InlineData("RoslynTargetsPath", "$(MSBuildProjectDirectory)/roslyn")]
    [InlineData("_DirectoryBuildPropsFile", "Other.props")]
    [InlineData("_DirectoryBuildTargetsBasePath", "$(MSBuildProjectDirectory)/build")]
    [InlineData("_DirectoryPackagesPropsFile", "Other.props")]
    [InlineData("_PublishTargetsDir", "$(MSBuildProjectDirectory)/publish/")]
    public void RefusesWhenAPropertyGivesTheFilesThatTheSdkImportsAnotherPlace(string property, string value)
        => Assert.Equal("conditional-source-file", FindProblemInProject($"<PropertyGroup><{property}>{value}</{property}></PropertyGroup>")?.Code);

    [Theory]
    [InlineData("<RoslynTargetsPath />")]
    [InlineData("""<RoslynTargetsPath>$(MSBuildToolsPath)\Roslyn</RoslynTargetsPath>""")]
    [InlineData("""<RoslynTargetsPath>$(PkgMicrosoft_Net_Compilers_Toolset)\tasks\netcore</RoslynTargetsPath>""")]
    [InlineData("""<VisualStudioVersion Condition="'$(VisualStudioVersion)' == ''">10.0</VisualStudioVersion>""")]
    [InlineData("""<VSToolsPath Condition="'$(VSToolsPath)' == ''">$(MSBuildExtensionsPath32)\Microsoft\VisualStudio\v$(VisualStudioVersion)</VSToolsPath>""")]
    public void AcceptsAPropertyThatNamesAPlaceOfTheSdkOrOfAPackage(string property)
        => Assert.Null(FindProblemInProject($"<PropertyGroup>{property}</PropertyGroup>"));

    [Fact]
    public async Task EveryProvenRefactoringRefuses()
    {
        const string code = "class Program { static int Two() => 1 + int.Parse(\"1\"); static void Main() => Two(); } class Target { }";
        var solution = CreateSolution("""<ItemGroup><Compile Remove="Debug.cs" Condition="'$(Configuration)' != 'Debug'" /></ItemGroup>""", code);
        var document = solution.Projects.Single().DocumentIds.Single();
        var method = code.IndexOf("Two", StringComparison.Ordinal);
        var selection = new TextSpan(code.IndexOf("int.Parse", StringComparison.Ordinal), "int.Parse(\"1\")".Length);

        RefactoringResult[] results =
        [
            await RenameRefactoring.RenameAsync(solution, document, method, "Second", cancellationToken: TestContext.Current.CancellationToken),
            await ExtractIifeRefactoring.ExtractAsync(solution, document, selection, cancellationToken: TestContext.Current.CancellationToken),
            await ExtractMethodRefactoring.ExtractAsync(solution, document, selection, "Parsed", cancellationToken: TestContext.Current.CancellationToken),
            await MoveStaticMemberRefactoring.MoveAsync(solution, document, method, "Target", cancellationToken: TestContext.Current.CancellationToken),
        ];

        Assert.All(results, result => Assert.Equal("conditional-source-file", Assert.Single(result.Reasons).Code));
    }

    [Theory]
    [MemberData(nameof(OtherRefactorings))]
    public async Task EveryOtherRefactoringRefuses(string refactoring, string code)
    {
        var position = code.IndexOf('|', StringComparison.Ordinal);
        var program = $"class Order {{ public int Count = 2; }} class Program {{ static void Log(int value) {{ }} static void Main() => Run(new Order(), true, 1); {code.Remove(position, 1)} }}";
        var cursor = program.IndexOf(code.Remove(position, 1), StringComparison.Ordinal) + position;

        var withCondition = await RefactorAsync("""<ItemGroup><Compile Remove="Debug.cs" Condition="'$(Configuration)' != 'Debug'" /></ItemGroup>""");
        var ordinary = await RefactorAsync("""<PropertyGroup Condition="'$(Configuration)' == 'Release'"><Optimize>true</Optimize></PropertyGroup>""");

        Assert.Equal("conditional-source-file", Assert.Single(withCondition.Reasons).Code);
        Assert.True(ordinary.Status == RefactoringStatus.Success, string.Join("\n", ordinary.Reasons));

        Task<RefactoringResult> RefactorAsync(string projectContent)
        {
            var solution = CreateSolution(projectContent, program);
            return Refactorings[refactoring](solution, solution.Projects.Single().DocumentIds.Single(), cursor);
        }
    }

    RefusalReason? FindProblemInProject(string content) => ConditionalSourceFiles.FindProblem(CreateSolution(content, "class Program;"));

    void WriteNextToProject(string fileName, string content)
    {
        var path = Path.Combine(this._directory, "App", fileName);
        Directory.CreateDirectory(Path.Combine(this._directory, "App"));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    Solution CreateSolution(string projectContent, string code, string fileName = "Program.cs")
    {
        var projectPath = Path.Combine(Directory.CreateDirectory(Path.Combine(this._directory, "App")).FullName, "App.csproj");
        File.WriteAllText(projectPath, $"""<Project Sdk="Microsoft.NET.Sdk">{projectContent}</Project>""");
        var solution = TestWorkspace.CreateSolution(new Dictionary<string, string> { [fileName] = code });
        return solution.WithProjectFilePath(solution.ProjectIds[0], projectPath);
    }
}

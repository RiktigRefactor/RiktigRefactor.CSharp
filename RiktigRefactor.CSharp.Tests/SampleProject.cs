using System.Diagnostics;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>A small program in a project on disk, for tests that run the built tool.</summary>
public class SampleProject : IDisposable
{
    public const string Program = """
        class Program
        {
            static int Main()
            {
                var count = 0;
                count += Total(2);
                count += Sum(3);
                return count == 25 ? 0 : 1;
            }

            static int Total(int price) => price * 5;

            static int Sum(int price) => price * 5;
        }

        """;

    const string ProjectFile = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>net10.0</TargetFramework>
          </PropertyGroup>
        </Project>
        """;

    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public SampleProject(string program = Program)
    {
        File.WriteAllText(PathOf("Sample.csproj"), ProjectFile);
        File.WriteAllText(PathOf("Program.cs"), program);
    }

    public string Workspace => PathOf("Sample.csproj");

    public string ProgramFile => PathOf("Program.cs");

    public string PathOf(string name) => Path.Combine(this._directory, name);

    public string ReadProgram() => File.ReadAllText(ProgramFile);

    /// <summary>Extraction needs the types of expressions, so without this every type is unknown and the tool refuses.</summary>
    public async Task RestoreAsync()
    {
        var start = new ProcessStartInfo("dotnet", ["restore", this.Workspace]) { RedirectStandardOutput = true };
        using var restore = Process.Start(start)!;
        var output = await restore.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
        await restore.WaitForExitAsync(TestContext.Current.CancellationToken);
        Assert.True(restore.ExitCode == 0, output);
    }

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }
}

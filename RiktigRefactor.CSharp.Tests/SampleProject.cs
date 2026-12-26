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
        Restore();
    }

    public string Workspace => PathOf("Sample.csproj");

    public string ProgramFile => PathOf("Program.cs");

    public string PathOf(string name) => Path.Combine(this._directory, name);

    public string ReadProgram() => File.ReadAllText(ProgramFile);

    public void Dispose()
    {
        // Git makes its objects read-only, and Windows does not delete such files.
        foreach (var file in Directory.EnumerateFiles(this._directory, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(file, FileAttributes.Normal);
        }

        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>The tool refuses to refactor a project whose packages are not restored.</summary>
    void Restore()
    {
        var start = new ProcessStartInfo("dotnet", ["restore", Workspace]) { RedirectStandardOutput = true };
        using var restore = Process.Start(start)!;
        var output = restore.StandardOutput.ReadToEnd();
        restore.WaitForExit();
        Assert.True(restore.ExitCode == 0, output);
    }
}

using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Tool;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>`--apply` writes every file of a change, or none.</summary>
public class FileChangesTests : IDisposable
{
    readonly string _directory = Directory.CreateTempSubdirectory("riktig-cs-").FullName;

    public void Dispose()
    {
        Directory.Delete(this._directory, recursive: true);
        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task WritesAndCreatesFiles()
    {
        File.WriteAllText(PathOf("Old.cs"), "old");

        await new FileChanges([Create("New.cs", "new"), Rewrite("Old.cs", "old", "changed")]).WriteAsync();

        Assert.Equal(["New.cs: new", "Old.cs: changed"], Contents());
    }

    [Fact]
    public async Task PutsEveryFileBackWhenOneCannotBeWritten()
    {
        File.WriteAllText(PathOf("First.cs"), "first");
        File.WriteAllText(PathOf("Second.cs"), "second");
        var changes = new FileChanges([Create("New.cs", "new"), Rewrite("First.cs", "first", "changed"), Rewrite("Second.cs", "second", "changed")]);

        var error = await Assert.ThrowsAsync<IOException>(() => changes.WriteAsync(FailHalfwayInSecond));

        Assert.Equal("The change can't be written: The disk is full. Every file is as it was before.", error.Message);
        Assert.Equal(["First.cs: first", "Second.cs: second"], Contents());
    }

    [Fact]
    public async Task NamesTheFilesThatCannotBePutBack()
    {
        File.WriteAllText(PathOf("First.cs"), "first");
        var changes = new FileChanges([Rewrite("First.cs", "first", "changed")]);

        var error = await Assert.ThrowsAsync<IOException>(() => changes.WriteAsync(change =>
        {
            File.Delete(change.Path);
            Directory.CreateDirectory(change.Path);
            throw new IOException("The disk is gone.");
        }));

        Assert.Contains($"could not be put back as they were, so check them: `{PathOf("First.cs")}`", error.Message);
    }

    [Fact]
    public async Task WritesNothingWhenAFileChangedSinceItWasRead()
    {
        File.WriteAllText(PathOf("First.cs"), "first");
        File.WriteAllText(PathOf("Second.cs"), "second");
        var changes = new FileChanges([Create("New.cs", "new"), Rewrite("First.cs", "first", "changed"), Rewrite("Second.cs", "second", "changed")]);
        File.WriteAllText(PathOf("Second.cs"), "edited by hand");

        var error = await Assert.ThrowsAsync<IOException>(changes.WriteAsync);

        Assert.Contains("changed while the tool ran", error.Message);
        Assert.Equal(["First.cs: first", "Second.cs: edited by hand"], Contents());
    }

    [Fact]
    public async Task WritesNothingWhenAFileIsLocked()
    {
        File.WriteAllText(PathOf("Old.cs"), "old");
        var changes = new FileChanges([Create("New.cs", "new"), Rewrite("Old.cs", "old", "changed")]);

        IOException error;
        using (new FileStream(PathOf("Old.cs"), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            error = await Assert.ThrowsAsync<IOException>(changes.WriteAsync);
        }

        Assert.EndsWith("Nothing was changed.", error.Message);
        Assert.Equal(["Old.cs: old"], Contents());
    }

    [Fact]
    public async Task KeepsAFileThatAppearedWhereOneWouldBeCreated()
    {
        File.WriteAllText(PathOf("Old.cs"), "old");
        var changes = new FileChanges([Rewrite("Old.cs", "old", "changed"), Create("New.cs", "new")]);
        File.WriteAllText(PathOf("New.cs"), "made by hand");

        await Assert.ThrowsAsync<IOException>(changes.WriteAsync);

        Assert.Equal(["New.cs: made by hand", "Old.cs: old"], Contents());
    }

    async Task FailHalfwayInSecond(FileChange change)
    {
        var fails = Path.GetFileName(change.Path) == "Second.cs";
        await File.WriteAllBytesAsync(change.Path, fails ? change.NewBytes[..2] : change.NewBytes, TestContext.Current.CancellationToken);
        if (fails)
        {
            throw new IOException("The disk is full.");
        }
    }

    FileChange Create(string name, string text) => FileChange.Create(PathOf(name), SourceText.From(text));

    FileChange Rewrite(string name, string oldText, string newText) => FileChange.Rewrite(PathOf(name), SourceText.From(oldText), SourceText.From(newText));

    string PathOf(string name) => Path.Combine(this._directory, name);

    IEnumerable<string> Contents() => Directory.GetFiles(this._directory).Order(StringComparer.Ordinal).Select(file => $"{Path.GetFileName(file)}: {File.ReadAllText(file)}");
}

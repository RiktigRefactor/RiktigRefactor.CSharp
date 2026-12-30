using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>The git working tree that contains a directory. Runs the <c>git</c> executable, never through a shell.</summary>
public class GitRepository
{
    readonly string _directory;

    GitRepository(string directory)
    {
        this._directory = directory;
    }

    /// <summary>Returns the repository containing <paramref name="directory"/>, or null if it is not in one or git is not installed.</summary>
    public static async Task<GitRepository?> FindAsync(string directory)
    {
        var (exitCode, output) = await RunAsync(directory, ["rev-parse", "--is-inside-work-tree"], standardInput: null).ConfigureAwait(false);
        return exitCode == 0 && output.Trim() == "true" ? new GitRepository(directory) : null;
    }

    /// <summary>Whether the <c>git</c> executable can be run.</summary>
    public static async Task<bool> IsOnPathAsync()
    {
        var (exitCode, _) = await RunAsync(Environment.CurrentDirectory, ["--version"], standardInput: null).ConfigureAwait(false);
        return exitCode == 0;
    }

    /// <summary>Returns the files of <paramref name="files"/> that have staged or unstaged changes, or that git does not track, or throws <see cref="IOException"/> if git can't tell, such as for a file outside the repository.</summary>
    public async Task<IReadOnlyList<string>> FilesWithUncommittedChangesAsync(IReadOnlyList<string> files)
    {
        var existing = files.Where(File.Exists).Select(RelativePath).ToList();
        if (existing.Count == 0)
        {
            return [];
        }

        var (exitCode, output) = await RunAsync(this._directory, ["status", "--porcelain", "--untracked-files=all", "--ignored", "--", .. existing], standardInput: null).ConfigureAwait(false);
        return exitCode == 0
            ? [.. output.Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line[3..])]
            : throw new IOException($"`git status` failed: {output.Trim()}");
    }

    /// <summary>Returns every file of the repository that differs from the last commit or is untracked, but not the ignored ones, or throws <see cref="IOException"/> if git can't tell.</summary>
    public async Task<IReadOnlyList<UncommittedChange>> UncommittedChangesAsync()
    {
        // `--show-toplevel` would resolve symbolic links, so its paths could differ from those of the loaded files.
        var (rootExitCode, pathToRoot) = await RunAsync(this._directory, ["rev-parse", "--show-cdup"], standardInput: null).ConfigureAwait(false);
        var (exitCode, output) = await RunAsync(this._directory, ["status", "--porcelain", "-z", "--untracked-files=all", "--no-renames", "--ignore-submodules=none"], standardInput: null).ConfigureAwait(false);
        if (rootExitCode != 0 || exitCode != 0)
        {
            throw new IOException($"`git status` failed: {(rootExitCode != 0 ? pathToRoot : output).Trim()}");
        }

        var root = Path.Combine(this._directory, pathToRoot.TrimEnd('\r', '\n'));

        // Whatever follows the last terminator is a message of git, not a file.
        return [.. output.Split('\0')[..^1].Select(entry => new UncommittedChange(
            Path.GetFullPath(Path.Combine(root, entry[3..])),
            entry[3..],
            IsDeleted: entry[..2].Contains('D', StringComparison.Ordinal),
            IsUntracked: entry[..2] == "??"))];
    }

    /// <summary>Stages <paramref name="files"/> and commits just them, with hooks. Returns git's output when it fails, otherwise null.</summary>
    public async Task<string?> CommitAsync(IReadOnlyList<string> files, string message)
    {
        var relative = files.Select(RelativePath).ToList();
        var (addExitCode, addOutput) = await RunAsync(this._directory, ["add", "--", .. relative], standardInput: null).ConfigureAwait(false);
        if (addExitCode != 0)
        {
            return addOutput.Trim();
        }

        // Naming the paths again commits only them, even if something else was already staged.
        var (commitExitCode, commitOutput) = await RunAsync(this._directory, ["commit", "--file", "-", "--", .. relative], message).ConfigureAwait(false);
        return commitExitCode == 0 ? null : commitOutput.Trim();
    }

    string RelativePath(string file) => Path.GetRelativePath(this._directory, file).Replace('\\', '/');

    static async Task<(int ExitCode, string Output)> RunAsync(string workingDirectory, IEnumerable<string> arguments, string? standardInput)
    {
        var start = new ProcessStartInfo("git")
        {
            WorkingDirectory = workingDirectory,
            // A child that inherits the input of `riktig-cs mcp` could read the client's messages, or hang on Windows.
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
        };
        if (standardInput is not null)
        {
            start.StandardInputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        }

        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        try
        {
            using var process = Process.Start(start)!;
            await GiveInputAsync(process, standardInput ?? string.Empty).ConfigureAwait(false);

            var output = process.StandardOutput.ReadToEndAsync();
            var error = process.StandardError.ReadToEndAsync();
            await process.WaitForExitAsync().ConfigureAwait(false);
            return (process.ExitCode, await output.ConfigureAwait(false) + await error.ConfigureAwait(false));
        }
        catch (Win32Exception exception)
        {
            return (-1, $"Could not run git: {exception.Message}");
        }
    }

    static async Task GiveInputAsync(Process process, string standardInput)
    {
        try
        {
            await process.StandardInput.WriteAsync(standardInput).ConfigureAwait(false);
            process.StandardInput.Close();
        }
        catch (IOException)
        {
            // Git exited without reading it all, such as when a hook failed first; its exit code and output say why.
        }
    }
}

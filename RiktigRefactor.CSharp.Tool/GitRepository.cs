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

    /// <summary>Returns every file of the repository that differs from the last commit, staged or not, or is untracked, but not the ignored ones, or throws <see cref="IOException"/> if git can't tell.</summary>
    public async Task<IReadOnlyList<string>> UncommittedFilesAsync()
        => [.. (await ListAsync("status", "--porcelain", "-z", "--untracked-files=all", "--no-renames", "--ignore-submodules=none").ConfigureAwait(false)).Select(entry => entry[3..])];

    /// <summary>Returns the files that git was told not to look at, so that <see cref="UncommittedFilesAsync"/> misses changes in them.</summary>
    public async Task<IReadOnlyList<string>> FilesThatGitDoesNotLookAtAsync()
    {
        const char SkipWorktree = 'S';
        var root = Path.Combine(this._directory, (await OutputAsync("rev-parse", "--show-cdup").ConfigureAwait(false)).TrimEnd('\r', '\n'));
        var entries = await ListAsync("ls-files", "-v", "-z", "--full-name", ":/").ConfigureAwait(false);

        // A lowercase letter means `assume-unchanged`. A sparse checkout skips files too, but leaves them out of the working tree.
        return [.. entries.Where(entry => char.IsLower(entry[0]) || (entry[0] == SkipWorktree && File.Exists(Path.Combine(root, entry[2..])))).Select(entry => entry[2..])];
    }

    /// <summary>Returns the files of <paramref name="files"/> that git ignores, so that it would not commit them.</summary>
    public async Task<IReadOnlyList<string>> IgnoredFilesAsync(IReadOnlyList<string> files)
    {
        const int NoneIsIgnored = 1;
        var (exitCode, output) = await RunAsync(this._directory, ["check-ignore", "-z", "--stdin"], string.Join('\0', files.Select(RelativePath))).ConfigureAwait(false);
        return exitCode switch
        {
            0 => Entries(output),
            NoneIsIgnored => [],
            _ => throw new IOException($"`git check-ignore` failed: {output.Trim()}"),
        };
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

    async Task<IReadOnlyList<string>> ListAsync(params string[] arguments) => Entries(await OutputAsync(arguments).ConfigureAwait(false));

    async Task<string> OutputAsync(params string[] arguments)
    {
        var (exitCode, output) = await RunAsync(this._directory, arguments, standardInput: null).ConfigureAwait(false);
        return exitCode == 0 ? output : throw new IOException($"`git {arguments[0]}` failed: {output.Trim()}");
    }

    /// <summary>Whatever follows the last terminator is a message of git, not an entry.</summary>
    static IReadOnlyList<string> Entries(string output) => output.Split('\0')[..^1];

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

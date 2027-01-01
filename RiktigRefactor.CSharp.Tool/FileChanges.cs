namespace RiktigRefactor.CSharp.Tool;

/// <summary>The files that a change writes: all of them, or none.</summary>
public class FileChanges(IReadOnlyList<FileChange> changes)
{
    /// <summary>Writes every file. When one can't be written, puts back what was written and removes what was created.</summary>
    /// <exception cref="IOException">A file can't be written, or changed since the tool read it.</exception>
    public Task WriteAsync() => WriteAsync(WriteFileAsync);

    /// <param name="write">Writes a file. A test gives one that fails.</param>
    public async Task WriteAsync(Func<FileChange, Task> write)
    {
        foreach (var change in changes.Where(change => change.OldBytes is not null))
        {
            ThrowIfNotReady(change);
        }

        var begun = new List<FileChange>();
        try
        {
            foreach (var change in changes)
            {
                if (change.OldBytes is null)
                {
                    await CreateEmptyAsync(change.Path).ConfigureAwait(false);
                }

                begun.Add(change);
                await write(change).ConfigureAwait(false);
            }
        }
        catch (Exception exception)
        {
            throw new IOException($"The change can't be written: {exception.Message} {PutBack(begun)}", exception);
        }
    }

    /// <summary>Something that appeared there since the tool looked is not the tool's to write or to remove, so this fails then.</summary>
    static async Task CreateEmptyAsync(string path)
    {
        await using var created = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
    }

    /// <summary>Opening a file for writing finds one that is read-only or locked before anything is written.</summary>
    static void ThrowIfNotReady(FileChange change)
    {
        try
        {
            using var writable = new FileStream(change.Path, FileMode.Open, FileAccess.ReadWrite);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new IOException($"{exception.Message} Nothing was changed.", exception);
        }

        if (!File.ReadAllBytes(change.Path).AsSpan().SequenceEqual(change.OldBytes!.Value.Span))
        {
            throw new IOException($"`{change.Path}` changed while the tool ran, so the change may not fit it anymore. Nothing was changed. Try again.");
        }
    }

    static Task WriteFileAsync(FileChange change) => File.WriteAllBytesAsync(change.Path, change.NewBytes, CancellationToken.None);

    /// <returns>What the files hold now.</returns>
    static string PutBack(List<FileChange> written)
    {
        var problems = written.Select(TryPutBack).OfType<string>().ToList();
        return problems.Count == 0
            ? "Every file is as it was before."
            : $"These files could not be put back as they were, so check them: {string.Join(", ", problems)}.";
    }

    /// <returns>Why the file could not be put back, or null when it was.</returns>
    static string? TryPutBack(FileChange change)
    {
        try
        {
            if (change.OldBytes is { } oldBytes)
            {
                File.WriteAllBytes(change.Path, oldBytes.Span);
            }
            else
            {
                File.Delete(change.Path);
            }

            return null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return $"`{change.Path}` ({exception.Message})";
        }
    }
}

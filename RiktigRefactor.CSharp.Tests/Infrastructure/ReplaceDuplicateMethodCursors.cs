namespace RiktigRefactor.CSharp.Tests.Infrastructure;

/// <summary>Where the input marked the method to keep and its duplicate.</summary>
public record ReplaceDuplicateMethodCursors(Selection Keep, Selection Duplicate)
{
    /// <summary>Marks the method to keep; the duplicate is marked with <see cref="SelectionMarkers.Cursor"/>.</summary>
    public const string KeepCursor = "/*keep:|*/";

    public static (IReadOnlyDictionary<string, string> Files, ReplaceDuplicateMethodCursors Cursors) Strip(IReadOnlyDictionary<string, string> files)
    {
        var cleanFiles = new Dictionary<string, string>(StringComparer.Ordinal);
        var keeps = new List<Selection>();
        var duplicates = new List<Selection>();
        foreach (var (name, text) in files)
        {
            var keep = text.IndexOf(KeepCursor, StringComparison.Ordinal);
            var duplicate = text.IndexOf(SelectionMarkers.Cursor, StringComparison.Ordinal);
            if (keep >= 0)
            {
                var start = duplicate >= 0 && duplicate < keep ? keep - SelectionMarkers.Cursor.Length : keep;
                keeps.Add(new Selection(name, start, start));
            }

            if (duplicate >= 0)
            {
                var start = keep >= 0 && keep < duplicate ? duplicate - KeepCursor.Length : duplicate;
                duplicates.Add(new Selection(name, start, start));
            }

            cleanFiles[name] = text.Replace(KeepCursor, string.Empty, StringComparison.Ordinal).Replace(SelectionMarkers.Cursor, string.Empty, StringComparison.Ordinal);
        }

        if (keeps.Count != 1 || duplicates.Count != 1)
        {
            throw new InvalidOperationException($"Expected one {KeepCursor} and one {SelectionMarkers.Cursor} across all input files, found {keeps.Count} and {duplicates.Count}.");
        }

        return (cleanFiles, new ReplaceDuplicateMethodCursors(keeps[0], duplicates[0]));
    }
}

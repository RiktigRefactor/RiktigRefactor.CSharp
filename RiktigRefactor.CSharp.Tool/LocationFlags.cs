using System.CommandLine;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>The flags that give the main location of a request.</summary>
public class LocationFlags
{
    readonly Option<string?>? _at;

    readonly Option<string?>? _range;

    readonly Option<string?>? _from;

    readonly Option<string?>? _to;

    readonly Option<string?> _pattern = new("--selection-pattern") { Description = "A regular expression that checks the location, or finds it when the position is left out: give one capturing group around the target." };

    public LocationFlags(Command command, LocationKind kind)
    {
        if (kind == LocationKind.Cursor)
        {
            this._at = new("--at") { Description = "The cursor position as line:column, both 1-based." };
            command.Options.Add(this._at);
        }
        else
        {
            this._range = new("--range") { Description = "The selection as line:column-line:column, both 1-based, the end exclusive." };
            this._from = new("--from") { Description = "The start of the selection as line:column, instead of --range." };
            this._to = new("--to") { Description = "The end of the selection (exclusive) as line:column, instead of --range." };
            command.Options.Add(this._range);
            command.Options.Add(this._from);
            command.Options.Add(this._to);
        }

        command.Options.Add(this._pattern);
    }

    /// <summary>Reads <c>line:column-line:column</c>.</summary>
    /// <exception cref="ArgumentException">It is not a range.</exception>
    public static RequestedLocation ParseRange(string range, string? file, string? pattern)
    {
        var parts = range.Split('-');
        return parts.Length == 2
            ? new RequestedLocation(file, RefactoringCommand.ParsePosition(parts[0]), RefactoringCommand.ParsePosition(parts[1]), pattern)
            : throw new ArgumentException($"`{range}` is not a range. Use line:column-line:column.");
    }

    /// <param name="file">The file, or null when selection markers have to give it.</param>
    public RequestedLocation Read(ParseResult parseResult, string? file)
    {
        var pattern = parseResult.GetValue(this._pattern);
        if (this._at is not null)
        {
            var at = parseResult.GetValue(this._at);
            return new RequestedLocation(file, at is null ? null : RefactoringCommand.ParsePosition(at), null, pattern);
        }

        var range = parseResult.GetValue(this._range!);
        var from = parseResult.GetValue(this._from!);
        var to = parseResult.GetValue(this._to!);
        if (range is not null)
        {
            return from is null && to is null
                ? ParseRange(range, file, pattern)
                : throw new ArgumentException("Give the selection with --range or with --from and --to, not both.");
        }

        if (from is null != to is null)
        {
            throw new ArgumentException("--from and --to go together.");
        }

        return from is null
            ? new RequestedLocation(file, null, null, pattern)
            : new RequestedLocation(file, RefactoringCommand.ParsePosition(from), RefactoringCommand.ParsePosition(to!), pattern);
    }
}

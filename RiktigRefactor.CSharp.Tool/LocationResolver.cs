using System.Text;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>
/// Checks a location against its selection pattern, or finds it by the pattern,
/// as "Checking the location" and "Locating by pattern" in the specification say.
/// </summary>
public static class LocationResolver
{
    const int MostPlacesToName = 10;

    static readonly TimeSpan LongestMatch = TimeSpan.FromSeconds(10);

    /// <summary>Where the location is, or why the request is refused.</summary>
    /// <param name="markers">The selection markers that <paramref name="document"/> no longer has, but its file does, so that messages name the places in the file.</param>
    /// <exception cref="ArgumentException">The location is a mistake in the request.</exception>
    public static async Task<(ResolvedLocation? Location, RefactoringResult? Refusal)> ResolveAsync(
        Document document,
        RequestedLocation location,
        LocationKind kind,
        SelectionMarkers? markers,
        CancellationToken cancellationToken)
    {
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var span = GivenSpan(text, location, kind);
        if (location.SelectionPattern is { } pattern)
        {
            var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false) ?? throw new ArgumentException($"`{document.Name}` has no syntax tree.");
            var file = document.FilePath ?? document.Name;
            var search = new PatternSearch(file, text, root, kind, markers);
            var (found, refusal) = span is { } given ? search.Check(pattern, given) : search.Locate(pattern);
            if (refusal is not null)
            {
                return (null, refusal);
            }

            span = found;
        }

        var selected = span!.Value;
        var resolved = new ResolvedLocation(document.FilePath!, Ranges.ToPosition(text, selected.Start), Ranges.ToPosition(text, selected.End));
        return (resolved, null);
    }

    /// <summary>The span that the positions give, or null when the pattern has to find it.</summary>
    static TextSpan? GivenSpan(SourceText text, RequestedLocation location, LocationKind kind)
    {
        if (location.Start is not { } start)
        {
            if (location.End is not null || location.SelectionPattern is null)
            {
                var positions = kind == LocationKind.Cursor ? "a position (`start`, or `--at`)" : "a range (`start` and `end`, or `--range`)";
                throw new ArgumentException($"The location needs {positions}, or a `selectionPattern` with one capturing group. On the command line, the file can have selection markers instead, such as `/*|*/`.");
            }

            return null;
        }

        var startOffset = Ranges.ToOffset(text, start);
        if (kind == LocationKind.Cursor)
        {
            return location.End is null || location.End == start
                ? new TextSpan(startOffset, 0)
                : throw new ArgumentException("This refactoring takes a cursor: give `start` alone, or an equal `end`.");
        }

        var end = location.End ?? throw new ArgumentException("This refactoring takes a range: give both `start` and `end`.");
        var endOffset = Ranges.ToOffset(text, end);
        return endOffset < startOffset
            ? throw new ArgumentException($"The end of the range, {end.Line}:{end.Column}, is before its start, {start.Line}:{start.Column}.")
            : TextSpan.FromBounds(startOffset, endOffset);
    }

    /// <summary>Matches a pattern against a file as a pattern sees it: with `\n` for every line break.</summary>
    class PatternSearch
    {
        readonly string _file;

        readonly SourceText _text;

        readonly SyntaxNode _root;

        readonly LocationKind _kind;

        readonly string _seen;

        readonly SelectionMarkers? _markers;

        /// <summary>The offsets in the file of the `\r` of each `\r\n`, which the pattern does not see.</summary>
        readonly List<int> _removed = [];

        public PatternSearch(string file, SourceText text, SyntaxNode root, LocationKind kind, SelectionMarkers? markers)
        {
            this._markers = markers;
            this._file = file;
            this._text = text;
            this._root = root;
            this._kind = kind;
            var seen = new StringBuilder(text.Length);
            for (var index = 0; index < text.Length; index++)
            {
                var character = text[index];
                if (character == '\r' && index + 1 < text.Length && text[index + 1] == '\n')
                {
                    this._removed.Add(index);
                }
                else
                {
                    seen.Append(SyntaxFacts.IsNewLine(character) ? '\n' : character);
                }
            }

            this._seen = seen.ToString();
        }

        /// <summary>Checks that the pattern matches so that what it acts on is the given span, or the token at the given cursor.</summary>
        public (TextSpan? Span, RefactoringResult? Refusal) Check(string pattern, TextSpan given)
        {
            var (regex, hasGroup, invalid) = Parse(pattern);
            if (regex is null)
            {
                return (null, invalid);
            }

            var actedOn = this._kind == LocationKind.Range ? given : TokenAt(given.Start);
            if (actedOn is { } target && MatchesAt(regex, pattern, hasGroup, ToSeen(target)))
            {
                return (given, null);
            }

            var actual = actedOn is { } found ? $"`{this._text.ToString(found)}`" : "no identifier or keyword";
            var elsewhere = Targets(regex, hasGroup).Select(target => ToFile(target.Start)).ToList();
            var matches = elsewhere.Count == 0 ? "It matches nowhere in the file." : $"It matches at {Places(elsewhere)}.";
            var message = $"`selectionPattern` does not match at {PlaceInFile(given.Start)}, where there is {actual}. {matches}";
            return (null, Refuse(RefusalCodes.SelectionPatternMismatch, message, given));
        }

        /// <summary>Finds the one place that the pattern's group matches.</summary>
        public (TextSpan? Span, RefactoringResult? Refusal) Locate(string pattern)
        {
            var (regex, hasGroup, invalid) = Parse(pattern);
            if (regex is null)
            {
                return (null, invalid);
            }

            if (!hasGroup)
            {
                return (null, Refuse(RefusalCodes.InvalidSelectionPattern, "A location without a position needs a `selectionPattern` with one capturing group around what to act on."));
            }

            var targets = Targets(regex, hasGroup);
            if (targets.Count == 0)
            {
                return (null, Refuse(RefusalCodes.PatternNotFound, "`selectionPattern` matches nowhere in the file."));
            }

            if (targets.Count > 1)
            {
                var places = Places([.. targets.Select(target => ToFile(target.Start))]);
                return (null, Refuse(RefusalCodes.PatternAmbiguous, $"`selectionPattern` matches more than once in the file, at {places}."));
            }

            var found = TextSpan.FromBounds(ToFile(targets[0].Start), ToFile(targets[0].End));
            if (this._kind == LocationKind.Range)
            {
                return (found, null);
            }

            return TokenAt(found.Start) == found
                ? (new TextSpan(found.Start, 0), null)
                : (null, Refuse(RefusalCodes.SelectionPatternMismatch, "The capturing group is not the whole identifier or keyword that it starts in.", found));
        }

        static (Regex? Regex, bool HasGroup, RefactoringResult? Refusal) Parse(string pattern)
        {
            try
            {
                var regex = Compile(pattern);
                var groups = regex.GetGroupNumbers().Length - 1;
                return groups <= 1
                    ? (regex, groups == 1, null)
                    : (null, false, RefactoringResult.Refuse(RefusalCodes.InvalidSelectionPattern, "`selectionPattern` has more than one capturing group; write the others as `(?:…)`."));
            }
            catch (RegexParseException exception)
            {
                return (null, false, RefactoringResult.Refuse(RefusalCodes.InvalidSelectionPattern, $"`selectionPattern` is not a valid regular expression: {exception.Message}"));
            }
        }

        /// <summary>`.` matches line breaks, and `^` and `$` match at each line.</summary>
        static Regex Compile(string pattern) => new(pattern, RegexOptions.Singleline | RegexOptions.Multiline, LongestMatch);

        static TextSpan? Target(Match match, bool hasGroup)
        {
            var group = match.Groups[hasGroup ? 1 : 0];
            return group.Success ? new TextSpan(group.Index, group.Length) : null;
        }

        /// <summary>What is acted on in the matches that a left-to-right scan finds, which do not overlap.</summary>
        List<TextSpan> Targets(Regex regex, bool hasGroup)
            => [.. regex.Matches(this._seen).Select(match => Target(match, hasGroup)).OfType<TextSpan>()];

        bool MatchesAt(Regex regex, string pattern, bool hasGroup, TextSpan span)
        {
            if (!hasGroup)
            {
                // The lookahead makes the match end where the span ends, and lets the pattern see the text around it.
                var anchored = Compile($@"\G(?:{pattern})(?=[\s\S]{{{this._seen.Length - span.End}}}\z)");
                return anchored.IsMatch(this._seen, span.Start);
            }

            // The group may follow context, so a match can start anywhere before it.
            for (var match = regex.Match(this._seen); match.Success && match.Index <= span.Start; match = regex.Match(this._seen, match.Index + 1))
            {
                if (Target(match, hasGroup) == span)
                {
                    return true;
                }

                if (match.Index == this._seen.Length)
                {
                    break;
                }
            }

            return false;
        }

        /// <summary>The identifier or keyword that the offset is in or at the start of.</summary>
        TextSpan? TokenAt(int offset)
        {
            var token = this._root.FindToken(offset);
            var isNameOrKeyword = token.IsKind(SyntaxKind.IdentifierToken) || SyntaxFacts.IsKeywordKind(token.Kind()) || SyntaxFacts.IsContextualKeyword(token.Kind());
            return isNameOrKeyword && token.Span.Contains(offset) ? token.Span : null;
        }

        TextSpan ToSeen(TextSpan span) => TextSpan.FromBounds(ToSeen(span.Start), ToSeen(span.End));

        int ToSeen(int offset) => offset - this._removed.Count(removed => removed < offset);

        int ToFile(int offset)
        {
            var result = offset;
            foreach (var removed in this._removed)
            {
                if (removed < result)
                {
                    result++;
                }
            }

            return result;
        }

        string PlaceInFile(int offset)
        {
            var position = Ranges.ToPosition(this._text, offset);
            position = this._markers?.InFile(position) ?? position;
            return $"{position.Line}:{position.Column}";
        }

        string Places(IReadOnlyList<int> offsets)
        {
            var named = offsets.Take(MostPlacesToName).Select(PlaceInFile);
            return string.Join(", ", named) + (offsets.Count > MostPlacesToName ? ", …" : string.Empty);
        }

        RefactoringResult Refuse(string code, string message, TextSpan? at = null)
            => RefactoringResult.Refuse(code, message, at is { } span ? Ranges.FromSpan(this._file, this._text, span) : new FileRange(this._file, new Position(1, 1), new Position(1, 1)));
    }
}

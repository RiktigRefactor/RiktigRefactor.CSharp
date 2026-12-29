using System.CommandLine;
using System.Text;

namespace RiktigRefactor.CSharp.Tool;

/// <summary>The command of each refactoring, whose flags make the same request as JSON does.</summary>
public static class CommandLineRefactorings
{
    const string ExitCodes = " Exits 0 on success, 1 when refused, 2 on error.";

    public static ResultOptions CreateResultOptions()
        => new(
            new Option<bool>("--apply") { Description = "Write the changes to disk instead of only previewing them." },
            new Option<bool>("--json") { Description = "Print the result as JSON, using the shared protocol." },
            new Option<bool>("--commit-message") { Description = "Include the generated commit message: printed after the diff, and as `commit` in the JSON result." },
            new Option<bool>("--commit") { Description = "Apply the change, then commit just the edited files with the generated commit message. Refuses when the workspace is not in a git repository or an edited file, or another source or build file, has uncommitted changes or is not tracked." });

    public static Command CommandOf(RefactoringDefinition definition, ResultOptions resultOptions, TextWriter standardOutput, TextWriter standardError)
    {
        var workspaceOption = new Option<string?>("--workspace") { Description = "The .sln, .slnx or .csproj to load. By default the only solution of the current directory, or else the solution above it, in the same repository, that has its only project, or else that project." };
        var fileOption = new Option<string?>("--file") { Description = "The file containing the symbol or selection. It can be left out when one file marks the location with a comment: /*|*/ for a cursor, or /*[*/ and /*]*/ around a range." };
        var command = new Command(definition.Name, definition.Summary + ExitCodes) { workspaceOption, fileOption };
        var location = new LocationFlags(command, definition.Location);
        var readers = definition.AllOptions
            .Where(option => option.Name != RefactoringDefinition.Experimental)
            .Select(option => (option.Name, Read: AddOption(command, option)))
            .ToList();
        resultOptions.AddTo(command);
        command.SetAction((parseResult, cancellationToken) => RefactoringCommand.ReportingErrorsAsync(
            async () =>
            {
                var currentDirectory = Directory.GetCurrentDirectory();
                var options = new Dictionary<string, object>(StringComparer.Ordinal);
                foreach (var (name, read) in readers)
                {
                    if (read(parseResult) is { } value)
                    {
                        options[name] = value;
                    }
                }

                if (!definition.IsProven)
                {
                    // ExperimentalOption has checked that the caller allows it.
                    options[RefactoringDefinition.Experimental] = true;
                }

                var requested = location.Read(parseResult, parseResult.GetValue(fileOption));
                var workspace = parseResult.GetValue(workspaceOption);
                if (workspace is null)
                {
                    (workspace, var isElsewhere) = await DefaultWorkspace.FindAsync(currentDirectory, cancellationToken).ConfigureAwait(false);
                    if (isElsewhere)
                    {
                        await standardError.WriteLineAsync($"Using `{workspace}`, which has the project of the current directory.").ConfigureAwait(false);
                    }
                }

                var request = new RefactoringRequest(
                    definition.Name,
                    workspace,
                    currentDirectory,
                    requested,
                    options,
                    ReadsMarkers: requested.Start is null);
                var outcome = await RequestRunner.RunAsync(request, parseResult.GetValue(resultOptions.Apply), resultOptions.CommitRequestOf(parseResult), cancellationToken).ConfigureAwait(false);
                return await RefactoringCommand.WriteAsync(outcome, parseResult.GetValue(resultOptions.Json), standardOutput, standardError, cancellationToken).ConfigureAwait(false);
            },
            standardError));
        return command;
    }

    /// <summary>Adds the flags of one option, and gives what reads its value, which is null when it is not given.</summary>
    static Func<ParseResult, object?> AddOption(Command command, RefactoringOption option)
        => option.Kind switch
        {
            OptionKind.Boolean => AddSwitch(command, option),
            OptionKind.Text => AddText(command, option),
            OptionKind.LongText => AddLongText(command, option),
            OptionKind.TextList => AddTextList(command, option),
            OptionKind.Location => AddFurtherLocation(command),
            OptionKind.Names => AddNames(command, option),
            _ => AddOccurrences(command),
        };

    /// <summary><c>newName</c> is <c>--new-name</c>. An option that holds several names has a flag for each of them, and <c>allOccurrences</c> is <c>--all</c>.</summary>
    public static string FlagOf(string optionName) => optionName switch
    {
        RefactoringCatalog.NewLocalNames => "--new-local-name",
        RefactoringCatalog.AllOccurrences => "--all",
        _ => "--" + string.Concat(optionName.Select(character => char.IsUpper(character) ? $"-{char.ToLowerInvariant(character)}" : character.ToString())),
    };

    static Func<ParseResult, object?> AddSwitch(Command command, RefactoringOption option)
    {
        var flag = new Option<bool>(FlagOf(option.Name)) { Description = option.Description };
        command.Options.Add(flag);
        return parseResult => parseResult.GetValue(flag) ? true : null;
    }

    static Func<ParseResult, object?> AddText(Command command, RefactoringOption option)
    {
        var flag = new Option<string>(FlagOf(option.Name)) { Description = option.Description, Required = option.IsRequired };
        command.Options.Add(flag);
        return parseResult => parseResult.GetValue(flag);
    }

    static Func<ParseResult, object?> AddLongText(Command command, RefactoringOption option)
    {
        var flag = new Option<string>(FlagOf(option.Name)) { Description = option.Description + " `-` reads it from stdin, as UTF-8.", Required = option.IsRequired };
        command.Options.Add(flag);
        return parseResult => parseResult.GetValue(flag) is not "-" ? parseResult.GetValue(flag) : ReadStandardInput();
    }

    /// <summary>Not through <see cref="Console.In"/>, whose encoding is that of the console, which is not UTF-8 on every system.</summary>
    static string ReadStandardInput()
    {
        using var reader = new StreamReader(Console.OpenStandardInput(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true));
        return reader.ReadToEnd();
    }

    static Func<ParseResult, object?> AddTextList(Command command, RefactoringOption option)
    {
        var flag = new Option<string[]>(FlagOf(option.Name)) { Description = option.Description + " Separate them with spaces or commas.", Required = option.IsRequired, AllowMultipleArgumentsPerToken = true };
        command.Options.Add(flag);
        return parseResult => parseResult.GetValue(flag) is { Length: > 0 } values
            ? values.SelectMany(value => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)).ToArray()
            : null;
    }

    static Func<ParseResult, object?> AddNames(Command command, RefactoringOption option)
    {
        var flag = new Option<string[]>(FlagOf(option.Name)) { Description = option.Description + " Written as OLD=NEW; repeat for several.", HelpName = "OLD=NEW" };
        command.Options.Add(flag);
        return parseResult =>
        {
            var names = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var pair in parseResult.GetValue(flag) ?? [])
            {
                if (pair.Split('=') is not [{ Length: > 0 } old, { Length: > 0 } renamed] || !names.TryAdd(old, renamed))
                {
                    throw new ArgumentException($"`{pair}` is not OLD=NEW, or gives a name twice.");
                }
            }

            return names.Count > 0 ? names : null;
        };
    }

    /// <summary>The flags of <c>keep</c>.</summary>
    static Func<ParseResult, object?> AddFurtherLocation(Command command)
    {
        var file = new Option<string?>("--keep-file") { Description = "The file containing the method to keep. Defaults to --file." };
        var at = new Option<string?>("--keep-at") { Description = "The position of the method to keep, on its declaration or a reference, as line:column, both 1-based." };
        var pattern = new Option<string?>("--keep-selection-pattern") { Description = "A regular expression that checks --keep-at, or finds the method to keep when --keep-at is left out." };
        command.Options.Add(file);
        command.Options.Add(at);
        command.Options.Add(pattern);
        return parseResult =>
        {
            var position = parseResult.GetValue(at) is { } given ? RefactoringCommand.ParsePosition(given) : null;
            var regex = parseResult.GetValue(pattern);
            if (position is null && regex is null && parseResult.GetValue(file) is null)
            {
                return null;
            }

            return position is null && regex is null
                ? throw new ArgumentException("Give the method to keep with --keep-at, or with --keep-selection-pattern.")
                : new RequestedLocation(parseResult.GetValue(file), position, null, regex);
        };
    }

    /// <summary>The flags of <c>additionalOccurrences</c>.</summary>
    static Func<ParseResult, object?> AddOccurrences(Command command)
    {
        var ranges = new Option<string[]>("--also") { Description = "A further occurrence of the same expression in the same file, as line:column-line:column. Repeat for several." };
        var patterns = new Option<string[]>("--also-selection-pattern") { Description = "A further occurrence, found by a regular expression with one capturing group around it. Repeat for several." };
        command.Options.Add(ranges);
        command.Options.Add(patterns);
        return parseResult =>
        {
            List<RequestedLocation> occurrences =
            [
                .. (parseResult.GetValue(ranges) ?? []).Select(range => LocationFlags.ParseRange(range, null, null)),
                .. (parseResult.GetValue(patterns) ?? []).Select(pattern => new RequestedLocation(null, null, null, pattern)),
            ];
            return occurrences.Count > 0 ? occurrences : null;
        };
    }
}

using System.CommandLine;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Tool;
using RiktigRefactor.CSharp.Tool.Batches;

var resultOptions = CommandLineRefactorings.CreateResultOptions();
var jsonOption = resultOptions.Json;
var rootCommand = new RootCommand("Behavior-preserving C# refactorings.");
foreach (var definition in RefactoringCatalog.All)
{
    var command = CommandLineRefactorings.CommandOf(definition, resultOptions, Console.Out, Console.Error);
    if (!definition.IsProven)
    {
        ExperimentalOption.Require(command, jsonOption, Console.Out, Console.Error);
    }

    rootCommand.Subcommands.Add(command);
}

var doctorWorkspaceOption = new Option<string?>("--workspace") { Description = "The .sln, .slnx or .csproj to check. Without it, the workspace and git checks are skipped." };
var doctorCommand = new Command("doctor", "Check whether riktig-cs can refactor in a workspace, and why not. Changes nothing. Exits 0, or 2 when the workspace does not load.") { doctorWorkspaceOption, jsonOption };
var refactorings = RefactoringCatalog.All.Select(definition => new DoctorCommand.Refactoring(definition.Name, !definition.IsProven)).ToList();
doctorCommand.SetAction((parseResult, cancellationToken) => DoctorCommand.RunAsync(
    parseResult.GetValue(doctorWorkspaceOption),
    parseResult.GetValue(jsonOption),
    DoctorCommand.CurrentEnvironment(refactorings),
    Console.Out,
    cancellationToken));

var skillCommand = new Command("skill", "Print the instructions for AI agents (SKILL.md). AI agents: run this before using the tool.");
skillCommand.SetAction(_ =>
{
    using var skill = new StreamReader(typeof(RefactoringCommand).Assembly.GetManifestResourceStream("SKILL.md")!);
    Console.Out.Write(skill.ReadToEnd());
    return RefactoringCommand.ExitSuccess;
});
rootCommand.Subcommands.Insert(0, skillCommand);

var installCommand = new Command("install", "Print instructions for an AI agent to install a riktig-cs skill. Installs nothing itself.");
installCommand.SetAction(_ =>
{
    using var skill = new StreamReader(typeof(RefactoringCommand).Assembly.GetManifestResourceStream("SKILL.md")!);
    Console.Out.Write(InstallInstructions.From(skill.ReadToEnd()));
    return RefactoringCommand.ExitSuccess;
});
rootCommand.Subcommands.Insert(1, installCommand);

var reportIssueCommand = new Command("report-issue", "Print a draft issue for a problem with riktig-cs, to fill in and file. It sends nothing itself.");
reportIssueCommand.SetAction(_ => ReportIssueCommand.Run(Console.Out));
rootCommand.Subcommands.Insert(2, reportIssueCommand);
rootCommand.Subcommands.Insert(3, doctorCommand);

var requestArgument = new Argument<string>("file") { Description = "The JSON file with the request, or - to read it from standard input." };
var requestCommand = new Command(RequestCommand.Name, "Run a refactoring request of the shared protocol, given as JSON. Exits 0 on success, 1 when refused, 2 on error.") { requestArgument };
resultOptions.AddTo(requestCommand);
requestCommand.SetAction((parseResult, cancellationToken) => RequestCommand.RunAsync(
    parseResult.GetRequiredValue(requestArgument),
    parseResult.GetValue(resultOptions.Apply),
    parseResult.GetValue(jsonOption),
    resultOptions.CommitRequestOf(parseResult),
    Console.Out,
    Console.Error,
    cancellationToken));
rootCommand.Subcommands.Insert(4, requestCommand);

var codeArgument = new Argument<string>("code") { Description = "The code of a refusal or a warning, such as name-collision." };
var explainRefusalCommand = new Command(ExplainRefusalCommand.Name, "Say what a refusal or warning code means, and what to do about it. Exits 0, or 2 for a code that the tool does not have.") { codeArgument, jsonOption };
explainRefusalCommand.SetAction(parseResult => ExplainRefusalCommand.RunAsync(parseResult.GetRequiredValue(codeArgument), parseResult.GetValue(jsonOption), Console.Out, Console.Error));
rootCommand.Subcommands.Insert(5, explainRefusalCommand);

var mcpCommand = new Command(McpCommand.Name, "Run an MCP server on standard input and output, until the input ends.");
mcpCommand.SetAction((_, cancellationToken) => McpCommand.RunAsync(cancellationToken));
rootCommand.Subcommands.Insert(6, mcpCommand);

if (BatchSwitch.IsOn)
{
    var batchArgument = new Argument<string>("file") { Description = "The file with one JSON request per line, or - to read it from standard input." };
    var batchWorkspaceOption = new Option<string?>("--workspace") { Description = "The .sln, .slnx or .csproj to load. By default the same as for a refactoring." };
    var bestEffortOption = new Option<bool>("--best-effort") { Description = "Apply the actions that succeed without conflict, instead of none, when some are refused." };
    var batchExperimentalOption = new Option<bool>(ExperimentalOption.Name) { Description = "Allow every action to be an experimental refactoring, which may change behavior of your program." };
    var batchCommand = new Command(BatchCommand.Name, "Run several refactoring requests together, whose locations all refer to the files as they are before. Exits 0 when all succeed, 1 when any is refused, 2 on error.") { batchArgument, batchWorkspaceOption, bestEffortOption, batchExperimentalOption };
    resultOptions.AddTo(batchCommand);
    batchCommand.SetAction((parseResult, cancellationToken) => BatchCommand.RunAsync(
        new BatchArguments(
            parseResult.GetValue(batchWorkspaceOption),
            parseResult.GetRequiredValue(batchArgument),
            parseResult.GetValue(bestEffortOption),
            parseResult.GetValue(batchExperimentalOption),
            parseResult.GetValue(resultOptions.Apply),
            parseResult.GetValue(jsonOption),
            resultOptions.CommitRequestOf(parseResult)),
        Console.Out,
        Console.Error,
        cancellationToken));
    rootCommand.Subcommands.Insert(5, batchCommand);
}
else if (args is [BatchCommand.Name, ..])
{
    await Console.Error.WriteLineAsync(BatchSwitch.OffMessage);
    return RefactoringCommand.ExitError;
}

var parseResult = rootCommand.Parse(args, new ParserConfiguration { ResponseFileTokenReplacer = null }); // A name such as `@class` is not a response file.
MisspelledFlags.SuggestLongerNames(parseResult, Console.Error);
var exitCode = await parseResult.InvokeAsync();
return parseResult.Errors.Count > 0 ? RefactoringCommand.ExitError : exitCode;

using System.CommandLine;
using RiktigRefactor.CSharp.Attacks;

var refactoringArgument = new Argument<string>("refactoring") { Description = "The refactoring to attack." };
refactoringArgument.AcceptOnlyFromAmong([.. AttackedRefactoring.All.Select(refactoring => refactoring.Name)]);
var directoryArgument = new Argument<string>("directory") { Description = "The directory of the pass, outside the repo." };
var specOption = new Option<string?>("--spec") { Description = "The directory of the specification; by default RiktigRefactor.Spec next to the repo." };
var onlyOption = new Option<string>("--only") { Description = "Try only the programs whose name contains this, and leave the verdicts file alone.", DefaultValueFactory = _ => string.Empty };
var limitationOption = new Option<string[]>("--limitation") { Description = "An attack, as PROGRAM/ID, whose change of behavior is a documented limitation. It is left out. Can be repeated.", DefaultValueFactory = _ => [] };

var startCommand = new Command("start", "Prepare a pass: freeze the tool, copy the specification, and write the brief for the attacker.") { refactoringArgument, directoryArgument, specOption };
startCommand.SetAction((parseResult, cancellationToken) =>
{
    var repository = Repository.Find();
    return StartCommand.RunAsync(
        AttackedRefactoring.All.Single(refactoring => refactoring.Name == parseResult.GetValue(refactoringArgument)),
        new PassDirectory(parseResult.GetValue(directoryArgument)!),
        repository,
        parseResult.GetValue(specOption) ?? Path.Combine(repository, "..", "RiktigRefactor.Spec"),
        Console.Out,
        cancellationToken);
});

var checkCommand = new Command("check", "Try every attack of a pass, and write the verdicts. Exits 1 when one changed what its program does.") { directoryArgument, onlyOption };
checkCommand.SetAction((parseResult, cancellationToken) => CheckCommand.RunAsync(
    new PassDirectory(parseResult.GetValue(directoryArgument)!),
    parseResult.GetValue(onlyOption)!,
    Console.Out,
    cancellationToken));

var importCommand = new Command("import", "Add the attacks of a pass to the corpus, once what they found is fixed.") { directoryArgument, limitationOption };
importCommand.SetAction((parseResult, cancellationToken) => ImportCommand.RunAsync(
    new PassDirectory(parseResult.GetValue(directoryArgument)!),
    Path.Combine(Repository.Find(), "RiktigRefactor.CSharp.Tests", "Corpus"),
    parseResult.GetValue(limitationOption)!,
    Console.Out,
    cancellationToken));

return await new RootCommand("Runs an adversarial pass; see docs/adversarial-pass.md.") { startCommand, checkCommand, importCommand }.Parse(args).InvokeAsync().ConfigureAwait(false);

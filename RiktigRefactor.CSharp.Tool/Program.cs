using System.CommandLine;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.ChainExclusiveIfs;
using RiktigRefactor.CSharp.ConsolidateConditionalFragments;
using RiktigRefactor.CSharp.InlineFunction;
using RiktigRefactor.CSharp.InlineVariable;
using RiktigRefactor.CSharp.IntroduceGuardClause;
using RiktigRefactor.CSharp.JoinNestedIfs;
using RiktigRefactor.CSharp.MoveStatementIntoBranches;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.RemoveDeadAssignment;
using RiktigRefactor.CSharp.RemoveUnusedUsing;
using RiktigRefactor.CSharp.ReplaceParameterWithValue;
using RiktigRefactor.CSharp.ReturnFromEachBranch;
using RiktigRefactor.CSharp.SplitAndCondition;
using RiktigRefactor.CSharp.Tool;
using RiktigRefactor.CSharp.UnrollLoop;

var workspaceOption = new Option<string>("--workspace") { Description = "The .sln, .slnx or .csproj to load.", Required = true };
var fileOption = new Option<string>("--file") { Description = "The file containing the symbol or selection.", Required = true };
var atOption = new Option<string>("--at") { Description = "The cursor position as line:column, both 1-based.", Required = true };
var newNameOption = new Option<string>("--new-name") { Description = "The new identifier.", Required = true };
var applyOption = new Option<bool>("--apply") { Description = "Write the changes to disk instead of only previewing them." };
var jsonOption = new Option<bool>("--json") { Description = "Print the result as JSON, using the shared protocol." };
var commitMessageOption = new Option<bool>("--commit-message") { Description = "Include the generated commit message: printed after the diff, and as `commit` in the JSON result." };
var commitOption = new Option<bool>("--commit") { Description = "Apply the change, then commit just the edited files with the generated commit message. Refuses when the workspace is not in a git repository or an edited file, or another source or build file, has uncommitted changes or is not tracked." };
var allowCallerInfoChangesOption = new Option<bool>("--allow-caller-info-changes") { Description = "Make the change, with a warning at each affected call, even if a [CallerFilePath], [CallerMemberName] or [CallerArgumentExpression] value would change." };

var allowDynamicAccessOption = new Option<bool>("--allow-dynamic-access") { Description = "Rename even if a dynamic operation or reflection uses the old or new name, with a warning at each such use. The program's behavior can change there." };
var renameCommand = new Command("rename", "Rename a symbol and every reference to it. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    atOption,
    newNameOption,
    allowDynamicAccessOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
renameCommand.SetAction((parseResult, cancellationToken) => RenameCommand.RunAsync(
    new RenameArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(atOption),
        parseResult.GetRequiredValue(newNameOption),
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(allowDynamicAccessOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

var fromOption = new Option<string>("--from") { Description = "The start of the selection as line:column, both 1-based.", Required = true };
var toOption = new Option<string>("--to") { Description = "The end of the selection (exclusive) as line:column, both 1-based.", Required = true };
var extractIifeCommand = new Command("extract-iife", "Extract Non-capturing Lambda / IIFE: wrap the selected expression or statements in an immediately-invoked static lambda. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    fromOption,
    toOption,
    allowCallerInfoChangesOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
extractIifeCommand.SetAction((parseResult, cancellationToken) => ExtractIifeCommand.RunAsync(
    new ExtractIifeArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(fromOption),
        parseResult.GetRequiredValue(toOption),
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(allowCallerInfoChangesOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

var receiverNameOption = new Option<string?>("--receiver-name") { Description = "The name of the new receiver parameter. Defaults to the type's name in camel case." };
var makeMethodStaticCommand = new Command("make-method-static", "Turn the instance method at the cursor into a static method that takes the receiver as its first parameter. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    atOption,
    receiverNameOption,
    allowCallerInfoChangesOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
makeMethodStaticCommand.SetAction((parseResult, cancellationToken) => MakeMethodStaticCommand.RunAsync(
    new MakeMethodStaticArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(atOption),
        parseResult.GetValue(receiverNameOption),
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(allowCallerInfoChangesOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

var targetOption = new Option<string>("--target") { Description = "The namespace-qualified name of the type to move the member to, such as Shop.Pricing.", Required = true };
var widenAccessibilityOption = new Option<bool>("--widen-accessibility") { Description = "Widen the moved member, and members of its type that it uses, as far as the move requires." };
var createTargetOption = new Option<bool>("--create-target") { Description = "Create the target as a static class in a new file next to the member's file, if no type has its name." };
var moveStaticMemberCommand = new Command("move-static-member", "Move the static member at the cursor to another type, and update every reference. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    atOption,
    targetOption,
    widenAccessibilityOption,
    createTargetOption,
    allowCallerInfoChangesOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
moveStaticMemberCommand.SetAction((parseResult, cancellationToken) => MoveStaticMemberCommand.RunAsync(
    new MoveStaticMemberArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(atOption),
        parseResult.GetRequiredValue(targetOption),
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(widenAccessibilityOption),
        parseResult.GetValue(createTargetOption),
        parseResult.GetValue(allowCallerInfoChangesOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

var receiverOption = new Option<string>("--receiver") { Description = "The name of the parameter that becomes the receiver.", Required = true };
var convertToInstanceMethodCommand = new Command("convert-to-instance-method", "Turn the static method at the cursor into an instance method on the type of one of its parameters. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    atOption,
    receiverOption,
    allowCallerInfoChangesOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
convertToInstanceMethodCommand.SetAction((parseResult, cancellationToken) => ConvertToInstanceMethodCommand.RunAsync(
    new ConvertToInstanceMethodArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(atOption),
        parseResult.GetRequiredValue(receiverOption),
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(allowCallerInfoChangesOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

var keepFileOption = new Option<string?>("--keep-file") { Description = "The file containing the method to keep. Defaults to --file." };
var keepAtOption = new Option<string>("--keep-at") { Description = "The position of the method to keep, on its declaration or a reference, as line:column, both 1-based.", Required = true };
var widenKeptAccessibilityOption = new Option<bool>("--widen-accessibility") { Description = "Widen the kept method as far as the references retargeted to it require." };
var replaceDuplicateMethodCommand = new Command("replace-duplicate-method", "Retarget every reference to the duplicate method at the cursor (--file, --at) to an identical method (--keep-file, --keep-at), and delete the duplicate. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    atOption,
    keepFileOption,
    keepAtOption,
    widenKeptAccessibilityOption,
    allowCallerInfoChangesOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
replaceDuplicateMethodCommand.SetAction((parseResult, cancellationToken) => ReplaceDuplicateMethodCommand.RunAsync(
    new ReplaceDuplicateMethodArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(atOption),
        parseResult.GetValue(keepFileOption),
        parseResult.GetRequiredValue(keepAtOption),
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(widenKeptAccessibilityOption),
        parseResult.GetValue(allowCallerInfoChangesOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

var extractVariableCommand = new Command("extract-variable", "Assign the selected expression to a new local declared before its statement, and use the local in its place. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    fromOption,
    toOption,
    newNameOption,
    allowCallerInfoChangesOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
extractVariableCommand.SetAction((parseResult, cancellationToken) => ExtractVariableCommand.RunAsync(
    new ExtractVariableArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(fromOption),
        parseResult.GetRequiredValue(toOption),
        parseResult.GetRequiredValue(newNameOption),
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(allowCallerInfoChangesOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

var extractMethodCommand = new Command("extract-method", "Move the selected expression or statements into a new private method declared after the enclosing member, and call it in their place. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    fromOption,
    toOption,
    newNameOption,
    allowCallerInfoChangesOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
extractMethodCommand.SetAction((parseResult, cancellationToken) => ExtractMethodCommand.RunAsync(
    new ExtractMethodArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(fromOption),
        parseResult.GetRequiredValue(toOption),
        parseResult.GetRequiredValue(newNameOption),
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(allowCallerInfoChangesOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

var additionalOption = new Option<string[]>("--also") { Description = "A further occurrence of the same literal in the same file, as line:column-line:column. Repeat for several.", AllowMultipleArgumentsPerToken = false };
var extractConstantCommand = new Command("extract-constant", "Move the selected literal to a new private const field of the innermost type that holds every occurrence, and use the constant in its place. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    fromOption,
    toOption,
    newNameOption,
    additionalOption,
    allowCallerInfoChangesOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
extractConstantCommand.SetAction((parseResult, cancellationToken) => ExtractConstantCommand.RunAsync(
    new ExtractConstantArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(fromOption),
        parseResult.GetRequiredValue(toOption),
        parseResult.GetRequiredValue(newNameOption),
        parseResult.GetValue(additionalOption) ?? [],
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(allowCallerInfoChangesOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

CommitRequest CommitRequestOf(ParseResult parseResult)
    => parseResult.GetValue(commitOption) ? CommitRequest.Commit : parseResult.GetValue(commitMessageOption) ? CommitRequest.MessageOnly : CommitRequest.None;

Command CursorCommandOf(string name, string description, Func<Solution, DocumentId, int, bool, bool, CancellationToken, Task<RefactoringResult>> refactor, Func<Document, SourceText, CursorArguments, CancellationToken, Task<CommitDescription>> describe)
{
    var command = new Command(name, description + " Exits 0 on success, 1 when refused, 2 on error.")
    {
        workspaceOption,
        fileOption,
        atOption,
        allowCallerInfoChangesOption,
        applyOption,
        jsonOption,
        commitMessageOption,
        commitOption,
    };
    command.SetAction((parseResult, cancellationToken) => CursorCommand.RunAsync(
        new CursorArguments(
            parseResult.GetRequiredValue(workspaceOption),
            parseResult.GetRequiredValue(fileOption),
            parseResult.GetRequiredValue(atOption),
            parseResult.GetValue(applyOption),
            parseResult.GetValue(jsonOption),
            parseResult.GetValue(allowCallerInfoChangesOption),
            CommitRequestOf(parseResult)),
        refactor,
        describe,
        Console.Out,
        Console.Error,
        cancellationToken));
    return command;
}

var returnFromEachBranchCommand = CursorCommandOf(
    "return-from-each-branch",
    "Return the value from each branch of the if chain that assigns the variable returned right after it.",
    ReturnFromEachBranchRefactoring.ReturnAsync,
    CommitDescriptions.InMember("return-from-each-branch", "Return from Each Branch"));

var unrollLoopCommand = CursorCommandOf(
    "unroll-loop",
    "Replace the for or foreach loop at the cursor, which runs a small known number of times, with one copy of its body per iteration.",
    UnrollLoopRefactoring.UnrollAsync,
    CommitDescriptions.InMember("unroll-loop", "Unroll Loop"));

var replaceParameterWithValueCommand = CursorCommandOf(
    "replace-parameter-with-value",
    "Move the literal that every call passes for the parameter at the cursor into the method as a local, and drop the parameter and the arguments.",
    ReplaceParameterWithValueRefactoring.ReplaceAsync,
    CommitDescriptions.ReplaceParameterWithValueAsync);

var inlineVariableCommand = CursorCommandOf(
    "inline-variable",
    "Replace every use of the local variable at the cursor, which is assigned once, with its value, and delete the declaration.",
    InlineVariableRefactoring.InlineAsync,
    CommitDescriptions.LocalInMember("inline-variable", "Inline Variable"));

var removeDeadAssignmentCommand = CursorCommandOf(
    "remove-dead-assignment",
    "Delete the assignment to the local variable at the cursor, which is never read, when evaluating its value does nothing.",
    RemoveDeadAssignmentRefactoring.RemoveAsync,
    CommitDescriptions.LocalInMember("remove-dead-assignment", "Remove Dead Assignment"));

var removeUnusedUsingCommand = CursorCommandOf(
    "remove-unused-using",
    "Delete the using directive at the cursor, when the compiler reports it as unnecessary and no name would bind differently.",
    RemoveUnusedUsingRefactoring.RemoveAsync,
    CommitDescriptions.InMember("remove-unused-using", "Remove Unused Using"));

var introduceGuardClauseCommand = CursorCommandOf(
    "introduce-guard-clause",
    "Invert the if without else at the cursor, which ends a void method or a loop body, so that it leaves early, and un-nest what was its body.",
    IntroduceGuardClauseRefactoring.IntroduceAsync,
    CommitDescriptions.InMember("introduce-guard-clause", "Introduce Guard Clause"));

var splitAndConditionCommand = CursorCommandOf(
    "split-and-condition",
    "Split the if at the cursor at the first && of its condition, into an if with another if in it.",
    SplitAndConditionRefactoring.SplitAsync,
    CommitDescriptions.InMember("split-and-condition", "Split And-Condition"));

var joinNestedIfsCommand = CursorCommandOf(
    "join-nested-ifs",
    "Join the if at the cursor, whose body is only another if, with that if, into one if with both conditions.",
    JoinNestedIfsRefactoring.JoinAsync,
    CommitDescriptions.InMember("join-nested-ifs", "Join Nested Ifs"));

var chainExclusiveIfsCommand = CursorCommandOf(
    "chain-exclusive-ifs",
    "Make the if after the one at the cursor an else if of it, when both compare the same variable with different constants.",
    ChainExclusiveIfsRefactoring.ChainAsync,
    CommitDescriptions.InMember("chain-exclusive-ifs", "Chain Exclusive Ifs"));

var consolidateConditionalFragmentsCommand = CursorCommandOf(
    "consolidate-duplicate-conditional-fragments",
    "Move the statement that ends every branch of the if chain at the cursor out of the branches, to right after the chain.",
    ConsolidateConditionalFragmentsRefactoring.ConsolidateAsync,
    CommitDescriptions.InMember("consolidate-duplicate-conditional-fragments", "Consolidate Duplicate Conditional Fragments"));

var moveStatementIntoBranchesCommand = CursorCommandOf(
    "move-statement-into-branches",
    "Move the statement at the cursor, which comes right after an if chain, to the end of each branch that can reach it.",
    MoveStatementIntoBranchesRefactoring.MoveAsync,
    CommitDescriptions.InMember("move-statement-into-branches", "Move Statement into Branches"));

var inlineFunctionCommand = CursorCommandOf(
    "inline-function",
    "Replace the call of a static method at the cursor with the method's returned expression, assigning the arguments to new locals first.",
    InlineFunctionRefactoring.InlineAsync,
    CommitDescriptions.InlineFunctionAsync);

var parametersOption = new Option<string[]>("--parameters") { Description = "The names of the contiguous parameters to group into the new record, in order.", AllowMultipleArgumentsPerToken = true, Required = true };
var typeNameOption = new Option<string>("--type-name") { Description = "The name of the new record type.", Required = true };
var parameterNameOption = new Option<string?>("--parameter-name") { Description = "The name of the new parameter. Defaults to the type name in camelCase." };
var extractObjectCommand = new Command("extract-object-from-arguments", "Group contiguous parameters of the method at the cursor into a new record, passed as one argument built at every call. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    atOption,
    parametersOption,
    typeNameOption,
    parameterNameOption,
    allowCallerInfoChangesOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
extractObjectCommand.SetAction((parseResult, cancellationToken) => ExtractObjectCommand.RunAsync(
    new ExtractObjectArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(atOption),
        parseResult.GetRequiredValue(parametersOption),
        parseResult.GetRequiredValue(typeNameOption),
        parseResult.GetValue(parameterNameOption),
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(allowCallerInfoChangesOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

var newOrderOption = new Option<string[]>("--parameters") { Description = "The names of all the parameters, in the new order. The receiver of an extension method is not listed.", AllowMultipleArgumentsPerToken = true, Required = true };
var allowEvaluationOrderChangesOption = new Option<bool>("--allow-evaluation-order-changes") { Description = "Evaluate the arguments of a call in another order, with a warning at the call, where the order may matter and naming the arguments can't keep it." };
var reorderParametersCommand = new Command("reorder-parameters", "Change the order of the parameters of the function at the cursor, and update every call so that each argument reaches the same parameter. Exits 0 on success, 1 when refused, 2 on error.")
{
    workspaceOption,
    fileOption,
    atOption,
    newOrderOption,
    allowEvaluationOrderChangesOption,
    allowCallerInfoChangesOption,
    applyOption,
    jsonOption,
    commitMessageOption,
    commitOption,
};
reorderParametersCommand.SetAction((parseResult, cancellationToken) => ReorderParametersCommand.RunAsync(
    new ReorderParametersArguments(
        parseResult.GetRequiredValue(workspaceOption),
        parseResult.GetRequiredValue(fileOption),
        parseResult.GetRequiredValue(atOption),
        parseResult.GetRequiredValue(newOrderOption),
        parseResult.GetValue(applyOption),
        parseResult.GetValue(jsonOption),
        parseResult.GetValue(allowEvaluationOrderChangesOption),
        parseResult.GetValue(allowCallerInfoChangesOption),
        CommitRequestOf(parseResult)),
    Console.Out,
    Console.Error,
    cancellationToken));

var rootCommand = new RootCommand("Behavior-preserving C# refactorings.") { renameCommand, extractIifeCommand, extractMethodCommand, makeMethodStaticCommand, moveStaticMemberCommand, convertToInstanceMethodCommand, replaceDuplicateMethodCommand, extractVariableCommand, extractConstantCommand, returnFromEachBranchCommand, unrollLoopCommand, replaceParameterWithValueCommand, inlineVariableCommand, removeDeadAssignmentCommand, removeUnusedUsingCommand, introduceGuardClauseCommand, splitAndConditionCommand, joinNestedIfsCommand, chainExclusiveIfsCommand, consolidateConditionalFragmentsCommand, moveStatementIntoBranchesCommand, inlineFunctionCommand, extractObjectCommand, reorderParametersCommand };
List<Command> provenCommands = [renameCommand, extractIifeCommand, extractMethodCommand, moveStaticMemberCommand];
foreach (var command in rootCommand.Subcommands.Except(provenCommands))
{
    ExperimentalOption.Require(command, jsonOption, Console.Out, Console.Error);
}

var doctorWorkspaceOption = new Option<string?>("--workspace") { Description = "The .sln, .slnx or .csproj to check. Without it, the workspace and git checks are skipped." };
var doctorCommand = new Command("doctor", "Check whether riktig-cs can refactor in a workspace, and why not. Changes nothing. Exits 0, or 2 when the workspace does not load.") { doctorWorkspaceOption, jsonOption };
var refactorings = rootCommand.Subcommands.Select(command => new DoctorCommand.Refactoring(command.Name, !provenCommands.Contains(command))).ToList();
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

var parseResult = rootCommand.Parse(args, new ParserConfiguration { ResponseFileTokenReplacer = null }); // A name such as `@class` is not a response file.
var exitCode = await parseResult.InvokeAsync();
return parseResult.Errors.Count > 0 ? RefactoringCommand.ExitError : exitCode;

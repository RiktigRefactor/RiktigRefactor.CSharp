# Command line

Install it with `npm install -g riktig-cs`; see [Install](../README.md#install) for how it finds the .NET SDK.
`riktig-cs install` prints instructions for an AI agent to install a `riktig-cs` skill that runs `riktig-cs skill`.
To run it from a clone instead, use `dotnet run --project RiktigRefactor.CSharp.Tool --` in place of `riktig-cs`.

Positions are 1-based, and columns count Unicode scalar values.
`--workspace` accepts a `.sln`, `.slnx`, or `.csproj`.
Without it, the tool loads the only solution of the current directory.
When that has no solution, it loads the solution that has the only project of the current directory and is in a directory above it, up to the root of the git repository, and says so on stderr, because other projects of the solution can use the code; without such a solution, it loads the project.
When there are several, or the current directory has a solution filter (`.slnf`), which leaves out projects, it exits with 2 and names them.

- `--at LINE:COLUMN` gives a cursor, and `--range LINE:COLUMN-LINE:COLUMN` (or `--from` and `--to`) a range, whose end is just after the selection.
- `--selection-pattern` checks the location, or gives it when the position is left out, as the specification's [Checking the location](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/request-and-result-protocol.md#checking-the-location) says.
  It is a .NET regular expression with the `Singleline` and `Multiline` options.
  `replace-duplicate-method` takes `--keep-selection-pattern`, and `extract-constant` and `extract-variable` `--also-selection-pattern`, in the same way.
- Instead of a position, the file can have [selection markers](#selection-markers).
- `--apply` writes the changes to disk: all the files, or none.
  It writes nothing when a file cannot be written or has changed since it was read, or when something is where a file would be created.
  If a write fails after that, it puts back what it wrote, removes what it created, and names each file that it could not put back.
  It writes each file in place, which keeps its owner and permissions, so a tool that is killed while it writes can leave a file half written; get it back from version control.
  A file that projects share through a symbolic link is checked for each project that compiles it, and written once, where the link leads.
  Nothing is written, and the exit code is 2, when a link leads out of the directory of the workspace; a file with several names on disk (hard links) is refused with `several-file-names`.
- `--json` prints the result using the shared protocol, without the diff.
- `--commit-message` adds the generated commit message, in [Arlo's Commit Notation](https://github.com/RefactoringCombos/ArlosCommitNotation), to the result: after the diff, or as `commit` (`subject`, `body` and `trailer`) in the JSON.
  The subject starts with `. r`, or with `! r` when the change relies on an `--allow-…` option or a warning says that something may break, and the body then names the option or the warning.
  Those warnings are `framework-may-use`, `dynamic-access` and `string-matches-old-name`; `visible-outside-workspace` alone keeps `. r`, and the body names it after saying that the change preserves behavior.
  The `Refactor:` and `Refactor-Tool:` trailers say what was done and by which version.
  The `Refactor:` trailer ends with the request's `options` as JSON, such as `Refactor: rename csharp src/Order.cs:12:17 {"newName":"Total"}`, as the specification's [Body and trailers](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/commit-message-generation.md#body-and-trailers) says.
  The specification has subjects for the refactorings it lists; for Inline Variable, Remove Dead Assignment, Remove Unused Using and Introduce Guard Clause the subject is `{refactoring} in`Member``.
- `--commit` applies the change, as `--apply` does, and then commits it with the message that `--commit-message` shows.
  It stages and commits only the files the refactoring edited, and never amends, pushes or skips hooks.
  It refuses, before changing anything, with `not-a-git-repository` when the workspace is not in a git repository, and with `uncommitted-changes` when a file the refactoring would edit has staged or unstaged changes or is not tracked.
  It also refuses with `uncommitted-changes` when another source or build file of the workspace has such changes or is deleted, because the change was checked with them and the commit would not have them.
  Build files, such as `Directory.Build.props`, `.editorconfig` and `.resx` files, count anywhere in the repository; ignored files, and other files such as documents, do not.
  If the change is applied but git does not commit it, such as when a hook fails, the edits stay and the result has a `commit-failed` warning holding git's output; the exit code is then 3.
  [`batch`](#batch) refuses it with `commit-unsupported-for-batch`.
- `--experimental` is needed to run any refactoring other than `rename`, `extract-iife`, `extract-method` and `move-static-member`.
  The others are experimental: they have tests, but have not been shown to keep behavior in every case they accept.
  Without the option they are refused with `experimental-refactoring`.
  The library refuses them in the same way unless the argument `experimental` is true.
- `--allow-caller-info-changes` (every command except `rename`) makes a change that would pass a different value to a `[CallerFilePath]`, `[CallerMemberName]` or `[CallerArgumentExpression]` parameter, and reports each such call as a `caller-info-changed` warning.
  Without it, such a change is refused with `caller-info`.
  `[CallerLineNumber]` values are not compared: refactorings move lines, so line numbers can change either way.
- `--allow-dynamic-access` (`rename` only) renames even where a `dynamic` operation or a call of the reflection API uses the old or the new name, and reports each such use as a `dynamic-access` warning.
  Without it, such a rename is refused with `dynamic-access-possible`.
  `--allow-dynamic-binding-access` allows only the `dynamic` operations, and `--allow-reflection-access` only the calls of the reflection API.
- `--allow-name-text-changes` (`rename` only) renames even where a string that `nameof`, `[CallerMemberName]` or `[CallerArgumentExpression]` makes of a name changes and [may be data](rename.md#names-that-may-become-data), and reports each such use as a `name-text-changed` warning.
  Without it, such a rename is refused with `name-may-be-data`.
- `--allow-evaluation-order-changes` (`reorder-parameters` only) lets a call evaluate its arguments in another order, where the order may matter and naming the arguments can't keep it, and reports each such call as an `evaluation-order-changed` warning.
  Without it, such a change is refused with `evaluation-order`.

A change that renames, moves or removes a declaration that code outside the workspace could be using, or gives it another signature, reports a `visible-outside-workspace` warning at the declaration, because that code is not updated.
Names and attributes that only a framework or library looks up are not accounted for; where a change of a method can tell cheaply, such as an attribute of a test framework or a type of a game engine, it reports a `framework-may-use` warning.
It is never a reason to refuse.
Code outside can use what is `public`, or `protected` in a type that is not sealed, and what is `internal` in an assembly with `[InternalsVisibleTo]`.

A comment that a change has no place for is no reason to refuse: the change drops it, and reports a `comment-lost` warning with where it was.

## Batch

`riktig-cs batch --workspace App.sln actions.jsonl` runs several refactorings together, and loads the workspace only once.
The file, or standard input for `-`, has one [request](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/request-and-result-protocol.md#request) on each line, which can leave out `workspace`:

```json
{ "refactoring": "rename", "location": { "file": "src/Order.cs", "selectionPattern": "decimal (Totl)\\(" }, "options": { "newName": "Total" } }
{ "refactoring": "extract-method", "location": { "file": "src/Order.cs", "selectionPattern": "= (price \\* rate);" }, "options": { "newName": "Tax" } }
```

- Every location refers to the files as they are before the batch, whatever the other actions change.
  So does every name in an option, such as `parameters` or `target`: an action conflicts with one that renames something with that name, or gives that name to something.
- If an action is refused, or conflicts with another, nothing is applied; `--best-effort` applies the others.
- When two actions conflict, the later one is refused, with `batch-edits-overlap` or `batch-semantic-conflict`, and `conflictsWith` has the lines of the others.
- Each action runs alone first, and then on the result of the ones before it with all its checks, so a batch of many actions compiles the workspace twice for each.
  The renames come first, so the other actions use the new names, and names can be swapped (`a` to `b` with `b` to `a`).
- `--apply`, `--json` and `--commit-message` work as for one refactoring; the message has a `Refactor:` trailer for each action.
  `--experimental` gives every action the option `experimental`.
- The exit code is 1 when any action is refused, also when `--best-effort` applied the others.

## Reporting a problem

`riktig-cs report-issue` prints a draft issue to stdout, for a person or an AI agent to fill in and file, and exits 0.
It never sends anything itself.
When the tool crashes, it ends its error output with how to run it.

`riktig-cs doctor [--workspace App.sln] [--json]` reports whether the tool can refactor in a workspace: the tool, OS and runtime, whether npm has a newer version, whether the workspace loads, the refactorings (marked when experimental), git, and, under Claude Code, whether the skill can be found.
It changes nothing, and exits 2 only when the workspace does not load.

## Selection markers

Comments in the code can mark the location, as in the specification's [test cases](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/test-case-format.md#selection-markers):

- `/*|*/` is a cursor, such as `var /*|*/totl = 0;`;
- `/*[*/` and `/*]*/` are around a range, such as `return /*[*/price * qty/*]*/;`;
- a label gives a further location: `/*keep:|*/` for `replace-duplicate-method`, and `/*additionalOccurrences:[*/0.2/*additionalOccurrences:]*/` for `extract-constant` and `extract-variable`.

Then `--file` can be left out, if only one file marks a selection; the method to keep can be marked in another file.
With `--file`, only the markers of that file count.
`--selection-pattern` checks what is marked, and positions in the flags come before markers, which then stay in the files.

The change removes the markers, so the preview shows that they go, and `--apply` writes the files without them.
A refusal changes nothing, so the markers stay.
It is a mistake (exit code 2) when a marker is all that separates two words or operators, as in `return/*|*/x;`, because the code would be other code without it.

Only the refactoring commands read markers: a JSON request, the MCP server and `riktig-cs request` do not.

## Exit codes

The exit code is 0 on success, 1 when the refactoring is refused, 2 on an error such as an unknown file, and 3 when `--commit` applied the change but could not commit it.

## A workspace that compiles

Every refactoring first checks that the code compiles, and refuses with `input-has-errors` when it does not.
In code with errors a reference can bind to nothing, or to another declaration than in the build, so the change could miss or break it.
An error counts in the project of the file, in every project that it uses or that uses it, directly or not, and in every project that compiles one of the same files; errors in other projects of the solution don't matter.

Often the project does build, and the tool sees less than the build does:

- The packages are not restored: run `dotnet restore`.
  This is refused even when the code compiles without them, because a call could then bind to something else.
- A source generator, or another program that writes source files, is not built, or has not run: run `dotnet build`.
  A source file that is not there yet is reported as an error, with exit code 2.
- A source generator does not load, or fails, in the tool: it is refused even when the code compiles without what it generates, because that could use what the change renames or moves.
  An analyzer that does not load makes no difference.
  The compiler of the build runs on the .NET of its SDK, and `riktig-cs` on the oldest .NET that it supports and finds, 10 or later.
  For a generator that needs a newer one, install that and set the environment variable `DOTNET_ROLL_FORWARD=LatestMajor`.
  The MCP server goes on with the generator that it loaded first, so restart it after building a generator again; until then it refuses.

When the .NET SDK is missing, or the one that `global.json` asks for, the tool says which, with exit code 2.

Loading runs part of the build, but leaves no `obj` or `bin` directory behind that was not there before.
In an `obj` directory that `dotnet restore` made, it writes a few files that the next build writes too.

## Other commands

`riktig-cs request FILE [--apply] [--json] [--commit-message] [--commit]` runs one [request of the shared protocol](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/request-and-result-protocol.md#request), read from `FILE`, or from stdin when `FILE` is `-`.
`workspace` is relative to the current directory, and the files of the locations are relative to the workspace's directory.
`location` is required: markers in files are not read.

`riktig-cs explain-refusal CODE [--json]` says what a refusal or warning code means, and what to do about it.
It exits 2 for a code that the tool does not have.

`riktig-cs mcp` runs the [MCP server](../README.md#mcp-server).

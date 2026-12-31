# Command line

[Install](../README.md#install) says how to install it, and how it finds the .NET SDK.
From a clone, `./run` takes the place of `riktig-cs`.

Positions are 1-based, and columns count Unicode scalar values.
`--workspace` accepts a `.sln`, `.slnx`, or `.csproj`.
Without it, the tool loads the only solution of the current directory, or else the solution above it, up to the root of the git repository, that has the only project of the current directory (and says so on stderr, because other projects can use the code), or else that project.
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
  A file that projects share through a symbolic link is checked for each project that compiles it, and written once, where the link leads; when that is out of the directory of the workspace, nothing is written, and the exit code is 2.
- `--json` prints the result using the shared protocol, without the diff.
- `--commit-message` adds the generated commit message, in [Arlo's Commit Notation](https://github.com/RefactoringCombos/ArlosCommitNotation), to the result: after the diff, or as `commit` (`subject`, `body` and `trailer`) in the JSON.
  The subject starts with `. r` (`. c` for a change of comments only), or with `! r` when the change relies on an `--allow-…` option or has a warning `framework-may-use`, `dynamic-access` or `string-matches-old-name`, which the body then names; `visible-outside-workspace` alone keeps `. r`.
  The `Refactor:` and `Refactor-Tool:` trailers say what was done and by which version, as the specification's [Body and trailers](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/commit-message-generation.md#body-and-trailers) says.
  Where the specification has no subject, for Inline Variable, Remove Dead Assignment, Remove Unused Using and Introduce Guard Clause, it is ``{refactoring} in `Member` ``.
- `--commit` applies the change, and commits only the files the refactoring edited with that message; it never amends, pushes or skips hooks.
  It refuses, before changing anything, with `not-a-git-repository`, and with `uncommitted-changes` when anything in the repository is not committed (a staged or unstaged change, or an untracked file, of any kind), when git was told not to look at a file, with `git update-index --assume-unchanged` or `--skip-worktree`, or when git ignores a file to edit; other ignored files do not count.
  The change was checked with the files on disk, so only then is the commit exactly what was checked.
  If git does not commit the change, such as when a hook fails, the edits stay and the result has a `commit-failed` warning holding git's output; the exit code is then 3.
- `--experimental` is needed to run any refactoring other than `rename`, `extract-iife`, `extract-method` and `move-static-member`.
  The others have tests, but have not been shown to keep behavior in every case they accept; without the option (`experimental` in the library) they are refused with `experimental-refactoring`.

These accept changes that are refused otherwise, with a warning at each place:

| Option | Accepts | Refusal without it | Warning |
| --- | --- | --- | --- |
| `--allow-caller-info-changes` (not `rename`) | another value for a `[CallerFilePath]`, `[CallerMemberName]` or `[CallerArgumentExpression]` parameter; for comments, also in calls in [files that are not loaded](change-comment.md#files-that-are-not-loaded), with one warning | `caller-info` | `caller-info-changed` |
| `--allow-dynamic-access`, or only `--allow-dynamic-binding-access` or `--allow-reflection-access` (`rename`) | [uses by name](rename.md#uses-by-name-when-the-program-runs), including [full names in strings](rename.md#full-names-in-strings) | `dynamic-access-possible` | `dynamic-access` |
| `--allow-name-text-changes` (`rename`) | a change of a name that [may be data](rename.md#names-that-may-become-data) | `name-may-be-data` | `name-text-changed` |
| `--allow-evaluation-order-changes` (`reorder-parameters`) | another order of arguments where it may matter and naming them can't keep it | `evaluation-order` | `evaluation-order-changed` |

`[CallerLineNumber]` values are not compared, because refactorings move lines.

These warnings are never a reason to refuse:

- `visible-outside-workspace`: code outside the workspace, which is not updated, could use a declaration that the change renames, moves, removes or gives another signature: one that is `public`, `protected` in a type that is not sealed, or `internal` in an assembly with `[InternalsVisibleTo]`.
- `framework-may-use`: a framework or library may look up the name or attribute of a changed method, as far as the tool can tell cheaply, such as an attribute of a test framework; others are not accounted for.
- `string-matches-old-name`: a string has the old name of what was renamed, moved or deleted, and is not changed.
- `comment-lost`: the change has no place for a comment, and drops it.

## Reporting a problem

`riktig-cs report-issue` prints a draft issue to stdout, for a person or an AI agent to fill in and file; it never sends anything itself.
When the tool crashes, it ends its error output with how to run it.

`riktig-cs doctor [--workspace App.sln] [--json]` reports whether the tool can refactor in a workspace: the tool, OS and runtime, whether npm has a newer version, whether the workspace loads, the refactorings, git, and, under Claude Code, whether the skill can be found.
It changes nothing, and exits 2 only when the workspace does not load.

## Selection markers

Comments in the code can mark the location, as in the specification's [test cases](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/test-case-format.md#selection-markers):

- `/*|*/` is a cursor, such as `var /*|*/totl = 0;`;
- `/*[*/` and `/*]*/` are around a range, such as `return /*[*/price * qty/*]*/;`;
- a label gives a further location: `/*keep:|*/` for `replace-duplicate-method`, and `/*additionalOccurrences:[*/0.2/*additionalOccurrences:]*/` for `extract-constant` and `extract-variable`.

Then `--file` can be left out, if only one file marks a selection; the method to keep can be marked in another file.
With `--file`, only the markers of that file count.
`--selection-pattern` checks what is marked, and positions in the flags come before markers, which then stay in the files.

The change removes the markers; a refusal leaves them.
It is a mistake (exit code 2) when a marker is all that separates two words or operators, as in `return/*|*/x;`, because the code would be other code without it.
A JSON request, the MCP server and `riktig-cs request` do not read markers.

## Exit codes

The exit code is 0 on success, 1 when the refactoring is refused, 2 on an error such as an unknown file, and 3 when `--commit` applied the change but could not commit it.

## A workspace that compiles

Every refactoring refuses with `input-has-errors` when the code does not compile, because a reference can then bind to nothing, or to another declaration than in the build.
An error counts in the project of the file, in every project that it uses or that uses it, directly or not, and in every project that compiles one of the same files.

Often the project does build, and the tool sees less than the build does:

- The packages are not restored: run `dotnet restore`.
  This is refused even when the code compiles without them, because a call could then bind to something else.
- A source generator, or another program that writes source files, is not built, or has not run: run `dotnet build`.
  A source file that is not there yet is reported as an error, with exit code 2.
- A source generator does not load, or fails, in the tool: it is refused even when the code compiles without what it generates, because that could use what the change renames or moves.
  An analyzer that does not load makes no difference.
  `riktig-cs` runs on the oldest .NET that it supports and finds, 11 or later; for a generator that needs a newer one, install that and set the environment variable `DOTNET_ROLL_FORWARD=LatestMajor`.
  The MCP server goes on with the generator that it loaded first, so restart it after building a generator again; until then it refuses.

When the .NET SDK is missing, or the one that `global.json` asks for, the tool says which, with exit code 2.

Loading runs part of the build, but leaves no `obj` or `bin` directory behind that was not there before.
In an `obj` directory that `dotnet restore` made, it writes a few files that the next build writes too.

## Other commands

`riktig-cs request FILE [--apply] [--json] [--commit-message] [--commit]` runs one [request of the shared protocol](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/request-and-result-protocol.md#request), read from `FILE`, or from stdin when `FILE` is `-`.
`workspace` is relative to the current directory, and the files of the locations are relative to the workspace's directory.
`location` is required.

`riktig-cs explain-refusal CODE [--json]` says what a refusal or warning code means, and what to do about it.
It exits 2 for a code that the tool does not have.

`riktig-cs skill` prints the instructions for AI agents, and `riktig-cs install` those for an agent to install a skill that runs it.

`riktig-cs mcp` runs the [MCP server](../README.md#mcp-server).

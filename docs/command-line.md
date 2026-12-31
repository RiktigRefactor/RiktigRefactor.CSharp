# Command line

[Install](../README.md#install) says how to install it, and how it finds the .NET SDK.
From a clone, `./run` takes the place of `riktig-cs`.

Positions are 1-based, and columns count Unicode scalar values.
`--workspace` accepts a `.sln`, `.slnx`, or `.csproj`.
Without it, the tool loads the only solution of the current directory, or else the solution above it, up to the root of the git repository, that has the only project of the current directory, or else that project.

- `--at LINE:COLUMN` gives a cursor, and `--range LINE:COLUMN-LINE:COLUMN` (or `--from` and `--to`) a range, whose end is just after the selection.
- `--selection-pattern` checks the location, or gives it when the position is left out, as the specification's [Checking the location](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/request-and-result-protocol.md#checking-the-location) says.
  It is a .NET regular expression with the `Singleline` and `Multiline` options.
  `replace-duplicate-method` takes `--keep-selection-pattern`, and `extract-constant` and `extract-variable` `--also-selection-pattern`, in the same way.
- Instead of a position, the file can have [selection markers](#selection-markers).
- `--apply` writes the changes to disk: all the files, or none.
  It does not write through a symbolic link that leads out of the directory of the workspace.
- `--json` prints the result using the shared protocol, without the diff.
- `--commit-message` adds the generated commit message, in [Arlo's Commit Notation](https://github.com/RefactoringCombos/ArlosCommitNotation), to the result.
- `--commit` applies the change, and commits only the files the refactoring edited with that message; it never amends, pushes or skips hooks.
  It refuses, before changing anything, with `not-a-git-repository`, and with `uncommitted-changes` when anything in the repository is not committed (a staged or unstaged change, or an untracked file, of any kind), when git was told not to look at a file, with `git update-index --assume-unchanged` or `--skip-worktree`, or when git ignores a file to edit; other ignored files do not count.
- `--experimental` is needed to run any refactoring other than `rename`, `extract-iife`, `extract-method` and `move-static-member`.
  The others have not been shown to keep behavior in every case they accept.

These accept changes that are refused otherwise, with a warning at each place:

| Option | Accepts | Refusal without it | Warning |
| --- | --- | --- | --- |
| `--allow-caller-info-changes` (not `rename`) | another value for a `[CallerFilePath]`, `[CallerMemberName]` or `[CallerArgumentExpression]` parameter; for comments, also in calls in [files that are not loaded](change-comment.md#files-that-are-not-loaded), with one warning | `caller-info` | `caller-info-changed` |
| `--allow-dynamic-access`, or only `--allow-dynamic-binding-access` or `--allow-reflection-access` (`rename`) | [uses by name](rename.md#uses-by-name-when-the-program-runs), including [full names in strings](rename.md#full-names-in-strings) | `dynamic-access-possible` | `dynamic-access` |
| `--allow-name-text-changes` (`rename`) | a change of a name that [may be data](rename.md#names-that-may-become-data) | `name-may-be-data` | `name-text-changed` |
| `--allow-evaluation-order-changes` (`reorder-parameters`) | another order of arguments where it may matter and naming them can't keep it | `evaluation-order` | `evaluation-order-changed` |

`[CallerLineNumber]` values are not compared.

## Selection markers

Comments in the code can mark the location, as in the specification's [test cases](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/test-case-format.md#selection-markers):

- `/*|*/` is a cursor, such as `var /*|*/totl = 0;`;
- `/*[*/` and `/*]*/` are around a range, such as `return /*[*/price * qty/*]*/;`;
- a label gives a further location: `/*keep:|*/` for `replace-duplicate-method`, and `/*additionalOccurrences:[*/0.2/*additionalOccurrences:]*/` for `extract-constant` and `extract-variable`.

Then `--file` can be left out, if only one file marks a selection; the method to keep can be marked in another file.
With `--file`, only the markers of that file count.
`--selection-pattern` checks what is marked, and positions in the flags come before markers, which then stay in the files.

A JSON request, the MCP server and `riktig-cs request` do not read markers.

## Exit codes

The exit code is 0 on success, 1 when the refactoring is refused, 2 on an error such as an unknown file, and 3 when `--commit` applied the change but could not commit it.

## A workspace that compiles

Every refactoring refuses with `input-has-errors` when the code does not compile.
An error counts in the project of the file, in every project that it uses or that uses it, directly or not, and in every project that compiles one of the same files.

## Other commands

`riktig-cs request FILE [--apply] [--json] [--commit-message] [--commit]` runs one [request of the shared protocol](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/request-and-result-protocol.md#request), read from `FILE`, or from stdin when `FILE` is `-`.
`workspace` is relative to the current directory, and the files of the locations are relative to the workspace's directory.
`location` is required.

`riktig-cs explain-refusal CODE [--json]` says what a refusal or warning code means, and what to do about it.


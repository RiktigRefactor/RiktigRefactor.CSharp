# Command line

Install it with `npm install -g riktig-cs`; see [Install](../README.md#install) for how it finds the .NET SDK.
To run it from a clone instead, use `dotnet run --project RiktigRefactor.CSharp.Tool --` in place of `riktig-cs`.

Positions are 1-based, and columns count Unicode scalar values.
`--workspace` accepts a `.sln`, `.slnx`, or `.csproj`.

- `--apply` writes the changes to disk.
- `--json` prints the result using the shared protocol, without the diff.
- `--commit-message` adds the generated commit message, in [Arlo's Commit Notation](https://github.com/RefactoringCombos/ArlosCommitNotation), to the result: after the diff, or as `commit` (`subject`, `body` and `trailer`) in the JSON.
  The subject starts with `. r`, and the `Refactor:` and `Refactor-Tool:` trailers say what was done and by which version.
  The specification has subjects for the refactorings it lists; for Inline variable, Remove dead assignment, Remove unused using and Introduce guard clause the subject is `{refactoring} in `Member``.
- `--experimental` is needed to run any refactoring other than `rename`, `extract-iife` and `move-static-member`.
  The others are experimental: they have tests, but have not been shown to keep behavior in every case they accept.
  Without the option they are refused with `experimental-refactoring`.
- `--allow-caller-info-changes` (every command except `rename`) makes a change that would pass a different value to a `[CallerFilePath]`, `[CallerMemberName]` or `[CallerArgumentExpression]` parameter, and reports each such call as a `caller-info-changed` warning.
  Without it, such a change is refused with `caller-info`.
  `[CallerLineNumber]` values are not compared: refactorings move lines, so line numbers can change either way.

The exit code is 0 on success, 1 when the refactoring is refused, and 2 on an error such as an unknown file.

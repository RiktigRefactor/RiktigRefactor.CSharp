---
name: riktig-cs
description: Use when renaming, extracting, inlining, or moving C# code. riktig-cs makes behavior-preserving refactorings, or refuses.
---

# riktig-cs

For the refactorings below, prefer this tool over editing by hand.
Its output preserves behavior (unless you pass an `--allow-...` option or `--experimental`); a hand edit might not.

## When to refactor

A refactoring changes how code is written, not what it does.
[When and why to refactor](https://raw.githubusercontent.com/RiktigRefactor/RiktigRefactor.Spec/main/refactorings/when-and-why.md) says what each one gains, and when to leave the code alone.

- Use the tool for every change that one of these refactorings covers, also when the edit looks easy.
- Refactor for a reason: to make the next change easy, to make code testable, or to understand it.
- Refactor first, then change behavior, in separate commits, and take small steps.
- When the user asked only for a fix or a feature, make only the refactorings that it needs, and say which.

| You want to | Use |
| --- | --- |
| Say what something is | `rename`, `extract-variable`, `extract-constant` |
| Shorten a long method | `extract-method`, after `extract-iife` where it is refused |
| Test one part of a method | `extract-method`, then `make-method-static` if it needs no object |
| Put behavior where its data is | `make-method-static`, `move-static-member`, `convert-to-instance-method` |
| Remove duplication | `replace-duplicate-method`, `consolidate-duplicate-conditional-fragments`, `extract-constant` |
| Simplify a signature | `extract-object-from-arguments`, `replace-parameter-with-value`, `reorder-parameters`, `introduce-parameter`, `remove-unused-returned-value` |
| Untangle conditions | `split-and-condition`, `join-nested-ifs`, `chain-exclusive-ifs`, `return-from-each-branch` |
| Test a condition once that nested code tests again and again | `introduce-empty-conditional`, then `move-statement-into-branches`; in each branch `replace-condition-with-known-value` and `simplify-constant-condition` |
| Specialize code for one case, then simplify it | `inline-function`, `unroll-loop`, then `split-variable`, `inline-variable` and `simplify-constant-condition` |
| Correct a comment, or remove one that says what the code says | `change-comment`, `remove-comment` |
| Remove a needless layer | `inline-function` |

## Refactorings

| Command | Location | What it does |
| --- | --- | --- |
| `rename --new-name NAME [--allow-name-text-changes]` | cursor | Renames a symbol and every reference to it across the solution. Refuses with `name-may-be-data` where a `nameof` or caller information makes a string of the name that may be data; pass `--allow-name-text-changes` only when the user agrees that these strings may change. |
| `extract-iife` | range | Wraps an expression or whole statements of one block in an immediately-invoked `static` lambda. |
| `move-static-member --target NAMESPACE.TYPE [--create-target] [--widen-accessibility]` | cursor on the member | Moves a static member to another type in the same project and updates every reference; `--create-target` creates the target as a static class. |
| `extract-method --new-name NAME` | range | Moves an expression or whole statements of one block into a new private method after the member they are in, and calls it. |

Statements extracted with `extract-iife` or `extract-method` may contain a `return` when no path goes on after them, such as a whole branch that returns; the call is then returned.
Statements with `await` become an async function, whose call is awaited.

## Experimental refactorings

These may change behavior of your program in cases that nobody has found yet, so they are refused unless you pass `--experimental`.
Review the diff and run the tests after using one.

| Command | Location | What it does |
| --- | --- | --- |
| `make-method-static [--receiver-name NAME]` | cursor on the method | Makes an instance method static, taking its receiver as the first parameter. |
| `convert-to-instance-method --receiver NAME` | cursor on the method | Makes a static method an instance method on the type of its parameter `NAME`. |
| `replace-duplicate-method --keep-at LINE:COLUMN [--keep-file FILE]` | cursor on the duplicate | Calls the identical method at `--keep-at` instead, and deletes the duplicate. |
| `extract-variable --new-name NAME [--all \| --also RANGE...]` | range on the expression | Assigns an expression to a new local just before its statement and uses the local in its place; `--all` replaces every occurrence in the function or refuses, naming each obstacle. |
| `extract-constant --new-name NAME [--also RANGE]...` | range on the literal | Moves a literal to a new `private const` field, or an array or dictionary of constants that is only read to a `static readonly` one; `--also` replaces more copies of it in the same file. |
| `inline-variable` | cursor on the variable | Replaces the uses of a local that is assigned once with its value. |
| `inline-function [--new-local-name OLD=NEW] [--inline-all]` | cursor on the call | Replaces a call of a static method with its body, when its only `return` is at the end; `--inline-all` does so for every call and deletes the method. |
| `remove-dead-assignment` | cursor on the variable | Deletes an assignment to a local that is never read. |
| `remove-unused-using` | cursor on the `using` | Deletes a `using` directive that nothing needs. |
| `change-comment --new-text TEXT` | range on the whole comment | Replaces a comment with another one; `--new-text -` reads it from stdin. All `//` comments on consecutive lines that start in the same column are one. |
| `remove-comment` | range on the whole comment | Deletes a comment, with the blank space that it leaves behind. |
| `introduce-guard-clause` | cursor on `if` | Un-nests an `if` by leaving early, also before a `return` or another jump, and removes an `else` after a branch that leaves. |
| `split-variable --new-name NAME` | cursor on the variable in `name = value;` | Gives that assignment, and the reads that only it reaches, a new variable. |
| `introduce-empty-conditional --condition CONDITION` | cursor on the statement | Puts an `if` with an `else`, both empty, before the statement; the first step of lifting a condition out of nested code. |
| `replace-condition-with-known-value` | range | Replaces a condition that an `if` around it has already decided with `true` or `false`. |
| `simplify-constant-condition` | cursor on `if` | Replaces an `if` or `else if` that literals decide, such as `if (1 == 2)`, with the branch that runs. |
| `split-and-condition` | cursor on `if` | Splits `if (a && b)` into `if (a)` with `if (b)` in it. |
| `join-nested-ifs` | cursor on the outer `if` | Joins an `if` whose body is only another `if` into one with `&&`. |
| `chain-exclusive-ifs` | cursor on the first `if` | Makes the next `if` an `else if`, when both compare one variable with different constants. |
| `consolidate-duplicate-conditional-fragments` | cursor on the first `if` | Moves the statement that ends every branch to right after the `if` chain. |
| `move-statement-into-branches` | cursor on the statement | Moves the statement right after an `if` chain to the end of each branch. |
| `replace-parameter-with-value` | cursor on the parameter | Drops a parameter that every call passes the same literal, and assigns the literal in the body. |
| `introduce-parameter --new-name NAME [--use-default-value]` | range | Makes an expression of a method a parameter, and passes the expression at every call: a constant, or what the method evaluates first. |
| `remove-unused-returned-value` | cursor on the value in a `return`, or where a caller receives it | Takes a value that no caller reads out of a returned tuple. |
| `return-from-each-branch` | cursor | Returns the value from each branch instead of assigning a variable that is then returned. |
| `unroll-loop` | cursor on `for` or `foreach` | Replaces a small loop with a copy of its body per iteration. |
| `extract-object-from-arguments --parameters A B --type-name NAME` | cursor on the method | Groups parameters into a new record and updates the calls. |
| `reorder-parameters --parameters A B C` | cursor on the method or constructor | Puts the parameters in the given order, which names all of them, and updates the calls. |

## Locations

```shell
riktig-cs rename --workspace App.sln --file src/Order.cs --selection-pattern 'decimal (Totl)\(' --new-name Total
riktig-cs extract-method --workspace App.sln --file src/Order.cs --selection-pattern 'var sum = (price \* qty);' --new-name Subtotal
```

`--workspace` is a `.sln`, `.slnx`, or `.csproj`, by default that of the current directory; loading it needs the .NET SDK.
Run `dotnet restore` first, and `dotnet build` if the build generates code: code that does not compile is refused (`input-has-errors`).

Always pass `--selection-pattern`.

It is important to specify accurately the thing to be refactored: serious mistakes have been made by getting this wrong.
A wrong location can still succeed, preserving behavior while changing the wrong code.
Line and column numbers are easy to get wrong.
In `selectionPattern`, give a regex for the code you intend to change: the whole identifier or keyword for a cursor, or the whole selection for a range.
Write it from what you mean to change, not by reading back what is at your line and column, or it checks nothing.
To say which occurrence you mean, include the surrounding code and put a group around the target, as in `var (count) = 0;`.
Prefer to leave out the line and column: with a group around the target, the tool finds it, and refuses unless the regex matches exactly one place in the file.
If you do give the line and column, they point at the target, not at the surrounding code.
Use only one capturing group; write any others as `(?:…)`.
Escape regex characters such as `(`, `.` and `[`.
If the call is refused for a mismatch, correct the line and column or leave them out; do not loosen the regex to something like `.*`.

The pattern is a .NET regular expression; `.` matches line breaks, and `\A` and `\z` are the start and end of the file.
The position, if given, is `--at LINE:COLUMN` for a cursor and `--range LINE:COLUMN-LINE:COLUMN` for a range.
Lines and columns are 1-based; columns count Unicode scalar values; the end of a range is just after the selection.
The other locations have `--keep-selection-pattern` and `--also-selection-pattern`.

## MCP and JSON

`riktig-cs mcp` runs an MCP server on stdin and stdout, with one tool per refactoring, such as `extract_method` with `newName` in its `options` for `extract-method --new-name`.
`riktig-cs request FILE` (or `-` for stdin) runs one request of the shared protocol, such as:

```json
{ "refactoring": "rename", "workspace": "App.sln", "location": { "file": "src/Order.cs", "selectionPattern": "decimal (Totl)\\(" }, "options": { "newName": "Total" } }
```

A file in a request is relative to the workspace's directory.
An experimental refactoring needs `"experimental": true` in `options`.

## Results

By default the command prints a diff and writes nothing; `--apply` writes the files, and `--json` prints the result as JSON.
The exit code is 0 on success, 1 on a refusal, 2 on an error, and 3 when `--commit` applied the change but could not commit it.

A refusal has a code, a message, usually a location, and sometimes a suggestion.
`riktig-cs explain-refusal CODE` says more about a code, of a refusal or a warning.
Change the selection or the code as it says, then retry.
Do not make the same change by hand to get around a refusal without telling the user that it is not verified.
`--allow-caller-info-changes` and `--allow-evaluation-order-changes` can change behavior; ask the user before using them.

## Reporting an issue

Report an issue when the output changed behavior or didn't compile, when the tool crashed, or when a refusal looks wrong or its suggested next step didn't help.

1. Cut the case down to a minimal standalone program that still shows the problem, without the user's own code.
2. Run `riktig-cs report-issue` and fill in the draft.
3. Show the person the complete text.
4. Only after they approve, file it: `gh issue create --repo RiktigRefactor/RiktigRefactor.CSharp --title "..." --body-file FILE`.
   Otherwise give them <https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/new/choose>.

## Commits

Commit refactorings separately from behavior changes.
`--commit-message` prints a ready commit message for the change; an MCP result always has it, as `commit`.
`--commit` applies the change and commits just the edited files with that message; it refuses when an edited file, or any other source or build file of the workspace, has uncommitted changes or is not tracked.
Exit code 3 means the change is applied but the commit failed.

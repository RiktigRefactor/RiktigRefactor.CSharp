---
name: riktig-cs
description: Use when renaming, extracting, inlining, or moving C# code. riktig-cs makes behavior-preserving refactorings, or refuses.
---

# riktig-cs

For the refactorings below, prefer this tool over editing by hand.
Its output preserves behavior (unless you pass an `--allow-...` option or `--experimental`); a hand edit might not.

## Refactorings

| Command | Location | What it does |
| --- | --- | --- |
| `rename --new-name NAME` | cursor | Renames a symbol and every reference to it across the solution. |
| `extract-iife` | range | Wraps an expression or whole statements of one block in an immediately-invoked `static` lambda. |
| `move-static-member --target NAMESPACE.TYPE [--create-target] [--widen-accessibility]` | cursor on the member | Moves a static member to another type in the same project and updates every reference; `--create-target` creates the target as a static class. |
| `extract-method --new-name NAME` | range | Moves an expression or whole statements of one block into a new private method after the member they are in, and calls it. |

Statements extracted with `extract-iife` or `extract-method` may contain a `return` only when they run to the end of the function's body; the call is then returned.

## Experimental refactorings

These might change behavior in cases that nobody has found yet, so they are refused unless you pass `--experimental`.
Review the diff and run the tests after using one.

| Command | Location | What it does |
| --- | --- | --- |
| `make-method-static [--receiver-name NAME]` | cursor on the method | Makes an instance method static, taking its receiver as the first parameter. |
| `convert-to-instance-method --receiver NAME` | cursor on the method | Makes a static method an instance method on the type of its parameter `NAME`. |
| `replace-duplicate-method --keep-at LINE:COLUMN [--keep-file FILE]` | cursor on the duplicate | Calls the identical method at `--keep-at` instead, and deletes the duplicate. |
| `extract-variable --new-name NAME` | range on the expression | Assigns an expression to a new local just before its statement and uses the local in its place. |
| `extract-constant --new-name NAME [--also RANGE]...` | range on the literal | Moves a literal to a new `private const` field; `--also` replaces more copies of it in the same file. |
| `inline-variable` | cursor on the variable | Replaces the uses of a local that is assigned once with its value. |
| `inline-function` | cursor on the call | Replaces a call of a static method that returns one expression with that expression. |
| `remove-dead-assignment` | cursor on the variable | Deletes an assignment to a local that is never read. |
| `remove-unused-using` | cursor on the `using` | Deletes a `using` directive that nothing needs. |
| `introduce-guard-clause` | cursor on `if` | Un-nests an `if` by leaving early. |
| `split-and-condition` | cursor on `if` | Splits `if (a && b)` into `if (a)` with `if (b)` in it. |
| `join-nested-ifs` | cursor on the outer `if` | Joins an `if` whose body is only another `if` into one with `&&`. |
| `chain-exclusive-ifs` | cursor on the first `if` | Makes the next `if` an `else if`, when both compare one variable with different constants. |
| `consolidate-duplicate-conditional-fragments` | cursor on the first `if` | Moves the statement that ends every branch to right after the `if` chain. |
| `move-statement-into-branches` | cursor on the statement | Moves the statement right after an `if` chain to the end of each branch. |
| `replace-parameter-with-value` | cursor on the parameter | Drops a parameter that every call passes the same literal, and assigns the literal in the body. |
| `return-from-each-branch` | cursor | Returns the value from each branch instead of assigning a variable that is then returned. |
| `unroll-loop` | cursor on `for` or `foreach` | Replaces a small loop with a copy of its body per iteration. |
| `extract-object-from-arguments --parameters A B --type-name NAME` | cursor on the method | Groups parameters into a new record and updates the calls. |
| `reorder-parameters --parameters A B C` | cursor on the method or constructor | Puts the parameters in the given order, which names all of them, and updates the calls. |

## Locations

```shell
riktig-cs rename --workspace App.sln --file src/Order.cs --at 12:5 --new-name total
riktig-cs extract-iife --workspace App.sln --file src/Order.cs --from 12:19 --to 12:30
```

`--workspace` is a `.sln`, `.slnx`, or `.csproj`; loading it needs the .NET SDK.
Run `dotnet restore` first, and `dotnet build` if the build generates code: code that does not compile is refused (`input-has-errors`).
Lines and columns are 1-based; columns count Unicode scalar values.
`--to` is the position just after the selection.
Line and column numbers are easy to get wrong, and a wrong location can still succeed, preserving behavior while changing the wrong code.
Check the diff changes the code you meant before passing `--apply`.

## Results

By default the command prints a diff and writes nothing; `--apply` writes the files, and `--json` prints the result as JSON.
The exit code is 0 on success, 1 on a refusal, 2 on an error, and 3 when `--commit` applied the change but could not commit it.

A refusal has a code, a message, usually a location, and sometimes a suggestion.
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
`--commit-message` prints a ready commit message for the change.
`--commit` applies the change and commits just the edited files with that message; it refuses when an edited file, or any other source or build file of the workspace, has uncommitted changes or is not tracked.
Exit code 3 means the change is applied but the commit failed.

# Move Statement into Branches

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Move Statement into Branches copies the statement right after an `if`/`else if`/`else` chain to the end of each branch that can reach it, and removes it after the chain.
[Consolidate Duplicate Conditional Fragments](consolidate-duplicate-conditional-fragments.md) is the opposite.

## Before

```csharp
if (isNight)
{
    cost = 0;
}
else if (isClosed)
{
    return;
}
else
{
    cost = 35;
}

Record(cost);
```

## After

```csharp
if (isNight)
{
    cost = 0;
    Record(cost);
}
else if (isClosed)
{
    return;
}
else
{
    cost = 35;
    Record(cost);
}
```

A branch whose end the compiler finds unreachable gets no copy, such as one that ends with `return`, `throw`, `goto`, or a `while (true)` without a `break`.
Each copy has the comments right above the statement, and is indented like its branch.
Lines that begin inside a string or a comment keep their indentation.

## Input

The cursor is on the statement; the innermost statement at the cursor is the one that moves.
It comes right after the chain in the same block or `switch` section.
The chain has an `else`, and every branch that gets a copy has braces.

## What is refused

| Code | Reason |
| --- | --- |
| `no-symbol` | The statement at the cursor does not come right after an `if`. |
| `unsupported-if` | The chain has no `else`, a branch that would get a copy has no braces, or no branch can reach the statement. |
| `declaration-escapes` | The statement declares a variable or a local function into its block, such as `var x = ...`, `Get(out var x)`, or an `if` with `is T x`. |
| `method-identity-observable` | The statement has a lambda, query or local function, and more than one branch would get a copy. The delegates of two copies are not equal, and those of one are. |
| `disposal-would-move` | A branch that would get a copy has a `using` declaration, which disposes when the branch ends. |
| `unsupported-layout` | The statement shares a line with other code, or the closing brace of a branch that would get a copy is not at the start of a line of its own. |
| `unsupported-construct` | The statement has a label, or a construct that can't be checked in a second copy, such as a member of an anonymous type. |
| `preprocessor-region` | A directive is inside the chain or the statement, or between them, or one of them or the code around them differs in another configuration, such as by an `else` after it or a loop around it. |
| `caller-info` | A `[CallerArgumentExpression]` value would change, because indenting changes the text of an argument that spans lines. |
| `conditional-source-file` | The project may compile other files in another configuration. |
| `input-has-errors` | A project that matters to the file does not compile, or its packages are not restored; see [the command line](command-line.md#a-workspace-that-compiles). |
| `generated-code` | The file is generated, and would be overwritten. |
| `would-introduce-errors` | The changed code does not compile. |
| `binding-would-change` | After the change, a name, operator or conversion would mean something else. |

`caller-info` is allowed with `--allow-caller-info-changes`, which makes the change and warns at each affected call.

## Command

Preview the change with the cursor on the statement at line 12, column 9:

```shell
riktig-cs move-statement-into-branches --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

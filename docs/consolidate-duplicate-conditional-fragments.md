# Consolidate Duplicate Conditional Fragments

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

When every branch of an `if`/`else if`/`else` chain ends with the same statement, this refactoring removes it from the branches and puts one copy right after the chain.
[Move Statement into Branches](move-statement-into-branches.md) is the opposite.

## Before

```csharp
if (isNight)
{
    cost = 0;
    Record(cost);
}
else
{
    cost = 35;
    Record(cost);
}
```

## After

```csharp
if (isNight)
{
    cost = 0;
}
else
{
    cost = 35;
}
Record(cost);
```

The kept copy is the one of the last branch, with the comments right above it, indented like the `if`.
A comment that only another copy has is dropped, with the warning `comment-lost`.
Lines that begin inside a string or a comment keep their indentation.
A branch that had only the statement keeps an empty block.
The statement may be a jump, such as `return result;` or `break;`.
The copies may differ in white space.

## Input

The cursor is on the first `if` of the chain, in its keyword or header.
The chain has an `else`, every branch has braces, and it is directly in a block or a `switch` section.

## What is refused

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on the first `if` of a chain. |
| `unsupported-if` | The chain has no `else`, or there is no place right after it: it is the body of another statement, has a label, is a top-level statement, or shares its last line with other code. |
| `branches-end-differently` | A branch has no braces or no statement, or ends with another statement than the last branch, or with one in which a name means something else. |
| `declaration-escapes` | The statement declares a variable or a local function into its block, such as `var x = ...`, `Get(out var x)`, or an `if` with `is T x`. |
| `method-identity-observable` | The statement has a lambda, query or local function. The delegates of two copies are not equal, and those of one are. |
| `disposal-would-move` | A branch has a `using` declaration, which disposes when the branch ends. |
| `unsupported-layout` | A copy shares a line with other code. |
| `unsupported-construct` | The statement has a label. |
| `preprocessor-region` | A directive is inside the chain, or the statement or the code around it differs in another configuration, such as by an `else` after it or a loop around it. |
| `caller-info` | A `[CallerArgumentExpression]` value would change, because un-indenting changes the text of an argument that spans lines, or the copies pass different texts. |
| `conditional-source-file` | The project may compile other files in another configuration. |
| `input-has-errors` | A project that matters to the file does not compile, or its packages are not restored; see [the command line](command-line.md#a-workspace-that-compiles). |
| `generated-code` | The file is generated, and would be overwritten. |
| `would-introduce-errors` | The changed code does not compile. |
| `binding-would-change` | After the change, a name, operator or conversion would mean something else. |

`caller-info` is allowed with `--allow-caller-info-changes`, which makes the change and warns at each affected call.

## Command

Preview the change with the cursor on the `if` at line 12, column 9:

```shell
riktig-cs consolidate-duplicate-conditional-fragments --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

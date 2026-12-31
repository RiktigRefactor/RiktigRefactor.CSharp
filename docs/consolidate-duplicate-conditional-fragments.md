# Consolidate Duplicate Conditional Fragments

[Experimental](command-line.md): needs `--experimental`.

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

The statement may be a jump, such as `return result;`, and the copies may differ in white space.

The cursor is on the first `if` of the chain, in its keyword or header.
The chain has an `else`, every branch has braces, and it is directly in a block or a `switch` section.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Reason |
| --- | --- |
| `unsupported-if` | The chain has no `else`, or there is no place right after it: it is the body of another statement, has a label, is a top-level statement, or shares its last line with other code. |
| `branches-end-differently` | A branch has no braces or no statement, or ends with another statement than the last branch, or with one in which a name means something else. |
| `declaration-escapes` | The statement declares a variable or a local function into its block, such as `var x = ...`, `Get(out var x)`, or an `if` with `is T x`. |
| `method-identity-observable` | The statement has a lambda, query or local function. |
| `disposal-would-move` | A branch has a `using` declaration. |
| `unsupported-layout` | A copy shares a line with other code. |
| `unsupported-construct` | The statement has a label, or its meaning can't be compared. |
| `preprocessor-region` | A directive is inside the chain, or the statement or the code around it differs in another configuration, such as by an `else` after it or a loop around it. |
| `caller-info` | Un-indenting changes the text of an argument that spans lines, or the copies pass different texts. |

## Command

```shell
riktig-cs consolidate-duplicate-conditional-fragments --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

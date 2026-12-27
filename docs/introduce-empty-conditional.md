# Introduce Empty Conditional

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Introduce Empty Conditional puts an `if` with an `else`, both empty, before a statement.
It is the first step of lifting a condition out of nested code that tests it again and again: [Move Statement into Branches](move-statement-into-branches.md) then moves the statements after it into both branches, and each branch can be simplified for its case.

## Before

With the condition `kind is null` and the cursor on `if (age < 6)`.

```csharp
var price = 35;
if (age < 6)
{
    price = 0;
}
```

## After

```csharp
var price = 35;
if (kind is null)
{
}
else
{
}
if (age < 6)
{
    price = 0;
}
```

Comments above the statement stay above the `if`.

## Input

The cursor is on the statement, which is directly in a block with braces or in a section of a `switch`.
`--condition` is the condition, which is written as given.

## The condition

Evaluating it must do nothing, so it is made of these tests, combined with `!`, `&&` and `||`:

- a local variable or a parameter of type `bool`;
- a local variable or a parameter that is compared with a constant by the built-in `==` or `!=`: an integer, `char`, `bool`, `string`, or a member of an enumeration, also nullable ones;
- a test of one for `null`: `is null`, `is not null`, or `==` and `!=` where the type has no operator of its own.

For a field, a property or a call, [Extract Variable](extract-variable.md) first gives it a local.

## What is refused

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on a statement directly in a block or a section of a `switch`, such as an `else if`, the body of an `if` without braces, or a top-level statement. |
| `unsupported-condition` | The condition is none of these, or is not one expression on one line. |
| `unsupported-layout` | The statement is not at the start of a line. |
| `preprocessor-region` | Conditional compilation makes the statement, or the code around it, different in another configuration. |
| `binding-would-change`, `would-introduce-errors` | A name of the condition means something else there, or a variable may be unassigned. |

## Command

```shell
riktig-cs introduce-empty-conditional --workspace App.sln --file src/Lift.cs --at 7:5 --condition "kind is null" --experimental
```

See [the command line](command-line.md) for the options every command accepts.

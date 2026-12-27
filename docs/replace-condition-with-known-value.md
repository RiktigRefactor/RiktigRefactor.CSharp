# Replace Condition with Known Value

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

In a branch where an `if` already decided a condition, this replaces a repeat of the condition with `true` or `false`.
[Simplify Constant Condition](simplify-constant-condition.md) can then remove the code that never runs.

## Before

With `kind != "night" && age < 6` selected.

```csharp
if (kind == "night")
{
    if (kind != "night" && age < 6)
    {
        price = 0;
    }
}
```

## After

```csharp
if (kind == "night")
{
    if (false)
    {
        price = 0;
    }
}
```

## What is known

- In the body of an `if`, its condition was true, and in its `else`, also in every `else if`, false.
- When `a && b` was true, both were; when `a || b` was false, both were false; `!` turns them around.
- A variable that is equal to one constant is not equal to another, and not `null`.

The conditions are those that [Introduce Empty Conditional](introduce-empty-conditional.md#the-condition) accepts: tests of local variables and parameters.
In the selection, an operand that never runs can be anything that declares no variable, and has no lambda and no `await`.

## What is refused

| Code | Reason |
| --- | --- |
| `invalid-selection` | The selection is not exactly one expression of type `bool`. |
| `condition-not-known` | No `if` around the selection in the same function decides it, or evaluating it could do something. |
| `variable-may-change` | The variable is assigned somewhere in the outer `if`, or in a lambda, or is used in a way that could change it. |
| `not-local-variable` | The variable is a reference, or belongs to another function. |
| `preprocessor-region` | Code that another configuration compiles mentions the variable, changes the statements, or could give a constant another value. |
| `caller-info` | The text of the condition is passed to a method, unless `--allow-caller-info-changes` is given. |
| `binding-would-change`, `would-introduce-errors` | The value goes to a dynamic operation, or the result does not compile. |

This first version refuses an assignment anywhere in the outer `if`, also in another branch or after the repeat.

## Command

```shell
riktig-cs replace-condition-with-known-value --workspace App.sln --file src/Lift.cs --from 7:13 --to 7:28 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

# Replace Condition with Known Value

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

In a branch where an `if` already decided a condition, this replaces a repeat of the condition with `true` or `false`.
[Simplify Constant Condition](simplify-constant-condition.md) can then remove the code that never runs.

## Before

```csharp
if (kind == "night")
{
    if (kind != "night" && age < 6)
    {
        price = 0;
    }
}
```

## After, with `kind != "night" && age < 6` selected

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

The conditions are those that [Introduce Empty Conditional](introduce-empty-conditional.md#the-condition) accepts.
In the selection, an operand that never runs can be anything that declares no variable, and has no lambda and no `await`.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Reason |
| --- | --- |
| `invalid-selection` | The selection is not exactly one expression of type `bool`. |
| `condition-not-known` | No `if` around the selection in the same function decides it, or evaluating it could do something. |
| `variable-may-change` | The variable is assigned anywhere in the outer `if`, also in another branch or after the repeat, or in a lambda, or is used in a way that could change it. |
| `not-local-variable` | The variable is a reference, or belongs to another function. |
| `preprocessor-region` | Code that another configuration compiles mentions the variable, changes the statements, or could give a constant another value. |
| `binding-would-change` | Also when the value goes to a dynamic operation. |

## Command

```shell
riktig-cs replace-condition-with-known-value --workspace App.sln --file src/Lift.cs --from 7:13 --to 7:28 --experimental
```

# Return from Each Branch

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Return from Each Branch turns the assignments at the ends of an `if` / `else if` / `else` chain into `return` statements, when the statement right after the chain returns the assigned variable.

## Before

```csharp
var result = 0;
if (tie)
{
    result = 1;
}
else
{
    result = result + points;
}
return result;
```

## After

```csharp
var result = 0;
if (tie)
{
    return 1;
}
else
{
    return result + points;
}
```

The value's text is kept as it is.
Other assignments to the variable stay; follow it with inlining the variable to remove them.

The cursor is on the variable in the `return`, or on the target of the last assignment of one of the branches.
Every branch must end with `name = value;` for the same local variable or ordinary parameter, the chain must have an `else`, and `return name;` must be the very next statement in the same block.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on the variable of a `return` right after an `if`, or on the target of an assignment ending one of its branches. |
| `not-local-variable` | The variable is a field, a `ref` or `out` parameter, or a variable of an enclosing function, so something could read it after the method returns. |
| `branches-do-not-assign` | A branch does not end with a plain assignment (but with one such as `+=`, or with a directive inside), the `else` is missing, or the `else` holds another `if`. |
| `return-conversion-differs` | The function's return type is not the variable's type, or it is async or returns by reference, so `return value` could convert differently. |
| `captured-variable` | A lambda, local function or query uses the variable, or it is passed by `ref` or has its address taken. |
| `observable-after-return` | The `if` is inside a `try` with a `finally`, a `using` statement or a `fixed` statement, or a `using` declaration is in an enclosing block. |
| `preprocessor-region` | Code that this configuration leaves out mentions the variable, or the `if`, the ends of its branches or the code around it differ in another configuration. |
| `invalid-selection` | The `return` statement shares its line with other code. |

## Command

```shell
riktig-cs return-from-each-branch --workspace App.sln --file src/Foo.cs --at 14:16 --experimental
```

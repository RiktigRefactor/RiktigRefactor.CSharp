# Return from Each Branch

This refactoring is [experimental](command-line.md): it may change behavior, and it needs `--experimental`.

Return from Each Branch turns the assignments at the ends of an `if` / `else if` / `else` chain into `return` statements, when the statement right after the chain returns the assigned variable.

```csharp
// Before
var result = 0;
if (tie)
{
    result = 1;
}
else if (endgame)
{
    result = points * 2;
}
else
{
    result = result + points;
}
return result;

// After
var result = 0;
if (tie)
{
    return 1;
}
else if (endgame)
{
    return points * 2;
}
else
{
    return result + points;
}
```

The value's text is kept as it is, including line breaks and comments inside it.
Other assignments to the variable stay, including earlier ones that a branch still reads.
Follow it with inlining the variable to remove them.

## Input

The cursor is on the variable in the `return`, or on the target of the last assignment of one of the branches.
Every branch must end with `name = value;` for the same local variable or ordinary parameter, and the chain must have an `else`.
The `return name;` must be the very next statement in the same block.

## What is refused

It refuses when it can't prove that returning directly keeps behavior.

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on the variable of a `return` right after an `if`, or on the target of an assignment ending one of its branches. |
| `not-local-variable` | The variable is a field, a `ref` or `out` parameter, or a variable of an enclosing function, so something could read it after the method returns. |
| `branches-do-not-assign` | A branch does not end with a plain assignment (including a compound assignment such as `+=`, or a comment inside the assignment), the `else` is missing, or the `else` holds another `if`. |
| `return-conversion-differs` | The function's return type is not the variable's type, or it is async or returns by reference, so `return value` could convert differently. |
| `captured-variable` | A lambda, local function or query uses the variable, or it is passed by `ref` or has its address taken. |
| `observable-after-return` | The `if` is inside a `try` with a `finally`, a `using` statement or a `fixed` statement, or a `using` declaration is in an enclosing block. |
| `preprocessor-region` | Code that this configuration leaves out mentions the variable, or the `if`, the ends of its branches or the code around it differ in another configuration. |
| `conditional-source-file` | The project may compile other files in another configuration. |
| `comment-would-be-lost` | The `return` statement has a comment that would be deleted. |
| `invalid-selection` | The `return` statement shares its line with other code. |

After rewriting, it checks that the result compiles and that every name binds as before.

## Command

Preview the change with the cursor on the variable at line 14, column 16:

```shell
riktig-cs return-from-each-branch --workspace App.sln --file src/Foo.cs --at 14:16 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

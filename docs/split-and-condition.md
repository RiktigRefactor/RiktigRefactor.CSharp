# Split And-Condition

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Split And-Condition turns an `if` whose condition is an `&&` into two nested `if` statements, splitting at the first `&&`.
[Join Nested Ifs](join-nested-ifs.md) is the opposite.

## Before

```csharp
if (order != null && order.Total > limit)
{
    Review(order);
}
```

## After

```csharp
if (order != null)
{
    if (order.Total > limit)
    {
        Review(order);
    }
}
```

`a && b && c` becomes `if (a)` with `if (b && c)` inside it, and `(a && b) && c` splits before `c`.
The outer `if` always gets braces, in the style of the body.
Lines that begin inside a string or a comment keep their indentation, and an operand that spans lines keeps its text.
A comment after the header goes with the inner header, and one inside an operand stays; others in the condition are dropped, with the warning `comment-lost`.

The cursor is on the `if`, in its keyword or header; it may be the `if` of an `else if`, when no `else` follows.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Reason |
| --- | --- |
| `unsupported-if` | The `if` has an `else`, which both `if` statements would need. |
| `unsupported-condition` | The condition is not an `&&`, an `&&` or an operand is not a plain `bool` (a user-defined operator, a conversion, `dynamic`), or an operand is a constant. |
| `variable-scope` | An operand after the first declares a variable (`out var x`, `is T x`), afterwards only in scope in the outer body, whose name the block around the `if` also uses. |
| `captured-variable` | A lambda, local function or query captures such a variable. |
| `ref-or-pointer-across-boundary` | A `ref` local or a pointer may refer to such a variable. |
| `preprocessor-region` | A directive is inside the `if`, code that this configuration leaves out mentions such a variable, or the statement or the code around it differs in another configuration, such as by an `else` after it or a loop around it. |

## Command

```shell
riktig-cs split-and-condition --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

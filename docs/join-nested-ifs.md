# Join Nested Ifs

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Join Nested Ifs turns an `if` whose body is only another `if` into one `if` with both conditions.
[Split And-Condition](split-and-condition.md) is the opposite.

## Before

```csharp
if (order != null)
{
    if (order.IsLate || order.Total > limit)
    {
        Review(order);
    }
}
```

## After

```csharp
if (order != null && (order.IsLate || order.Total > limit))
{
    Review(order);
}
```

A condition gets parentheses when it is an `||`, `??`, `?:`, an assignment or a query expression; the operands of an `&&` join the chain.
Lines that begin inside a string or a comment keep their indentation.
A comment after the inner header goes with the joined header, and one inside a condition, or next to it in the parentheses, stays; others between the headers, and those after the inner `if`, are dropped, with the warning `comment-lost`.

The cursor is on the outer `if`, in its keyword or header; it may be the `if` of an `else if`, when no `else` follows.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Reason |
| --- | --- |
| `unsupported-if` | The body is not only another `if`, that `if` has a label, or one of them has an `else`. |
| `unsupported-condition` | A condition or an operand of its `&&` is not a plain `bool` (a user-defined operator, a conversion, `dynamic`), or is a constant. |
| `variable-scope` | The inner condition declares a variable (`out var x`, `is T x`), afterwards in scope in the whole block around the outer `if`, whose name that block also uses. |
| `captured-variable` | A lambda, local function or query captures such a variable. |
| `ref-or-pointer-across-boundary` | A `ref` local or a pointer may refer to such a variable. |
| `preprocessor-region` | As for [Split And-Condition](split-and-condition.md#what-is-refused), for the outer `if`. |

## Command

```shell
riktig-cs join-nested-ifs --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

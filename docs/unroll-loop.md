# Unroll Loop

[Experimental](command-line.md): needs `--experimental`.

Unroll Loop replaces a `foreach` over a few literals, or a `for` that counts between int literals, with one copy of the body per iteration.

**Before**:

```csharp
foreach (var player in new[] { 1, 2 }) { Score(player); }
```

**After**:

```csharp
{ var player = 1; Score(player); }
{ var player = 2; Score(player); }
```

A `for` becomes one block that declares the variable once:

**Before**:

```csharp
for (int i = 0; i < 2; i++) { Log(i); }
```

**After**:

```csharp
{
    int i = 0;
    { Log(i); }
    i = 1;
    { Log(i); }
}
```

## What it unrolls

- `foreach (var x in new[] { ... })` and `new T[] { ... }`, with 1 to 10 literal elements of the array's element type, where the loop variable has that type, and not `await foreach`.
- `for (int i = A; i < B; i++)` where `A` and `B` are int literals, also with `<=`, `>`, `>=`, `i--`, `++i`, `i += K`, `i -= K` and `var i`, running 1 to 10 times.

## Refusals

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | When |
| --- | --- |
| `no-symbol` | The cursor is not on the header of a `for` or `foreach`. |
| `unsupported-loop` | The loop is not one of the shapes above, is labeled, or is a `foreach` that is the body of an `if` or another statement without braces. |
| `iteration-count` | The loop runs 0 times or more than 10 times. |
| `loop-variable-assigned` | The body assigns the `for` variable, passes it by `ref`, `out` or `in`, takes its address, or calls an extension that takes it by reference. |
| `non-local-control-flow` | A `break` or `continue` in the body targets the loop, or the body has a `goto` or a label. |
| `preprocessor-region` | The loop header has a directive. |
| `unsupported-construct` | The body has a construct that can't be copied and checked: a query expression, an anonymous type or a preprocessor directive. Also `&` and `Unsafe.SkipInit`. |
| `method-identity-observable` | The loop runs more than once, and the body makes a delegate of a lambda that captures no variable of the iteration, or of a local function in the body. A lambda passed to LINQ to Objects is accepted. |

## Command

```shell
riktig-cs unroll-loop --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

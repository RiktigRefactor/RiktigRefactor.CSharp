# Unroll Loop

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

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

Each copy of a `foreach` body is a block that declares the iteration variable afresh, because each iteration has its own variable, so a lambda in one copy captures that copy's variable.
It does not simplify code that the known values make constant; an `if (i == 1)` stays as it is.

A `for` variable is one variable that all iterations share, so a `for` is written as one block that declares it once:

**Before**:

```csharp
for (int i = 0; i < 3; i++) { Log(i); }
```

**After**:

```csharp
{
    int i = 0;
    { Log(i); }
    i = 1;
    { Log(i); }
    i = 2;
    { Log(i); }
}
```

When a lambda or local function in the body uses `i`, the block ends with an assignment of the value the loop ended with, because that is what the lambda sees after the loop.
The variable is declared in the same scope as in the loop, so the block also keeps it out of the code after the loop.

## What it unrolls

- `foreach (var x in new[] { ... })` and `new T[] { ... }`, with 1 to 10 literal elements of the array's element type, where the loop variable has that type, and not `await foreach`.
- `for (int i = A; i < B; i++)` where `A` and `B` are int literals, also with `<=`, `>`, `>=`, `i--`, `++i`, `i += K`, `i -= K` and `var i`, running 1 to 10 times.

A comment in the loop header is deleted with it.
Comments in the body are repeated in each copy.
After unrolling, it checks that the result compiles and that every name in each copy binds as before.

## Refusals

| Code | When |
| --- | --- |
| `no-symbol` | The cursor is not on the header of a `for` or `foreach`. |
| `unsupported-loop` | The loop is not one of the shapes above: elements that are not literals, a list or a variable instead of an array creation, `await foreach`, a loop variable of another type than the elements, other `for` shapes, or a labeled loop. Also a `foreach` that is the body of an `if` or another statement without braces, which could hold only the first copy. |
| `iteration-count` | The loop runs 0 times or more than 10 times; a loop that never runs is refused rather than deleted. |
| `loop-variable-assigned` | The body assigns the `for` variable or passes it by `ref`, `out` or `in`, so the next value depends on the body. Taking its address, and an extension that takes its receiver by reference, count too. |
| `non-local-control-flow` | A `break` or `continue` in the body targets the loop. A `break` of a nested loop or `switch` is fine. |
| `preprocessor-region` | The loop header has a directive. |
| `unsupported-construct` | The body has a construct that can't be copied and checked: a query expression, an anonymous type, a label, a `goto` or a preprocessor directive. Also `&` and `Unsafe.SkipInit`, with which an iteration can read what an earlier one left in a variable. |
| `method-identity-observable` | The loop runs more than once, and the body makes a delegate of a lambda that captures no variable of the iteration, or of a local function in the body. The delegates of all iterations are equal, and those of the copies would not be. LINQ to Objects never compares them, so a lambda passed to it is accepted. |
| `would-introduce-errors` | The result doesn't compile, or a name in a copy would bind differently. |
| `caller-info` | A `[CallerArgumentExpression]` value would change, because an argument in the body spans lines, whose indentation changes. Pass `--allow-caller-info-changes` to unroll anyway. |

## Command

Unroll the loop whose header is at line 12, column 9:

```shell
riktig-cs unroll-loop --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

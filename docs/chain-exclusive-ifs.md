# Chain Exclusive Ifs

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Chain Exclusive Ifs turns an `if` and the `if` right after it into one `if`/`else if` chain, when at most one of their conditions can be true.

## Before

```csharp
if (points == 0)
{
    result = "Love";
}
if (points == 1)
{
    result = "Fifteen";
}
```

## After

```csharp
if (points == 0)
{
    result = "Love";
}
else if (points == 1)
{
    result = "Fifteen";
}
```

Only `else` is added.
Each statement may already have `else if` clauses; to chain three statements, run it twice with the cursor on the same `if`.

## Input

The cursor is on the first `if`, in its keyword or header.
The next statement in the same block or `switch` section is an `if`, and neither has an `else`.
Every condition compares the same variable with a constant by `==`, on either side:

- The variable is a local variable or parameter of the function that directly contains the statements.
  Its type is `bool`, `char`, an integer type other than `nint` and `nuint`, an enumeration, the nullable form of one of these, or `string`.
- A constant is a literal, a number with a sign, or a member of an enumeration.
  The constants of the two statements have different values.

Nothing may change the variable while the first statement runs, so only these uses of it are accepted anywhere in the function:

- Reading its value, also in a lambda, local function, query or expression tree.
- Outside the first statement, lambdas, local functions and queries, assigning it, and passing it as `out` to a call that can't keep the reference.

For a field or property, first [extract a variable](extract-variable.md).

One risk remains, a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#expression-trees-rewritten-into-assignments): code in the first body that rewrites an expression tree over the variable into an assignment, such as with `Expression.Assign`, and runs it.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Reason |
| --- | --- |
| `unsupported-if` | The next statement is not an `if`, one of them has an `else`, or the last body of the first has no braces. |
| `unsupported-condition` | A condition is not a comparison as above, or two of them compare different variables or in different types, such as `u == -1` and `u == 1` for a `uint`. |
| `not-exclusive` | Both statements test the same value, so both bodies can run. |
| `not-local-variable` | The variable is a `ref`, `out` or `in` parameter, a `ref` local, a primary constructor parameter, or a variable of an enclosing function. |
| `variable-may-change` | The variable is used in another way: assigned in the first statement, a lambda or a query; `ref`, `in` or `&`; a user-defined operator or conversion with an `in` parameter; returned by reference; declared by a positional pattern whose `Deconstruct` can keep a reference; or the receiver of an extension that takes a reference, called by a pattern, deconstruction or `foreach`. |
| `preprocessor-region` | A directive is between the statements, an `#if` is inside one, code that this configuration leaves out mentions the variable, a statement or the code around it differs in another configuration, or a constant is a member of an enumeration in the workspace and the project, or one it references, has an `#if` that depends on a symbol such as `DEBUG`. |

`--allow-caller-info-changes` has nothing to allow.

## Command

```shell
riktig-cs chain-exclusive-ifs --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

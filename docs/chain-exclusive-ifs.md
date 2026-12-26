# Chain Exclusive Ifs

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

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

Each statement may already have `else if` clauses.
To chain three statements, run it twice with the cursor on the same `if`.
Only `else` is added: the bodies, and comments and blank lines between the statements, stay as they are.

## Input

The cursor is on the first `if`, in its keyword or header.
The next statement in the same block or `switch` section is an `if`, and neither has an `else`.
Every condition is `variable == constant` or `constant == variable`, with the same variable:

- The variable is a local variable or parameter of the function that directly contains the statements.
  Its type is `bool`, `char`, an integer type other than `nint` and `nuint`, an enumeration, the nullable form of one of these, or `string`.
- A constant is a literal, a number with a sign, or a member of an enumeration.
  The constants of the two statements have different values.

Nothing may change the variable while the first statement runs, so only these uses of it are accepted anywhere in the function:

- Reading its value, also in a lambda, local function or query, whether that becomes a delegate or an expression tree, such as `db.Users.Where(u => u.Id == id)`.
- Outside the first statement and outside lambdas, local functions and query expressions, assigning it, and passing it as `out` to a call that can't keep the reference.

For conditions on a field or property, first [extract a variable](extract-variable.md).

One risk remains, a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#expression-trees-rewritten-into-assignments): code that takes an expression tree over the variable apart, rewrites it into an assignment, such as with `Expression.Assign`, and runs that in the first body changes the variable.

## What is refused

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on the first `if` of a statement. |
| `unsupported-if` | The next statement is not an `if`, one of them has an `else`, or the last body of the first has no braces. |
| `unsupported-condition` | A condition is not a comparison as above, or two of them compare different variables or in different types, such as `u == -1` and `u == 1` for a `uint`. |
| `not-exclusive` | Both statements test the same value, so both bodies can run. |
| `not-local-variable` | The variable is a `ref`, `out` or `in` parameter, a `ref` local, a primary constructor parameter, or a variable of an enclosing function. |
| `variable-may-change` | The variable is used in another way, such as an assignment in the first statement, or in a lambda or a query; `ref`, `in` or `&`; a user-defined operator or conversion with an `in` parameter; a reference that a lambda or local function returns; a positional pattern that declares it when `Deconstruct` can keep a reference to it; a pattern, deconstruction or `foreach` that calls an extension whose receiver is a reference. |
| `preprocessor-region` | A directive is between the statements, an `#if` is inside one, code that this configuration leaves out mentions the variable, a statement or the code around it differs in another configuration, such as by an `else` after it, or the project has an `#if` that depends on a symbol such as `DEBUG` and a constant is a member of an enumeration it declares. |
| `conditional-source-file` | The project may compile other files in another configuration. |
| `input-has-errors` | A project that matters to the file does not compile, or its packages are not restored; see [the command line](command-line.md#a-workspace-that-compiles). |
| `generated-code` | The file is generated, and would be overwritten. |
| `would-introduce-errors` | The changed code does not compile. |
| `binding-would-change` | After the change, a name, operator or conversion would mean something else. |

No call moves or changes its text, so `--allow-caller-info-changes` has nothing to allow.

## Command

Preview the change with the cursor on the first `if` at line 12, column 9:

```shell
riktig-cs chain-exclusive-ifs --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

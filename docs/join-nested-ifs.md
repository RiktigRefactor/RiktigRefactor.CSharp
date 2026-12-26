# Join Nested Ifs

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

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

A condition gets parentheses when it is an `||`, `??`, `?:`, an assignment or a query expression.
An `&&` does not, so its operands and those of the other condition become one chain.
The inner body stays as it is, one level less deep; lines that begin inside a string or a comment keep their indentation.
A comment after the inner header goes with the joined header, and one inside a condition, or next to it in the parentheses, stays.
Other comments between the two headers, and those after the inner `if`, are dropped, with the warning `comment-lost`.

## Input

The cursor is on the outer `if`, in its keyword or header.
It may be the `if` of an `else if`, when no `else` follows.

## What is refused

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on an `if`. |
| `unsupported-if` | The body is not only another `if`, that `if` has a label, or one of them has an `else`. |
| `unsupported-condition` | A condition or an operand of its `&&` is not a plain `bool` (a user-defined operator, a conversion, `dynamic`), or is a constant. |
| `variable-scope` | The inner condition declares a variable (`out var x`, `is T x`) whose name the block around the outer `if` also uses. After joining, the variable is in scope in that whole block. |
| `captured-variable` | A lambda, local function or query captures such a variable. |
| `ref-or-pointer-across-boundary` | A `ref` local or a pointer may refer to such a variable. |
| `preprocessor-region` | A directive is inside the outer `if`, code that this configuration leaves out mentions a variable whose scope changes, or the statement or the code around it differs in another configuration, such as by an `else` after it or a loop around it. |
| `caller-info` | A `[CallerArgumentExpression]` value would change, because un-indenting changes the text of an argument that spans lines. |
| `conditional-source-file` | The project may compile other files in another configuration. |
| `input-has-errors` | A project that matters to the file does not compile, or its packages are not restored; see [the command line](command-line.md#a-workspace-that-compiles). |
| `generated-code` | The file is generated, and would be overwritten. |
| `would-introduce-errors` | The changed code does not compile. |
| `binding-would-change` | After the change, a name, operator or conversion would mean something else. |

`caller-info` is allowed with `--allow-caller-info-changes`, which makes the change and warns at each affected call.

## Command

Preview the change with the cursor on the outer `if` at line 12, column 9:

```shell
riktig-cs join-nested-ifs --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

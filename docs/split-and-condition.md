# Split And-Condition

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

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

`a && b && c` becomes `if (a)` with `if (b && c)` inside it.
Parentheses keep a group of operands together: `(a && b) && c` splits before `c`.
Parentheses around the whole condition are dropped.

The outer `if` always gets braces, on the header's line if the body has its opening brace there, and otherwise on lines of their own.
The body stays as it is, one level deeper.
Lines that begin inside a string or a comment keep their indentation, and an operand that spans lines keeps its text.
A comment after the header goes with the inner header, and one inside an operand stays with the operand.
Other comments in the condition are dropped, with the warning `comment-lost`.

## Input

The cursor is on the `if`, in its keyword or header.
It may be the `if` of an `else if`, when no `else` follows.

## What is refused

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on an `if`. |
| `unsupported-if` | The `if` has an `else`, which both `if` statements would need. |
| `unsupported-condition` | The condition is not an `&&`, or an `&&` or an operand is not a plain `bool` (a user-defined operator, a conversion, `dynamic`), or an operand is a constant. |
| `variable-scope` | An operand after the first declares a variable (`out var x`, `is T x`) whose name the block around the `if` also uses. After the split, the variable is only in scope in the outer body. |
| `captured-variable` | A lambda, local function or query captures such a variable. |
| `ref-or-pointer-across-boundary` | A `ref` local or a pointer may refer to such a variable. |
| `preprocessor-region` | A directive is inside the `if`, code that this configuration leaves out mentions a variable whose scope changes, or the statement or the code around it differs in another configuration, such as by an `else` after it or a loop around it. |
| `caller-info` | A `[CallerArgumentExpression]` value would change, because indenting changes the text of an argument that spans lines. |
| `conditional-source-file` | The project may compile other files in another configuration. |
| `input-has-errors` | A project that matters to the file does not compile, or its packages are not restored; see [the command line](command-line.md#a-workspace-that-compiles). |
| `generated-code` | The file is generated, and would be overwritten. |
| `would-introduce-errors` | The changed code does not compile. |
| `binding-would-change` | After the change, a name, operator or conversion would mean something else. |

`caller-info` is allowed with `--allow-caller-info-changes`, which makes the change and warns at each affected call.

## Command

Preview the change with the cursor on the `if` at line 12, column 9:

```shell
riktig-cs split-and-condition --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

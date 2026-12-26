# Simplify Constant Condition

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Simplify Constant Condition replaces an `if` whose condition literals alone decide with the branch that runs.
It is the step after [Unroll Loop](unroll-loop.md), which leaves an `if (i == 1)` in each copy, and [Inline Variable](inline-variable.md), which makes it `if (1 == 1)`.
It follows the specification's [Simplify Constant Condition](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/refactorings/simplify-constant-condition.md).

## Before

```csharp
if (1 == 1)
{
    points = Player1Points;
}
else
{
    result += "-";
    points = Player2Points;
}
```

## After

```csharp
points = Player1Points;
```

## What it does

- When the condition is true, the body takes the place of the `if`, and every `else` goes away.
- When it is false, the `else` takes its place: a block or statement, or the `else if`, which becomes the `if`.
  Without an `else`, the statement goes away.
- On an `else if` that is true, its body becomes the `else`, and the clauses after it go away.
  One that is false goes away alone.

The braces of the branch go away where several statements can stand, unless the branch declares a variable, a local function or a label, whose scope would grow.
A branch without braces that declares a variable, such as with `out var x`, gets them.
As the body of a loop or of another `if`, a block stays, and `{ }` takes the place of nothing.
Lines that begin inside a string or a comment keep their indentation.
Comments in the condition and in the code that goes away are lost, with the warning `comment-lost`.

## Input

The cursor is on the `if`, in its keyword or header.
It may be the `if` of an `else if`.

The condition has only `true`, `false`, comparisons (`==`, `!=`, `<`, `<=`, `>`, `>=`) of two literals, `!`, `&&`, `||` and parentheses.
A literal is a number, with or without a sign, a string, a character, `true`, `false` or `null`.
The compiler finds the value, as it does in the build.
A constant with a name is refused, because its value can depend on the configuration.

## What is refused

Code that never runs can still matter by being there.

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on an `if`. |
| `unsupported-condition` | Something else than literals has a part in the condition, even when it can't change the value. |
| `unsupported-construct` | The code that never runs has the only `yield` of an iterator, a `return` that gives a lambda or the program its return type, or the only `field` of a property. |
| `captured-variable` | A type has a field for a parameter of its primary constructor only because of the code that never runs; a struct is compared by its fields. |
| `method-identity-observable` | The code that never runs captures a variable or `this`, which decides which object a delegate belongs to, so delegates would compare otherwise. |
| `unsupported-if` | The `if` is the only top-level statement, and nothing would be left. |
| `binding-would-change` | After the change, a name, operator or conversion would mean something else, such as a call with a lambda that fits another overload without the code that never runs. |
| `preprocessor-region` | A directive is inside the `if`, or the statement or the code around it differs in another configuration, such as by an `else` after it. |
| `caller-info` | A `[CallerArgumentExpression]` value would change, because removing braces changes the text of an argument that spans lines. |
| `conditional-source-file` | The project may compile other files in another configuration. |
| `input-has-errors` | A project that matters to the file does not compile, or its packages are not restored; see [the command line](command-line.md#a-workspace-that-compiles). |
| `generated-code` | The file is generated, and would be overwritten. |

`caller-info` is allowed with `--allow-caller-info-changes`, which makes the change and warns at each affected call.

## Command

Preview the change with the cursor on the `if` at line 12, column 9:

```shell
riktig-cs simplify-constant-condition --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

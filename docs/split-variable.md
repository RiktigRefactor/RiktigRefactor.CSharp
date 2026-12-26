# Split Variable

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Split Variable gives one assignment of a local variable, and the reads that only that assignment reaches, a new variable.
Each part of a variable that is assigned more than once can then be read, renamed or inlined on its own.
It follows the specification's [Split Variable](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/refactorings/split-variable.md).

## Before

```csharp
var player = 1;
if (player == 1)
    points += Player1Points;
player = 2;
if (player == 1)
    points += Player1Points;
```

## After, with the new name `second`

```csharp
var player = 1;
if (player == 1)
    points += Player1Points;
var second = 2;
if (second == 1)
    points += Player1Points;
```

Each variable is now assigned once, so [Inline Variable](inline-variable.md) can inline both, and [Simplify Constant Condition](simplify-constant-condition.md) can then remove the `if` statements.

## What it does

The assignment becomes a declaration with the type that the old variable is declared with.
It is `var` where the old one is, and `var` means the same type for the value.
Otherwise the type is written out, because a value of another type could choose another overload.
The value itself still reads the old variable, as does everything that another assignment reaches.

Which reads the assignment reaches comes from the compiler's control flow graph.
An assignment in a loop is accepted when no later round reads its value.

## Input

The cursor is on the variable in an assignment statement `name = value;`, which is directly in a block, a `switch` section or the top-level statements.
The variable is declared in a statement of the same function, or is one of its value parameters.

## What is refused

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on the variable of an assignment statement. A declaration already is a variable of its own. |
| `invalid-identifier` | The new name is not a valid identifier, or is a word with a meaning. |
| `not-local-variable` | The variable is a field, a `ref`, `out` or `in` parameter, a `ref` local, a parameter of a primary constructor, a variable of an enclosing function, or one that a pattern, an `out` argument or a loop declares. |
| `unsupported-place` | The assignment is the body of an `if` or a loop, or has a label, where no variable can be declared. |
| `value-may-reach-other-uses` | A read can get the value of the assignment or another one, such as after a branch, in the next round of a loop, or in a `catch` or `finally`, or because the next assignment is in an argument that the compiler can leave out, as that of a `[Conditional]` method. Or a member of a struct is called on the variable while its arguments assign it, as in `x.CompareTo(x = 5)`. Or it gets the value outside the block of the assignment. |
| `variable-may-change` | Before its next assignment, the variable may change in another way: `+=`, `++`, `??=`, a deconstruction, a `ref`, `out` or `in` argument, or a member of a struct that may change it. |
| `captured-variable` | A lambda, local function or query uses the variable, and can run at any time. |
| `ref-or-pointer-across-boundary` | A reference or a pointer to the variable may last. |
| `name-spelled-by-code` | `nameof`, a `[CallerArgumentExpression]` parameter, or a member of an anonymous type or a tuple gets the name of the variable. |
| `type-not-nameable` | The type can't be written, such as an anonymous type for which `var` would mean something else. |
| `binding-would-change` | The new name would hide another one, or a name, operator or conversion would mean something else. Also when the code reads an element of a tuple or a member of an anonymous type by a name that the value declares. |
| `would-introduce-errors` | The result would not compile, such as when the block uses the new name already. |
| `preprocessor-region` | Another configuration may have other code in the member. |
| `conditional-source-file` | The project may compile other files in another configuration. |
| `input-has-errors` | A project that matters to the file does not compile, or its packages are not restored; see [the command line](command-line.md#a-workspace-that-compiles). |
| `generated-code` | The file is generated, and would be overwritten. |

`--allow-caller-info-changes` makes no difference here: a call that would get another text is refused.

## Command

Preview splitting the assignment at line 12, column 9:

```shell
riktig-cs split-variable --workspace App.sln --file src/Foo.cs --at 12:9 --new-name second --experimental
```

See [the command line](command-line.md) for the options every command accepts.

# Split Variable

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Split Variable gives one assignment of a local variable, and the reads that only that assignment reaches, a new variable, so that each part can be read, renamed or inlined on its own.
It follows the specification's [Split Variable](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/refactorings/split-variable.md).

## Before

```csharp
var player = 1;
Print(player);
player = 2;
Print(player);
```

## After, with the new name `second`

```csharp
var player = 1;
Print(player);
var second = 2;
Print(second);
```

The assignment becomes a declaration with the type that the old variable is declared with: `var` where the old one is and `var` means the same type for the value, and otherwise written out, because a value of another type could choose another overload.
The value itself still reads the old variable, as does everything that another assignment reaches, by the compiler's control flow graph.
An assignment in a loop is accepted when no later round reads its value.

The cursor is on the variable in an assignment statement `name = value;`, which is directly in a block, a `switch` section or the top-level statements.
The variable is declared in a statement of the same function, or is one of its value parameters.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on the variable of an assignment statement. A declaration already is a variable of its own. |
| `invalid-identifier` | The new name is not a valid identifier, or is a word with a meaning. |
| `not-local-variable` | The variable is a field, a `ref`, `out` or `in` parameter, a `ref` local, a parameter of a primary constructor, a variable of an enclosing function, or one that a pattern, an `out` argument or a loop declares. |
| `unsupported-place` | The assignment is the body of an `if` or a loop, or has a label, where no variable can be declared. |
| `value-may-reach-other-uses` | A read can get the value of the assignment or another one: after a branch, in the next round of a loop, in a `catch` or `finally`, or because the next assignment is in an argument that the compiler can leave out, as that of a `[Conditional]` method. Or a member of a struct is called on the variable while its arguments assign it, as in `x.CompareTo(x = 5)`. Or a read gets the value outside the block of the assignment. |
| `variable-may-change` | Before its next assignment, the variable may change in another way: `+=`, `++`, `??=`, a deconstruction, a `ref`, `out` or `in` argument, or a member of a struct that may change it. |
| `captured-variable` | A lambda, local function or query uses the variable, and can run at any time. |
| `ref-or-pointer-across-boundary` | A reference or a pointer to the variable may last. |
| `name-spelled-by-code` | `nameof`, a `[CallerArgumentExpression]` parameter, or a member of an anonymous type or a tuple gets the name of the variable. |
| `type-not-nameable` | The type can't be written, such as an anonymous type for which `var` would mean something else. |
| `binding-would-change` | Also when the code reads an element of a tuple or a member of an anonymous type by a name that the value declares. |
| `preprocessor-region` | Another configuration may have other code in the member. |

`--allow-caller-info-changes` makes no difference here: a call that would get another text is refused.

## Command

```shell
riktig-cs split-variable --workspace App.sln --file src/Foo.cs --at 12:9 --new-name second --experimental
```

# Inline Variable

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Inline Variable replaces every use of a local variable with the value it was initialized with, and deletes the declaration.
The cursor can be on the declaration or on any use.

## Before

```csharp
var sum = a + b;
var doubled = sum * 2;
```

## After

```csharp
var doubled = (a + b) * 2;
```

The value is parenthesized when the position of the use needs it.
The variable must be declared by a plain declaration with an initializer, alone on its line, and never be assigned again.
The initializer must have a type of its own that is the variable's type, so no conversion or target typing is involved, and the variable must not be a struct.

Two kinds of initializer are accepted:

- A stable one: a literal, a signed literal, a constant, `this` of a class, `typeof`, `default`, or a read of a local or parameter that nothing writes after the declaration, or at all when a use is in a lambda or local function.
  An `in` parameter is not stable, because it refers to a variable of the caller that other code can change, and neither is a parameter of a primary constructor, which every member can change.
  Each use gets a copy, however many there are.
- Any other initializer, such as a call or arithmetic, when there is exactly one use, in the statement right after the declaration, which may be the first one of a plain block, and moving the evaluation there can't be observed.
  The rules are those of Extract Variable: it is evaluated exactly once, not after `&&`, `||`, `??` or `?:`, not in a lambda, a loop condition or an `else if` (the collection of a `foreach`, the value of a `switch` and the object of a `lock` or `using` are fine), and everything evaluated before it in that statement is independent of it, as [Extract Variable](extract-variable.md) defines it.

After inlining, it checks that the result compiles, that every name binds as before, and that the compiler makes the same choices for everything without a name.

## Refusals

| Code | Refused when |
| --- | --- |
| `no-symbol` | The cursor is not on a local variable or a use of one, or the variable is never used. |
| `not-assigned-once` | The declaration is not plain or has no initializer, or the variable is assigned, incremented or passed by reference. Also when it is the receiver of an extension that takes it as `ref`. |
| `target-typed-expression` | The initializer is converted to the variable's type, has no type of its own, or the variable is a struct, or of a type parameter that may be one. |
| `value-not-stable` | The initializer is not stable and there are several uses, or the single use is not in the next statement, or is in a statement inside that one, such as the body of an `if` or a loop, where it could run after other code, never, or several times. Also when the initializer reads a field or another variable that may change, and the use passes the variable itself, such as to an `in` parameter. |
| `evaluation-order` | Something that is not independent of the initializer would be evaluated, converted or made into text before it, or the use is in a lambda, or in a short-circuit or conditional position, such as after `??=`. Also when the initializer is not stable and the use is in an interpolated string that becomes a handler of its own type, or after a hole that is made into text first. |
| `conditional-call` | The initializer is not stable, and its use is an argument of a call of a `[Conditional]` method, or of a partial method without a body, which can be left out with its arguments, so the initializer would not run where it did. |
| `expression-tree-or-query` | A use is inside an expression tree or a query. |
| `unsupported-layout` | The declaration shares its line with other code, or has a directive. |
| `unsupported-construct` | The initializer has a construct that can't be copied and checked, or the variable is named in `nameof`. |
| `binding-would-change` | A name in the copied initializer would bind to something else at a use. Also when the initializer is a constant and the compiler would convert it differently than the variable, such as `0` to an enum, or join it with another constant string into one object, or when a use is in a `dynamic` operation. |
| `preprocessor-region` | The project, or a project it uses, has an `#if` or `#elif` that depends on a symbol another configuration may define differently, such as `DEBUG`, and that changes a declaration, or is in the member that changes, so the initializer could have another type there, and convert differently where it is inlined. |
| `would-introduce-errors` | The result would not compile. |
| `caller-info` | A use is an argument whose text a `[CallerArgumentExpression]` parameter receives, which would change; `--allow-caller-info-changes` allows it with a warning. |
| `method-identity-observable` | A lambda or local function captures the variable, and nothing else of its block, so without it, delegates that are made at different times would be equal. A lambda passed to LINQ to Objects, which never compares it, is accepted. |

## Command

Preview inlining the variable at line 12, column 13:

```shell
riktig-cs inline-variable --workspace App.sln --file src/Foo.cs --at 12:13 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

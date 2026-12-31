# Inline Variable

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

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

The variable must be declared by a plain declaration with an initializer, alone on its line, and never be assigned again.
The initializer must have a type of its own that is the variable's type, and the variable must not be a struct.

Two kinds of initializer are accepted:

- A stable one: a literal, a signed literal, a constant, `this` of a class, `typeof`, `default`, or a read of a local or parameter that nothing writes after the declaration, or at all when a use is in a lambda or local function.
  An `in` parameter and a parameter of a primary constructor are not stable, because other code can change them.
  Each use gets a copy, however many there are.
- Any other initializer, when there is exactly one use, in the statement right after the declaration, which may be the first one of a plain block, and moving the evaluation there can't be observed, by the rules of [Extract Variable](extract-variable.md): it is evaluated exactly once there, and everything evaluated before it in that statement is independent of it.

## Refusals

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Refused when |
| --- | --- |
| `no-symbol` | The cursor is not on a local variable or a use of one, or the variable is never used. |
| `not-assigned-once` | The declaration is not plain or has no initializer, or the variable is assigned, incremented or passed by reference, also as the receiver of an extension that takes it as `ref`. |
| `target-typed-expression` | The initializer is converted to the variable's type, has no type of its own, or the variable is a struct, or of a type parameter that may be one. |
| `value-not-stable` | The initializer is not stable and there are several uses, or the single use is not in the next statement, or is in a statement inside that one, such as the body of an `if` or a loop, where it could run after other code, never, or several times. Also when the initializer reads a field or another variable that may change, and the use passes the variable itself, such as to an `in` parameter. |
| `evaluation-order` | Something that is not independent of the initializer would be evaluated, converted or made into text before it, or the use is in a lambda, a loop condition, an `else if`, or a short-circuit or conditional position (such as `&&`, `??`, `?:` or `??=`). Also when the initializer is not stable and the use is in an interpolated string that becomes a handler of its own type, or after a hole that is made into text first. |
| `conditional-call` | The initializer is not stable, and its use is an argument of a call of a `[Conditional]` method, or of a partial method without a body, which can be left out with its arguments. |
| `expression-tree-or-query` | A use is inside an expression tree or a query. |
| `unsupported-layout` | The declaration shares its line with other code, or has a directive. |
| `unsupported-construct` | The initializer has a construct that can't be copied and checked, or the variable is named in `nameof`. |
| `binding-would-change` | Also when the initializer is a constant and the compiler would convert it differently than the variable, such as `0` to an enum, or join it with another constant string into one object, or when a use is in a `dynamic` operation. |
| `preprocessor-region` | The project, or a project it uses, has an `#if` or `#elif` that depends on a symbol another configuration may define differently, such as `DEBUG`, and that changes a declaration, or is in the member that changes, so the initializer could have another type there. |
| `method-identity-observable` | A lambda or local function captures the variable, and nothing else of its block, so without it, delegates that are made at different times would be equal. A lambda passed to LINQ to Objects, which never compares it, is accepted. |

## Command

```shell
riktig-cs inline-variable --workspace App.sln --file src/Foo.cs --at 12:13 --experimental
```

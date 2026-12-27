# Introduce Parameter

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Introduce Parameter turns an expression in a method's body into a parameter, and passes the expression at every call, across the whole workspace.
It makes a hidden choice visible to the callers, such as a rate, or the clock that a test wants to replace.

## Before

With `1.25m` selected.

```csharp
static decimal Total(decimal price, int count) => price * count * 1.25m;

static decimal Bill(decimal price) => Total(price, 2);
```

## After

```csharp
static decimal Total(decimal price, int count, decimal tax) => price * count * tax;

static decimal Bill(decimal price) => Total(price, 2, 1.25m);
```

## Input

The selection is one expression in the body of a method or a local function; the parameter belongs to the innermost one around it.
One occurrence is replaced, and the others stay.

`--use-default-value` makes a literal the default value of the parameter (`decimal tax = 1.25m`), and leaves every call as it is.

## What it writes

- The parameter comes last, and so does its argument.
  Where the method has optional parameters or `params`, it comes before those, since every call passes it; a default value comes after them.
- In a call that names its arguments, the new one is named too.
- An expression that reads the method's parameters is written with the call's arguments in their place: with `price * count` selected, `Total(cost, 2)` becomes `Total(cost, 2, cost * 2)`.
- A number gets the type that it is converted to, so `price * 2` with a `decimal` price gives a `decimal`; everything else keeps its own type.
- When the selection is the value of the first statement of the body, and that declares a local with the new name, the parameter takes the place of the local.
  This is the inverse of [Replace Parameter with Value](replace-parameter-with-value.md).

## The expression

A **constant** can stand anywhere in the method, but not in a lambda, which would capture the parameter.

**Any other** expression must be what the method evaluates first in each call, once: in a statement directly in the body, with only declarations of constants before it.
It can be made of names, members, calls, object creations without initializer, elements of arrays, operators, conversions, `?:`, `??`, `?.` and tuples.

## What is refused

| Code | Reason |
| --- | --- |
| `invalid-selection` | The selection is not one expression, is written to, or has to be a constant, as in a pattern. |
| `unsupported-function` | The selection is not in a method or local function, or that is partial, extern or in an `extension` block. With `--use-default-value`, the method has a `params` parameter. |
| `evaluation-order` | The method does something before it evaluates the expression, or does not evaluate it once in every call; or a call passes an optional or `params` argument, which would be evaluated after it. |
| `unsupported-body` | The body is an expression (`=>`), and the selection is not a constant. |
| `unsupported-construct` | The expression has something that is not known to do the same in a caller, such as an interpolated string or a lambda; or it is not a constant, and a call is in another project. |
| `uses-local-declaration` | The expression names a local, a local function or a type parameter of the method. |
| `argument-not-repeatable` | The expression reads a parameter, and what a call passes for it can't be written twice: only a literal, or a variable of the same type that nothing else in the call changes. |
| `receiver-not-variable` | The expression uses the object of the method, and a call is on another object. |
| `receiver-may-be-null` | The expression runs code, and a call is on another object, which may be null. |
| `selection-is-variable`, `struct-this` | The expression uses a parameter or an object of a struct type, and the caller would use another copy. |
| `initialization-order` | The type of the method has a static constructor, which the call starts, and the expression is not a constant. |
| `arithmetic-context` | The expression or a call is in `checked` or `unchecked`, and the expression is not a constant. |
| `method-identity-observable` | The expression tells which method runs it, such as `MethodBase.GetCurrentMethod()`, or gets its name by caller information. |
| `captured-variable` | The expression is in a lambda. |
| `argument-not-literal` | With `--use-default-value`, the selection is not a literal. |
| `target-typed-expression` | The expression has no type of its own, such as `default`. |
| `dynamic-dispatch` | The method is virtual, abstract, an override, or implements an interface member. |
| `method-group-reference` | The method is used as a delegate. |
| `implicit-reference`, `string-names-symbol`, `dynamic-access-possible`, `unsupported-attribute-or-modifier` | Something other than its written calls may call the method. |
| `expression-tree-or-query` | A call is in an expression tree or a query. |
| `caller-info` | A call would pass other caller information, unless `--allow-caller-info-changes` is given. |
| `preprocessor-region` | Code that is conditionally compiled may use the method, or give the expression another type. |
| `binding-would-change` | A name would mean something else, such as at a call where a local has the name; or a call would choose another overload. |
| `name-collision`, `conflicting-declaration`, `inaccessible`, `would-introduce-errors` | The result does not compile. |
| `unsupported-layout` | Other code is on the line of the declaration that the parameter replaces. |

Constructors, operators and accessors are not supported.
Public methods can have callers outside the workspace, for which there is the warning `visible-outside-workspace`.

## Command

```shell
riktig-cs introduce-parameter --workspace App.sln --file src/Shop.cs --selection-pattern "count \* (1\.25m)" --new-name tax --experimental
```

See [the command line](command-line.md) for the options every command accepts.

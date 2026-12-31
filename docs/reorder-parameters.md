# Reorder Parameters

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Reorder Parameters (also called Change Signature) changes the order of a function's parameters, and updates every call in the workspace so that each argument still reaches the same parameter.

## Before

```csharp
static decimal Quote(string sku, decimal price, int qty) => price * qty;
var three = Quote(sku, price, 3);
var many = Quote(Sku(), Price(), Qty());
```

## After, with the order `sku, qty, price`

```csharp
static decimal Quote(string sku, int qty, decimal price) => price * qty;
var three = Quote(sku, 3, price);
var many = Quote(Sku(), price: Price(), qty: Qty());
```

Put the cursor on the function's name, or on a call of it, and name all its parameters in the new order; the receiver of an extension method is not listed, and stays first.
It works for methods, constructors and local functions, with `ref`, `out`, `in`, optional and `params` parameters.
Documentation comments that spell the types of the parameters, such as `<see cref="Quote(string, decimal, int)"/>`, change too, but `<param>` elements keep their order.
A comment next to a parameter or an argument moves with it.

## What happens to a call

Each call gets the first of these that applies:

1. The arguments change places, if the order in which they are evaluated can't matter.
1. The arguments keep their order, and those from the first one that moved on are named.
   This also happens when the call leaves out an optional parameter that now comes before a given one.
1. With `--allow-evaluation-order-changes`, the arguments change places anyway, with the warning `evaluation-order-changed`.
1. The refactoring is refused, and the refusal lists every call that prevents it.

Only a call that passes the elements of a `params` array one by one, or that has a `ref`, `out` or `in` parameter and an `await` or a `ref` assignment in its arguments, can need the option.

The order can't matter when, for each two arguments that change places, one of these holds:

- Neither has an effect: each is a constant, a variable, `this`, a field of `this`, or arithmetic on numbers that can't fail.
- One is a constant, `this` in a class, or a variable that nothing in the other can change.
  Anything can change a variable that a lambda captures and that is assigned after its declaration, or that something may have a reference to.
- One passes a local variable or a parameter by `ref` or `out`.

A user-defined conversion of an argument has an effect, and everything else, such as reading a property, may have an effect or throw.

## Checks after the change

It finds all calls of the function again, and checks that they are the same calls, that each passes the same code for each parameter in the same way, and that each leaves out the same parameters.
Binding alone does not show a wrong call: when two parameters have the same type, it still compiles.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | When |
| --- | --- |
| `no-symbol` | The cursor is not on a method, a constructor, a local function or a call of one. |
| `invalid-order` | A parameter is missing, unknown or named twice, the order does not change, a `params` parameter would not be last, or a required parameter would follow an optional one. |
| `unsupported-function` | The function is partial, extern, an operator, a primary constructor, in an `extension` block, or not in the source. |
| `dynamic-dispatch` | The method is virtual, abstract, an override, or implements an interface member. |
| `implicit-reference` | The compiler or the runtime may call the function without a written call (`Deconstruct`, an instance method `Add`, the constructor of an interpolated string handler), or a collection expression passes it arguments in `with(...)`. |
| `unsupported-attribute-or-modifier` | The function or a parameter has an attribute, declared in the workspace or acted on by the compiler, the runtime or the standard library, that is not known to be independent of the order. |
| `string-names-symbol` | An attribute names the method, so a library or the runtime may call it, or an `[UnsafeAccessor]` calls the constructor. Text for people, such as `[Description]`, does not count. |
| `method-group-reference` | The function is used as a value, such as a delegate. |
| `dynamic-access-possible` | A dynamically bound call, or creation of an object, may reach the function. |
| `call-does-not-bind` | A call can't be bound exactly. |
| `expression-tree-or-query` | A call is in an expression tree or a query expression. |
| `unsupported-construct` | An attribute uses the constructor, or the workspace has an interceptor. |
| `preprocessor-region` | The function, a call, or something with the function's name is in conditional code. |
| `evaluation-order` | The order of the arguments of a call may matter, and naming them can't keep it. |
| `generated-code` | Also when generated code calls the function. |
| `binding-would-change` | Also when the method would implement or override something else, or a file that several projects or target frameworks compile would change differently in each. |

## Limitations

The workspace is taken to be the whole program.
The warning `visible-outside-workspace` matters here: where parameters have the same type, an outside call still compiles, and passes the wrong values.
Reflection that calls the function, such as `MethodInfo.Invoke` or `Activator.CreateInstance`, is not found.
A call in conditional code that uses other types or `using` aliases in another configuration is not checked there, unless the function's name is in that code.

## Command

```shell
riktig-cs reorder-parameters --workspace App.sln --file src/Order.cs --at 12:16 --parameters sku qty price --experimental
```

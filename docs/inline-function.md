# Inline Function

[Experimental](command-line.md): needs `--experimental`.

Inline Function replaces a call of a static method with the method's body: its statements go before the call's statement, and the expression that it returns takes the call's place.

**Before**:

```csharp
static decimal Total(decimal price, int count)
{
    var sum = price * count;
    return sum - sum * 0.1m;
}

static decimal Pay(decimal price, int items)
{
    return Total(price, items);
}
```

**After**, in `Pay`:

```csharp
int count = items;
var sum = price * count;
return sum - sum * 0.1m;
```

Each argument is first assigned to a new local named after its parameter.
A variable of the caller that has the name and the type of the parameter it is passed for, such as `price` above, is used as it is, when nothing can change it while the body runs: the method does not assign the parameter, no other argument assigns the variable, and no lambda or reference reaches it.
The method definition stays, and only the call at the cursor is inlined, unless `inlineAll` is given.

## Options

- `newLocalNames` (`--new-local-name OLD=NEW`, repeatable): the name in the caller of a parameter or local of the method, for when the caller uses its own name already.
- `inlineAll` (`--inline-all`): inlines every call of the method, and deletes the method.
  The cursor may then be on the method's name in its declaration.
  Two calls in one block are refused with `name-collision`: inline them one at a time, with other names, and use `inlineAll` for the rest.
  It refuses when the method is used in another way than by calling it, when reflection, a `dynamic` operation or conditional code may look for it, and when it calls itself or implements a member of an interface.
  A project that is not loaded can compile the same file, as a linked one, and call an internal method too: load the solution that has every project.

## What it refuses

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Reason |
| --- | --- |
| `not-static-method` | The method is not an ordinary static, non-generic, non-async method that returns a value, or it is an extension method, extern, partial, has attributes or is not declared once in the workspace. |
| `unsupported-body` | The body does not end with `return expression;`, or has another `return`, a `yield`, an `await`, a `goto`, or a `using` declaration at its top level. |
| `not-ordinary-parameter` | A parameter is `ref`, `out`, `in`, `params`, `scoped`, optional or has attributes. |
| `call-does-not-bind` | The call does not pass every parameter explicitly as an ordinary argument. |
| `unsupported-construct` | The body has a local function, a query, a lambda that is not an argument of a LINQ to Objects method, or something that can't be copied and checked, such as a directive or a `dynamic` operation; it returns a `checked` expression or `nameof`; the method is in another project; or the call is in the method itself. |
| `captured-variable` | The body has a lambda, and the function around the call has a `goto`. |
| `name-spelled-by-code` | `nameof` in the body names a variable that `newLocalNames` renames. |
| `method-group-reference`, `dynamic-dispatch`, `dynamic-access-possible`, `string-names-symbol` | With `inlineAll`: something other than a call needs the method. |
| `method-identity-observable` | The body looks at the current method or the call stack, such as `MethodBase.GetCurrentMethod()`. |
| `target-typed-expression` | The expression is converted to the return type, or is not of the return type. |
| `expression-tree-or-query` | The call is inside an expression tree or a query. |
| `arithmetic-context` | The call is inside `checked` or `unchecked`. |
| `initialization-order` | The method's type has a static constructor, and the call, in another type, is what starts it. |
| `name-collision` | The caller already uses the name of a new local. |
| `binding-would-change` | Also when the compiler would convert a returned constant differently than the result of the call, or would choose another operator for it, or the call is in a `dynamic` operation and the method returns a constant. |
| `inaccessible` | The body uses a member the caller can't reach. |
| `evaluation-order` | The call is not always evaluated exactly once, or something that is not independent of it is evaluated before it in its statement, as [Extract Variable](extract-variable.md) defines it, also in an interpolated string. |
| `invalid-selection` | The call has no statement to put the locals before, such as in a field initializer or a loop condition. |
| `preprocessor-region` | As for [Inline Variable](inline-variable.md#refusals), for the type of the expression. |
| `caller-info` | Also for the calls in the returned expression, which get the name of the method and the text of its arguments. |
| `conditional-call` | The call is in an argument of a call of a `[Conditional]` method. Or the body calls a `[Conditional]` method, the caller is in another file, and one of them has a `#define`. |
| `struct-mutation-possible` | The method returns the value of a variable, such as a field, and the call is used in a way that would use or change the variable itself: a member of a struct that may change it, or an `in` parameter. |

A returned constant string in a concatenation of constants becomes the same object as an equal literal, which only `ReferenceEquals` can tell.

## Command

```shell
riktig-cs inline-function --workspace App.sln --file src/Foo.cs --at 12:19 --experimental
```

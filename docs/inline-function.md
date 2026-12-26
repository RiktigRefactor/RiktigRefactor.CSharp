# Inline Function

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Inline Function replaces a call of a static method with the method's body.

**Before**:

```csharp
static int Area(int width, int height)
{
    return width * height;
}

static int Room(int w, int h)
{
    return Area(w + 1, h) * 2;
}
```

**After**:

```csharp
static int Room(int w, int h)
{
    int width = w + 1;
    int height = h;
    return (width * height) * 2;
}
```

The body can have statements before its `return`, with loops, branches and jumps inside it; they go before the call's statement, with their comments:

**Before**:

```csharp
static decimal Total(decimal price, int count)
{
    var discount = count > 10 ? 0.1m : 0m;
    var sum = price * count;
    return sum - sum * discount;
}

static decimal Pay(decimal price, int items)
{
    return Total(price, items);
}
```

**After**, in `Pay`:

```csharp
int count = items;
var discount = count > 10 ? 0.1m : 0m;
var sum = price * count;
return sum - sum * discount;
```

Each argument is first assigned to a new local named after its parameter, with the parameter's declared type, in statements inserted just before the call's statement, in the order the arguments are written.
So every argument is still evaluated once, in the same order, even if the expression uses its parameter twice, in another order, or not at all.
A variable of the caller that has the name and the type of the parameter it is passed for, such as `price` above, is used as it is, when nothing can change it while the body runs: the method does not assign the parameter, no other argument assigns the variable, and no lambda or reference reaches it.
The returned expression is parenthesized only where precedence needs it.
When the call is a statement of its own, a returned expression that can't be one is discarded: `_ = count;`.
The method definition stays, and only the call at the cursor is inlined, unless `inlineAll` is given.

The result composes with other refactorings: Inline Variable removes locals you don't want, and Rename renames them.

## Options

- `newLocalNames` (`--new-local-name OLD=NEW`, repeatable): the name in the caller of a parameter or local of the method, for when the caller uses its own name already.
- `inlineAll` (`--inline-all`): inlines every call of the method, and deletes the method.
  The cursor may then be on the method's name in its declaration.
  Each call is checked like a single one, so two calls in one block are refused with `name-collision`: inline them one at a time, with other names, and use `inlineAll` for the rest.
  It refuses when the method is used in another way than by calling it, when reflection, a `dynamic` operation or conditional code may look for it, and when it calls itself or implements a member of an interface.
  Its comments that no copy keeps are reported with `comment-lost`, and a method that code outside the workspace can call with `visible-outside-workspace`.
  A string that equals the method's name gets `string-matches-old-name`, as reflection may use it.
  A project that is not loaded can compile the same file, as a linked one, and call an internal method too; the tool doesn't see that, so load the solution that has every project.

## What it refuses

It refuses when it can't prove that inlining keeps behavior.
After rewriting, it checks that the result compiles and that every name binds as before.

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on the name of a call of a method. |
| `not-static-method` | The method is not an ordinary static, non-generic, non-async method that returns a value, or it is an extension method, extern, partial, has attributes or is not declared once in the workspace. |
| `unsupported-body` | The body does not end with `return expression;`, or has another `return`, a `yield`, an `await`, a `goto`, or a `using` declaration at its top level, whose resource would be disposed when the caller's block ends. |
| `not-ordinary-parameter` | A parameter is `ref`, `out`, `in`, `params`, `scoped`, optional or has attributes. |
| `call-does-not-bind` | The call does not pass every parameter explicitly as an ordinary argument. |
| `unsupported-construct` | The body has a local function, a query, a lambda that is not an argument of a LINQ to Objects method, or something that can't be copied and checked, such as a directive or a `dynamic` operation; it returns a `checked` expression or `nameof`; the method is in another project; or the call is in the method itself. |
| `captured-variable` | The body has a lambda, and the function around the call has a `goto`, so a new variable that the lambda captures would not be made anew for each run. |
| `invalid-identifier`, `no-such-parameter` | A name in `newLocalNames` is not an identifier, or is not that of a parameter or local of the method. |
| `name-spelled-by-code` | `nameof` in the body names a variable that `newLocalNames` renames. |
| `method-group-reference`, `dynamic-dispatch`, `dynamic-access-possible`, `string-names-symbol` | With `inlineAll`: the method can't be deleted, since something other than a call needs it. |
| `method-identity-observable` | The body looks at the current method or the call stack, such as `MethodBase.GetCurrentMethod()`. |
| `target-typed-expression` | The expression is converted to the return type, or is not of the return type, so it would mean something else at the call. |
| `expression-tree-or-query` | The call is inside an expression tree or a query. |
| `arithmetic-context` | The call is inside `checked` or `unchecked`, which would cover the inlined body. |
| `initialization-order` | The method's type has a static constructor, and the call, in another type, is what starts it. |
| `name-collision` | The caller already uses the name of a new local. |
| `binding-would-change` | A name in the body, or in the caller after a new variable, would bind to something else at the call. Also when the compiler would convert a returned constant differently than the result of the call, or would choose another operator for it, or the call is in a `dynamic` operation and the method returns a constant. |
| `inaccessible` | The body uses a member the caller can't reach. |
| `evaluation-order` | The call is not always evaluated exactly once (after `&&`, ` | | ` or `??`, in a conditional branch, in an initializer), or something that is not independent of it is evaluated before it in its statement, as [Extract Variable](extract-variable.md) defines it. Also when the call is in an interpolated string that becomes a handler of its own type, or after a hole that is made into text first. |
| `invalid-selection` | The call has no statement to put the locals before, such as in a field initializer or a loop condition. |
| `preprocessor-region` | The project, or a project it uses, has an `#if` or `#elif` that depends on a symbol another configuration may define differently, such as `DEBUG`, and that changes a declaration, or is in the member that changes, so the expression could have another type there, which the method's return type converted. |
| `would-introduce-errors` | The result would not compile. |
| `caller-info` | The result would change caller information, unless `--allow-caller-info-changes` is given. This includes the calls in the returned expression, which get the name of the method and the text of its arguments. |
| `conditional-call` | The call is in an argument of a call of a `[Conditional]` method, which a configuration without its symbol leaves out with its arguments, so the arguments of the call would run where they did not. Or the body calls a `[Conditional]` method, and the caller is in another file, and one of them has a `#define`. |
| `struct-mutation-possible` | The method returns the value of a variable, such as a field, and the call is used in a way that would use or change the variable itself: a member of a struct that may change it, or an `in` parameter. |

A method that returns a constant string, called in a concatenation of constants, is one that the compiler joins after inlining, so the result is the same object as an equal literal.
Only a comparison of references, such as `ReferenceEquals`, can tell.

## Command

Preview inlining the call whose name starts at line 12, column 19:

```shell
riktig-cs inline-function --workspace App.sln --file src/Foo.cs --at 12:19 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

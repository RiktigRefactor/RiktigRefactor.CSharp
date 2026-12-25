# Inline Function

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Inline Function replaces one call of a static method with the expression the method returns.

```csharp
// Before
static int Area(int width, int height)
{
    return width * height;
}

static int Room(int w, int h)
{
    return Area(w + 1, h) * 2;
}

// After
static int Room(int w, int h)
{
    int width = w + 1;
    int height = h;
    return (width * height) * 2;
}
```

Each argument is first assigned to a new local named after its parameter, with the parameter's declared type, in statements inserted just before the call's statement, in the order the arguments are written.
So every argument is still evaluated once, in the same order, even if the expression uses its parameter twice, in another order, or not at all.
The returned expression is parenthesized only where precedence needs it.
The method definition stays, and only the call at the cursor is inlined.

The result composes with other refactorings: Inline Variable removes locals you don't want, and Rename renames them.

## What it refuses

It refuses when it can't prove that inlining keeps behavior.
After rewriting, it checks that the result compiles and that every name binds as before.

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on the name of a call of a method. |
| `not-static-method` | The method is not an ordinary static, non-generic, non-async method that returns a value, or it is an extension method, extern, partial, has attributes or is not declared once in the workspace. |
| `unsupported-body` | The body is not just `return expression;` or an expression body. |
| `not-ordinary-parameter` | A parameter is `ref`, `out`, `in`, `params`, `scoped`, optional or has attributes. |
| `call-does-not-bind` | The call does not pass every parameter explicitly as an ordinary argument. |
| `unsupported-construct` | The expression has a lambda, local function, query, `checked` expression or `nameof`, or the method is in another project. |
| `method-identity-observable` | The expression looks at the current method or the call stack, such as `MethodBase.GetCurrentMethod()`. |
| `target-typed-expression` | The expression is converted to the return type, or is not of the return type, so it would mean something else at the call. |
| `expression-tree-or-query` | The call is inside an expression tree or a query. |
| `arithmetic-context` | The call is inside `checked` or `unchecked`, which would cover the inlined body. |
| `initialization-order` | The method's type has a static constructor, and the call, in another type, is what starts it. |
| `name-collision` | The caller already uses the name of a new local. |
| `binding-would-change` | A name in the expression would bind to something else at the call. Also when the compiler would convert a returned constant differently than the result of the call, or would choose another operator for it, or the call is in a `dynamic` operation and the method returns a constant. |
| `inaccessible` | The expression uses a member the caller can't reach. |
| `evaluation-order` | The call is not always evaluated exactly once (after `&&`, ` | | ` or `??`, in a conditional branch, in an initializer), or something that is not independent of it is evaluated before it in its statement, as [Extract Variable](extract-variable.md) defines it. Also when the call is in an interpolated string that becomes a handler of its own type, or after a hole that is made into text first. |
| `invalid-selection` | The call has no statement to put the locals before, such as in a field initializer or a loop condition. |
| `preprocessor-region` | The project, or a project it uses, has an `#if` or `#elif` that depends on a symbol another configuration may define differently, such as `DEBUG`, and that changes a declaration, or is in the member that changes, so the expression could have another type there, which the method's return type converted. |
| `would-introduce-errors` | The result would not compile. |
| `caller-info` | The result would change caller information, unless `--allow-caller-info-changes` is given. This includes the calls in the returned expression, which get the name of the method and the text of its arguments. |
| `conditional-call` | The call is in an argument of a call of a `[Conditional]` method, which a configuration without its symbol leaves out with its arguments, so the arguments of the call would run where they did not. |
| `struct-mutation-possible` | The method returns the value of a variable, such as a field, and the call is used in a way that would use or change the variable itself: a member of a struct that may change it, or an `in` parameter. |

## Command

Preview inlining the call whose name starts at line 12, column 19:

```shell
riktig-cs inline-function --workspace App.sln --file src/Foo.cs --at 12:19 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

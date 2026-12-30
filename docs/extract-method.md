# Extract Method

Extract Method moves a selected expression, or whole statements of one block or `switch` section, into a new private method, and calls it where the selection was.
It can also move the one statement that is the body of an `if`, `else`, loop, `using` or `lock` without braces.
The method is declared right after the member that holds the selection.

**Before**:

```csharp
public decimal Total(decimal price, int qty)
{
    var total = price * qty;
    return total;
}
```

**After**:

```csharp
public decimal Total(decimal price, int qty)
{
    var total = Subtotal(price, qty);
    return total;
}

private static decimal Subtotal(decimal price, int qty) => price * qty;
```

It is [Extract Non-capturing Lambda / IIFE](extract-iife.md) with a name and a new home, and shares its analysis.
Variables from outside become parameters, in the order the selection first uses them.
Variables the statements assign and the code after them reads, or declare and the code after them uses, are returned in a tuple and assigned at the call.
It never uses `ref` or `out` parameters.
Statements may contain the `return` of the function around them when no path goes on after them, wherever they are, as in [Extract Non-capturing Lambda / IIFE](extract-iife.md): the method returns what that function returns, and the call is written `return Subtotal(price, qty);`, or `Send(order); return;` where the function returns no value.
So a branch of a long method can become a method of its own:

**Before**:

```csharp
if (first >= 4 || second >= 4)
{
    var lead = first - second;
    if (lead >= 2)
    {
        return "Win";
    }

    return "Advantage";
}

return $"{first}-{second}";
```

**After**:

```csharp
if (first >= 4 || second >= 4)
{
    return Endgame(first, second);
}

return $"{first}-{second}";
```

A nullable reference that is not null where the method returns it, such as a `var` local or an expression of `var` locals, is returned as not nullable, so the code after the call still knows it is not null and gets no warning.
A compiler warning that the change still adds, such as for a nullable value type that is not null, changes nothing the program does, so it is no reason to refuse, even where the project treats warnings as errors.

## The method

- It is `private static`, or a `private` instance method when the selection uses `this`, `base` or an instance member.
  An instance method runs on the same `this`, so nothing is copied, and `base` means the same.
- In a struct, a selection in an instance member always becomes an instance method, which is `readonly` when the member is.
- In a class with a static constructor, a selection directly in an instance member, not in a lambda or local function, becomes an instance method, whose call does not start the static constructor or wait for it.
- Type parameters of the method and local functions around the selection that it mentions, or that are in the type it returns, are declared again, with their constraints, and the call names them.
  A selection with a lambda, a local function or a method group gets all of them, because the compiler keeps one delegate for each set of type arguments.
  A lambda in a generic local function is the exception: the compiler makes a new delegate for it each time, so it is refused.
- It is `unsafe` when a member, a local function or a statement around the selection is.
- Its name is the one you give with `--new-name`.

## What is refused

Everything that Extract Non-capturing Lambda / IIFE refuses is refused with the same code, except `base`, `this` of a struct, and a variable named `@this`.
In a `switch` section, that includes a variable that the selection declares and a lambda or local function in it captures, when a `goto case`, a `goto default` or a `goto` to a label before the selection in the same `switch` can run the selection again, sharing the variable between the runs.
Extract Method also refuses:

| Code | Refused when |
| --- | --- |
| `input-has-errors` | A project that matters to the file does not compile, or its packages are not restored; see [the command line](command-line.md#a-workspace-that-compiles). |
| `unsupported-place` | The selection is not in the body of a method, constructor, accessor, operator or local function of a class, struct or record, or in a lambda in one: it is in a field or property initializer, a constructor initializer, a default parameter value, top-level statements, an interface, an extension block or a finalizer. |
| `invalid-identifier` | The name is not an identifier, has a character that the compiler ignores, or is a keyword, a contextual keyword or another word that means something to the compiler, such as `nameof` or `var`. A word that is only the target of an attribute, such as `method` in `[method: Obsolete]`, is accepted. |
| `implicit-reference` | The compiler, the runtime or the standard library may look for a method with the name, such as `Main`, `Dispose`, `GetEnumerator` or `ShouldSerialize…`. |
| `name-collision` | The name is written anywhere in the type, in any of its parts and nested types, or it already means something where the method would be: a member of a base type, an interface or an enclosing type, a type, a namespace, an alias or an imported member. So the method never overloads or hides anything. |
| `preprocessor-region` | Code that is conditionally compiled out mentions the name, or a `#pragma`, `#nullable` or `#line` directive is between the selection and the end of its member. Also when the project, or a project it uses, has an `#if` or `#elif` that depends on a symbol another configuration may define differently, such as `DEBUG`, and not only on the target framework and platform or on a symbol its file defines, and that changes a declaration, not only the body of a member: the code it compiles there can give the selection's code other types or members, and only the loaded configuration can be checked. |
| `contains-await` | The selection awaits in a way that an async method would change; see [Selections that await](#selections-that-await). |
| `binding-would-change` | The selection uses a variable whose type comes from the parameters of a lambda that does not write their types, and the lambda is in an argument of a call, object creation, indexer or collection initializer that has another candidate with as many parameters, in an operand of a user-defined operator, or in a collection expression or a call or indexer after `?.`; only the one that receives the lambda counts, and those around another lambda that holds it. The new method's parameter could make the lambda fit another overload, which the compiler could then choose. Also when the lambda around the selection is in such a place and the call would let it fit a delegate that returns nothing: the selection is its whole expression body and not a call, assignment, increment, `await` or object creation, or is statements whose end can't be reached. Extract Non-capturing Lambda / IIFE refuses these too. |
| `struct-this` | The method would be an instance method of a struct, and the selection is in a constructor, where `this` is not yet assigned, in a lambda or local function, which can't use `this`, or in an `init` accessor of a readonly struct. |
| `initialization-order` | The method would be static, the type has a static constructor, and the selection is in a lambda, a local function, or a static async method or iterator, which can run while the static constructor does; a call of a static method would wait for it. |
| `arithmetic-context` | The selection is inside `checked` or `unchecked`, which would not cover the new method. |
| `unsupported-attribute-or-modifier` | A method, accessor, property, local function or lambda around the selection has an attribute of .NET that is not known to leave the code in its body alone, or a modifier that is not, or the member, a type around it or the module has `[SkipLocalsInit]`. |
| `uses-local-declaration` | The selection uses a local function or a local constant declared outside it, names a local only in `nameof`, or uses `field`. |
| `assigns-readonly-member` | The selection assigns a `readonly` field, or a property with no setter or an `init` one, which only a constructor or an `init` accessor may do. |
| `unsupported-construct` | The selection needs type parameters that one method can't declare, such as two with the same name, or one that `allows ref struct`. Also a whole `checked` or `unchecked` statement or expression, which the shared analysis can't compare. |
| `string-names-symbol` | An `[UnsafeAccessor]` method names the new name, by its attribute or by its own name, or a string constant anywhere in the workspace, generated code included, equals it, whether a literal, a `nameof` or constant strings joined together, so the runtime or reflection could find the new method. |
| `conditional-call` | A call of a `[Conditional]` method in the selection may change a variable from outside through its arguments, or one outside the selection uses a variable that the selection assigns. Where such a call is left out, data-flow analysis sees nothing its arguments do, and another configuration may compile it, so the method might not return the variable. |
| `method-identity-observable` | The compiler would keep a delegate differently in the new method: a static method group that depends on a type parameter of a method, when the member converts the same method elsewhere; a lambda in a generic method, when the member has another lambda or local function outside the selection; or a lambda in a generic local function, or in a function nested in one, which makes a new delegate each time it runs there, while the new method would keep one. Also a lambda or local function that uses only `this`, when the selection has it or a lambda that captures a parameter or an outermost local of the member: the object that holds such variables also holds `this`, and is the `Target` of its delegates, which is `this` where no such variable is captured. It is accepted when that stays the same. |
| `caller-info` | A call in the selection would receive another `[CallerMemberName]`, because it moves into the new method. This includes the calls the compiler makes with no call in the code: `Dispose` at the end of `using`, `foreach` or a spread element, and the constructor and `Add` of a collection expression. |

With `--allow-caller-info-changes`, a `caller-info` refusal becomes a success that warns at each affected call.

After extracting, it checks that the result compiles, that every name binds as before, that the compiler makes the same choices for everything without a name, that the new method is the private method that was planned, and that the new call is the only thing that refers to it.
Each refusal has a code, listed in [refusal-codes.md](../refusal-codes.md).
See [hazards](hazards.md) for why each known way to change behavior is ruled out.

## What it does not do

- It does not find other copies of the selected code.
- A name that reflection computes at run time, or from constants with no literal that is part of the name, is not checked: if it equals the new name, reflection that found no method with that name will find the new one.

## Selections that await

A selection with `await` becomes an async method, whose call is awaited: `var order = await LoadOrder(id);`.
Where the code after an `await` runs, such as in the context of a user interface, stays the same: when every `await` of the selection has `ConfigureAwait(false)`, the call gets it too.
An async function also catches the exceptions of its code, and puts back the values that flow with the execution when it returns, so these are refused with `contains-await`:

- `ConfigureAwait(false)` on some of the `await`s only, or an `await` of something other than `Task`, `ValueTask`, `Task.Yield()`, or an `IAsyncEnumerable` or `IAsyncDisposable`, because where the code goes on is not known;
- a `try` around the selection with an exception filter (`when`), which would run after the `finally` clauses inside the selection instead of before them;
- a change of an `AsyncLocal`, the current culture, `Activity.Current`, a logging scope or a `TransactionScope`, unless no code of the function runs after the selection.
  Any use of such a value that is not plainly a read counts, in the selection and in all code of the workspace that it can run, also where the compiler makes the call, such as `Dispose` of a `using`, the enumerator of a `foreach`, or `ToString` of a hole in a string.
  When the workspace has such a change anywhere, a selection that runs code which can't be followed, such as a delegate or a `dynamic` operation, is refused too.

Two things are not found:

- A library can change such a value: `ActivitySource.StartActivity`, `ILogger.BeginScope`, `LogContext.PushProperty` and `new TransactionScope(…)` are known, but others are not, so check libraries for tracing, logging, transactions, tenants and users.
- A synchronization context that is not `SynchronizationContext.Current` while it runs its callbacks: the code after the call goes on in the context, though the selection had left it.
  The contexts of Windows Forms, WPF and the test frameworks are current there.

With a context that gives each callback a new copy of itself, as that of WPF does by default, the code after the call [can run one callback later](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#code-after-an-extracted-await-can-run-one-callback-later), which matters only to a program that depends on the order of queued callbacks.

In an instance member of a struct, a selection with `await` is refused with `struct-this`, because an async method works on a copy of `this`.

## Command

Preview an Extract Method of the text from line 12, column 19 up to (not including) column 30, naming the method `Subtotal`:

```shell
riktig-cs extract-method --workspace App.sln --file src/Foo.cs --from 12:19 --to 12:30 --new-name Subtotal
```

See [the command line](command-line.md) for the options every command accepts.

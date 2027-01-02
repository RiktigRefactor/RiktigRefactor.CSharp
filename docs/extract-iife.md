# Extract Non-capturing Lambda / IIFE

Extract Non-capturing Lambda / IIFE (also called extract static lambda) wraps a selected expression, or whole statements of one block, in an immediately-invoked `static` lambda.

## Before

```csharp
var total = price * qty;
```

## After

```csharp
var total = ((Func<decimal, int, decimal>)(static (price, qty) => price * qty))(price, qty);
```

Variables from outside become parameters, and `this` becomes a parameter named `@this`.
Variables the statements assign and the code after them reads, or declare and the code after them uses, are returned in a tuple and assigned at the call site.

A selection with a `return` of the function around it is accepted when only `return` or an exception leaves it and no path goes on after it, also in a branch, a loop or a `try` with more code after it.
A variable that the selection writes and that code could still see, such as a captured variable, a `ref` or `out` parameter, or in a `try` one that is read outside the selection, is then refused.

## What is refused

Besides what the [refusal codes](../refusal-codes.md) tell, it refuses:

- a local that the selection declares and whose address may be kept, as by `Unsafe.AsPointer`, a span over it, or a method that may use pointers and takes it by `ref` or `in`;
- a variable of a struct type from a compiled library; the libraries of .NET and of its compiler (`Microsoft.CodeAnalysis`) are trusted not to keep a pointer to it;
- a variable of a struct type from a project that uses such a library or has unsafe code, unless
  - the members of the struct, and of the structs in its fields, only copy `this` and its fields, as in `X + Y` or `Draw(X)`, or call members on them that do the same: `ref`, `in`, `foreach`, positional patterns, `unsafe` members, events, `#if`, and fields of an unconstrained type parameter are refused;
  - every use of the variable copies its value, unlike `ref`, `in` or a `foreach` over it;
- a variable whose type is a type parameter without a `class` constraint, or a struct such as `(T, int)`, when a member is called on it, as in `foreach`, `t.ToString()` or `t is { Count: 1 }`;
- `new P(1)` or `new P { X = 1 }` as the selection, when a variable of the struct type `P` would be refused, except where it is returned at once;
- a `using` declaration, unless the selection goes on to the end of its block or its `return` leaves the function;
- a local that `Unsafe.SkipInit` leaves without a value;
- a selection with a `return` in top-level statements, or in a function that returns a type without a name;
- a captured variable that never changes, when a lambda in the selection captures it, unless LINQ to Objects takes the lambda, or it is the only lambda in the selection, no code outside captures a variable, and no loop or function between them makes the selection run twice for one variable;
- a tuple literal that converts to a tuple type with other element types or names, also inside a nullable conversion;
- a selection in a lambda where overloads are chosen, when the change could make the lambda fit another one ([details](extract-method.md#what-is-refused)).

## Selections that await

A selection with `await` becomes an async lambda, whose call is awaited.
When every `await` of the selection has `ConfigureAwait(false)`, the call gets it too.
These are refused with `contains-await`:

- `ConfigureAwait(false)` on some of the `await`s only, or an `await` of something other than `Task`, `ValueTask`, `Task.Yield()`, or an `IAsyncEnumerable` or `IAsyncDisposable`;
- a `try` around the selection with an exception filter (`when`);
- a change of an `AsyncLocal`, the current culture, `Activity.Current`, a logging scope or a `TransactionScope`, unless no code of the function runs after the selection.
  Any use of such a value that is not plainly a read counts, in the selection and in all code of the workspace that it can run, also where the compiler makes the call, such as `Dispose` of a `using`, the enumerator of a `foreach`, or `ToString` of a hole in a string.
  When the workspace has such a change anywhere, a selection that runs code which can't be followed, such as a delegate or a `dynamic` operation, is refused too.

Two things are not found:

- A library can change such a value: `ActivitySource.StartActivity`, `ILogger.BeginScope`, `LogContext.PushProperty` and `new TransactionScope(…)` are known, but others are not, so check libraries for tracing, logging, transactions, tenants and users.
- A synchronization context that is not `SynchronizationContext.Current` while it runs its callbacks: the code after the call goes on in the context, though the selection had left it.
  The contexts of Windows Forms, WPF and the test frameworks are current there.

With a context that gives each callback a new copy of itself, as that of WPF does by default, the code after the call [can run one callback later](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#code-after-an-extracted-await-can-run-one-callback-later), which matters only to a program that depends on the order of queued callbacks.

## Command

```shell
riktig-cs extract-iife --workspace App.sln --file src/Foo.cs --from 12:19 --to 12:30
```

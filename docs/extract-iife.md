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
A nullable reference that is not null where the lambda returns it is returned as not nullable.

A selection with a `return` of the function around it is accepted when only `return` or an exception leaves it and no path goes on after it, also in a branch, a loop or a `try` with more code after it.
The lambda then returns what the function returns, or the value its task holds when it is async, and the call is returned; in a function that returns no value, a `return;` follows the call, unless the function ends there anyway, when a path may also reach the end of the selection.
No variable is returned; one that code could still see, such as a captured variable, a `ref` or `out` parameter, or in a `try` one that is read outside the selection, is refused.

## What is refused

It accepts only kinds of code that are known to mean the same in a lambda.
[Refusal codes](../refusal-codes.md) say what is refused, and [hazards](hazards.md) why each known way to change behavior is ruled out.
Less obvious are:

- a local that the selection declares and whose address may be kept, as by `Unsafe.AsPointer`, a span over it, or a method that may use pointers and takes it by `ref` or `in`: it would stop existing when the lambda returns;
- a variable of a struct type from a compiled library, or from a project that uses one, because a member of the struct may use pointers; the libraries of .NET and of its compiler (`Microsoft.CodeAnalysis`) are trusted not to keep one;
- a `using` declaration, unless the selection goes on to the end of its block or its `return` leaves the function;
- a local that `Unsafe.SkipInit` leaves without a value;
- a selection with a `return` in top-level statements, or in a function that returns a type without a name;
- a captured variable that never changes, when a lambda in the selection captures it, unless LINQ to Objects takes the lambda, or it is the only lambda in the selection, no code outside captures a variable, and no loop or function between them makes the selection run twice for one variable: the delegates could be told apart otherwise;
- a tuple literal that converts to a tuple type with other element types or names, also inside a nullable conversion, because it converts each element as soon as that is evaluated and takes the names of the type it converts to;
- a selection in a lambda where overloads are chosen, when the change could make the lambda fit another one ([details](extract-method.md#what-is-refused)).

A compiler warning that the change adds changes nothing the program does, so it is no reason to refuse, even where the project treats warnings as errors.

## Selections that await

A selection with `await` becomes an async lambda, whose call is awaited.
Where the code after an `await` runs stays the same: when every `await` of the selection has `ConfigureAwait(false)`, the call gets it too.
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

## Command

```shell
riktig-cs extract-iife --workspace App.sln --file src/Foo.cs --from 12:19 --to 12:30
```

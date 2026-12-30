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
A nullable reference that is not null where the lambda returns it, such as a `var` local, is returned as not nullable, so the code after the call still knows it is not null.
A selection with a `return` of the function around it is accepted wherever it is, also in a branch, a loop or a `try` with more code after it, when only `return` or an exception leaves it and no path goes on after it.
The lambda then returns what the function returns, or the value its task holds when it is async, and the call is returned: `return ((Func<int, int>)(static (value) => { … }))(value);`.
In a function that returns no value, a `return;` follows the call.
Where the function ends after the selection anyway, at the end of its body or of a branch of an `if` that ends it, no `return;` is needed, and a path may reach the end of the selection.
No variable is returned; one that code could still see, such as a captured variable, a `ref` or `out` parameter, or in a `try` one that is read outside the selection, is refused as anywhere else.

It accepts only kinds of code that are known to mean the same in a lambda, and refuses everything else, for example:

- code that assigns or changes a variable that something else can see before the lambda returns (captured variables that anything may assign after their declaration, `ref` variables, variables whose address is taken or that are passed by reference to code that may use pointers, or any assignment inside a `try` that is read outside the selection);
- a local that the selection declares and whose address may be kept, as by `Unsafe.AsPointer`, a span over it, or a method that may use pointers and takes it by `ref` or `in`: it would stop existing when the lambda returns;
- a variable of a struct type from a compiled library, or from a project that uses one, because a member of the struct may use pointers; the libraries of .NET and of its compiler (`Microsoft.CodeAnalysis`) are trusted not to keep one;
- a `using` declaration, unless the selection goes on to the end of its block or its `return` leaves the function, because its resource would be disposed at another time;
- a local that `Unsafe.SkipInit` leaves without a value, which keeps what was in its place before;
- `return` out of a selection that another path goes on after, and in top-level statements;
- a selection with a `return` in a function that returns a reference, a `ref struct`, a pointer or a type without a name, or of an async function whose type is not `void`, `Task` or `ValueTask`;
- `break` and other jumps out of the selection, `yield`, `base`, and `dynamic` operations;
- a variable that the selection declares and a lambda or local function in it captures, when a `goto` to a label before the selection in its block can run the selection again: that does not make a new variable, so the lambdas of both runs share one, while each call of the lambda would make its own;
- a captured variable that never changes, when a lambda in the selection captures it, unless LINQ to Objects takes the lambda, or it is the only lambda in the selection, no code outside captures a variable, and no loop or function between them makes the selection run twice for one variable: the delegates could be told apart otherwise;
- constant expressions, such as literals, because what they convert to and combine with depends on their being constants;
- a tuple literal that converts to a tuple type with other element types or names, also inside a nullable conversion, because it converts each element as soon as that is evaluated and takes the names of the type it converts to;
- a selection in a method that is partly inside `#if`, or in a project that has, or uses one that has, an `#if` that depends on a symbol another configuration may define differently, such as `DEBUG`, and that changes a declaration, not only the body of a member;
- a selection in a lambda that is an argument or operand where overloads are chosen, when the selection uses a parameter of the lambda that does not write its type, or when the call in its place would let the lambda fit a delegate that returns nothing;
- a selection whose `[Conditional]` calls may change a variable through their arguments, or that assigns a variable that a `[Conditional]` call outside it uses: where such a call is left out, data-flow analysis sees nothing its arguments do, and another configuration may compile it.

A compiler warning that the change adds, such as for a nullable value type the lambda returns, changes nothing the program does, so it is no reason to refuse, even where the project treats warnings as errors.

It also refuses, with `method-identity-observable`, a lambda or method group in a static constructor or static initializer, and a variable that the selection declares and a lambda captures while code outside the selection captures another: the compiler keeps their delegates, or the object that holds their variables, differently in the lambda.
Also a lambda in the selection that captures a parameter or an outermost local of the member, when nothing outside the selection does and another lambda or local function uses only `this`: the object that holds the variable also holds `this`, and is the `Target` of that one's delegates, which would become `this`.
A selection that uses `this` where another variable is named `@this` is refused with `this-not-rewritable`.
A lambda in the selection that uses `this` is refused with `captured-variable`, because it would capture the `@this` parameter, and its delegates would no longer be equal.

After extracting, it checks that the result compiles, that every name binds as before, and that the compiler makes the same choices for everything without a name.
Each refusal has a code, listed in [refusal-codes.md](../refusal-codes.md).
See [hazards](hazards.md) for why each known way to change behavior is ruled out.

## Selections that await

A selection with `await` becomes an async lambda, whose call is awaited: `var order = await ((Func<int, Task<Order>>)(static async (id) => …))(id);`.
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

## Command

Preview an Extract Non-capturing Lambda / IIFE of the text from line 12, column 19 up to (not including) column 30:

```shell
riktig-cs extract-iife --workspace App.sln --file src/Foo.cs --from 12:19 --to 12:30
```

See [the command line](command-line.md) for the options every command accepts.

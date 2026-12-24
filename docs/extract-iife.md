# Extract Non-capturing Lambda / IIFE

Extract Non-capturing Lambda / IIFE (also called extract static lambda) wraps a selected expression, or whole statements of one block, in an immediately-invoked `static` lambda.

```csharp
// Before
var total = price * qty;

// After
var total = ((Func<decimal, int, decimal>)(static (price, qty) => price * qty))(price, qty);
```

Variables from outside become parameters, and `this` becomes a parameter named `@this`.
Variables the statements assign and the code after them reads, or declare and the code after them uses, are returned in a tuple and assigned at the call site.
A nullable reference that is not null where the lambda returns it, such as a `var` local, is returned as not nullable, so the code after the call still knows it is not null.
A selection with a `return` of the function around it is accepted when it is the end of that function: a run of statements directly in the body of a method, accessor, operator, local function or lambda, up to its last statement, that only `return` or an exception leaves.
The lambda then returns what the function returns, or the value its task holds when it is async, and the call is returned: `return ((Func<int, int>)(static (value) => { … }))(value);`.
In a function that returns no value, the call is its last statement, without `return`.
Nothing runs after the call but the disposal of earlier `using` declarations, so no variable is returned; one that code could still see, such as a captured variable or a `ref` or `out` parameter, is refused as anywhere else.

It accepts only kinds of code that are known to mean the same in a lambda, and refuses everything else, for example:

- code that assigns or changes a variable that something else can see before the lambda returns (captured variables that anything may assign after their declaration, `ref` variables, variables whose address is taken or that are passed by reference to code that may use pointers, or any assignment inside a `try` that is read outside the selection);
- a local that the selection declares and whose address may be kept, as by `Unsafe.AsPointer`, a span over it, or a method that may use pointers and takes it by `ref` or `in`: it would stop existing when the lambda returns;
- a local that `Unsafe.SkipInit` leaves without a value, which keeps what was in its place before;
- `return` out of a selection that is not the end of the function, also when it is the end of a block nested in it, and in top-level statements;
- the end of a function that returns a reference, a `ref struct`, a pointer or a type without a name, or of an async function whose type is not `void`, `Task` or `ValueTask`;
- `break` and other jumps out of the selection, `await`, `yield`, `base`, and `dynamic` operations;
- a variable that the selection declares and a lambda or local function in it captures, when a `goto` to a label before the selection in its block can run the selection again: that does not make a new variable, so the lambdas of both runs share one, while each call of the lambda would make its own;
- a captured variable that never changes, when a lambda in the selection captures it, unless LINQ to Objects takes the lambda, or it is the only lambda in the selection, no code outside captures a variable, and no loop or function between them makes the selection run twice for one variable: the delegates could be told apart otherwise;
- constant expressions, such as literals, because what they convert to and combine with depends on their being constants;
- a tuple literal that converts to a tuple type with other element types or names, also inside a nullable conversion, because it converts each element as soon as that is evaluated and takes the names of the type it converts to;
- a selection in a method that is partly inside `#if`, or in a project that has, or uses one that has, an `#if` that depends on a symbol another configuration may define differently, such as `DEBUG`, and that changes a declaration, not only the body of a member;
- a selection in a lambda that is an argument or operand where overloads are chosen, when the selection uses a parameter of the lambda that does not write its type, or when the call in its place would let the lambda fit a delegate that returns nothing;
- a selection whose `[Conditional]` calls may change a variable through their arguments, or that assigns a variable that a `[Conditional]` call outside it uses: where such a call is left out, data-flow analysis sees nothing its arguments do, and another configuration may compile it.

A compiler warning that the change adds, such as for a nullable value type the lambda returns, changes nothing the program does, so it is no reason to refuse, even where the project treats warnings as errors.

It also refuses, with `method-identity-observable`, a lambda or method group in a static constructor or static initializer, and a variable that the selection declares and a lambda captures while code outside the selection captures another: the compiler keeps their delegates, or the object that holds their variables, differently in the lambda.
A selection that uses `this` where another variable is named `@this` is refused with `this-not-rewritable`.
A lambda in the selection that uses `this` is refused with `captured-variable`, because it would capture the `@this` parameter, and its delegates would no longer be equal.

After extracting, it checks that the result compiles, that every name binds as before, and that the compiler makes the same choices for everything without a name.
Each refusal has a code, listed in [refusal-codes.md](../refusal-codes.md).
See [hazards](hazards.md) for why each known way to change behavior is ruled out.

## Command

Preview an Extract Non-capturing Lambda / IIFE of the text from line 12, column 19 up to (not including) column 30:

```shell
riktig-cs extract-iife --workspace App.sln --file src/Foo.cs --from 12:19 --to 12:30
```

See [the command line](command-line.md) for the options every command accepts.

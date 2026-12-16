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
It accepts only kinds of code that are known to mean the same in a lambda, and refuses everything else, for example:

- code that assigns or changes a variable that something else can see before the lambda returns (captured variables, `ref` variables, variables whose address is taken or that are passed by reference to code that may use pointers, or any assignment inside a `try` that is read outside the selection);
- a local that the selection declares and whose address may be kept, as by `Unsafe.AsPointer`, a span over it, or a method that may use pointers and takes it by `ref` or `in`: it would stop existing when the lambda returns;
- `return`, `break` and other jumps out of the selection, `await`, `yield`, `base`, and `dynamic` operations;
- a variable that the selection declares and a lambda or local function in it captures, when a `goto` to a label before the selection in its block can run the selection again: that does not make a new variable, so the lambdas of both runs share one, while each call of the lambda would make its own;
- constant expressions, such as literals, because what they convert to and combine with depends on their being constants;
- a tuple literal that converts to a tuple type with other element types or names, also inside a nullable conversion, because it converts each element as soon as that is evaluated and takes the names of the type it converts to;
- a selection in a method that is partly inside `#if`, or in a project that has, or uses one that has, an `#if` anywhere that depends on a symbol another configuration may define differently, such as `DEBUG`;
- a selection in a lambda that is an argument or operand where overloads are chosen, when the selection uses a parameter of the lambda that does not write its type, or when the call in its place would let the lambda fit a delegate that returns nothing;
- a selection whose `[Conditional]` calls may change a variable through their arguments, or that assigns a variable that a `[Conditional]` call outside it uses: where such a call is left out, data-flow analysis sees nothing its arguments do, and another configuration may compile it.

A compiler warning that the change adds, such as for a nullable value type the lambda returns, changes nothing the program does, so it is no reason to refuse, even where the project treats warnings as errors.

It also refuses, with `method-identity-observable`, a lambda or method group in a static constructor or static initializer, and a variable that the selection declares and a lambda captures while code outside the selection captures another: the compiler keeps their delegates, or the object that holds their variables, differently in the lambda.
Delegates made by the same code still compare equal, so with `--allow-delegate-identity-changes` it extracts them, with a `delegate-identity-changed` warning at the selection.
A lambda in the selection that uses `this` is refused with `captured-variable` even with that option, because it would capture the `@this` parameter, and its delegates would no longer be equal.

After extracting, it checks that the result compiles, that every name binds as before, and that the compiler makes the same choices for everything without a name.
Each refusal has a code, listed in [refusal-codes.md](../refusal-codes.md).
See [hazards](hazards.md) for why each known way to change behavior is ruled out.

## Command

Preview an Extract Non-capturing Lambda / IIFE of the text from line 12, column 19 up to (not including) column 30:

```shell
riktig-cs extract-iife --workspace App.sln --file src/Foo.cs --from 12:19 --to 12:30
```

See [the command line](command-line.md) for the options every command accepts.

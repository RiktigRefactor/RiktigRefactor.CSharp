# Extract Object from Arguments

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Extract Object from Arguments (also called Introduce Parameter Object) groups some of a method's parameters into a new record, and passes the record instead.

```csharp
// Before
static decimal Quote(string sku, decimal price, int qty) => price * qty;
var total = Quote(Sku(), Price(), Qty());

// After
static decimal Quote(string sku, QuoteLine quoteLine) => quoteLine.Price * quoteLine.Qty;
var total = Quote(Sku(), new QuoteLine(Price(), Qty()));

public record QuoteLine(decimal Price, int Qty);
```

Put the cursor on the method's name, or on a call of it, and name the parameters to group and the new type.
The record is declared right after the method's containing type, in the same namespace.
Its members are the parameters' names, capitalized, in the order of the signature.
The new parameter takes the first grouped parameter's place and, unless you name it, is the type name in camel case.
Reads of a grouped parameter in the body become reads of the matching member.

Every call passes the same argument expressions in the same order, now inside `new QuoteLine(...)` where the first grouped argument was.
Arguments written with names keep them, and the names become the record's member names: `Quote("a", qty: 2, price: 5m)` becomes `Quote("a", new QuoteLine(Qty: 2, Price: 5m))`.
Because the argument text is kept as written, evaluation order is kept too.

It refuses when it can't prove that the change keeps behavior.
After rewriting, it checks that the result compiles and that every name binds as before.

## What is refused

| Code | When |
| --- | --- |
| `no-symbol` | The cursor is not on a method or a call of one. |
| `invalid-identifier` | The type name or the parameter name is not a plain identifier, or is a keyword. |
| `not-instance-method` | The method is partial, extern, an extension method, declared twice, or not in a class, struct or record. |
| `dynamic-dispatch` | The method is virtual, abstract, an override, or implements an interface member. |
| `implicit-reference` | The method is `Main`, or has a name the compiler looks up by pattern, such as `Add` or `GetEnumerator`. Also a name that a common framework looks up, such as `Configure` or `ShouldSerializeTotal` beside a property `Total`, and any method of a type that derives from one of a game engine. |
| `method-group-reference` | The method is used as a delegate or in `nameof`, so it is not an ordinary call. |
| `invalid-receiver` | A named parameter does not exist, is named twice, or no parameter is named. |
| `not-ordinary-parameter` | A grouped parameter is `ref`, `out`, `in`, `params`, `scoped`, optional, a `ref struct`, has attributes, or has a name that can't become a member name. |
| `non-contiguous-parameters` | The grouped parameters are not next to each other, or a call writes other arguments between them. |
| `call-does-not-bind` | A call does not pass every grouped parameter as an ordinary argument. |
| `parameter-assigned` | The body assigns a grouped parameter, or passes it by reference. |
| `struct-mutation-possible` | The body calls a member of a struct in a grouped parameter that may change it, and would change a copy of the record's property. Also when the project has unsafe code and a grouped parameter is passed by reference, such as to an `in` parameter, through which that code could change it. |
| `name-spelled-by-code` | The body uses `nameof` on a grouped parameter, or an anonymous object or tuple takes a member name from one. |
| `name-collision` | The type already exists, the new parameter clashes with a name in the body, or two members would have the same name. |
| `binding-would-change` | A call, such as `Show(null)`, would bind to a different overload afterwards. |
| `would-introduce-errors` | The result would not compile, such as a public record with a member of a less accessible type. |
| `caller-info` | A call would receive different caller information. |
| `dynamic-access-possible` | A dynamically bound call uses the name of the method. |
| `string-names-symbol` | Reflection is given the name of the method as a string, such as `GetMethod("Total")`, or an `[UnsafeAccessor]` names it. Also when a string constant equals the name of the new type, which reflection would then find. |
| `preprocessor-region` | Code that is conditionally compiled out mentions the method or the name of the new type. |
| `expression-tree-or-query` | A call is inside an expression tree or a query, whose shape would change. |
| `unsupported-attribute-or-modifier` | The method or a parameter has an attribute that may make something else call the method, such as one of a test framework, or depend on its parameters. |

## Limitations

Only ordinary methods are changed, not constructors, local functions or delegates.
Optional parameters and `ref` parameters can't be grouped.
A lambda or local function in the body that uses a grouped parameter reads the record's member instead, which gives the same value because the record is immutable and the parameter is never assigned.

## Command

Group `x` and `y` of the method at line 12, column 16 into a new record `Point`:

```shell
riktig-cs extract-object-from-arguments --workspace App.sln --file src/Foo.cs --at 12:16 --parameters x y --type-name Point --experimental
```

Add `--parameter-name` to name the new parameter, and `--allow-caller-info-changes` to accept changes to caller information.
See [the command line](command-line.md) for the options every command accepts.

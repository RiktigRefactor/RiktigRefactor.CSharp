# Extract Object from Arguments

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Extract Object from Arguments (also called Introduce Parameter Object) groups some of a method's parameters into a new record, and passes the record instead.

## Before

```csharp
static decimal Quote(string sku, decimal price, int qty) => price * qty;
var total = Quote(Sku(), Price(), Qty());
```

## After

```csharp
static decimal Quote(string sku, QuoteLine quoteLine) => quoteLine.Price * quoteLine.Qty;
var total = Quote(Sku(), new QuoteLine(Price(), Qty()));

public record QuoteLine(decimal Price, int Qty);
```

Put the cursor on the method's name, or on a call of it, and name the parameters to group and the new type.
The record is declared right after the method's containing type; its members are the parameters' names, capitalized, in the order of the signature.
The new parameter takes the first grouped parameter's place and, unless you name it, is the type name in camel case.

Every call passes the same argument expressions in the same order, so evaluation order is kept.
Named arguments keep their names, as the record's member names: `Quote("a", qty: 2, price: 5m)` becomes `Quote("a", new QuoteLine(Qty: 2, Price: 5m))`.
A lambda or local function in the body can use a grouped parameter, because the record is immutable and the parameter is never assigned.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | When |
| --- | --- |
| `not-instance-method` | The method is partial, extern, an extension method, declared twice, or not in a class, struct or record. Constructors, local functions and delegates are not changed. |
| `dynamic-dispatch` | The method is virtual, abstract, an override, or implements an interface member. |
| `method-group-reference` | The method is used as a delegate or in `nameof`. |
| `no-such-parameter` | A named parameter does not exist, is named twice, or no parameter is named. |
| `not-ordinary-parameter` | A grouped parameter is `ref`, `out`, `in`, `params`, `scoped`, optional, a `ref struct`, has attributes, or has a name that can't become a member name. |
| `non-contiguous-parameters` | The grouped parameters are not next to each other, or a call writes other arguments between them. |
| `call-does-not-bind` | A call does not pass every grouped parameter as an ordinary argument. |
| `parameter-assigned` | The body assigns a grouped parameter, or passes it by reference. |
| `struct-mutation-possible` | The body calls a member of a struct in a grouped parameter that may change it, and would change a copy of the record's property. Also when the project has unsafe code and a grouped parameter is passed by reference, such as to an `in` parameter, through which that code could change it. |
| `name-spelled-by-code` | The body uses `nameof` on a grouped parameter, or an anonymous object or tuple takes a member name from one. |
| `name-collision` | The type already exists, the new parameter clashes with a name in the body, or two members would have the same name. |
| `string-names-symbol` | Reflection or an `[UnsafeAccessor]` is given the name of the method, or a string constant equals the name of the new type, which reflection would then find. |
| `preprocessor-region` | Conditional code that is left out mentions the method or the name of the new type. |
| `expression-tree-or-query` | A call is inside an expression tree or a query. |
| `implicit-reference`, `dynamic-access-possible`, `unsupported-attribute-or-modifier` | Something other than its written calls may call the method, such as by the name `Main` or `Add`, a dynamically bound call or an attribute, or depend on its parameters. |

## Command

```shell
riktig-cs extract-object-from-arguments --workspace App.sln --file src/Foo.cs --at 12:16 --parameters x y --type-name Point --experimental
```

`--parameter-name` names the new parameter.

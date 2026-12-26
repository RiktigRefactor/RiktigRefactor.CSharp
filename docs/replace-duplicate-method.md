# Replace Duplicate Method with Call

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Replace Duplicate Method with Call takes two methods that are identical after binding, retargets every reference to the duplicate to the method to keep, and deletes the duplicate.

## Before

```csharp
static int Total(int price, int quantity) => price * quantity;
static int Subtotal(int unitPrice, int count) => unitPrice * count;
var t = Subtotal(5, 2);
```

## After

```csharp
static int Total(int price, int quantity) => price * quantity;
var t = Total(5, 2);
```

The methods must be both static (in any class, struct or record of the same project), or both instance methods of the same type.
They may differ only in whitespace, comments, accessibility, their own names, and the names of their parameters, type parameters and locals, renamed consistently.
Every other name must bind to the same declaration in both, so a body that reads `Rate` from a different type is not a duplicate.

A reference written through the duplicate's type, or unqualified, is qualified with the kept method's type when that differs.
A named argument keeps its name, so it must match the kept method's parameter in the same position.

It refuses when it can't prove that every reference keeps its behavior, including when:

- a body, or a reference, can tell which method it is in or calls (`nameof`, a cached delegate, delegates to both methods);
- a call would receive different caller information: a call in the duplicate's body whose `[CallerMemberName]`, `[CallerFilePath]` or `[CallerArgumentExpression]` value differs in the kept method's body, or a call whose argument text includes a retargeted reference; `--allow-caller-info-changes` makes the change anyway, with a `caller-info-changed` warning at each such call;
- the methods are in different types, or under different `using`s, and a body has code whose meaning depends on that: `dynamic`, a collection expression that calls `Add`, a spread, or `fixed`;
- calling the kept method instead would run a different type's static initialization;
- a method is `virtual`, `abstract`, an `override`, or implements an interface member.

With `--widen-accessibility`, the kept method is widened to the least accessibility that the retargeted references need, and reported as an `accessibility-widened` warning.
Without it, a change that needs wider accessibility is refused.
A duplicate that code outside the workspace could use is reported as a `visible-outside-workspace` warning.

## Command

Replace the method at line 12, column 23 with the identical one at line 5, column 23:

```shell
riktig-cs replace-duplicate-method --workspace App.sln --file src/Order.cs --at 12:23 --keep-file src/Pricing.cs --keep-at 5:23 --experimental
```

`--file` and `--at` name the duplicate, which is deleted; `--keep-file` (by default the same file) and `--keep-at` name the method to keep.
Each position can be on the method's declaration or on any reference to it.

See [the command line](command-line.md) for the options every command accepts.

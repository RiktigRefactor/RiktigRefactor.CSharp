# Replace Duplicate Method with Call

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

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
Every other name must bind to the same declaration in both.

A reference is qualified with the kept method's type when that differs.
A named argument keeps its name, so it must match the kept method's parameter in the same position.

[Refusal codes](../refusal-codes.md) say what is refused.
Caller information (`caller-info`) can change by a call in the duplicate's body, or a call whose argument text includes a retargeted reference.

With `--widen-accessibility`, the kept method is widened to the least accessibility that the retargeted references need, with an `accessibility-widened` warning; without it, such a change is refused.

## Command

Replace the method at line 12, column 23 with the identical one at line 5, column 23:

```shell
riktig-cs replace-duplicate-method --workspace App.sln --file src/Order.cs --at 12:23 --keep-file src/Pricing.cs --keep-at 5:23 --experimental
```

`--file` and `--at` name the duplicate, which is deleted; `--keep-file` (by default the same file) and `--keep-at` name the method to keep.
Each position can be on the method's declaration or on any reference to it.

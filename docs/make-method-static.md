# Make Method Static

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Make Method Static turns an instance method into a static method on the same type, with the receiver as a new first parameter, and rewrites every call.

## Before

```csharp
public decimal Total(int qty) => price * qty;
var t = order.Total(3);
```

## After

```csharp
public static decimal Total(Order order, int qty) => order.price * qty;
var t = Order.Total(order, 3);
```

A struct receiver is passed by `ref`, or by `in` when the method is `readonly` or the struct is a `readonly struct`.
[Refusal codes](../refusal-codes.md) say what is refused.

## Command

```shell
riktig-cs make-method-static --workspace App.sln --file src/Order.cs --at 5:20 --receiver-name self --experimental
```

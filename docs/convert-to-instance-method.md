# Convert Static Method to Instance Method

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

This is the inverse of [Make Method Static](make-method-static.md): a parameter of a class type becomes the receiver, the method moves into that class, and every call passes the argument as the receiver.

## Before

```csharp
public static class Pricing { public static decimal Total(Order order, int qty) => order.Price * qty; }
var t = Pricing.Total(order, 3);
```

## After

```csharp
public class Order { public decimal Total(int qty) => this.Price * qty; }
var t = order.Total(3);
```

[Refusal codes](../refusal-codes.md) say what is refused, such as a receiver that might be null or would be evaluated earlier.

## Command

```shell
riktig-cs convert-to-instance-method --workspace App.sln --file src/Pricing.cs --at 3:27 --receiver order --experimental
```

# RiktigRefactor.CSharp

**Safe refactoring, built for AI agents.**

[![Build and test](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/actions/workflows/build-and-test.yml/badge.svg)](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/actions/workflows/build-and-test.yml)
![Status: early development](https://img.shields.io/badge/status-early%20development-orange)

Seriously safe behavior-preserving refactorings for C#.
*Riktig* means "correct" in Swedish/Norwegian.
When the tool cannot prove a transformation is safe, it refuses with a clear reason instead of guessing.

This is the C# implementation of the [RiktigRefactor specification](https://github.com/RiktigRefactor/riktigrefactor.spec).

<!-- toc -->
## Contents

  * [What it can do](#what-it-can-do)
    * [Rename](#rename)
    * [Extract IIFE](#extract-iife)
    * [Make method static](#make-method-static)
    * [Move static member](#move-static-member)
    * [Convert static method to instance method](#convert-static-method-to-instance-method)
    * [Replace duplicate method with call](#replace-duplicate-method-with-call)
  * [Using it](#using-it)
  * [Building and testing](#building-and-testing)<!-- endToc -->

## What it can do

The tool has these refactorings:

### Rename

Rename renames a symbol and every reference to it across a whole solution or project.

#### Before

```csharp
class Order
{
    int qty;
    int Total() => qty * 2;
}
```

#### After

```csharp
class Order
{
    int quantity;
    int Total() => quantity * 2;
}
```

See more details in [docs/rename.md](docs/rename.md).

### Extract IIFE

Extract IIFE (also called extract static lambda) wraps a selected expression, or whole statements of one block, in an immediately-invoked `static` lambda.

#### Before

```csharp
var total = price * qty;
```

#### After

```csharp
var total = ((Func<decimal, int, decimal>)(static (price, qty) => price * qty))(price, qty);
```

See more details in [docs/extract-iife.md](docs/extract-iife.md).

### Make method static

Make method static turns an instance method into a static method on the same type, with the receiver as a new first parameter, and rewrites every call.

#### Before

```csharp
public decimal Total(int qty) => price * qty;
var t = order.Total(3);
```

#### After

```csharp
public static decimal Total(Order order, int qty) => order.price * qty;
var t = Order.Total(order, 3);
```

See more details in [docs/make-method-static.md](docs/make-method-static.md).

### Move static member

Move static member moves a static method (including an extension method), field, property, event or constant to another class, struct or record in the same project, and updates every reference.
With `--create-target`, a target that doesn't exist yet is created as a static class in a new file.

#### Before

```csharp
class Order { public static decimal Total(Order order, int qty) => order.Price * qty; }
var t = Order.Total(order, 3);
```

#### After

```csharp
class Pricing { public static decimal Total(Order order, int qty) => order.Price * qty; }
var t = Pricing.Total(order, 3);
```

See more details in [docs/move-static-member.md](docs/move-static-member.md).

### Convert static method to instance method

Convert static method to instance method is the inverse of Make method static: a parameter of a class type becomes the receiver, the method moves into that class, and every call passes the argument as the receiver.

#### Before

```csharp
public static class Pricing { public static decimal Total(Order order, int qty) => order.Price * qty; }
var t = Pricing.Total(order, 3);
```

#### After

```csharp
public class Order { public decimal Total(int qty) => this.Price * qty; }
var t = order.Total(3);
```

See more details in [docs/convert-to-instance-method.md](docs/convert-to-instance-method.md).

### Replace duplicate method with call

Replace duplicate method with call retargets every reference from a method to an identical one, and deletes the duplicate.

#### Before

```csharp
static int Total(int price, int quantity) => price * quantity;
static int Subtotal(int unitPrice, int count) => unitPrice * count;
var t = Subtotal(5, 2);
```

#### After

```csharp
static int Total(int price, int quantity) => price * quantity;
var t = Total(5, 2);
```

See more details in [docs/replace-duplicate-method.md](docs/replace-duplicate-method.md).

## Using it

The package is not published yet; run it from a clone:

```shell
dotnet run --project RiktigRefactor.CSharp.Tool -- rename --workspace App.sln --file src/Foo.cs --at 12:5 --new-name count
```

See [the command line](docs/command-line.md) for the options, exit codes and refusal codes.

## Building and testing

```shell
./build-and-test
```

For more information, see [CONTRIBUTING.md](CONTRIBUTING.md).

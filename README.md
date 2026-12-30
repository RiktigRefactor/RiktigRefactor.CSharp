# RiktigRefactor.CSharp

**Safe refactoring, built for AI agents.**

[![Build and test](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/actions/workflows/build-and-test.yml/badge.svg)](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/actions/workflows/build-and-test.yml)
![Status: early development](https://img.shields.io/badge/status-early%20development-orange)
[![npm](https://img.shields.io/npm/v/riktig-cs)](https://www.npmjs.com/package/riktig-cs)

*Riktig* means "correct" in Swedish/Norwegian.

RiktigRefactor is a family of refactoring tools that always preserve behavior, including in weird edge cases, in untested code, and in very large and complicated code.<!-- include: https://raw.githubusercontent.com/RiktigRefactor/.github/main/profile/about.include.md -->
The bar: select an arbitrary chunk in the middle of a 10,000-line method, extract a new method, and ship to production without worry.

When Riktig cannot prove a transformation is safe, it refuses with a clear reason instead of guessing.<!-- endInclude -->

This is the C# implementation of the [RiktigRefactor specification](https://github.com/RiktigRefactor/riktigrefactor.spec).

## Status

| Refactoring | Status |
| --- | :-: |
| [Rename](docs/rename.md) | ✅ |
| [Extract Non-capturing Lambda / IIFE](docs/extract-iife.md) | ✅ |
| [Make Method Static](docs/make-method-static.md) | 🟡 |
| [Move Static Member](docs/move-static-member.md) | ✅ |
| [Convert to Instance Method](docs/convert-to-instance-method.md) | 🟡 |
| [Extract Object from Arguments](docs/extract-object-from-arguments.md) (a record) | 🟡 |
| [Replace Duplicate Method](docs/replace-duplicate-method.md) | 🟡 |
| [Replace Parameter with Value](docs/replace-parameter-with-value.md) | 🟡 |
| [Introduce Parameter](docs/introduce-parameter.md) | 🟡 |
| [Remove Unused Returned Value](docs/remove-unused-returned-value.md) | 🟡 |
| [Reorder Parameters](docs/reorder-parameters.md) | 🟡 |
| [Return from Each Branch](docs/return-from-each-branch.md) | 🟡 |
| [Unroll Loop](docs/unroll-loop.md) | 🟡 |
| [Split Variable](docs/split-variable.md) | 🟡 |
| [Introduce Empty Conditional](docs/introduce-empty-conditional.md) | 🟡 |
| [Replace Condition with Known Value](docs/replace-condition-with-known-value.md) | 🟡 |
| [Simplify Constant Condition](docs/simplify-constant-condition.md) | 🟡 |
| [Extract Constant](docs/extract-constant.md) | 🟡 |
| [Extract Variable](docs/extract-variable.md) | 🟡 |
| [Extract Method](docs/extract-method.md) | ✅ |
| [Inline Function](docs/inline-function.md) (static methods with one `return`, at the end) | 🟡 |
| [Remove Dead Assignment](docs/remove-dead-assignment.md) | 🟡 |
| [Inline Variable](docs/inline-variable.md) | 🟡 |
| [Change Comment](docs/change-comment.md) | 🟡 |
| [Remove Comment](docs/change-comment.md) | 🟡 |
| [Remove Unused Using](docs/remove-unused-using.md) (Python: Remove Unused Import) | 🟡 |
| [Introduce Guard Clause](docs/introduce-guard-clause.md) | 🟡 |
| [Split And-Condition](docs/split-and-condition.md) | 🟡 |
| [Join Nested Ifs](docs/join-nested-ifs.md) | 🟡 |
| [Chain Exclusive Ifs](docs/chain-exclusive-ifs.md) | 🟡 |
| [Consolidate Duplicate Conditional Fragments](docs/consolidate-duplicate-conditional-fragments.md) | 🟡 |
| [Move Statement into Branches](docs/move-statement-into-branches.md) | 🟡 |
| Move to Module Level | N/A: C# has no module-level functions; Move Static Member moves between types. |
| Move to Module | N/A: C# has no modules; Move Static Member covers it. |
| Extract Generator | Not planned: C# has no `yield from`, so variables that the selection changes could not come back; use Extract Method on the code between the `yield` statements. |

✅ available · 🚧 in development · 🟡 experimental: may change behavior of your program, and needs `--experimental`

The latest adversarial pass over the ✅ refactorings, by Fable (189 tries, 97 accepted), found no change of behavior that is not documented (see [docs/hazards.md](docs/hazards.md#adversarial-passes)).

<!-- toc -->
## Contents

* [Install](#install)
  * [Which .NET SDK your project can use](#which-net-sdk-your-project-can-use)
* [What it can do](#what-it-can-do)
  * [Rename](#rename)
  * [Extract Non-capturing Lambda / IIFE](#extract-non-capturing-lambda--iife)
  * [Make Method Static](#make-method-static)
  * [Move Static Member](#move-static-member)
  * [Convert Static Method to Instance Method](#convert-static-method-to-instance-method)
  * [Replace Duplicate Method with Call](#replace-duplicate-method-with-call)
  * [Extract Object from Arguments](#extract-object-from-arguments)
  * [Replace Parameter with Value](#replace-parameter-with-value)
  * [Introduce Parameter](#introduce-parameter)
  * [Remove Unused Returned Value](#remove-unused-returned-value)
  * [Reorder Parameters](#reorder-parameters)
  * [Return from Each Branch](#return-from-each-branch)
  * [Unroll Loop](#unroll-loop)
  * [Split Variable](#split-variable)
  * [Introduce Empty Conditional](#introduce-empty-conditional)
  * [Replace Condition with Known Value](#replace-condition-with-known-value)
  * [Simplify Constant Condition](#simplify-constant-condition)
  * [Extract Constant](#extract-constant)
  * [Extract Variable](#extract-variable)
  * [Extract Method](#extract-method)
  * [Inline Function](#inline-function)
  * [Remove Dead Assignment](#remove-dead-assignment)
  * [Inline Variable](#inline-variable)
  * [Change Comment](#change-comment)
  * [Remove Comment](#remove-comment)
  * [Remove Unused Using](#remove-unused-using)
  * [Introduce Guard Clause](#introduce-guard-clause)
  * [Split And-Condition](#split-and-condition)
  * [Join Nested Ifs](#join-nested-ifs)
  * [Chain Exclusive Ifs](#chain-exclusive-ifs)
  * [Consolidate Duplicate Conditional Fragments](#consolidate-duplicate-conditional-fragments)
  * [Move Statement into Branches](#move-statement-into-branches)
* [Using it](#using-it)
  * [MCP server](#mcp-server)
* [Reporting issues](#reporting-issues)
* [Building and testing](#building-and-testing)<!-- endToc -->

## Install

It needs Node.js 22 or later, to install it, and the .NET SDK 11 or later, to run it.
Your project can use an [older SDK](#which-net-sdk-your-project-can-use).

```shell
npm install -g riktig-cs
riktig-cs install
```

`riktig-cs install` prints instructions for your AI agent to install a `riktig-cs` skill, so it knows to use the tool; give them to your agent.
The skill runs `riktig-cs skill`, which prints the instructions for AI agents (`SKILL.md`) that match the installed version.

To try the latest prerelease, run `npm install -g riktig-cs@next`.

When npm has a newer version, `riktig-cs` says so on stderr after it runs; it checks at most once a day.
Set `RIKTIG_NO_UPDATE_CHECK=1` to turn that off.

`riktig-cs` runs with `dotnet` on the `PATH`, or `RIKTIG_DOTNET` if it is set.

### Which .NET SDK your project can use

The .NET SDK 11 is only what `riktig-cs` itself runs on.
It loads your solution with the SDK that `dotnet build` would use there: the one that your `global.json` asks for, or else the newest one installed.
That can be the .NET SDK 8 or later, next to SDK 11 on the same machine; your `global.json` and target frameworks stay as they are.
When the SDK that `global.json` asks for is not installed, `riktig-cs` says which one is missing.
`riktig-cs doctor` shows the SDK that it loaded your solution with.

## What it can do

The tool has these refactorings:

### Rename

Rename renames a symbol and every reference to it across a whole solution or project.
It refuses when a `nameof` or caller information makes a string of the name that may be data, such as a JSON key, unless `--allow-name-text-changes` is given.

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

### Extract Non-capturing Lambda / IIFE

Extract Non-capturing Lambda / IIFE (also called extract static lambda) wraps a selected expression, or whole statements of one block, in an immediately-invoked `static` lambda.

#### Before

```csharp
var total = price * qty;
```

#### After

```csharp
var total = ((Func<decimal, int, decimal>)(static (price, qty) => price * qty))(price, qty);
```

See more details in [docs/extract-iife.md](docs/extract-iife.md).

### Make Method Static

Make Method Static turns an instance method into a static method on the same type, with the receiver as a new first parameter, and rewrites every call.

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

### Move Static Member

Move Static Member moves a static method (including an extension method), field, property, event or constant to another class, struct or record in the same project, and updates every reference.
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

### Convert Static Method to Instance Method

Convert Static Method to Instance Method is the inverse of Make Method Static: a parameter of a class type becomes the receiver, the method moves into that class, and every call passes the argument as the receiver.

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

### Replace Duplicate Method with Call

Replace Duplicate Method with Call retargets every reference from a method to an identical one, and deletes the duplicate.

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

### Extract Object from Arguments

Extract Object from Arguments (also called introduce parameter object) groups some of a method's parameters into a new public record declared after the method's type.
It replaces them with one parameter, rewrites reads in the body to members of it, and builds the record at every call from the same argument expressions in the same order.
It refuses when it can't prove that the change keeps behavior.

#### Before

```csharp
static decimal Quote(string sku, decimal price, int qty) => price * qty;
var total = Quote(Sku(), Price(), Qty());
```

#### After

```csharp
static decimal Quote(string sku, QuoteLine quoteLine) => quoteLine.Price * quoteLine.Qty;
var total = Quote(Sku(), new QuoteLine(Price(), Qty()));

public record QuoteLine(decimal Price, int Qty);
```

See more details in [docs/extract-object-from-arguments.md](docs/extract-object-from-arguments.md).

### Replace Parameter with Value

When every call of a method passes the same literal for a parameter, this moves the value into the method.
The parameter becomes a local with the same type and name, which is the first statement of the body, and every call drops the argument, across the whole workspace.
Public methods can have callers outside the workspace, which the tool can't see.

#### Before

```csharp
static string RunningScore(Game game, string result) { result += "-"; return result; }
var score = RunningScore(game, "");
```

#### After

```csharp
static string RunningScore(Game game) { string result = ""; result += "-"; return result; }
var score = RunningScore(game);
```

See more details in [docs/replace-parameter-with-value.md](docs/replace-parameter-with-value.md).

### Introduce Parameter

Introduce Parameter turns an expression of a method into a parameter, and passes the expression at every call, across the whole workspace.
The expression is a constant, or what the method evaluates first.

#### Before

```csharp
static decimal Total(decimal price, int count) => price * count * 1.25m;
static decimal Bill(decimal price) => Total(price, 2);
```

#### After

```csharp
static decimal Total(decimal price, int count, decimal tax) => price * count * tax;
static decimal Bill(decimal price) => Total(price, 2, 1.25m);
```

See more details in [docs/introduce-parameter.md](docs/introduce-parameter.md).

### Remove Unused Returned Value

When no caller reads one of the values that a method returns as a tuple, this takes it out of the return type, out of every `return`, and out of every caller.

#### Before

```csharp
static (string, string) Endgame(string lead) { return (lead, "Win, " + lead); }
static string Score() { var (lead, result) = Endgame("ahead"); return result; }
```

#### After

```csharp
static string Endgame(string lead) { return "Win, " + lead; }
static string Score() { var result = Endgame("ahead"); return result; }
```

See more details in [docs/remove-unused-returned-value.md](docs/remove-unused-returned-value.md).

### Reorder Parameters

This changes the order of a function's parameters, and updates every call across the whole workspace, so that each argument still reaches the same parameter.
The arguments of a call change places when the order in which they are evaluated can't matter.
Otherwise they stay where they are, and are named.

#### Before

```csharp
static decimal Quote(string sku, decimal price, int qty) => price * qty;
var three = Quote(sku, price, 3);
var many = Quote(Sku(), Price(), Qty());
```

#### After

```csharp
static decimal Quote(string sku, int qty, decimal price) => price * qty;
var three = Quote(sku, 3, price);
var many = Quote(Sku(), price: Price(), qty: Qty());
```

See more details in [docs/reorder-parameters.md](docs/reorder-parameters.md).

### Return from Each Branch

When every branch of an `if` / `else if` / `else` chain ends by assigning the same local variable, and the statement right after the chain returns that variable, each assignment becomes a `return` and the final `return` is deleted.
Earlier assignments stay.
It refuses when the variable is observable after the assignment, for example when it is captured, passed by reference, or used in a `finally`.

#### Before

```csharp
var result = 0;
if (tie)
{
    result = 1;
}
else
{
    result = result + points;
}
return result;
```

#### After

```csharp
var result = 0;
if (tie)
{
    return 1;
}
else
{
    return result + points;
}
```

See more details in [docs/return-from-each-branch.md](docs/return-from-each-branch.md).

### Unroll Loop

Unroll Loop replaces a `foreach` over a few literals, or a `for` that counts between int literals, with one copy of the body per iteration, each in its own block.
A `foreach` copy declares the iteration variable afresh.
A `for` declares its one variable once and assigns it before each copy.
It refuses loops that run 0 or more than 10 times, bodies that assign the loop variable or break out of the loop, and anything it can't copy and check.

#### Before

```csharp
foreach (var player in new[] { 1, 2 }) { Score(player); }
```

#### After

```csharp
{ var player = 1; Score(player); }
{ var player = 2; Score(player); }
```

See more details in [docs/unroll-loop.md](docs/unroll-loop.md).

### Split Variable

Split Variable gives one assignment of a local variable, and the reads that only it reaches, a new variable.

#### Before

```csharp
var player = 1;
Print(player);
player = 2;
Print(player);
```

#### After

```csharp
var player = 1;
Print(player);
var second = 2;
Print(second);
```

See more details in [docs/split-variable.md](docs/split-variable.md).

### Introduce Empty Conditional

Introduce Empty Conditional puts an `if` with an `else`, both empty, before a statement.
It is the first step of lifting a condition out of nested code that tests it again and again.

#### Before

```csharp
if (age < 6) { price = 0; }
```

#### After

```csharp
if (kind is null)
{
}
else
{
}
if (age < 6) { price = 0; }
```

See more details in [docs/introduce-empty-conditional.md](docs/introduce-empty-conditional.md).

### Replace Condition with Known Value

In a branch where an `if` already decided a condition, this replaces a repeat of the condition with `true` or `false`.

#### Before

```csharp
if (kind == "night") { Close(kind != "night"); }
```

#### After

```csharp
if (kind == "night") { Close(false); }
```

See more details in [docs/replace-condition-with-known-value.md](docs/replace-condition-with-known-value.md).

### Simplify Constant Condition

Simplify Constant Condition replaces an `if` whose condition literals alone decide, such as after Unroll Loop, with the branch that runs.

#### Before

```csharp
if (1 == 1)
{
    points = Player1Points;
}
else
{
    points = Player2Points;
}
```

#### After

```csharp
points = Player1Points;
```

See more details in [docs/simplify-constant-condition.md](docs/simplify-constant-condition.md).

### Extract Constant

Extract Constant moves a selected number, string, character or boolean literal to a new `private const` field, as the first member of the innermost type that holds every occurrence, and writes the constant's name in its place.
An array, dictionary or set of constants that is only read becomes a `static readonly` field.

#### Before

```csharp
decimal WithMarkup(decimal price) => price * 1.25m;
```

#### After

```csharp
private const decimal Markup = 1.25m;
decimal WithMarkup(decimal price) => price * Markup;
```

See more details in [docs/extract-constant.md](docs/extract-constant.md).

### Extract Variable

Extract Variable assigns a selected expression to a new local declared with `var`, in a statement inserted immediately before the statement that holds the expression, and replaces the expression with the local.
It refuses unless the expression is evaluated exactly once each time its statement runs and everything the statement evaluates before it is stable, and it checks that the result compiles and that every name binds as before.

#### Before

```csharp
return price * qty + shipping;
```

#### After

```csharp
var subtotal = price * qty;
return subtotal + shipping;
```

With `--all`, it replaces every occurrence of the expression in the function, or refuses.

See more details in [docs/extract-variable.md](docs/extract-variable.md).

### Extract Method

Extract Method moves a selected expression, or whole statements of one block or `switch` section, into a new private method declared right after the member that holds them, and calls it in their place.
It is Extract Non-capturing Lambda / IIFE with a name and a new home: it refuses what that refuses, and also a name that is used anywhere the new method would be visible.

#### Before

```csharp
public decimal Total(decimal price, int qty)
{
    var total = price * qty;
    return total;
}
```

#### After

```csharp
public decimal Total(decimal price, int qty)
{
    var total = Subtotal(price, qty);
    return total;
}

private static decimal Subtotal(decimal price, int qty) => price * qty;
```

See more details in [docs/extract-method.md](docs/extract-method.md).

### Inline Function

Inline Function replaces a call of a static method with the method's body: its statements go before the call's statement, and the expression that it returns takes the call's place.
Each argument is first assigned to a new local named after its parameter, just before the call's statement, so every argument is still evaluated once, in the same order.
The method definition stays, unless `--inline-all` inlines every call.

#### Before

```csharp
static int Room(int w, int h)
{
    return Area(w + 1, h) * 2;
}
```

#### After

```csharp
static int Room(int w, int h)
{
    int width = w + 1;
    int height = h;
    return (width * height) * 2;
}
```

See more details in [docs/inline-function.md](docs/inline-function.md).

### Remove Dead Assignment

Deletes an assignment statement `name = value;`, or a declaration `T name = value;`, of a local variable that is never read.
It only does so when evaluating the value has no effect and can't fail, such as a literal, a constant, `this`, or a read of a local or parameter.
It refuses when the variable is read anywhere, or when the value could do something.

#### Before

```csharp
var scratch = 0;
scratch = 42;
return n * 2;
```

#### After

```csharp
var scratch = 0;
return n * 2;
```

See more details in [docs/remove-dead-assignment.md](docs/remove-dead-assignment.md).

### Inline Variable

Inline Variable replaces every use of a local variable that is assigned once with the value it was initialized with, and deletes the declaration.
The value must be stable, such as a literal, a constant or an unwritten local, or else the variable must have a single use in the next statement where moving the evaluation can't be observed.
It refuses when it can't prove that behavior stays the same.

#### Before

```csharp
var sum = a + b;
var doubled = sum * 2;
```

#### After

```csharp
var doubled = (a + b) * 2;
```

See more details in [docs/inline-variable.md](docs/inline-variable.md).

### Change Comment

Change Comment replaces a comment with another one, and proves that the program stays the same.
You decide that the comment should change, and give the new text; the tool can't tell whether it is true.

#### Before

```csharp
// get the rows
// and sort them
Array.Sort(rows, (a, b) => a.Length - b.Length);
```

#### After

```csharp
// Ties can come in any order.
Array.Sort(rows, (a, b) => a.Length - b.Length);
```

See more details in [docs/change-comment.md](docs/change-comment.md).

### Remove Comment

Remove Comment deletes a comment, and proves that the program stays the same.

#### Before

```csharp
return rows[^1]; // last one
```

#### After

```csharp
return rows[^1];
```

See more details in [docs/change-comment.md](docs/change-comment.md).

### Remove Unused Using

Remove Unused Using deletes a `using` directive (a namespace, an alias, or `using static`) that the compiler reports as unnecessary.
A `using` directive runs no code, so it only checks that every name still binds to the same symbol and that no new compile errors appear.
It refuses when the directive is used, is `global`, shares its line or has a comment, when a documentation comment mentions it, or when the file has preprocessor directives.

#### Before

```csharp
using System.Text;
using System.Globalization;
```

#### After

```csharp
using System.Globalization;
```

See more details in [docs/remove-unused-using.md](docs/remove-unused-using.md).

### Introduce Guard Clause

Introduce Guard Clause inverts an `if` without `else` that is the last statement of a void (or async `Task`) method, constructor or local function body, or of a loop body, so it leaves early with `return` (`continue` in loops), and un-nests what was its body.
`!x` becomes `x`, a simple condition gets a leading `!`, any other condition gets `!(...)`, and comparisons are never inverted.
It also gives an `if` right before a `return` or another jump a copy of that as its guard, and removes an `else` after a branch that leaves.

#### Before

```csharp
void Ship(Order order, bool paid)
{
    Check(order);
    if (paid)
    {
        Send(order);
        Notify(order);
    }
}
```

#### After

```csharp
void Ship(Order order, bool paid)
{
    Check(order);
    if (!paid)
        return;
    Send(order);
    Notify(order);
}
```

See more details in [docs/introduce-guard-clause.md](docs/introduce-guard-clause.md).

### Split And-Condition

Split And-Condition turns an `if` whose condition is an `&&` into two nested `if` statements, splitting at the first `&&`.

#### Before

```csharp
if (order != null && order.Total > limit)
{
    Review(order);
}
```

#### After

```csharp
if (order != null)
{
    if (order.Total > limit)
    {
        Review(order);
    }
}
```

See more details in [docs/split-and-condition.md](docs/split-and-condition.md).

### Join Nested Ifs

Join Nested Ifs turns an `if` whose body is only another `if` into one `if` with both conditions, the opposite of Split And-Condition.

#### Before

```csharp
if (order != null)
{
    if (order.IsLate || order.Total > limit)
    {
        Review(order);
    }
}
```

#### After

```csharp
if (order != null && (order.IsLate || order.Total > limit))
{
    Review(order);
}
```

See more details in [docs/join-nested-ifs.md](docs/join-nested-ifs.md).

### Chain Exclusive Ifs

Chain Exclusive Ifs makes an `if` the `else if` of the one before it, when both compare the same variable with different constants and nothing can change the variable in between.

#### Before

```csharp
if (points == 0)
{
    result = "Love";
}
if (points == 1)
{
    result = "Fifteen";
}
```

#### After

```csharp
if (points == 0)
{
    result = "Love";
}
else if (points == 1)
{
    result = "Fifteen";
}
```

See more details in [docs/chain-exclusive-ifs.md](docs/chain-exclusive-ifs.md).

### Consolidate Duplicate Conditional Fragments

Consolidate Duplicate Conditional Fragments moves a statement that ends every branch of an `if`/`else if`/`else` chain out of the branches, to right after the chain.

#### Before

```csharp
if (isNight)
{
    cost = 0;
    Record(cost);
}
else
{
    cost = 35;
    Record(cost);
}
```

#### After

```csharp
if (isNight)
{
    cost = 0;
}
else
{
    cost = 35;
}
Record(cost);
```

See more details in [docs/consolidate-duplicate-conditional-fragments.md](docs/consolidate-duplicate-conditional-fragments.md).

### Move Statement into Branches

Move Statement into Branches moves the statement right after an `if`/`else if`/`else` chain to the end of each branch that can reach it, the opposite of Consolidate Duplicate Conditional Fragments.

#### Before

```csharp
if (isNight)
{
    cost = 0;
}
else if (isClosed)
{
    return;
}
else
{
    cost = 35;
}

Record(cost);
```

#### After

```csharp
if (isNight)
{
    cost = 0;
    Record(cost);
}
else if (isClosed)
{
    return;
}
else
{
    cost = 35;
    Record(cost);
}
```

See more details in [docs/move-statement-into-branches.md](docs/move-statement-into-branches.md).

## Using it

Install it (see [Install](#install)), then:

```shell
riktig-cs rename --workspace App.sln --file src/Foo.cs --at 12:5 --new-name count
```

See [the command line](docs/command-line.md) for the options, exit codes and refusal codes.

### MCP server

`riktig-cs mcp` runs an [MCP](https://modelcontextprotocol.io/) server on stdin and stdout, for clients of protocol version 2026-07-28 or 2025-11-25.
Add it to your agent's MCP configuration; for Claude Code:

```shell
claude mcp add riktig-cs -- riktig-cs mcp
```

Or, for clients that take JSON:

```json
{ "mcpServers": { "riktig-cs": { "command": "riktig-cs", "args": ["mcp"] } } }
```

It has a tool for each refactoring, such as `extract_method`, plus `explain_refusal` and `list_refactorings`.
A call writes nothing unless it has `apply: true`.
But every call that loads the workspace, also a preview, may run part of its MSBuild build, which runs code that the repository and its packages choose, so use it only where you would build.

## Reporting issues

Report a problem at <https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/new/choose>, or run `riktig-cs report-issue` to print a draft issue to fill in and file.
The command only prints; you decide what leaves your machine.

Run `riktig-cs doctor --workspace App.sln` to check that the tool can work in a workspace, and why not.
It changes nothing, and asks the npm registry whether a newer version exists.

## Building and testing

```shell
./build-and-test
```

For more information, see [CONTRIBUTING.md](CONTRIBUTING.md).

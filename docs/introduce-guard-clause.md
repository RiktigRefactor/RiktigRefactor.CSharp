# Introduce Guard Clause

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Introduce Guard Clause makes an `if` leave early, and un-nests the code that this frees from it.
The first form below inverts an `if` without `else` that is the last statement of a body; [the other forms](#next-to-code-that-leaves) are for an `if` next to code that already leaves.

## Before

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

## After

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

Inside the body of a `for`, `foreach`, `while` or `do` loop the guard is `continue` instead of `return`.
A `continue` in a `do` loop goes to its condition, and in a `for` loop to its iterator, as reaching the end of the body did.

The condition is negated like this:

- `!x` becomes `x`.
- An identifier, invocation, member access, parenthesized expression, element access or `this` gets a leading `!`.
- Any other condition gets `!(...)`.
- Comparisons are never inverted, so `a < b` becomes `!(a < b)`, not `a >= b`, which differs when a value is `NaN`.

The body is dedented by one level.
Lines that start inside a multi-line string or comment are left alone, since changing them would change the string.
Variables declared by the condition (`out var`, patterns) stay in scope after the `if`, so the un-nested body can still use them.

## Next to code that leaves

An `if` without `else` that is followed by `return`, `throw`, `break`, `continue` or `yield break` gets a copy of that statement as its guard, and the statement stays where it is:

**Before**:

```csharp
if (order.IsPaid)
{
    Send(order);
}

return order.Total;
```

**After**:

```csharp
if (!order.IsPaid)
    return order.Total;
Send(order);

return order.Total;
```

When the body never reaches its end, such as when it ends with `return`, the `else` goes away, and what it holds follows the `if`; an `else if` becomes an `if`.
The condition stays as it is.

When only the `else` leaves, the condition is negated and the branches change places, so that the `else` is the guard:

**Before**:

```csharp
if (order.IsPaid)
{
    Send(order);
}
else
{
    return 0;
}
```

**After**:

```csharp
if (!order.IsPaid)
{
    return 0;
}
Send(order);
```

These forms are for an `if` directly in a block or a `switch` section, of any kind of function; its branches may have no braces, or have them on the line of the header.
A comment stays with the code of its branch; one next to a brace or an `else` that goes away can be lost, with the warning `comment-lost`.

## Input

In the first form, the cursor is on the `if`, in its header or condition.
The `if` has no `else`, is directly in a block, and is the last statement of that block.
The block is the body of a void method, constructor, local function, or async method returning `Task` or `ValueTask`, or the body of a loop.
The `if` starts its line, its body has braces that are alone on their lines, and the body is not empty.

## What is refused

It refuses when it can't prove that the rewrite keeps behavior.

| Code | Reason |
| --- | --- |
| `no-guard-form` | The `if` has none of the forms: it is not the last statement of a block, not right before a jump, and no branch leaves; or it is an `else if`, has a label, or is a top-level statement. Or the `if` ends a block that is not the body of a loop or of a void function with nowhere else to leave to: a method returning a value, an iterator, a lambda, an accessor, or the body of a `try`. |
| `unsupported-condition` | The condition, or what its `!` negates, is not a `bool` itself: a `dynamic` value, or one of a type with its own `!`, `true` or conversion to `bool`, which need not agree. |
| `unsupported-layout` | The `if` has a directive in its header or next to its braces, a brace shares a line with the `if` or with a statement, the body has no braces or is empty, or the `if` does not start its line. |
| `preprocessor-region` | In another configuration, the `if` or the code around it differs, such as by an `else` or a statement after the `if`, or the block, or another section of the same `switch`, names something that the branch to un-nest declares, or the function has a `goto` and the branch a lambda. |
| `conditional-source-file` | The project may compile other files in another configuration. |
| `would-introduce-errors` | The rewritten code does not compile, for example because a local declared in the body would clash with a variable that is nested in the same block. |
| `binding-would-change` | After un-nesting, a name binds to something else, for example a call that now finds a local function declared in the old body. |
| `caller-info` | A `[CallerArgumentExpression]` value would change, because dedenting changes the text of an argument that spans lines. |
| `disposal-would-move` | What was a branch has a `using` declaration, and code follows it in the block, so the disposal would come after that code. |
| `declaration-escapes` | The statement after the `if` declares a variable, which a copy would declare again. |
| `method-identity-observable` | The statement after the `if` has a lambda, and two copies of it make delegates that are not equal. |
| `unsupported-construct` | The statement after the `if` has a construct that can't be copied and checked, such as a member of an anonymous type. |
| `non-local-control-flow` | The function has a `goto`, and the branch to un-nest has a lambda, whose variables a jump back would no longer make anew. In the first form: A `goto` in the body jumps to a label in the block around the `if`, and a lambda or local function in the body captures variables: each run of the body makes them anew, but the block would not. |

`caller-info` is allowed with `--allow-caller-info-changes`, which makes the change and warns at each affected call.

## Command

Preview the change with the cursor on the `if` at line 12, column 9:

```shell
riktig-cs introduce-guard-clause --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

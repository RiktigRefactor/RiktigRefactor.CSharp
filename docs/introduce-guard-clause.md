# Introduce Guard Clause

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Introduce Guard Clause inverts an `if` that has no `else` and is the last statement of a body, so it leaves early, and un-nests what was its body.

```csharp
// Before
void Ship(Order order, bool paid)
{
    Check(order);
    if (paid)
    {
        Send(order);
        Notify(order);
    }
}

// After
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

## Input

The cursor is on the `if`, in its header or condition.
The `if` has no `else`, is directly in a block, and is the last statement of that block.
The block is the body of a void method, constructor, local function, or async method returning `Task` or `ValueTask`, or the body of a loop.
The `if` starts its line, its body has braces that are alone on their lines, and the body is not empty.

## What is refused

It refuses when it can't prove that the rewrite keeps behavior.

| Code | Reason |
| --- | --- |
| `no-guard-form` | The cursor is not on an `if` without `else` that is the last statement of a block, or the block is not the body of a loop or of a void function with nowhere else to leave to: a method returning a value, an iterator, a lambda, an accessor, or the body of a `try`. |
| `unsupported-condition` | The condition, or what its `!` negates, is not a `bool` itself: a `dynamic` value, or one of a type with its own `!`, `true` or conversion to `bool`, which need not agree. |
| `unsupported-layout` | The `if` has a directive in its header or next to its braces, a brace shares a line with the `if` or with a statement, the body has no braces or is empty, or the `if` does not start its line. |
| `preprocessor-region` | In another configuration, the `if` or the code around it differs, such as by an `else` or a statement after the `if`, or the block names something that the body declares. |
| `conditional-source-file` | The project may compile other files in another configuration. |
| `would-introduce-errors` | The rewritten code does not compile, for example because a local declared in the body would clash with a variable that is nested in the same block. |
| `binding-would-change` | After un-nesting, a name binds to something else, for example a call that now finds a local function declared in the old body. |
| `caller-info` | A `[CallerArgumentExpression]` value would change, because dedenting changes the text of an argument that spans lines. |
| `non-local-control-flow` | A `goto` in the body jumps to a label in the block around the `if`, and a lambda or local function in the body captures variables: each run of the body makes them anew, but the block would not. |

`caller-info` is allowed with `--allow-caller-info-changes`, which makes the change and warns at each affected call.

## Not yet supported

An `if` followed by a `return`, `throw`, `break` or `continue` could get a copy of that statement as its guard.
An `else` branch that ends in a jump could be removed.
Both are refused with `no-guard-form` for now.

## Command

Preview the change with the cursor on the `if` at line 12, column 9:

```shell
riktig-cs introduce-guard-clause --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

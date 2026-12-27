# Remove Unused Returned Value

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

When a method returns several values as a tuple, and no caller reads one of them, this takes the value out of the return type, out of every `return`, and out of every caller.

## Before

```csharp
static (string, string) Endgame(int first, int second)
{
    var lead = first > second ? "ahead" : "behind";
    var result = "Win, " + lead;
    return (lead, result);
}

static string Score(int first, int second)
{
    var (lead, result) = Endgame(first, second);
    return result;
}
```

## After

```csharp
static string Endgame(int first, int second)
{
    var lead = first > second ? "ahead" : "behind";
    var result = "Win, " + lead;
    return result;
}

static string Score(int first, int second)
{
    var result = Endgame(first, second);
    return result;
}
```

- Of three values or more, the others stay a tuple; of two, the one that is left is returned by itself.
- The value is still computed; [Remove Dead Assignment](remove-dead-assignment.md) can take that away.
- A call that is a statement by itself stays as it is.

## Input

The cursor is on the value in a `return` of the method, or on the variable that receives it in a caller.

## What is refused

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on a value in `return (a, b);`, or where a caller receives one. |
| `variable-is-read` | A caller reads the value, keeps the tuple as a whole, or stores the value anywhere but in a local variable. |
| `value-has-effect` | The value is not a constant, a local variable or a parameter, or code of the program converts it. |
| `value-end-may-matter` | The value, or what the variable of the caller could hold before, is not a number, a string or another plain value, so it may be an object that does something when it is freed. |
| `unsupported-body` | A `return` has no tuple that is written out, or the body is an expression (`=>`). |
| `unsupported-function` | The return type is not a tuple type that is written out, or the method is `async` or an iterator. |
| `unsupported-construct` | The value that is left goes to a property, an element or another deconstruction, which is evaluated at another time without the tuple. |
| `dynamic-dispatch` | The method is virtual, abstract, an override, or implements an interface member. |
| `method-group-reference` | The method is used as a delegate. |
| `implicit-reference`, `string-names-symbol`, `dynamic-access-possible`, `unsupported-attribute-or-modifier` | Something other than its written calls may call the method. |
| `preprocessor-region` | A directive, or code that is conditionally compiled, is in the way. |
| `binding-would-change`, `would-introduce-errors` | The result would mean something else, or does not compile. |

The specification's option `allowEarlierRelease` does not exist yet.
Public methods can have callers outside the workspace, for which there is the warning `visible-outside-workspace`.

## Command

```shell
riktig-cs remove-unused-returned-value --workspace App.sln --file src/Game.cs --selection-pattern "return \((lead)," --experimental
```

See [the command line](command-line.md) for the options every command accepts.

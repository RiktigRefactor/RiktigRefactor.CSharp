# Remove Unused Returned Value

[Experimental](command-line.md): needs `--experimental`.

When a method returns several values as a tuple, and no caller reads one of them, this takes the value out of the return type, out of every `return`, and out of every caller.

## Before

```csharp
static (string, string) Endgame(string lead) { return (lead, "Win, " + lead); }
static string Score() { var (lead, result) = Endgame("ahead"); return result; }
```

## After

```csharp
static string Endgame(string lead) { return "Win, " + lead; }
static string Score() { var result = Endgame("ahead"); return result; }
```

[Remove Dead Assignment](remove-dead-assignment.md) can then take away the computation of the value.

The cursor is on the value in a `return` of the method, or on the variable that receives it in a caller.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Reason |
| --- | --- |
| `variable-is-read` | A caller reads the value, keeps the tuple as a whole, or stores the value anywhere but in a local variable. |
| `value-has-effect` | The value is not a constant, a local variable or a parameter, or code of the program converts it. |
| `value-end-may-matter` | The value, or what the variable of the caller could hold before, is not a number, a string or another plain value, so it may be an object that does something when it is freed. |
| `unsupported-body` | A `return` has no tuple that is written out, or the body is an expression (`=>`). |
| `unsupported-function` | The return type is not a tuple type that is written out, or the method is `async` or an iterator. |
| `unsupported-construct` | The value that is left goes to a property, an element or another deconstruction. |
| `dynamic-dispatch`, `method-group-reference` | The method is virtual, abstract, an override, or implements an interface member; or is used as a delegate. |
| `implicit-reference`, `string-names-symbol`, `dynamic-access-possible`, `unsupported-attribute-or-modifier` | Something other than its written calls may call the method. |
| `preprocessor-region` | A directive, or code that is conditionally compiled, is in the way. |

## Command

```shell
riktig-cs remove-unused-returned-value --workspace App.sln --file src/Game.cs --selection-pattern "return \((lead)," --experimental
```

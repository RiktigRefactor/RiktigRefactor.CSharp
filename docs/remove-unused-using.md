# Remove Unused Using

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Remove Unused Using deletes a `using` directive (a namespace, an alias, or `using static`) that the compiler reports as unnecessary, with its whole line.

## Before

```csharp
using System.Text;
using System.Globalization;
```

## After

```csharp
using System.Globalization;
```

A `using` directive runs no code, so only name binding can change; checking it afterwards also catches what the directive supplied without being named, such as an extension method.

## Refusals

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | When |
| --- | --- |
| `no-symbol` | The cursor is not on a `using` directive, or the directive is `global`, which affects other files. |
| `name-is-used` | The compiler does not report the directive as unnecessary, or a documentation comment mentions its name. |
| `preprocessor-region` | The file has a preprocessor directive, so code in another configuration might use the `using`. |
| `unsupported-layout` | The directive shares its line with other code. |

## Command

```shell
riktig-cs remove-unused-using --workspace App.sln --file src/Foo.cs --at 3:1 --experimental
```

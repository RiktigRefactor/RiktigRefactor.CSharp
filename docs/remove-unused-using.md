# Remove Unused Using

[Experimental](command-line.md): needs `--experimental`.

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

## Refusals

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | When |
| --- | --- |
| `no-symbol` | The directive is `global`. |
| `name-is-used` | The compiler does not report the directive as unnecessary, or a documentation comment mentions its name. |
| `preprocessor-region` | The file has a preprocessor directive. |
| `unsupported-layout` | The directive shares its line with other code. |

## Command

```shell
riktig-cs remove-unused-using --workspace App.sln --file src/Foo.cs --at 3:1 --experimental
```

# Remove unused using

This refactoring is [experimental](command-line.md): it may change behavior, and it needs `--experimental`.

Remove unused using deletes a `using` directive that the compiler reports as unnecessary.
It works on namespace directives, alias directives and `using static` directives.

```csharp
// Before
using System.Text;
using System.Globalization;

// After
using System.Globalization;
```

A `using` directive runs no code, so only name binding can change.
After deleting, it checks that every name still binds to the same symbol and that no new compile errors appear.
That catches what the directive supplied without being named in the text, such as an extension method or an overload.
It deletes the directive's whole line.

## Refusals

| Code | When |
| --- | --- |
| `no-symbol` | The cursor is not on a `using` directive, or the directive is `global`, which affects other files. |
| `name-is-used` | The compiler does not report the directive as unnecessary, because something uses it, or a documentation comment mentions its name. |
| `preprocessor-region` | The file has a preprocessor directive, because code in a configuration that is not compiled might use the `using`. |
| `comment-would-be-lost` | The directive shares its line with other code, or has a comment, which deleting the line would delete. |
| `binding-would-change` | A name in the file would bind to another symbol without the directive. |
| `would-introduce-errors` | The result has a compile error that the original did not. |

## Command

Remove the `using` directive at line 3, column 1:

```shell
riktig-cs remove-unused-using --workspace App.sln --file src/Foo.cs --at 3:1 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

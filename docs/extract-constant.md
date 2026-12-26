# Extract Constant

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Extract Constant moves a selected number, string, character or boolean literal to a new `private const` field, and writes the constant's name in its place.
An [array, dictionary or set of constants](#arrays-dictionaries-and-sets) that is only read becomes a `private static readonly` field.

## Before

```csharp
class Order
{
    decimal WithMarkup(decimal price) => price * 1.25m;
}
```

## After

```csharp
class Order
{
    private const decimal Markup = 1.25m;
    decimal WithMarkup(decimal price) => price * Markup;
}
```

The constant becomes the first member of the innermost class, struct or record that holds every occurrence.
The caller can name further occurrences of the same literal in the same file to replace too.
Each one must be written the same as the selection and have the same type, so `1`, `1L` and `true` are different literals.
The tool does not look for occurrences itself, because two equal literals can mean different things.
A signed number such as `-1` is one literal.
After extracting, it checks that the result compiles and that every name binds as before.

## Arrays, dictionaries and sets

### Before

```csharp
static string Score(int points) => new[] { "Love", "Fifteen", "Thirty", "Forty" }[points];
```

### After

```csharp
private static readonly string[] PointNames = new[] { "Love", "Fifteen", "Thirty", "Forty" };
static string Score(int points) => PointNames[points];
```

Each evaluation makes an object of its own, and the field holds one for all, so nothing may change the object or keep it:

- It is an array with one dimension, a `Dictionary` or a `HashSet`, without a comparer or capacity, whose elements are constants: numbers, strings, characters, booleans or members of an `enum`, and not `null`.
  A dictionary has each key once, since making it would fail otherwise.
- It is read where it is made: an element or a range of an array (a range is a copy), a `foreach` over an array, `Length`, `Contains` or `Array.IndexOf` without a comparer; an element of a dictionary, `Count`, `ContainsKey`, `TryGetValue` or `GetValueOrDefault`; `Contains` or `Count` of a set.
- The type has no static constructor, and its static initializers are constants, collections of constants, or empty objects such as `new object()` and `new List<int>()`, because reading the field would run them, perhaps earlier than now.

## What is refused

Refusing is always acceptable, and wrong output never is.

| Refusal code | Reason |
| --- | --- |
| `invalid-identifier` | The name is not a valid identifier, or is a keyword. |
| `invalid-selection` | The selection is not exactly one number, string, character or boolean literal. `null`, `default`, UTF-8 string literals, interpolated strings, a collection with something other than constants in it, and part of a token are not accepted. |
| `mutable-literal-may-escape` | An array, dictionary or set is used in a way that could change it or keep it, such as returning it or passing it to a method. |
| `initialization-order` | The field for an array, dictionary or set would be in a type with a static constructor or a computed static initializer. |
| `literal-in-constant-expression` | The literal is part of a larger constant expression, such as the second `60` in `60 * 60`, which the compiler computes once. |
| `occurrence-differs` | An additional occurrence is not written the same as the selection, or has another type. |
| `invalid-target` | No class, struct or record with a body holds every occurrence, such as top-level statements or an interface. |
| `binding-would-change` | A name would bind to something else, for example a local variable or an outer member that the new constant would hide. |
| `dynamic-access-possible` | A `dynamic` operation uses the name, and could find the constant instead of an inherited member. |
| `would-introduce-errors` | The result would not compile, for example because the type already declares a member with that name. |
| `caller-info` | A `[CallerArgumentExpression]` parameter would receive the constant's name instead of the literal's text. Pass `--allow-caller-info-changes` to extract anyway. |
| `string-names-symbol` | A string constant equals the name, or an `[UnsafeAccessor]` has it, so reflection or the runtime could find the constant. |
| `preprocessor-region` | Code that is conditionally compiled out mentions the name. For an array, dictionary or set: a file of the type has conditional code that could give it a static initializer. |

## Command

Extract the literal at line 12, columns 19 up to 24 into a constant named `Markup`, and replace the literal at line 20, columns 30 up to 35 too:

```shell
riktig-cs extract-constant --workspace App.sln --file src/Foo.cs --from 12:19 --to 12:24 --new-name Markup --also 20:30-20:35 --experimental
```

`--also` can be repeated.

See [the command line](command-line.md) for the options every command accepts.

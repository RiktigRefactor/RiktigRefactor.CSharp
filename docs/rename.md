# Rename

It renames a symbol and every reference to it across a whole solution or project.

After Roslyn computes the rename, the tool re-binds the result and checks that no reference changed which symbol it binds to.
It also checks that the compiler writes the same code for every method, apart from names, strings and integers, so that nothing the compiler looks up by itself changed either.
It refuses (exit code 1) when:

- the new name is not a valid identifier, or is a keyword without an `@` escape;
- the symbol is not declared in the workspace, or overrides or implements a member that is not;
- the rename would introduce a compile error, or collide with an existing declaration;
- a name would be captured, or an overload resolution would change, in a way that is not fixed by qualifying the name;
- the compiler would choose a different constructor, operator, conversion or member for code that names none;
- another member would implement an interface member or override a base member, which changes what calls through it run;
- a dynamically bound member access, call or named argument uses the old or new name, or a call of the reflection API is given one of them as a string, unless [an option](#uses-by-name-when-the-program-runs) allows it;
- a string that `nameof`, `[CallerMemberName]` or `[CallerArgumentExpression]` makes of a name would change and [may be data](#names-that-may-become-data), unless `--allow-name-text-changes` is given;
- an `[UnsafeAccessor]` method finds a member with the old or new name;
- the symbol is a tuple element;
- a conditionally compiled (`#if`) region mentions the old or new name; for a local, a label, a query variable, or a parameter of a lambda or local function, only a region in the member that declares it counts;
- the old or new name of a member is one that the compiler looks up by itself, such as `GetEnumerator` or `Add`, and a conditionally compiled region has a construct that may look it up, such as a `foreach` or a collection initializer.

Each refusal has a code, listed in [refusal-codes.md](../refusal-codes.md).

See [limitations](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md) for what is out of scope, such as reflection, serialization by name, and updating comments and strings.
Rename warns when any other string literal equals the old name.

See [hazards](hazards.md) for why each known way to change behavior is ruled out.

## Uses by name when the program runs

Code can find a declaration by its name when the program runs, and would find something else, or nothing, after the rename.
So Rename refuses with `dynamic-access-possible`, unless an option allows that kind of use:

| Option | Allows |
| --- | --- |
| `--allow-dynamic-binding-access` | a member access, call or named argument on a `dynamic` value, or in a call with a `dynamic` argument, that uses the old or new name |
| `--allow-reflection-access` | a call of the reflection API that is given the old or new name as a string, such as `GetMethod("Total")`, also in an attribute of the standard library that looks it up, such as `[TypeConverter("Shop.PriceConverter")]` |
| `--allow-dynamic-access` | both |

Each such use gets a `dynamic-access` warning, because the program can behave differently there.
The options lift no other refusal: an `[UnsafeAccessor]` with the name is still refused.

## Names that may become data

`nameof(Total)` is a string, and renaming `Total` changes it.
If the string is a JSON key, a column name or a key in a stored file, the program then behaves differently.
So Rename refuses with `name-may-be-data`, with a reason for each such use, unless the string goes directly to something that is known not to use it as data:

- the constructor of an exception that a library declares, also as `[CallerMemberName]`, or in a message that is written right there, such as `new ArgumentException($"{nameof(count)} is negative.")`;
- the `paramName` or the `[CallerArgumentExpression]` parameter of a library method whose name says that it checks an argument: `ThrowIf…`, `Assert…`, or a method of a type named `Guard…` or `…Assert`, such as `ArgumentNullException.ThrowIfNull(customer)`; also a message of `Debug.Assert`;
- `[DebuggerDisplay]`, and the attributes for the compiler's own analysis, such as `[MemberNotNull(nameof(_name))]`;
- an attribute of a library with a parameter named `…memberName`, `…sourceName` or `…methodName`, such as `[MemberData(nameof(Cases))]`, or `[DefaultProperty]` or `[DefaultEvent]`, when the name finds the renamed member in the type around the attribute or in the type that another argument gives;
- a lookup in a type that is written out, such as `typeof(Order).GetProperty(nameof(Order.Total))`, that finds the renamed member before and after.

These rules hold for every library; no framework is known by rules of its own.
A lookup counts only when every member that it could find by the old name is renamed, and no other member has the new name: overloads, members that hide others, and flags that are not constant or ignore case are refused.
Everything else is refused, also a string that is assigned, returned, compared, joined to another, logged, or passed to a method of the workspace, such as a wrapper around `ThrowIfNull` or one that raises `PropertyChanged`.
So is a renamed member with a conditionally compiled region that calls a method with a `[CallerMemberName]` parameter.

`--allow-name-text-changes` renames anyway, and reports each use as a `name-text-changed` warning.
It does not lift the refusal of a name that the compiler or the runtime itself acts on, such as the entry point of a `[DllImport]` (`string-names-symbol`).

## Command

Rename the symbol at line 12, column 5 to `count`:

```shell
riktig-cs rename --workspace App.sln --file src/Foo.cs --at 12:5 --new-name count
```

See [the command line](command-line.md) for the options every command accepts.

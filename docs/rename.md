# Rename

It renames a symbol and every reference to it across a whole solution or project.

After Roslyn computes the rename, the tool re-binds the result and checks that no reference changed which symbol it binds to.
It also checks that the compiler writes the same code for every method, apart from names, strings and integers, so that nothing the compiler looks up by itself changed either.

[Refusal codes](../refusal-codes.md) say what is refused; [hazards](hazards.md) says why each known way to change behavior is ruled out, and [limitations](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md) what is out of scope, such as serialization by name, and updating comments and strings.
Besides what the codes tell, it refuses when:

- the old or new name is one that .NET makes from the name of a property of the type and looks for (`ShouldSerializeTotal`, `ResetTotal`, `TotalSpecified`, `TotalChanged`), or the declaration is in an `EventSource`, which names its events, tasks and keywords after its members; `--allow-reflection-access` allows it;
- the old or new name is written where the compiler tells nothing about what a name means, which is the size of a `fixed` buffer, as in `fixed byte Data[Limits.Size]`;
- an attribute sets a property of a base class by its name, as in `[Title(Order = 3)]`, and a class nearer to the attribute's would have a property of that name, which the runtime finds first, also when the place may not access it;
- a conditionally compiled (`#if`) region mentions the old or new name (for a local, a label, a query variable, or a parameter of a lambda or local function, only a region in the member that declares it counts), or has a construct, such as a `foreach`, that may look up a name of a member that the compiler looks up by itself, such as `GetEnumerator`.

## Uses by name when the program runs

Code can find a declaration by its name when the program runs, and would find something else, or nothing, after the rename.
So Rename refuses with `dynamic-access-possible`, unless an option allows that kind of use, with a `dynamic-access` warning at each, because the program can behave differently there:

| Option | Allows |
| --- | --- |
| `--allow-dynamic-binding-access` | a member access, call or named argument on a `dynamic` value, or in a call with a `dynamic` argument, that uses the old or new name |
| `--allow-reflection-access` | a call of the reflection API that is given the old or new name as a string, such as `GetMethod(byTotal ? "Total" : "Count")`, also when it names an argument for `InvokeMember`, when it goes to a binder of `Microsoft.CSharp.RuntimeBinder`, and in an attribute of the standard library that looks it up, such as `[TypeConverter("Shop.PriceConverter")]`; and a [full name in a string](#full-names-in-strings) |
| `--allow-dynamic-access` | both |

The options lift no other refusal, such as that of an `[UnsafeAccessor]` with the name.

### Full names in strings

A string anywhere in the workspace that has the full name of the renamed type or namespace, old or new, refuses, because it can be given to `Type.GetType` later.
For a member, one string has the full name of its type, or of a type that inherits it, and the same or another one the name of the member.

- The full name can be a part of the text, as in `"App.Order, App"`, `"App.Shop+Order"` and ``"App.Box`1"``.
- The string can be verbatim, raw, interpolated or UTF-8, and it can be joined from constants: `Prefix + ".Order"`.
- The full name of a type or namespace without a namespace around it is an ordinary word, so it has to be the whole text, or be written as only the name of a type is, such as `"Order, App"` or `"Order+Line"`, not `"Order.Total"`.
- Another case counts only when the workspace has a lookup that may ignore case.

Excepted is a string that is written directly in a call that only prints it, logs it or puts it in the message of an exception, such as `Console.WriteLine`, or in an attribute with text for people, such as `[Obsolete]`; [`TextsForPeople`](../RiktigRefactor.CSharp/Analysis/TextsForPeople.cs) lists them, one by one.
Comparing is not excepted, because the text can be compared with `Type.FullName`.

A string that is the old or new name of a type or member and nothing else, or the name of an accessor such as `get_Total`, refuses too, wherever it is, because reflection, a serializer or an attribute such as `[CustomValidation(typeof(Limits), "Check")]` can get it from there.
Excepted are a string that is only shown, as above; one that is only compared, with `==`, `!=` or a pattern, which gets a warning; and one that is given to a lookup that is known to look in another type.
The simple name inside a longer string, such as `"Total and tax"`, is no reason to refuse.

A name that is put together at run time is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access), because no string in the code has it.
Rename accepts renaming `Order` in these, and `GetType` then gives `null`: `Prefix + "Order"` where `Prefix` is not a constant, `string.Concat("App.", "Order")`, `string.Format("App.{0}", kind)` and `"xApp.Order".Substring(1)`.

## Names that may become data

`nameof(Total)` is a string, and renaming `Total` changes it, which matters if it is a JSON key, a column name or a key in a stored file.
So Rename refuses with `name-may-be-data`, with a reason for each such use, unless the string goes directly to something that is known not to use it as data:

- the constructor of an exception that a library declares, also as `[CallerMemberName]`, or in a message that is written right there, such as `new ArgumentException($"{nameof(count)} is negative.")`;
- the `paramName` or the `[CallerArgumentExpression]` parameter of a library method whose name says that it checks an argument: `ThrowIf…`, `Assert…`, or a method of a type named `Guard…` or `…Assert`; also a message of `Debug.Assert`;
- `[DebuggerDisplay]`, and the attributes for the compiler's own analysis, such as `[MemberNotNull(nameof(_name))]`;
- an attribute of a library with a parameter named `…memberName`, `…sourceName` or `…methodName`, such as `[MemberData(nameof(Cases))]`, or `[DefaultProperty]` or `[DefaultEvent]`, when the name finds the renamed member in the type around the attribute or in the type that another argument gives;
- a lookup in a type that is written out, such as `typeof(Order).GetProperty(nameof(Order.Total))`, that finds the renamed member before and after: every member that it could find by the old name is renamed, no other member has the new name, and its flags are constant and do not ignore case.

Everything else is refused, also a string that is assigned, returned, compared, joined to another, logged, or passed to a method of the workspace, such as a wrapper around `ThrowIfNull` or one that raises `PropertyChanged`.
So is a renamed member with a conditionally compiled region that calls a method with a `[CallerMemberName]` parameter.

`--allow-name-text-changes` renames anyway, and reports each use as a `name-text-changed` warning.
It does not lift the refusal of a name that the compiler or the runtime itself acts on, such as the entry point of a `[DllImport]` (`string-names-symbol`).

## Command

```shell
riktig-cs rename --workspace App.sln --file src/Foo.cs --at 12:5 --new-name count
```

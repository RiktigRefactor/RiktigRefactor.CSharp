# Ideas for attacks on Rename

Fixed last, so try variants:

- Methods that the runtime or `dynamic` finds by a special name (`op_…`, `get_…`), and strings in attributes that name a type.
- Slots of generic base types whose signature comes from type arguments, also nested and through several levels.
- Names that the runtime looks up: `[DllImport]` and `[LibraryImport]` entry points, `[UnsafeAccessor]` and `[UnsafeAccessorType]`, custom marshalers, COM interfaces, `[ModuleInitializer]`, inline arrays.
- Interface slots and overrides that the runtime matches by signature: `ref`, `out` and `in`, custom modifiers, `dynamic` and `object`, tuple names, generic instantiations that make two signatures equal, covariant returns.

- A name that reaches a lookup by another way than a literal argument: through each form of expression (`?:`, `??`, `switch`, a cast, an array, an interpolated constant), each place to keep it (a local, a field, a default value, a dictionary, an attribute), and each thing that takes names (reflection, binders made by hand, attributes of every standard library namespace, constructors such as `PropertyChangedEventArgs`).
  Try the same for the names of parameters, type parameters, namespaces and local functions (whose compiled name is `<Main>g__Local|0_0`), not only members.
- Names that a library makes from another name and that no string has: beyond `ShouldSerializeX`, `ResetX`, `XSpecified`, `XChanged` and `EventSource`, look in `System.ComponentModel`, `System.Xml.Serialization`, `System.Runtime.Serialization`, `System.Text.Json`, `System.Configuration` and `Microsoft.Extensions.*` for `"Prefix" + name` given to reflection.
- Names that the runtime resolves again after the compiler did, by its own rules: named arguments of attributes with hidden, inaccessible, generic or `new` members, `dynamic` binders, slots.
- Places where the compiler's API tells nothing about a name: the size of a `fixed` buffer was one. Look for others: attribute arguments, `default` values, `stackalloc` sizes, constant patterns, `#line`, `extern alias`, function pointers, and every other place that takes a constant expression.
- Text that the compiler or the library generates from names, where its use is visible (a record's `ToString`, `object.ToString` of a type without its own).

Tried least so far:

- Members that the compiler finds by name: awaiters, enumerators, `Dispose` of a `ref struct`, `Deconstruct`, `Slice` and `Length`, `Add` of collection initializers, collection builders, interpolated-string handlers, query operators, `GetPinnableReference`.
- Members that the compiler makes, whose names collide with or are hidden by the new name: records, properties, events, primary constructors, anonymous types, extension blocks.
- Overload resolution, hiding and extension lookup that change because the new name exists elsewhere, including in base types from other assemblies.
- A valid versioned `[InterceptsLocation]`, with real data: so far every project that declares the attribute was refused.
- `--commit`: a real sparse checkout, a file whose line endings a filter changes, a build that reads files through a task or a target instead of a property, and what else makes the files that git would commit differ from those on disk.
- Names derived by frameworks: ASP.NET routing and model binding, configuration binding, `[GeneratedComInterface]` and COM, `[MemberData]`, `[DebuggerDisplay]`.
- NativeAOT and trimming, projects in F# or Visual Basic next to the C# one, several target frameworks, Windows, and large programs.
- Mixing several of these.

# Ideas for attacks on Rename

Fixed last, so try variants:

- Methods that the runtime or `dynamic` finds by a special name (`op_…`, `get_…`), and strings in attributes that name a type.
- Slots of generic base types whose signature comes from type arguments, also nested and through several levels.
- Names that the runtime looks up: `[DllImport]` and `[LibraryImport]` entry points, `[UnsafeAccessor]` and `[UnsafeAccessorType]`, custom marshalers, COM interfaces, `[ModuleInitializer]`, inline arrays.
- Interface slots and overrides that the runtime matches by signature: `ref`, `out` and `in`, custom modifiers, `dynamic` and `object`, tuple names, generic instantiations that make two signatures equal, covariant returns.

Tried least so far:

- Members that the compiler finds by name: awaiters, enumerators, `Dispose` of a `ref struct`, `Deconstruct`, `Slice` and `Length`, `Add` of collection initializers, collection builders, interpolated-string handlers, query operators, `GetPinnableReference`.
- Members that the compiler makes, whose names collide with or are hidden by the new name: records, properties, events, primary constructors, anonymous types, extension blocks.
- Overload resolution, hiding and extension lookup that change because the new name exists elsewhere, including in base types from other assemblies.
- `[InterceptsLocation]`, both the old and the versioned form.
- `--commit`: with submodules, worktrees, sparse checkouts, `assume-unchanged` files, line-ending filters, or build files with unusual names.
- Names derived by libraries: ASP.NET conventions, JSON, configuration binding, `[MemberData]`, `[DebuggerDisplay]`.
- Mixing several of these.

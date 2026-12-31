# Ideas for attacks on Move Static Member

Fixed last, so try variants:

- Attributes on what the compiler makes: `[field: …]`, `[method: …]`, `[return: …]`, and attributes on local functions and lambdas.
- Code that the compiler makes without a call or lambda in the source: queries, `await using`, `await foreach`, collection expressions.
- Conditional code elsewhere in the project: `[Conditional]`, `#if` in files of other projects, multi-targeting, and symbols that only some configurations define.
- Interpolated strings built by handlers or factories that the program declares.
- Delegates that share their object or `Target` with others in the type, including cached ones and those of generic types.

Tried least so far:

- When static constructors and field initializers run: `beforefieldinit`, generic types, nested types, cycles, exceptions in initializers, access from other threads, `RuntimeHelpers.RunClassConstructor`, module initializers.
- The order of field initializers, and fields that read others through methods.
- Names that mean something else in the target: hidden and inherited members, type parameters, `using static`, aliases, `global::`, namespaces with the names of types, extension methods found through the enclosing namespace.
- Overload resolution among the members that the target has already, and extension methods that become ambiguous or preferred.
- `protected` and `private protected` access, `file` types, `InternalsVisibleTo`, nested types that use private members.
- Attributes and context of the source type that the member loses: `[SkipLocalsInit]`, `[Obsolete]`, `unsafe`, nullable context, `checked` context.
- `[ThreadStatic]`, `volatile`, `const` against `static readonly`, constants in other assemblies.
- Operators, extension blocks, partial members, static abstract members, records, interfaces and structs as source or target.
- `--create-target`, `--widen-accessibility` and `--commit`, the last with files that a task or target of the build reads, and line endings that a filter changes.
- Places where the compiler's API tells nothing about a name, beyond the size of a `fixed` buffer: go through every place that takes a constant expression, with the member's name and with a name that the move brings into scope.
- The member's name in a string, or made by a library from another name, by every way that is not a literal argument of reflection (see the ideas for Rename).
- NativeAOT and trimming, F# and Visual Basic projects, ASP.NET and WPF, interceptors, analyzers as errors, several target frameworks, Windows, MCP and `request`, and races between threads.
- Mixing several of these.

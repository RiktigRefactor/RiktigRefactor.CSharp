# Move Static Member

Move Static Member moves a static method (including an extension method), field, property, event or constant to another class, struct or record in the same project, and updates every reference.

References written through the source type, a subclass, or `using static`, and unqualified ones inside the source, become `Target.Member`.
Names in the moved declaration that were found through the source's scope are qualified, such as `Source.Rate`.
The target's file gets the `using`s that the declaration needs, including for extension methods that a query, `foreach`, `await`, deconstruction, positional pattern or collection initializer calls without naming them.
The exception is the extension methods that a collection expression or `fixed` calls; if the target's file lacks a `using` for one, the move is refused.
It refuses when it can't prove that the move keeps behavior, for example when:

- the source or the target has a static constructor;
- the member is a field, or a property or event that the compiler stores in a field, and the source or the target has a static initializer that is not a constant or whose conversion runs code;
- code in the project, or in a project it uses or that uses it, depends on a symbol such as `DEBUG` and changes a declaration, or is in either type, because another configuration could give a type a static constructor or a name another meaning;
- the member makes a delegate that shares its object, or its `Target`, with one made elsewhere in the source or the target, as lambdas that capture nothing do;
- the member would fill a slot of an interface that the target implements;
- a `dynamic` operation uses the member's name, or is in the member;
- an attribute is given the member's `nameof`, as test data attributes are, because they look for it in the type around them;
- the compiler would choose a different overload, constructor, operator or conversion anywhere, such as when a private constructor is no longer accessible.

It refuses when a string is the member's name and nothing else, anywhere in the workspace, also as a `nameof` outside an attribute, unless a call only shows it or it is only compared, which gets a warning: an attribute of the standard library such as `[Display(Name = "Title", ResourceType = typeof(Texts))]`, or reflection that gets the name from a variable, would no longer find the member.
It also refuses a member in an `EventSource`, such as a constant of its nested class `Keywords`, and a member whose name, or that of a member it makes more accessible, is written in the size of a `fixed` buffer, where the compiler tells nothing about what a name means.
Attributes on the moved member whose meaning depends on the type that contains it are moved with it and are not checked.
Test framework lifecycle attributes are the main case, such as MSTest's `[ClassInitialize]`, `[ClassCleanup]`, `[AssemblyInitialize]` and `[AssemblyCleanup]` (found only in a `[TestClass]`), as is any attribute that a framework finds by scanning the members of a type.
After such a move the framework may silently stop running the method, so the caller must check these attributes.
An attribute of a framework or library that is given the member's `nameof`, such as a test data attribute, is rewritten, and reported with the warning `framework-may-use`; one that the workspace declares, or that the compiler or the runtime acts on, is refused (`string-names-symbol`).
`[ModuleInitializer]` is not affected, because the module initializer calls it wherever it is declared, and a target that is generic or less accessible than it requires fails to compile.
Each refusal has a code, listed in [refusal-codes.md](../refusal-codes.md).
See [hazards](hazards.md) for why each known way to change behavior is ruled out.

With `--widen-accessibility`, the moved member, and members of the source type that it uses, including constructors, are widened to the least accessibility the move needs, and each is reported as an `accessibility-widened` warning.
Without it, a move that needs wider accessibility is refused.

With `--create-target`, a target that no type has the name of is created, and the member moves into it; without it, a missing target is refused, so a misspelled name can't create a type.
If the target exists, the option has no effect.
The new type is a static class named by the last part of the target, in the namespace the rest of it names (created if needed), in a new file named after the type next to the member's file.
The file uses a file-scoped namespace if the member's file does, and gets the `using`s the member needs.
The class is `internal`, or `public` if a project that can't see the member's project's internals uses the member, and its creation is reported as a `target-created` warning.
It refuses when the file already exists, when a type or namespace already has the name (or a containing type would have to be created), when the new name would change what an existing reference binds to, even in a conditionally compiled region, when the member's file is linked into several projects, when the change alters source-generated code, and when the build might not compile the new file.
The last is decided conservatively, by reading every file the build imports that is not part of the .NET SDK.
The project must be a restored `.csproj` using `Microsoft.NET.Sdk` (or one of its `Microsoft.NET.Sdk.*` variants), whose default items include the file.
Its project file and `.user` file, every `Directory.Build.props`, `Directory.Build.targets` and `Directory.Packages.props` above it, and the other files restore wrote to `obj`, must not mention `Compile` items, set properties that change default items or import other files (such as `CustomAfterMicrosoftCommonTargets`, or `PublishProfile` for a profile that exists), or import anything but the `Directory.Build` files above them.
The packages they import may add `Compile` items, but must not remove them, change default items, or import files outside the package, themselves or by such a property.
A `Directory.Build.rsp` above the project is refused, since it can set properties on MSBuild's command line.
The two options work together: with both, members are widened to what the new class needs.

## Command

Move the static member at line 8, column 27 to `Shop.Pricing`:

```shell
riktig-cs move-static-member --workspace App.sln --file src/Order.cs --at 8:27 --target Shop.Pricing
```

Move it to a new static class `Shop.Pricing` in `src/Pricing.cs`:

```shell
riktig-cs move-static-member --workspace App.sln --file src/Order.cs --at 8:27 --target Shop.Pricing --create-target
```

See [the command line](command-line.md) for the options every command accepts.

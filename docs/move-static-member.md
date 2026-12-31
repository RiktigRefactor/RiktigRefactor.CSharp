# Move Static Member

Move Static Member moves a static method (including an extension method), field, property, event or constant to another class, struct or record in the same project, and updates every reference.

## Before

```csharp
class Order { public static decimal Total(Order order, int qty) => order.Price * qty; }
var t = Order.Total(order, 3);
```

## After

```csharp
class Pricing { public static decimal Total(Order order, int qty) => order.Price * qty; }
var t = Pricing.Total(order, 3);
```

References written through the source type, a subclass, or `using static`, and unqualified ones inside the source, become `Target.Member`.
Names in the moved declaration that were found through the source's scope are qualified, such as `Source.Rate`.
The target's file gets the `using`s that the declaration needs, including for extension methods that are called without naming them, except by a collection expression or `fixed`; if the target's file lacks a `using` for one of those, the move is refused.

[Refusal codes](../refusal-codes.md) say what is refused, and [hazards](hazards.md) why each known way to change behavior is ruled out.
Besides what the codes tell, it refuses:

- a string anywhere in the workspace that is the member's name and nothing else, also as a `nameof` outside an attribute, unless a call only shows it or it is only compared, which gets a warning;
- a member in an `EventSource`, such as a constant of its nested class `Keywords`;
- a member whose name, or that of a member it makes more accessible, is written in the size of a `fixed` buffer, where the compiler tells nothing about what a name means.

An attribute of a framework or library that is given the member's `nameof`, such as a test data attribute, is rewritten, and reported with the warning `framework-may-use`.
**Check attributes on the moved member** whose meaning depends on the type that contains it: they are moved with it and are not checked, and the framework may silently stop running the method.
The main case are test framework lifecycle attributes, such as MSTest's `[ClassInitialize]` and `[AssemblyCleanup]` (found only in a `[TestClass]`), as is any attribute that a framework finds by scanning the members of a type.

With `--widen-accessibility`, the moved member, and members of the source type that it uses, including constructors, are widened to the least accessibility the move needs, and each is reported as an `accessibility-widened` warning.
Without it, a move that needs wider accessibility is refused.

## Creating the target

With `--create-target`, a target that no type has the name of is created; without it, a missing target is refused, so a misspelled name can't create a type.
The new type is a static class named by the last part of the target, in the namespace the rest of it names, in a new file named after the type next to the member's file, in the same style.
The class is `internal`, or `public` if a project that can't see the member's project's internals uses the member, and its creation is reported as a `target-created` warning.

It refuses when the file already exists, when a type or namespace already has the name (or a containing type would have to be created), when the new name would change what an existing reference binds to, even in a conditionally compiled region, when the member's file is linked into several projects, when the change alters source-generated code, and when the build might not compile the new file.
The last is decided conservatively, by reading every file the build imports that is not part of the .NET SDK:

- The project must be a restored `.csproj` using `Microsoft.NET.Sdk` (or one of its `Microsoft.NET.Sdk.*` variants), whose default items include the file.
- Its project file and `.user` file, every `Directory.Build.props`, `Directory.Build.targets` and `Directory.Packages.props` above it, and the other files restore wrote to `obj`, must not mention `Compile` items, set properties that change default items or import other files (such as `CustomAfterMicrosoftCommonTargets`, or `PublishProfile` for a profile that exists), or import anything but the `Directory.Build` files above them.
- The packages they import may add `Compile` items, but must not remove them, change default items, or import files outside the package, themselves or by such a property.
- A `Directory.Build.rsp` above the project is refused, since it can set properties on MSBuild's command line.

## Command

```shell
riktig-cs move-static-member --workspace App.sln --file src/Order.cs --at 8:27 --target Shop.Pricing --create-target
```

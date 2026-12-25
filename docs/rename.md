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
- a dynamically bound member access, call or named argument uses the old or new name, or a call of the reflection API is given one of them as a string, unless `--allow-dynamic-access` is given;
- an `[UnsafeAccessor]` method finds a member with the old or new name;
- the symbol is a tuple element;
- a conditionally compiled (`#if`) region mentions the old or new name; for a local, a label, a query variable, or a parameter of a lambda or local function, only a region in the member that declares it counts;
- the old or new name of a member is one that the compiler looks up by itself, such as `GetEnumerator` or `Add`, and a conditionally compiled region has a construct that may look it up, such as a `foreach` or a collection initializer.

Each refusal has a code, listed in [refusal-codes.md](../refusal-codes.md).

See [limitations](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md) for what is out of scope, such as reflection, serialization by name, and updating comments and strings.
Rename warns when any other string literal equals the old name.

See [hazards](hazards.md) for why each known way to change behavior is ruled out.

## Command

Rename the symbol at line 12, column 5 to `count`:

```shell
riktig-cs rename --workspace App.sln --file src/Foo.cs --at 12:5 --new-name count
```

See [the command line](command-line.md) for the options every command accepts.

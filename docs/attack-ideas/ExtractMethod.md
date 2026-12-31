# Ideas for attacks on Extract Method

Tried least so far:

- Overload resolution that changes because an argument's type changes from a `var` local, a literal, a lambda, a method group, `null`, `default`, a tuple or a collection expression to a parameter or return of the new method: better conversion, `params`, optional and named arguments, extension against instance, `OverloadResolutionPriority`, ref safety.
- Implicit conversions of returned values and parameters: user-defined, numeric, nullable, boxing of structs and of interfaces with default methods.
- `ref struct`, `scoped`, `ref readonly` returns and `ref` fields.
- Volatile, `Interlocked`, thread-static fields, `lock` and `System.Threading.Lock`.
- Async state (`ExecutionContext`, `AsyncLocal`, `SynchronizationContext`) in sync code that the selection runs.
- `stackalloc` in expressions, exception filters, and the order of `finally` with exceptions from the new method.
- Definite assignment with `out` and pattern variables declared in the selection and used after, also in `switch` expressions.
- Object and collection initializers, `with` on records, `required` and `init` members, primary constructors with captured parameters.
- Static abstract interface members, generic math, default interface methods, partial members, extension blocks, `params` spans and collections.
- The new name colliding with or hiding something in a derived or base class, an interface, an extension, or a nested type used by reflection or a source generator; `nameof`.
- Attributes on the enclosing method that the new method doesn't get: `SkipLocalsInit`, `AggressiveInlining`, `DynamicDependency`, trimming attributes.
- Top-level statements, and selections that are a whole method body or an expression-bodied member.
- Mixing several of these.

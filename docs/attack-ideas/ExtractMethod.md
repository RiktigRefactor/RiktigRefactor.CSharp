# Ideas for attacks on Extract Method

Tried least so far:

- Overload resolution changing because an argument's type changes from a local of type var / a literal / a lambda / a method group / null / default / a tuple / a collection expression to a parameter or return of the new method (better conversion, params, optional parameters, named arguments, extension vs instance, OverloadResolutionPriority, ref-safety rules).
- Implicit conversions (user-defined implicit operators, numeric widening, nullable lifting, boxing of structs and interfaces with default methods) at the new boundary — returned values and parameters.
- Ref struct and scoped/ref-safety.
- Readonly/ref readonly returns.
- Volatile and Interlocked.
- Lock statement and the new System.Threading.Lock.
- Async state (ExecutionContext, AsyncLocal, SynchronizationContext) in sync code that the selection runs.
- Thread-static fields.
- Stackalloc in expressions.
- Exception filters and when.
- Finally ordering with exceptions thrown from the new method.
- Definite assignment with out vars and pattern variables declared in the selection and used after.
- Switch expressions and pattern variables.
- Object and collection initializers.
- With-expressions on records.
- Required members and init.
- Primary constructors in classes and structs (captured parameters).
- Static abstract interface members and generic math.
- Default interface methods.
- Partial methods/properties.
- Extension members (C# 14 extension blocks).
- Ref fields.
- Params Span/ReadOnlySpan and collections.
- The new method's name colliding with or hiding something in a derived/base class, an interface, an extension, or a nested type used by reflection or by a source generator.
- Nameof.
- Attributes on the enclosing method that the new method doesn't get (SkipLocalsInit, AggressiveInlining, DynamicDependency, trimming attributes).
- Top-level statements.
- Selections that are a whole method body or an expression-bodied member.
- Mixing several of these.

Covered by passes that did not record what held:

- Struct copies (mutating calls/getters/indexers/events/patterns/deconstruction/foreach/using on readonly fields, in/ref/out, constrained calls, readonly members).
- Aliasing (ref locals, pointers, Unsafe, spans, __makeref, stackalloc, inline arrays, fixed buffers).
- Closures and stale copies.
- Delegate identity (method-group caches in generic methods, static constructors, closure Target sharing — just fixed, a quick re-check of variants is welcome).
- Constants, constant folding and string interning.
- Target-typed expressions.
- Interpolated-string handlers.
- Expression trees and queries.
- Dynamic.
- Generics and constraints.
- Names (escaped, keyword-like, convention names, reflection strings, UnsafeAccessor).
- Caller information.
- Checked/unchecked, unsafe, Obsolete, Experimental, field keyword, #line, #if (DEBUG etc. refused), LangVersion.
- Control/data flow, throw, labels, using declarations, loops, catch filters, async and iterators.
- Places (operators, indexers, accessors, ctors, static ctors, local functions, records).
- [Conditional] calls.
- Nullable flow (not-null returned as not-null).
- Linked files and multi-targeting.
- Text and encodings.

# Ideas for attacks on Consolidate Duplicate Conditional Fragments

Tried least so far:

- Copies with the same text and another meaning: locals, pattern variables, local functions, `const` locals, aliases of types by narrowing, `var` of different types, and `dynamic`.
- Overload resolution and conversions that depend on what a branch knows: nullable flow state, `[CallerArgumentExpression]`, `[CallerLineNumber]`, `checked` contexts, and constant conversions.
- What ends when a branch ends: `using` declarations, also in nested blocks and `switch` sections, `lock`, `fixed`, `stackalloc`, `ref struct` values, ref locals and finalizers.
- Things that are one for each place they are written: lambdas and delegate identity, method groups, queries, anonymous types, collection expressions, interpolated-string handlers, `stackalloc`.
- Declarations that the statement makes: `out var`, `is T x`, deconstruction, labels, and names that then clash after the `if`.
- Jumps as the statement: `return`, `ref` return, `throw;` in a `catch`, `break`, `continue`, `goto`, `yield return` and `yield break`.
- Definite assignment, constant conditions, `while (true)`, and nullable analysis with warnings as errors, after the statement has moved.
- Where the `if` is: `else if`, unbraced bodies with an outer `else`, labels, `switch` sections, top-level statements, `try` with filters, iterators and async methods.
- Comments, `#if`, `#region`, `#pragma`, and multi-line raw and verbatim strings in copies with other indentation.
- Ref locals that the branches point at different variables, `out` and `ref` aliasing, volatile fields, and properties with side effects in the statement.
- Mixing several of these.

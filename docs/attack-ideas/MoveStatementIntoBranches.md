# Ideas for attacks on Move Statement into Branches

Tried least so far:

- Names that a branch takes over: locals, pattern variables, local functions, labels, and type or alias names that match fields, properties or types in the statement.
- What the branch ends after the copy: `using` declarations, also in nested blocks, `lock`, `fixed`, `stackalloc`, `ref struct` values and ref locals.
- Which branches can complete: `goto`, `goto case`, `while (true)`, `for (;;)`, constant conditions, `switch` without `default`, `throw` expressions, `[DoesNotReturn]`, `try` with `finally`, and `yield break`.
- Things that are one for each place they are written: lambdas and delegate identity, method groups, queries, anonymous types, collection expressions, interpolated-string handlers.
- Statements of other kinds: loops, `switch`, `try`, `lock`, `using (…)`, blocks, `return`, `break`, `continue`, `throw;`, `await` and `yield return`.
- Binding that depends on what a branch knows: nullable flow state, ref safety, `[CallerArgumentExpression]`, `[CallerLineNumber]`, `checked` contexts, and `dynamic`.
- Definite assignment and nullable analysis with warnings as errors, when the statement is read once in each branch.
- Where the `if` is: `else if` chains, unbraced branches, outer `else`, labels, `switch` sections, top-level statements, iterators and async methods.
- Comments, `#if`, `#region`, `#pragma` around the statement, and multi-line raw and verbatim strings that indenting could change.
- Ref locals, `out` and `ref` aliasing, volatile fields, properties with side effects, and exceptions that a `catch` or filter sees.
- Mixing several of these.

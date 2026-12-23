# Ideas for attacks on Split And-Condition

Tried least so far:

- Operands that are not plainly `bool`: user-defined `&`, `true` and `false` operators, implicit conversions to `bool`, `dynamic`, `bool?` behind `== true` or `??`, and type parameters.
- Pattern variables and `out var` in later operands: used or assigned after the `if`, in the next statement, a later sibling or another `switch` section, or with the name of a field, property or type.
- Closures and references that see which variable it is: lambdas, local functions, queries, `ref` locals, spans and pointers to a declared variable, with loops and `goto` back to before the `if`.
- Definite assignment: variables assigned in an operand or in the body and read later, constant conditions, `while (true)`, and what the compiler then finds unreachable.
- Other ifs around it: an unbraced `if` with an `else` outside, `else if`, unbraced loop and `using` bodies, labels, `switch` sections and top-level statements.
- Operands that throw, `await`, `yield` in the body, exception filters and `using` declarations nearby, and when temporaries and `ref struct` values end.
- Volatile fields, properties with side effects, `ref` returns, and `out` or `ref` arguments that alias what another operand reads.
- Nullable analysis with warnings as errors: flow state after the `if`, `is null` tests, `[NotNullWhen]` and `[MaybeNullWhen]`.
- Caller information: `[CallerArgumentExpression]` and `[CallerLineNumber]` on calls in the condition and body, and arguments that span lines.
- Text that indentation could change: multi-line raw, verbatim and interpolated strings, comments, `#if`, `#region`, `#pragma` and `#line`.
- `checked` contexts, expression trees, and lambdas that contain the `if`.
- Mixing several of these.

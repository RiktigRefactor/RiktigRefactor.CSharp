# Ideas for attacks on Join Nested Ifs

Tried least so far:

- Precedence: `||`, `??`, `?:`, assignments, `is` patterns with `or` and `and`, `switch` and `with` expressions, casts, `await` and lambdas as either condition.
- Conditions that are not plainly `bool`: `true` and `false` operators, implicit conversions, `dynamic`, and operands of an `&&` chain that are.
- Variables that the inner condition declares, whose scope grows: fields, properties, types and type parameters with the same name, later declarations, sibling `switch` sections, top-level statements, and local functions that use the name.
- A variable that is now one per block and not one per pass: closures, `ref` locals, pointers, and loops or `goto` back to before the `if`.
- Definite assignment after the joined `if`, constant conditions, unreachable code, and nullable analysis with warnings as errors.
- An `else` that could bind differently, with braces missing at any level, inside loops, `lock` and `using`.
- Things that the outer braces did: `using` declarations, local functions, labels, local and `const` declarations, and when `ref struct` values end.
- Caller information, `[CallerArgumentExpression]` on calls in either condition or the body, and arguments that span lines.
- Text that un-indenting could change: multi-line raw, verbatim and interpolated strings, comments, `#if`, `#region`, `#pragma` and `#line`.
- Enum aliases, volatile fields, properties with side effects, exceptions, and `yield` in the body.
- Mixing several of these.

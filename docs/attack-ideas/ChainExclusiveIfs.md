# Ideas for attacks on Chain Exclusive Ifs

Tried least so far:

- Constants that are equal after conversion: enum aliases and casts, `char` against numbers, signed against unsigned, nullable forms, `-0`, escapes in `char` and `string`, `null` and `default`.
- Comparisons that are not the built-in one: user-defined `==` and conversions, `dynamic`, `object`, type parameters, records, interned and non-interned strings.
- Writes to the variable from elsewhere: `ref`, `out` and `in` parameters and arguments, `ref` locals and returns, pointers, `Unsafe`, spans, `__makeref`, `ref` extension methods, and structs that keep a reference.
- Writes that come later in the source and run earlier: loops, `goto`, `switch` sections, local functions, lambdas, queries, `await`, iterators, and primary constructor parameters.
- Variables that are not what they look like: captured parameters, pattern variables, `foreach` and `using` variables, `static` local functions, properties against fields, and volatile fields.
- A first body that leaves or jumps: `return`, `throw`, `goto`, `goto case`, `continue`, labels, and exceptions caught outside or inside.
- Definite assignment and nullable analysis: variables that both bodies assign, `[DoesNotReturn]`, constant conditions, and warnings as errors.
- Declarations in the bodies and the second condition, and what the second statement's scope becomes as a nested `else`.
- A statement that is itself unbraced, or has an outer `else` after it, `else if` chains in either statement, and `switch` sections.
- `checked` contexts, expression trees, comments, `#if` and `#region` between and inside the statements.
- Mixing several of these.

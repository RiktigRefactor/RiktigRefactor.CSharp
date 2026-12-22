# Ideas for attacks on Extract Non-capturing Lambda / IIFE

Fixed last, so try variants:

- Code that the compiler runs after the selection on a variable: `Dispose`, `DisposeAsync`, the end of `foreach`, `fixed` and `lock`.
- Members that the compiler calls for indices, ranges, slices and list patterns, and how often it calls them.
- A copy that is changed instead of the variable: receivers of `extension(ref …)` blocks, references returned from calls, members of nullable structs that they do not override, patterns that call members, and `ref`-like results stored in between.
- Delegates whose identity shows: elements added through interfaces, builders, spread elements, `+=` on events, dictionary keys, `Delegate.Combine` and `Remove`.

Tried least so far:

- Types at the parameters and the return of the lambda: `ref struct`, `scoped`, pointers and function pointers, `dynamic`, tuple names, nullable annotations, natural types of lambdas and method groups, collection expressions, `default`, `throw`.
- Order of evaluation, when values are read before the lambda is called, and writes by calls in between.
- Definite assignment, `out` variables and pattern variables used after the selection.
- Overload resolution and generic inference that change because an argument is a lambda call instead of the expression.
- Selections in places with special rules: attributes, constants, field initializers, constructor initializers, primary constructors, `catch … when`, `switch` guards, queries, `using`, `lock`, `fixed`, `foreach`, `stackalloc`, async methods and iterators, top-level statements.
- `checked` and `unchecked`, and constants that overflow.
- Union types and extension members.
- `--commit`: with submodules, worktrees, sparse checkouts, `assume-unchanged` files, line-ending filters, or build files with unusual names.
- Mixing several of these.

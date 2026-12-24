# To do

## Remaining work

- Fix behavior changes in experimental refactorings; the finding IDs are in the [review of 2026-12-03](https://github.com/RiktigRefactor/RiktigRefactor.Spec/blob/main/reviews/2026-12-03.md).
  - CS-1: Inline Variable picks another overload.
  - CS-2: Inline Variable changes string identity.
  - CS-5: Extract Variable copies a struct reached through a pointer, so a mutation is lost.
  - CS-6: Extract Object from Arguments loses a mutation of a struct parameter, with public types.
  - CS-7: Introduce Guard Clause on a `dynamic` condition throws at run time.
  - FZ-C1: Introduce Guard Clause deletes a custom `!`, so another branch runs.
  - CS-8: Remove Dead Assignment drops a user-defined or `dynamic` conversion.
  - CS-9: Replace Parameter with Value reorders a user-defined conversion after later arguments.
  - CS-10: Unroll Loop changes lambda identity.
  - CS-11: Extract Constant breaks a `dynamic` lookup of an inherited member.
  - CS2-2: Make Method Static fills a `static virtual` interface slot.
  - CS2-3: Make Method Static breaks calls through a `dynamic` receiver.
- Every refactoring refuses a project with `<Analyzer Remove=...>` or `<PackageReference Remove=...>` in a target (`conditional-source-file`: OpenRA, NServiceBus), and Rename refuses nearly everything in a multi-target project (Polly, Humanizer, NodaTime, Serilog).
  The refactorings that can edit several files (Move Static Member, Make Method Static, Convert Static Method to Instance Method, Replace Duplicate Method with Call, Inline Function, Replace Parameter with Value, Extract Object from Arguments, Reorder Parameters) refuse every file that several target frameworks compile, because they change only one project's copy; `EveryProject` does it for those that edit one file.
  A project that targets Windows cannot be loaded as a solution on Linux (Radarr's `Radarr.csproj`), so the performance benchmark loads Radarr's core project alone.
- Check the 🟡 refactorings for what the pass of 2026-12-22 found in the core ones: `extension(ref …)` receivers, nullable structs that call their value in place, unions that a pattern changes, delegates shared by the code of one type (Convert Static Method to Instance Method, Replace Duplicate Method), and code that another configuration compiles.
- Reorder Parameters: change overrides, interface implementations and partial methods together, which are refused now; and answer the hazards and repeat the adversarial pass until it finds nothing, before it can be more than experimental.
  The first pass, by Claude Sonnet, did not try linked files, several target frameworks, source generators, interceptors, `[UnsafeAccessor]`, interpolated string handlers, or C# 15 features other than `with(...)`.
- Repeat the [adversarial pass](docs/adversarial-pass.md) by another model over Split And-Condition, Join Nested Ifs, Chain Exclusive Ifs, Consolidate Duplicate Conditional Fragments and Move Statement into Branches until a pass finds nothing.
  The [passes so far](docs/hazards.md#adversarial-passes) say what was not tried: source generators, analyzers, conditional items in build files, several projects with different symbols, and very large programs.
- Extract Method and Extract Non-capturing Lambda / IIFE do not go through `RewriteAndVerify`, so check whether they can lose a comment without the warning `comment-lost`.
- Extract Method writes the call without a space when the selection touches a keyword (`return-x`, `else(…)`), and names a nested type of another construction of the enclosing generic class (`P<string>.Inner` in `P<T>`) as `Inner`; both are refused, as `internal-verification-failed` or `would-introduce-errors`.
- Extract Method throws instead of refusing when the selection uses a query's range variable in a generic method (`MethodTypeParameters.Find` asks for its type); `ExtractMethodFuzzTests` finds it in `refuse/lambda-shares-with-query-in-generic-method`.
- Make the [core refactorings](README.md) pass an adversarial test that finds nothing, which is what they still need to be ✅; see the [passes so far](docs/hazards.md#adversarial-passes).
- Accept more where it can be proven. The adversarial tests noted these refusals:
  - Extract Non-capturing Lambda / IIFE: every assignment in a `try` to a variable read outside the selection, primary constructor parameters, and closures that only read a variable that never changes.
  - Both extractions: a variable that the selection declares and a lambda captures, when a label before the selection in its block has a `goto` that can't run after the selection, or when the variable is declared in a block inside the selection, which each run enters again; and in Extract Method, any `goto case` or `goto default` in a `switch` around the selection.
  - Move Static Member: a member whose body uses `typeof` or `nameof` of its own type, a member called in a `let` clause, and `--create-target` when the body needs a `using` alias or `using static`.
  - Move Static Member, from the pass of 2026-12-22: a member of a generic type that does not use the type parameter, `lock (typeof(S))`, and a struct initializer that is `default`.
  - Move Static Member, from the later pass of 2026-12-22: a member with a `static` local function (the call is written `P.L()`), a member of a nested type that uses a sibling without its type (`P.Rate` instead of `OuterP.P.Rate`), `x is P.K ? a : b` when the target is shadowed, and a reference in an interpolation that needs `global::`, which is refused as `internal-verification-failed` when a variable is named `global`.
  - Chain Exclusive Ifs, Consolidate Duplicate Conditional Fragments and Move Statement into Branches: top-level statements, whose list is that of the file and not of a block.
  - Consolidate Duplicate Conditional Fragments and Move Statement into Branches: a branch or statement that shares its line with a brace, and, in Move Statement into Branches with several copies, a named tuple element that the statement declares or a member of an anonymous type.
  - Split And-Condition and Join Nested Ifs: a variable of the condition that a lambda captures, when no `goto` can jump back to before the `if`.
  - Rename: tuple elements, and any name when the program calls a record's synthesized `Equals`, `Deconstruct`, `GetHashCode` or `ToString`.
  - Rename and Move Static Member: nearly all changes in multi-target projects and linked files.
  - Both extractions, from the fifth pass: one `unsafe`, `Unsafe` or `MemoryMarshal` anywhere in the project makes unrelated selections refuse with `ref-or-pointer-across-boundary`, such as a `DateTime` local declared in the selection, `Swap(ref x, ref y)`, `Fill(out s)` and `v.X /= l`; and a local that the selection declares and passes by `ref` or `in` to such code is refused even when nothing uses its address after the selection.
  - Both extractions, for a selection that returns from the function around it: a `using` declaration in the selection, which is disposed at the same point; an async function with its own task type; local functions declared after the selection; and the end of a block nested at the end of the function, such as a branch of the last `if`.
  - Extract Method: a selection that starts with a local function counts that function as one around the selection, so a generic one makes the result fail to compile.
  - Extract Method, from the fifth pass: several statements whose last one has an unbraced body (`int acc = 0; for (...) acc += i;`) give `invalid-selection`, though they are accepted with braces; a primary constructor parameter that is only read (`captured-variable`); an expression-bodied lambda's body in an overloaded call such as `Task.Run(() => expr)` (`binding-would-change`); an argument or tuple with a user-defined implicit conversion, such as `M(GetA(), G())` or `(B, B) t = (a, b)` (`target-typed-expression`); and a call of an extension-block member on a parameter, or a constrained call on a value of a type parameter, refused as a possible reference.
  - Extract Method: a `void` call as an expression body, also of a lambda; `Sum`, `ContinueWith` and `Sort` with a lambda whose result type is the same under every candidate it fits; a lambda in the selection that reads a captured variable that never changes; `nameof` of a type parameter in a generic method; `stackalloc` or `Unsafe.SkipInit` that never leaves the selection; an unknown attribute on the member; `Take(in _field)` in a constructor; assigning a `catch` variable; an input that a lambda captures and that is assigned after its declaration, or that a lambda in the selection stores; an iterator local function wholly in the selection; `goto case` in a selected `switch`; `var (a, b) = o;` with a user `Deconstruct`; a finalizer body; and a lambda or local function in an instance member of a class with a static constructor.
- Extract Non-capturing Lambda / IIFE refuses some ordinary expressions with `internal-verification-failed`, which asks the user to report a bug, such as `k switch { 1 => 1, _ => 2.5f }`, `(a: x, b: 2)`, `t.Length` or `ns?.Length` as a tuple element whose name is inferred, a local function that code before the selection uses and that has the name of a method, a selection with an implicit `this` and a variable named `@this`, a call that returns `(dynamic a, int b)`, and a local function in the selection that has an attribute.

- Make the tool standalone (see [principles](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/correctness-and-refusal-principles.md#standalone)): publish self-contained and single-file, not Native AOT.
  Decide how to load a solution: `MSBuildLocator` against the repo's SDK, or shelling out to `dotnet msbuild` for sources, references and defines.
- Refuse cleanly when the repo uses a language version the bundled analyzer cannot parse, and when the repo's build tool is missing but needed.

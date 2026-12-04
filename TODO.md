# To do

## Remaining work

- Make the [core refactorings](README.md) pass an adversarial test that finds nothing, which is what they still need to be ✅; see the [passes so far](docs/hazards.md#adversarial-passes).
- Rename: refuse to change a string that the compiler or the runtime resolves, when it is written with `nameof` in an attribute (H-6).
  The fourth adversarial pass found that the rename updates the `nameof` and the program then behaves differently:
  - `[DllImport("kernel32.dll", EntryPoint = nameof(GetTickCount64))]`, also through a constant, and `[DllImport(nameof(kernel32))]`: the function or library is not found.
  - `[Conditional(nameof(Flags.DEBUG))]`: the calls disappear.
  - `[CallerArgumentExpression(nameof(Names.cond))]`, where `Names.cond` is not the parameter: the argument becomes null.
- Accept more where it can be proven. The adversarial tests noted these refusals:
  - Extract IIFE: every assignment in a `try` to a variable read outside the selection, primary constructor parameters, and closures that only read a variable that never changes.
  - Move static member: a member whose body uses `typeof` or `nameof` of its own type, a member called in a `let` clause, and `--create-target` when the body needs a `using` alias or `using static`.
  - Rename: tuple elements.
- Extract IIFE refuses some ordinary expressions with `internal-verification-failed`, which asks the user to report a bug, such as `k switch { 1 => 1, _ => 2.5f }` and `(a: x, b: 2)`.

- Make the tool standalone (see [principles](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/principles.md#standalone)): publish self-contained and single-file, not Native AOT.
  Decide how to load a solution: `MSBuildLocator` against the repo's SDK, or shelling out to `dotnet msbuild` for sources, references and defines.
- Refuse cleanly when the repo uses a language version the bundled analyzer cannot parse, and when the repo's build tool is missing but needed.

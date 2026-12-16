# To do

## Remaining work

- Rename refuses a project with `<Analyzer Remove=...>` or `<PackageReference Remove=...>` (`conditional-source-file`: OpenRA, NServiceBus), and nearly everything in a multi-target project (Polly, Humanizer, NodaTime, Serilog).
  A project that targets Windows cannot be loaded as a solution on Linux (Radarr's `Radarr.csproj`), so the performance benchmark loads Radarr's core project alone.
- Make the [core refactorings](README.md) pass an adversarial test that finds nothing, which is what they still need to be ✅; see the [passes so far](docs/hazards.md#adversarial-passes).
- Accept more where it can be proven. The adversarial tests noted these refusals:
  - Extract Non-capturing Lambda / IIFE: every assignment in a `try` to a variable read outside the selection, primary constructor parameters, and closures that only read a variable that never changes.
  - Both extractions: a variable that the selection declares and a lambda captures, when a label before the selection in its block has a `goto` that can't run after the selection, or when the variable is declared in a block inside the selection, which each run enters again; and in Extract Method, any `goto case` or `goto default` in a `switch` around the selection.
  - Move static member: a member whose body uses `typeof` or `nameof` of its own type, a member called in a `let` clause, and `--create-target` when the body needs a `using` alias or `using static`.
  - Rename: tuple elements, and any name when the program calls a record's synthesized `Equals`, `Deconstruct`, `GetHashCode` or `ToString`.
  - All three: nearly all changes in multi-target projects and linked files.
  - Extract Method: a `void` call as an expression body, also of a lambda; `Sum`, `ContinueWith` and `Sort` with a lambda whose result type is the same under every candidate it fits; a lambda in the selection that reads a captured variable that never changes; `nameof` of a type parameter in a generic method; `stackalloc` or `Unsafe.SkipInit` that never leaves the selection; an unknown attribute on the member; `Take(in _field)` in a constructor; assigning a `catch` variable; an input that a lambda captures and that is assigned after its declaration, or that a lambda in the selection stores; an iterator local function wholly in the selection; `goto case` in a selected `switch`; `var (a, b) = o;` with a user `Deconstruct`; a finalizer body; and a lambda or local function in an instance member of a class with a static constructor.
- Extract Non-capturing Lambda / IIFE refuses some ordinary expressions with `internal-verification-failed`, which asks the user to report a bug, such as `k switch { 1 => 1, _ => 2.5f }`, `(a: x, b: 2)`, and a call that returns `(dynamic a, int b)`.

- Make the tool standalone (see [principles](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/principles.md#standalone)): publish self-contained and single-file, not Native AOT.
  Decide how to load a solution: `MSBuildLocator` against the repo's SDK, or shelling out to `dotnet msbuild` for sources, references and defines.
- Refuse cleanly when the repo uses a language version the bundled analyzer cannot parse, and when the repo's build tool is missing but needed.

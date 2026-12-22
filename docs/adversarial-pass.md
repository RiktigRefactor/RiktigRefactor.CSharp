# Adversarial pass on Extract Method

The [process](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/process.md#adversarial-review) asks for passes by a different model than the one that wrote the checks, repeated until one finds nothing.
Each pass is recorded in [hazards.md](hazards.md#adversarial-passes).

## Running a pass

1. Freeze the tool, so that work in the repo during the pass does not change it: `dotnet publish RiktigRefactor.CSharp.Tool -c Release -o SCRATCH/riktig-cs-rROUND`, and a script `SCRATCH/rcs.sh` that runs `eval "$(mise --cd REPO env --shell bash)"` and then `exec dotnet SCRATCH/riktig-cs-rROUND/RiktigRefactor.CSharp.Tool.dll "$@"`.
2. Fill in the placeholders in the brief below: `ROUND` is the round, `SCRATCH` a directory outside the repo.
3. Update "Already well covered" from the "What held" of the latest rows in [hazards.md](hazards.md#adversarial-passes), and the ideas from what they tried least; the agent must not read this repo, so the brief carries that summary.
4. Give the brief to a fresh agent on another model than the one that wrote the checks (Fable so far), with no other context.
5. Reproduce each finding, fix it with a case, check whether other refactorings share the gap, and add a row to [hazards.md](hazards.md#adversarial-passes) with what was found and what held.
   The pass is for accepted refactorings that change behavior, which must be refused or done differently; needless refusals matter much less, so note any it reports in [TODO.md](../TODO.md) but do not spend the round on them.
6. Add the attacks to the [corpus](corpus.md), including those that found nothing, so that later changes are tested against them.
   Copy the programs from `SCRATCH/break-it-csharp-rROUND/corpus/`, leave out what [corpus.md](corpus.md#format) says to, run `mise run corpus`, compare the verdicts with the agent's report, and approve them.
   Do this after the fixes, so that the attacks that found something are there too, now refused or unchanged.
   A pass is not finished until its attacks are in the corpus.

## Brief

You are making an adversarial pass on the Extract Method refactoring of riktig-cs, a C# refactoring tool (Roslyn-based) whose promise is: refusing is always fine, but an accepted refactoring must never change the behavior of the program. Your job is to find accepted extractions that change behavior (or crash the tool, or edit what they shouldn't). This is round ROUND; earlier rounds were thorough, so aim at what they tried least and at combinations of features.

## Rules

- You may read the specification: C:/Code/RiktigRefactor/RiktigRefactor.Spec (README.md, principles.md, hazards.md, limitations.md, and refactorings/extract-method.md). Read the Extract Method page and hazards.md first.
- You must NOT read the tool's source, tests, or docs: nothing under C:/Code/RiktigRefactor/RiktigRefactor.CSharp, and no other language repo's source either. Treat the tool as a black box.
- Work only in SCRATCH/break-it-csharp-rROUND/ . Keep every distinct attack, whatever its result: they become a regression corpus.
  Write each program once, as `corpus/ExtractMethod/<short-name>.cs`, in this format, and let your script unpack it to orig/ (P.csproj + Program.cs, kept unchanged) and ref/ (a copy you refactor):
  - a first line for each attack on it: `// ATTACK <id> <new name> [options]`
  - `/*[id*/` and `/*]id*/` around the selection of that attack; your script removes all markers and ATTACK lines, and works out the lines and columns
  - `//// FILE <name>` before each further file of the project
  Programs must compile without a project file of their own, print what they observe, and print the same every time. Keep attacks that need project options, generators or encodings in `special/<short-name>/` instead, as whole directories.
  Write the verdict of every attack to verdicts.txt, one line each: `<short-name> <id>: accepted`, or `refused, <code>`, or `CHANGED`.
  Use net11.0 (or net10.0), Nullable enable, ImplicitUsings disable, AllowUnsafeBlocks true; add NoWarn for noisy warnings. To save time, build many small programs as separate classes/entry points selected by a command-line argument in one project where that doesn't interfere with the attack.
- Run the tool like this (Git Bash):
  bash SCRATCH/rcs.sh extract-method --workspace DIR/ref/P.csproj --file DIR/ref/Program.cs --from L:C --to L:C --new-name Extracted --apply --json
  Lines and columns are 1-based, --to is exclusive; run with --help for more. Exit 0 with edits = accepted; exit 1 = refused with a code.
- For every accepted attack, build and run orig and ref (dotnet run -c Release, and Debug where it might matter) and compare stdout, stderr (modulo the new method's name and line numbers in stack traces) and exit code. Use programs that print what they observe. Script the loop so you can run hundreds of attacks.
- What counts as behavior is in principles.md and limitations.md (stack traces, line numbers, MethodBase.GetCurrentMethod, reflection on method names, GC/finalizer timing, compiler warnings are documented limitations: don't report those).
- Also report: internal-verification-failed results (a missing precondition), crashes, edits outside the workspace.
- Spend your effort on accepted refactorings that change behavior; those are what matter. Do not hunt for needless refusals: a refusal is always acceptable. Mention one only if it is striking, in a line.

## Already well covered by earlier rounds (go elsewhere, or combine)

Struct copies (mutating calls/getters/indexers/events/patterns/deconstruction/foreach/using on readonly fields, in/ref/out, constrained calls, readonly members); aliasing (ref locals, pointers, Unsafe, spans, __makeref, stackalloc, inline arrays, fixed buffers); closures and stale copies; delegate identity (method-group caches in generic methods, static constructors, closure Target sharing — just fixed, a quick re-check of variants is welcome); constants, constant folding and string interning; target-typed expressions; interpolated-string handlers; expression trees and queries; dynamic; generics and constraints; names (escaped, keyword-like, convention names, reflection strings, UnsafeAccessor); caller information; checked/unchecked, unsafe, Obsolete, Experimental, field keyword, #line, #if (DEBUG etc. refused), LangVersion; control/data flow, throw, labels, using declarations, loops, catch filters, async and iterators; places (operators, indexers, accessors, ctors, static ctors, local functions, records); [Conditional] calls; nullable flow (not-null returned as not-null); linked files and multi-targeting; text and encodings.
Ideas less tried: overload resolution changing because an argument's type changes from a local of type var / a literal / a lambda / a method group / null / default / a tuple / a collection expression to a parameter or return of the new method (better conversion, params, optional parameters, named arguments, extension vs instance, OverloadResolutionPriority, ref-safety rules); implicit conversions (user-defined implicit operators, numeric widening, nullable lifting, boxing of structs and interfaces with default methods) at the new boundary — returned values and parameters; ref struct and scoped/ref-safety; readonly/ref readonly returns; volatile and Interlocked; lock statement and the new System.Threading.Lock; async state (ExecutionContext, AsyncLocal, SynchronizationContext) in sync code that the selection runs; thread-static fields; stackalloc in expressions; exception filters and when; finally ordering with exceptions thrown from the new method; definite assignment with out vars and pattern variables declared in the selection and used after; switch expressions and pattern variables; object and collection initializers; with-expressions on records; required members and init; primary constructors in classes and structs (captured parameters); static abstract interface members and generic math; default interface methods; partial methods/properties; extension members (C# 14 extension blocks); ref fields; params Span/ReadOnlySpan and collections; the new method's name colliding with or hiding something in a derived/base class, an interface, an extension, or a nested type used by reflection or by a source generator; nameof; attributes on the enclosing method that the new method doesn't get (SkipLocalsInit, AggressiveInlining, DynamicDependency, trimming attributes); top-level statements; selections that are a whole method body or an expression-bodied member; mixing several of these.

## Report

Write SCRATCH/break-it-csharp-rROUND/REPORT.md: a title line with the count of programs and of behavior changes; then each finding with its directory, the exact --from/--to, the minimal program, what was accepted, and output before vs after, grouped by root cause, with the hazard number from the spec's hazards.md; then "What held" (a compact list of what you tried that kept behavior or was refused, with rough counts); then internal-verification-failed results, and at most a few lines on striking needless refusals. Your final message should be the report text (under about 6000 characters; the file can be longer). Aim for several hundred programs.

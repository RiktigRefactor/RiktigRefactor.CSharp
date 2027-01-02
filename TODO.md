# To do

## Open decisions

From the [adversarial passes](docs/hazards.md#adversarial-passes) of 2026-12-30.

- Rename and Move Static Member now refuse a string that is the name and nothing else, wherever it is, unless it is only shown or compared (`NamesAsTexts`; see [full names in strings](docs/rename.md#full-names-in-strings)).
  There are no numbers from real projects: it refuses 5 of the 1501 attacks that the two passes had accepted without a change, and all the new rules together refuse 8 of 396 on Rename and 9 of 976 on Move Static Member that the earlier corpus had accepted.
  - ⭐ O1: Keep it, and count on three real projects how many renames and moves it refuses; if too many, widen `TextsForPeople` and what counts as only compared, not the rule.
  - ❌ O2: Go back to the lists of lookups and a warning: the passes got around the lists in 12 ways.
  - ❌ O3: Refuse only in the arguments of calls and attributes of .NET's own libraries: a name that is kept first, in a variable or a field, gets through again.
- The other refactorings that ask `MemberLookups` or `ReflectionLookups.FindMemberAsync` (Reorder Parameters, Make Method Static, Convert Static Method to Instance Method, Replace Duplicate Method with Call, Replace Parameter with Value, Extract Object from Arguments, Inline Function, Introduce Parameter, Remove Unused Returned Value) still go by the lists, and warn at most about a string that is the name.
  The same rule there changed the outcome of 14 of their tests.
  - ⭐ O4: Give them the rule too, each with its own cases, after O1 has numbers.
  - ❌ O5: Leave them: they are experimental, but they share the hole that the passes found.
- A constructor parameter that `System.Text.Json` matches with a property by its name: renaming `b` in `public D(int b) => B = b;` makes `Deserialize<D>` throw (`rt-json-ctor`, `rt-json-ctor2` of the Rename pass).
  - ⭐ O6: Keep it a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access), as serialization by member name: refusing it would refuse a parameter or property of nearly every class with a constructor.
  - ❌ O7: Refuse when the workspace uses `System.Text.Json` on the type: only a type that is named in a call can be seen.

## Design that the passes of 2026-12-30 ask for

- *A name is looked up only where a list says so.*
  `NamesAsTexts`, `FullNamesInTexts` and `NewNameLookups` start from the strings, and list only what is harmless.
  Still lists: `TextsForPeople`; the lookups in which a longer text counts; `NamesMadeFromOtherNames`, which has only what a pass found; and the names of arguments, known only for `InvokeMember` and `CSharpArgumentInfo.Create`.
  Wished: a catalog of every construct where the text of a name affects behavior, made from the sources of .NET and not by hand: every place in `dotnet/runtime` that gives reflection a name that is put together (`"ShouldSerialize" + name`) or the name of a parameter, and every place where Roslyn's lowering and emit read `Symbol.Name`.
  Each entry gets a case, and Rename refuses what a declaration matches in it, also for [generated text](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/refactorings/rename.md#generated-text), below.
- *What the compiler binds is what runs.*
  The runtime resolves some names again, by other rules, such as the property of an attribute's named argument, for which `AttributePropertiesSetByName` refuses any property of that name in a nearer class.
  Wished: for every name that metadata keeps as text (named arguments of attributes, the binders of `dynamic` calls, `[DllImport]`, `[UnsafeAccessor]`), a model of the runtime's lookup that is run before and after, as `DispatchVerifier` does for slots; start from where Roslyn's emit writes a name as a string.
- *The compiler's API answers for every name.*
  It says nothing about a member in the size of a `fixed` buffer; `NamesWithoutMeaning` refuses when a name of the change is written there, in Rename, Move Static Member and what uses `MemberLookups` or `NewNameLookups`.
  Wished: `RewriteVerifier` and `BindingVerifier` treat a name without a symbol, a candidate, a reason or an error as not known, for every name and not only those of the change; and a second witness that does not ask the same API, the comparison of compiled code that Rename has (`CompiledCodeVerifier`), for every refactoring.
  Find out first why `CompiledCodeVerifier` did not catch the size of the buffer in Rename, which is in the metadata.

## Remaining work

### Soundness

- A source generator of the workspace that was edited but not built again still generates what its last build did, so a rename can break what the next build generates.
  Compare the generator with its sources, such as by building it, or by its time, and refuse when it is older.
- The checks of the build files still miss some of what MSBuild reads, so the tool may accept a change that it should refuse.
  These come from reading the code, so start each with a failing test.
  - `BuildFiles` takes an import through `$(VSToolsPath)`, `$(Pkg...)` or `$(MicrosoftNET...)` for one of an installed file, also when the build files give the property a value of their own.
  - `ResourceNames` doesn't look at the metadata `ManifestResourceName`, and compares a `LogicalName` with a property or metadata, such as `$(RootNamespace).Texts.%(Filename)`, as it is written.
  - The build changes the directories in the name of a resource into identifiers, such as `my-texts` into `my_texts`, and `ResourceNames` doesn't.
  - `ResourceLinks` doesn't find the `Link` of a file that comes from another item, as in `Include="@(None)"`, a `LinkBase` in an `ItemDefinitionGroup`, or the files outside the project of a pattern with a property, such as `$(Shared)/*.resx`.
- Check the 🟡 refactorings for unions that a pattern changes, and for a reference that unsafe code keeps from an `in` parameter: only Extract Object from Arguments looks for unsafe code.
  Also for code that another configuration compiles and that does not name what changes, such as a static constructor, which only the core refactorings, Inline Variable and Inline Function look for.
- Go through the reasons to refuse that no test needs, in `RiktigRefactor.CSharp.Tests/Mutations`.
  Add a case or remove the check for:
  - what checks the result: `OperationVerifier` in Rename and Reorder Parameters, `FindCallProblem` and `FindOtherReferenceAsync` of `MethodVerifier`, and the new compile errors in `ExtractionSteps`;
  - the checks of names of Replace Duplicate Method with Call;
  - in Move Static Member, the check of preprocessor directives in the declaration, and in `NewFileBuildInclusion` those of a project that is not restored, has no SDK, has a `Directory.Build.rsp`, or gets a file outside its directory or next to a `.resx`.
- A new type can be found by its full name in a string that is kept first, such as `"App.OrderArguments"` in an array: Extract Object from Arguments and Move Static Member with `--create-target` compare only the simple name, or none.
- Rename does not refuse where [generated text](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/refactorings/rename.md#generated-text) that has the name is visibly used, which the specification's to-do list has for every language, C# first.
  With `record Point(int X);` and `Console.WriteLine(new Point(1));`, renaming `X` to `Y` prints `Point { Y = 1 }` instead of `Point { X = 1 }`, with no refusal and no warning.
  The 60 attacks that show it are in [`docs/attack-ideas/deferred/Rename`](docs/attack-ideas/deferred/Rename); import them into the [corpus](docs/corpus.md) when they are refused.
- Rename does not look in files that are not source for the name of a type or member: a linker descriptor (`TrimmerRootDescriptor`, `ILLink.Descriptors.xml`) or XAML that names it no longer finds it.
  The [specification](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#files-that-are-not-source) asks each repo to list the files it looks in.
- Inline Variable, Remove Dead Assignment, Replace Parameter with Value and the other 🟡 refactorings that remove a use of a variable from a lambda: when it was the last captured parameter or outermost local of the member, the delegates of another lambda that uses only `this` get another `Target`, and can become equal.
  `DelegatesOfThis` finds this for the extractions and Simplify Constant Condition.
- Split Variable accepts a change that reflection can see: with `Item3 = 2; var pair = (Item3, "two"); var read = () => pair;`, the tuple element gets the name of the new variable, because `Item3` could not name it before.
  `KeepsName` looks only for the old name, and `OperationDescriber` leaves out the names of tuple elements.
- `generated-code` is for every refactoring, but only those that call `GeneratedFiles.FindEditedAsync` refuse to edit generated code: Inline Variable changes a file that starts with `// <auto-generated/>`.
  Inline Function, Extract Variable, Extract Constant, Extract Object from Arguments, Make Method Static, Convert Static Method to Instance Method, Replace Duplicate Method with Call, Replace Parameter with Value, Remove Dead Assignment, Remove Unused Using, Return from Each Branch and Unroll Loop do not call it either; move the check into `RewriteAndVerify`.
- Answer hazard H-21 for the other refactorings in [hazards](docs/hazards.md); only Change Comment and Remove Comment have answers.

### Adversarial passes and fuzzing

How to: [adversarial pass](docs/adversarial-pass.md); what was tried: [passes so far](docs/hazards.md#adversarial-passes).

- Rename and Move Static Member need another pass each to keep their ✅: those of 2026-12-30 were not clean.
  Make Rename's after the generated text above is refused; both should try the new rules, and full names in any string (`FullNamesInTexts`).
- The next pass over the core refactorings could try source generators that run in the build, names in resources of a pattern beyond the tests, interceptors, Windows, and large random programs.
- Repeat it by another model, until a pass finds nothing, over:
  - Split And-Condition, Join Nested Ifs, Chain Exclusive Ifs, Consolidate Duplicate Conditional Fragments and Move Statement into Branches; not tried: source generators, analyzers, conditional items in build files, several projects with different symbols, and very large programs;
  - the other experimental refactorings: Extract Variable, Inline Variable, Extract Constant, Remove Dead Assignment, Introduce Guard Clause, Unroll Loop, Return from Each Branch, Inline Function, Replace Parameter with Value, Extract Object from Arguments, Make Method Static, Convert Static Method to Instance Method and Replace Duplicate Method with Call.
    They have no answers in [hazards](docs/hazards.md) yet, and no ideas in `docs/attack-ideas`; Replace Parameter with Value, Extract Object from Arguments and Replace Duplicate Method with Call had only the pass whose author saw the source.
- Have another model make a pass over Simplify Constant Condition and Split Variable; over Replace Condition with Known Value, which had none, before it can get its ✅; and over Change Comment and Remove Comment, whose attacks also belong in the [corpus](docs/corpus.md).
- Fuzz Move Static Member in a fifth project, which the release threshold needs: on `b866a1ef` it was applied 139 times in four, without a breakage.
  GuardClauses would do, once a move to a new class is accepted with several target frameworks: the ten `binding-would-change` refusals there that were checked by hand were all safe, and the message doesn't give the real reason.
- Both extractions accept a selection that then reads an old value when a project that references this one keeps the pointer: for an `override`, a method of an interface or a delegate that gets a variable by `ref` or `in`, such as `taker.Take(ref x)`, `LastingReferences.MayRunUnsafeCode` asks only this project and what it references whether they use unsafe code.
  Ask every project of the solution that references it, and count what a refusal for code that is not loaded would cost.
- Checks that follow a call to the code that it runs, such as `ReachableCode` and `OperationEffects`, go by the method that it names, also when a source generator intercepts the call (`SemanticModel.GetInterceptorMethod`); only `LastingReferences` and `UsesOfThis` look for the one that runs.
  A generator that writes other code in another configuration is not noticed anywhere.
- The compiler makes `new P(1)` where its value goes, so a constructor or setter that keeps a pointer to `this` keeps one to the variable or the argument there; the extractions refuse it (`NewStructs`), but these accept it and change the output:
  - Extract Variable, as in `P p = new P(1);`, `new P(1) is var p`, `new P(1).Read()` or `F(b: new P(1), a: Change())`;
  - Inline Function, when the function returns `new P(x)` or the call passes `new P(1)`;
  - Introduce Parameter, in `P p = new P(1);`;
  - Split Variable, when code reads the old value through the pointer after the second assignment.
- `mise run corpus` fails at random on `attack-csharp-57-pass-context` in both extractions: its attack `h` awaits `Task.Run(() => "s").ConfigureAwait(false)`, which prints `pump` or `pool` depending on whether the task has already ended.
  It also fails with SDK 11.0.101 because attack `g224` of `gen-asynclinq`, in both, is `accepted` in the approved verdicts and now `refused, binding-would-change`; find out why before approving that.

### Habit-hooks findings

- `swallowed-exception` in `BuildLeftovers.Remove`: it catches only two exception types and says why it ignores them; decide whether to report them, which changes behavior, or to snooze it.

### Loading projects

- Every refactoring but Change Comment and Remove Comment refuses a project with `<Analyzer Remove=...>` or `<PackageReference Remove=...>` in a target (`conditional-source-file`: OpenRA, NServiceBus).
- Move Static Member with `--create-target` refuses in every project with several target frameworks (`binding-would-change`), because the command line would write the new file once for each; `EveryCopy` could accept it when the file is created in all of them.
- Target frameworks that a project has only on another platform, such as `net462` on Windows, are not loaded.
- A project that targets Windows cannot be loaded as a solution on Linux (Radarr's `Radarr.csproj`), so the performance benchmark loads Radarr's core project alone.
- `riktig-cs` cannot load Serilog from `test/Serilog.Tests/Serilog.Tests.csproj` ("Project does not contain 'Compile' target"), though `dotnet test` works there.
- `BuildFiles` makes projects refuse that need not be: it reads a `Directory.Build` file that MSBuild doesn't import, because a nearer one doesn't import it, and it can't find an import through a property that the build files define, such as `$(MyDir)`, or that adds to itself, such as `$(CustomAfterMicrosoftCommonTargets);more.targets`.
  Moving it to MSBuild's `ProjectRootElement`, together with `Project.Imports`, ends those refusals.
  This needs MSBuild loaded from the repo's SDK, on a runtime at least as new (`RollForward=LatestMajor`).
  `Imports` leaves out an import whose condition is false in the loaded configuration, so those still have to be found.
- Make the tool standalone (see [principles](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/correctness-and-refusal-principles.md#standalone)): publish self-contained and single-file, not Native AOT.
  Load a solution with the MSBuild of the repo's SDK, which `MSBuildLocator` finds; test first that this works in a single file, and fall back to `dotnet msbuild` for sources, references and defines if not.
- Refuse cleanly when the repo uses a language version the bundled analyzer cannot parse.

### Features

- C# lacks these things that Python has, the most useful for the effort first; the issues have the details and counts:
  1. [Simplify Constant Condition on partly constant conditions](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/75)
  1. [Collapse Else-If](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/76)
  1. [Remove Empty Conditional](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/77)
  1. [`--all` in Extract Constant](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/78)
  1. [`--all` in Extract IIFE](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/79)
  1. [Introduce Guard Clause through `using` and `lock`](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/80)
  1. [Expand Else-If](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/81)
  1. [`--allow-attribute-reads` in Extract Variable](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/82)
  1. [Variables of the caller in Inline Function](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/83)
  1. [Nested `if`s in Return from Each Branch](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/84)

  Two smaller ones have no issue: Move Statement into Branches replacing an empty statement (no use found in four real projects), and whether Split Variable before a `return` is covered (untested).
- Reorder Parameters: change overrides, interface implementations and partial methods together, which are refused now; and answer the hazards and repeat the adversarial pass until it finds nothing, before it can be more than experimental.
  The first pass did not try linked files, several target frameworks, source generators, interceptors, `[UnsafeAccessor]`, interpolated string handlers, or C# 15 features other than `with(...)`.
- Introduce Guard Clause: refuse an `if` without an `else` whose body already leaves, since it is a guard clause already.
  At the end of a loop, `if (problem is not null) { return problem; }` now becomes `if (!(problem is not null)) continue; return problem;`.
- Introduce Guard Clause: write the exact opposite of the condition where there is one, instead of `!(...)`: always for `is` and `is not`, for `==` and `!=` with predefined operators, and for `<`, `>`, `<=` and `>=` with operands that can't be `NaN` or null.
  `Negation` now only removes a `!`; Simplify Negation and Invert If, in the [specification's list](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/TODO.md), need the same.
- Introduce Parameter: accept constructors (10 of 206 methods with a literal), and a literal in a lambda that captures something of its method already.
  Then an expression-bodied method whose expression is evaluated first, and an interpolated string.
  Then an expression that is not a constant in an `async` method, when every call is awaited at once, so that an exception comes out at the same place.
- Remove Unused Returned Value: `allowEarlierRelease`, `async` methods, whose callers have `await`, and methods with an expression body.
- Change Comment and Remove Comment: count in projects that are built how often a source generator reads the file (`code-would-change`), or could where files are not loaded (`conditional-source-file`), as with the interceptors of the SDK for ASP.NET Core, and accept an interceptor whose hash alone changes.
- Replace Condition with Known Value: accept an assignment in another branch of the outer `if`, or after the repeat outside a loop.
  Then a variable that keeps its value in a lambda, and a condition that an `&&`, a `?:` or a loop around the repeat decided.
  `UnchangedVariable`, which it shares with Chain Exclusive Ifs, also refuses a variable that is the condition of a loop, and an object of the program whose inherited method is called, which can't change the variable.
- Decide whether the other refactorings should accept an attribute that the workspace declares, as Extract Method does.
  Make Method Static, Convert Static Method to Instance Method, Reorder Parameters, Extract Object from Arguments, Replace Parameter with Value and Replace Duplicate Method with Call refuse one on the method or a parameter, though they accept one of a library with `framework-may-use`; Move Static Member refuses one that is given the member's `nameof`.
  In this repo, `[Spec]` keeps Make Method Static from any test that has it, and so keeps large test classes from being split with Move Static Member.

### Accept more where it can be proven

Core refactorings:

- Rename:
  - every name in the solution, when a program with top-level statements names its own `Program`, as in `typeof(Program)`, without declaring a `partial class Program` (`binding-would-change`): `BindingVerifier` looks for a token `Program` at the location of the top-level statements;
  - a local whose name is also in a generated file, and any method that a generated file calls (`generated-code`); the first is on common code;
  - tuple elements.
- Both extractions:
  - a variable of the user's own struct, in a project that has unsafe code or uses a compiled package other than .NET's or Roslyn's (`ref-or-pointer-across-boundary`), when a member (`UsesOfThis`):
    - passes `this` or a field by `ref`, `in` or `out` to a method of the project that could be read, as in `Contains(ref this, point)`, or to one of .NET, such as `int.TryParse`; or calls its own method that has such a parameter, as in `Intersects(other, out _)` (19 of 65 structs in MonoGame.Extended);
    - assigns fields in a tuple, as in `(X, Y) = (x, y)` (1 of 62 in ScottPlot), or has an `#if` for a target framework only;
    - belongs to a struct with a field of an unconstrained type parameter, or of a compiled package's struct, such as `Vector2` in 33 of those 65, whose members could be read from its IL;
  - a variable whose type is a type parameter, when a member is called on it only after the selection, outside a loop (`ref-or-pointer-across-boundary`), since nothing can have kept a reference to it before;
  - a read of a property of a mutable struct that also has a setter, such as `public int X { get; set; }` (`struct-mutation-possible`): `StructCopies.IsReadOnly` asks about the setter too;
  - one `unsafe`, `Unsafe` or `MemoryMarshal` anywhere in the project makes unrelated selections refuse with the same code, such as a `DateTime` local declared in the selection, a local of a library's struct (`SymbolRenameOptions` in `RenameInCompilingCodeAsync`), `Swap(ref x, ref y)`, `Fill(out s)` and `v.X /= l`; and a local that the selection declares and passes by `ref` or `in` to such code is refused even when nothing uses its address after the selection;
  - a variable that never changes and that a lambda in the selection captures, when another lambda in or outside the selection captures one too; the `Target` of the delegates could show it;
  - a variable that the selection declares and a lambda captures, when a label before the selection in its block has a `goto` that can't run after the selection, or when the variable is declared in a block inside the selection, which each run enters again; and in Extract Method, any `goto case` or `goto default` in a `switch` around the selection;
  - a method that only reads a struct, called on a variable of a struct type or of a type parameter, such as `first.Area()` (`struct-mutation-possible`), which its body could show; and any `dynamic` operation;
  - for a selection that returns from the function around it: an async function with its own task type; and in a `try`, a variable that the selection writes and that only code before it, or on a path that the `return` ends, reads;
  - an element of a tuple literal that gives it its name, such as `t.Length`, which the call could be given (`Length: …`); and a nested type of another construction of the generic type around the selection (`P<string>.Inner` in `P<T>`), which could be written in full.
- Extract Non-capturing Lambda / IIFE: every assignment in a `try` to a variable read outside the selection, and primary constructor parameters.
- Extract Method:
  - the new name `Add` (`implicit-reference`), on common code;
  - a selection with a `using` declaration that goes to the end of a function that returns nothing (`disposal-would-move`), since nothing runs between the two disposals; the suggestion, to extend the selection to the end of the block, does not help there;
  - a selection that touches a keyword (`return-x`, `else(…)`), which needs a space before the call;
  - a selection that starts with a local function counts that function as one around the selection, so a generic one makes the result fail to compile;
  - several statements whose last one has an unbraced body (`int acc = 0; for (...) acc += i;`) give `invalid-selection`, though they are accepted with braces;
  - a primary constructor parameter that is only read (`captured-variable`);
  - an expression-bodied lambda's body in an overloaded call such as `Task.Run(() => expr)` (`binding-would-change`);
  - an argument or tuple with a user-defined implicit conversion, such as `M(GetA(), G())` or `(B, B) t = (a, b)` (`target-typed-expression`);
  - a call of an extension-block member on a parameter, or a constrained call on a value of a type parameter, refused as a possible reference;
  - a `void` call as an expression body, also of a lambda;
  - `Sum`, `ContinueWith` and `Sort` with a lambda whose result type is the same under every candidate it fits;
  - `nameof` of a type parameter in a generic method;
  - `stackalloc` or `Unsafe.SkipInit` that never leaves the selection;
  - `Take(in _field)` in a constructor, and assigning a `catch` variable;
  - an input that a lambda captures and that is assigned after its declaration, or that a lambda in the selection stores;
  - an iterator local function wholly in the selection, `goto case` in a selected `switch`, and `var (a, b) = o;` with a user `Deconstruct`;
  - a finalizer body, and a lambda or local function in an instance member of a class with a static constructor.
- Move Static Member:
  - an extension method that goes to another namespace, when another project calls it as an extension, on common code;
  - a member whose body uses `typeof` or `nameof` of its own type, a member called in a `let` clause, and `--create-target` when the body needs a `using` alias or `using static`;
  - a member of a generic type that does not use the type parameter, `lock (typeof(S))`, and a struct initializer that is `default`;
  - a member with a `static` local function (the call is written `P.L()`; `would-introduce-errors`), a member of a nested type that uses a sibling without its type (`P.Rate` instead of `OuterP.P.Rate`), `x is P.K ? a : b` when the target is shadowed, and a reference in an interpolation that needs `global::`, which parentheses would allow;
  - a move into or out of a linked file that has an `#if` far from the member (`preprocessor-region`).
- What the passes of 2026-12-30 added refuses more than it must:
  - `AttributePropertiesSetByName`: any property of the name in a class nearer to the attribute's, though the runtime is only misled by one that is private, not static and of the same type (`attr-hidden-named-prot`, `attr2-static-prop`, `attr2-type-differs`, `attr2-generic`, `mix-attr-data` of the Rename pass, in the corpus).
  - `ReflectionLookups` takes every constant in an argument for a name, so `Array.Find(new[] { "Total" }, …)` refuses, in every refactoring that asks it.
  - `NamesMadeFromOtherNames`: `ResetTotal` or `TotalChanged` next to `Total` in a type that no `TypeDescriptor` or `XmlSerializer` ever gets, and every member of an `EventSource`.
  - `NamesWithoutMeaning`: the size of a `fixed` buffer that names another declaration of the same name.
  - Rename, for a string that is the name: a `nameof` of another declaration with the same name. No case covers it.

Experimental refactorings:

- Extract Variable: an expression in an initializer, in a collection expression (`["restore", PathOf("Sample.csproj")]`), or after `&&`, `||`, `??` or `?.`, which is what it refuses most in real projects.
- Extract Variable with several occurrences, one kind at a time and each with a proof:
  - code in one arm of a `switch` with an occurrence only in another, as with the branches of `?:` and `if`;
  - between reads of a property, an assignment of another member (`order.Name = ""` for `order.Total`), a call of a function of the program whose whole body is harmless, and library calls that only read;
  - as the expression, a concatenation of strings, whose copies only `ReferenceEquals` tells apart, a static field that is not `readonly` or not of a built-in type, a parameter that is `in`, `ref` or `out`, a field of a struct in its own members, and calls such as `Math.Max` or `name.Trim()`.
- Inline Variable: a field read whose use is in the first statement of a `checked` or `try` block that comes right after the declaration; a call there would run under other rules.
- Extract Constant, for a collection: a type with a static constructor, which has run before any other code of a class that is not nested; a static initializer that makes a logger or a `Regex`; an `#if` in a file of the type that gives it no static initializer; `string.Join` with an array; a new `List`; a collection expression; and a further occurrence with other spacing.
- Make Method Static: a call through a receiver that may be null or has a constructed generic type.
- Convert Static Method to Instance Method: after Make Method Static, five of six round trips gave other text (`this.`, class names, a method moved to the end of the class), without a change of behavior.
- Chain Exclusive Ifs, Consolidate Duplicate Conditional Fragments, Move Statement into Branches and Introduce Guard Clause: top-level statements; Introduce Guard Clause also the first form with other layouts, which the other forms accept.
- Consolidate Duplicate Conditional Fragments and Move Statement into Branches: a branch or statement that shares its line with a brace, and, in Move Statement into Branches with several copies, a named tuple element that the statement declares or a member of an anonymous type.
- Simplify Constant Condition: a `return;` that is dropped from a lambda, such as one given to `Task.Run`, and a `return` with a value in a lambda whose type is written.
- Split And-Condition and Join Nested Ifs: a variable of the condition that a lambda captures, when no `goto` can jump back to before the `if`.
- Unroll Loop: a lambda that captures only the `for` variable, whose delegates are equal, when nothing compares them.
- Split Variable: an assignment with parentheses around the variable, such as `(x) = 2;`; a variable that a pattern, an `out` argument or a loop declares; and one whose tuple elements or members of an anonymous type are read by a name that the value declares.
- Renames in batch mode that also add code, such as `this.`, still get their edits from Roslyn's tree differ, which can join two edits at random, so that the batch is refused.

### Tool problems found by refactoring this repo with itself

- Extract Method declares `Dictionary<…>? x = …` for a value that is never null, instead of `var` ([result](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/130bba3a0611abf0cdb46563333597a0fa091a9d/RiktigRefactor.CSharp/ExtractMethod/MethodWriter.cs#L35)).
- A multi-line expression that becomes `=>` keeps the old indentation on its later lines ([result](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/130bba3a0611abf0cdb46563333597a0fa091a9d/RiktigRefactor.CSharp/Analysis/MethodTargets.cs#L137-L143)).
- Extract Method can put a `CancellationToken` parameter before others ([input](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/130bba3a0611abf0cdb46563333597a0fa091a9d/RiktigRefactor.CSharp/Rename/RenameRefactoring.cs#L99-L100)).
- Extracting `declaration switch { … _ => (null, null) }` in `ReplaceInOneCopyAsync` is refused as `internal-verification-failed`, not with a specific code ([input](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/130bba3a0611abf0cdb46563333597a0fa091a9d/RiktigRefactor.CSharp/ReplaceParameterWithValue/ReplaceParameterWithValueRefactoring.cs#L75-L80)).
- Move Static Member with `--create-target` puts the new file next to the source member, as documented, even when the target namespace belongs to another folder (moving [`IsWritten`](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/130bba3a0611abf0cdb46563333597a0fa091a9d/RiktigRefactor.CSharp/ExtractObjectFromArguments/ExtractObjectFromArgumentsRefactoring.cs#L276-L280) to `RiktigRefactor.CSharp.Analysis.WrittenNames` would create the file in `ExtractObjectFromArguments/`).
- Replace Duplicate Method with Call can leave an unused `using` (seen in `SplitVerifier.cs`) ([result](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/9a2df39d00e54bdfeb43ea7d1e91bb519c645f6e/RiktigRefactor.CSharp/SplitVariable/SplitVerifier.cs#L3)).
- Move Static Member adds `using`s out of order, and in a file without a `using` for the target namespace writes calls qualified, such as `Analysis.VariableUses.TypeOf(...)` ([order](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/130bba3a0611abf0cdb46563333597a0fa091a9d/RiktigRefactor.CSharp/Analysis/MethodTargets.cs#L1-L6), [qualified](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/130bba3a0611abf0cdb46563333597a0fa091a9d/RiktigRefactor.CSharp/ChainExclusiveIfs/ConstantTest.cs#L39-L41)).
  Replace Duplicate Method with Call also writes such calls, `Infrastructure.CaseRunner.TestsDirectory()` ([result](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/2d1fc8e9b0a036e3362292310aa17c663c5a4b1f/RiktigRefactor.CSharp.Tests/HazardAnswersTests.cs#L47)).
- Introduce Guard Clause drops the braces of the `if`, and leaves no blank line after the guard ([input](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/3d2cb26a8470c2c0726fa49cb3bcb6b067fc1642/RiktigRefactor.CSharp/Rewriting/RewriteVerifier.cs#L155)).
- Make Method Static writes `async static` instead of `static async`, and qualifies calls inside the type itself (previewed on [`RestoreAsync`](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/3d2cb26a8470c2c0726fa49cb3bcb6b067fc1642/RiktigRefactor.CSharp.Tests/ConvertToInstanceMethodCommandTests.cs#L78)).
- Extract Method refuses `line[..n]` of a string as a variable (`selection-is-variable`), though it is a new string ([input](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/2e15b6ae1627c86837a0dc5513968ba32dcc5637/RiktigRefactor.CSharp/IfStatements/Reindentation.cs#L27)).
- Extract Variable refuses `method` as a name (`invalid-identifier`), though it is a keyword only in the target of an attribute ([input](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/2e15b6ae1627c86837a0dc5513968ba32dcc5637/RiktigRefactor.CSharp/MakeMethodStatic/MakeMethodStaticRefactoring.cs#L57)).
- Extract Variable with `--all` refuses `arguments.Source` (`variable-may-change`) in a condition and one branch of a `?:`, for a call in the other branch and one that takes the second occurrence as its argument; neither runs between the two ([input](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/2e15b6ae1627c86837a0dc5513968ba32dcc5637/RiktigRefactor.CSharp.Tool/Batches/BatchCommand.cs#L21-L23)).
- Extract Method writes `private`, also where the `.editorconfig` says `dotnet_style_require_accessibility_modifiers = omit_if_default`.
- Extract Method keeps the old indentation of the braces and arms of a `switch` expression that comes after `&&` ([input](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/blob/2e15b6ae1627c86837a0dc5513968ba32dcc5637/RiktigRefactor.CSharp/Extraction/LastingReferences.cs#L58)).

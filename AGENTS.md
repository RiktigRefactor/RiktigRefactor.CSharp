This repo implements the C# side of RiktigRefactor.
The specification is the source of truth: <https://github.com/RiktigRefactor/riktigrefactor.spec>
Read its `README.md`, `correctness-and-refusal-principles.md`, and the page for the refactoring you are changing before you change behavior.
Soundness comes before completeness: refusing is always acceptable, and wrong output never is.
A refactoring gets its ✅ only by the steps in [hardening.md](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hardening.md).

Don't bother touching line endings and BOMs.
Let `./tidy-code` handle that as needed.

When asked to "build" or "test", run `./build-and-test`.
Also run it automatically before each commit.
Run `./run ARGS` to build the command line from source and run it with those arguments, in the current directory.
For a quick run while working, pass a filter to `./build-and-test`, which hands it to `dotnet test`: `./build-and-test --filter-class "*ExtractMethod*"` runs every test class whose name contains `ExtractMethod` (about 1½ minutes instead of 5), and `--filter-method "*Lambda*"` selects by test name.

## Test cases

Rename cases are directories under `RiktigRefactor.CSharp.Tests/Cases/Rename/` holding `input/` (and `expected/` unless a refusal is expected) as real `.cs` files.
Each case has one `[Fact]` in the matching `*RenameCaseTests.cs` class, which supplies the options, spec citations and expectations through `RenameCase`; there is no `case.json`.
Extract Non-capturing Lambda / IIFE cases work the same way under `RiktigRefactor.CSharp.Tests/Cases/ExtractIife/`, with one `[Fact]` per case in a `*ExtractIifeCaseTests.cs` class using `ExtractIifeCase`, and the selection marked with `/*[*/` and `/*]*/`.
Extract Method cases work the same way under `Cases/ExtractMethod/`, with one `[Fact]` per case in a `*ExtractMethodCaseTests.cs` class using `ExtractMethodCase`, which also takes the new method's name.
Make Method Static, Move Static Member and Convert Static Method to Instance Method cases work the same way under `Cases/MakeMethodStatic/`, `Cases/MoveStaticMember/` and `Cases/ConvertToInstanceMethod/`, with one `[Fact]` per case in the matching `*CaseTests.cs` class using its `*Case` record, and the member marked with the cursor `/*|*/`.
Replace Duplicate Method with Call cases work the same way under `Cases/ReplaceDuplicateMethod/`, with one `[Fact]` per case in `ReplaceDuplicateMethodCaseTests` using `ReplaceDuplicateMethodCase`, the method to keep marked with `/*keep:|*/` and the duplicate with the cursor `/*|*/`, each on its declaration or a reference.
Reorder Parameters cases work the same way under `Cases/ReorderParameters/`, in the `*ReorderParametersCaseTests.cs` classes using `ReorderParametersCase`, with the cursor `/*|*/` on the function or a call of it.
Split And-Condition, Join Nested Ifs, Chain Exclusive Ifs, Consolidate Duplicate Conditional Fragments and Move Statement into Branches cases work the same way under `Cases/SplitAndCondition/`, `Cases/JoinNestedIfs/`, `Cases/ChainExclusiveIfs/`, `Cases/ConsolidateConditionalFragments/` and `Cases/MoveStatementIntoBranches/`, in the `Success*CaseTests.cs` and `Refusal*CaseTests.cs` classes, with the cursor `/*|*/` on the `if` or, for the last one, on the statement.
Simplify Constant Condition and Split Variable cases work like these, under `Cases/SimplifyConstantCondition/` and `Cases/SplitVariable/`; Split Variable names the new variable `second`.
Refactorings other than Rename and Extract Non-capturing Lambda / IIFE rewrite code through `Rewriting/RewrittenSolution`, which maps original text through the edits so `RewriteVerifier` can check every name, and share `CaseRunner` in the tests.
Every input and expected file set is a complete program that asserts something about the code being refactored, so the assertion fails if the refactoring changes that code's behavior; printing is not an assertion, and the runner does not compare output before and after (only `EveryPlaceTests` does).
`EveryPlaceTests` tries the proven refactorings at a sample of the places in larger programs under `Cases/EveryPlace/`; run it with `RIKTIG_EVERY_PLACE=1` to try all of them after changing one of these refactorings.
`ExtractMethodFuzzTests` tries Extract Method at every place of every case input that is one runnable file, and is skipped unless `RIKTIG_FUZZ_EXTRACT_METHOD=1`; run it after changing Extract Method or the extraction it shares.
`IfStatementFuzzTests` tries the refactorings in `RiktigRefactor.CSharp/IfStatements` and their neighbors at every `if` of the case inputs and the corpus, and is skipped unless `RIKTIG_FUZZ_IF_STATEMENTS=1`; run it after changing one of them.
`MutationTests` takes each reason to refuse out of the library in turn and checks that a test fails without it; run it on a refactoring after changing its checks, such as `RIKTIG_MUTATIONS=InlineVariable ./build-and-test --filter-class "*MutationTests"`, or the *Mutations* workflow for all.
It compares the reasons that no test needs with the approved ones in `Mutations/`; add a case for each new one, and approve it only when another check refuses the same or it guards against a bug of the tool.
To create the `expected/` directory for a new case, run the tests once with `RIKTIG_WRITE_EXPECTED=1`, then read the output and confirm it is correct and behavior-preserving before keeping it.
Edge cases call `.NaiveShouldFail()` so the tests prove the assertion can detect the problem.

`mise run corpus` repeats the attacks of earlier adversarial passes; run it before you push a change to what a refactoring accepts or how it edits.
After an adversarial pass, add its attacks to the corpus; see [docs/adversarial-pass.md](docs/adversarial-pass.md) and [docs/corpus.md](docs/corpus.md).

## Adding a refactoring

Merge a narrow first version, which refuses whatever it need not accept yet, and widen it in later pull requests.
Before you fix the design, count on three real projects how often it would apply and why it would refuse, and put the numbers into the pull request.

`git grep IntroduceParameter` and `git grep introduce-parameter` find every place that has to know about a refactoring.
Answer every hazard in `docs/hazards.md`, and explain each new code in `CodeExplanations`.

Before each push, run the tests that go through all refactorings, and raise the number that they expect: `./build-and-test --filter-class "*InputErrorsTests" --filter-class "*ExperimentalRefactoringsTests" --filter-class "*CodeExplanationsTests" --filter-class "*HazardAnswersTests"`.

## Secrets

Always obscure API keys and other secrets, especially in saved screenshots.

## C #

A `switch` should only ever have a single statement in a case.
If it's going to be more than that, extract.

Avoid ternary (`?:`) except for very simple cases.

Don't use `sealed` on classes or records.

The most important thing about a name is that it not be misleading.
A reader should never need to look at how a variable or method is used/implemented to understand what it represents.
It is OK to make the name long to achieve this.
If you see a comment explaining what a function or variable does/is, rename it to make it more obvious.

## Committing

Before committing, run `./build-and-test`.
If the change has more than one thing going on, split it into multiple commits, each with a clear purpose.
Especially separate refactoring from behavior changes.
See [CONTRIBUTING.md](CONTRIBUTING.md) for the commit notation convention.

## Cloud sessions

- `gh pr create` is blocked in cloud sessions (it uses GraphQL).
  Open pull requests with `gh api repos/OWNER/REPO/pulls -f title=... -f head=... -f base=main -f body=...`.
- Cloud sessions reach the network only through an allowlisting proxy.
  Hosts needed: NuGet (`api.nuget.org`, `*.nuget.org`), PyPI (`pypi.org`, `files.pythonhosted.org`), and LLVM (`apt.llvm.org`, `github.com` for LLVM release downloads).
- Cloud sessions need both the .NET 11 SDK and the .NET 10 runtime, because the tests target `net10.0`.

## After every task

At the end of every task report on all of these, briefly:

- Skills used: name them.
- Skill gaps: if a skill you wished existed would have helped, propose one, even briefly.
- Prompt feedback: one concrete way the request could have been made more effectively this time — skip it only if there's genuinely nothing worth saying.
- Questions, ideas, concerns: surface them as they come up, not just at the end.
- Changes to your skills and instructions that would reduce token usage or improve efficiency.

Treat this end-of-task report as mandatory, like a checklist item — don't let it get crowded out by concise-output-style guidance; it's a small fixed addition, not a violation of terseness.

Never use Claude Code's persistent memory system for this project.
Durable guidance (conventions, process corrections, preferences) belongs in-repo instead — this file or a skill — so it's visible in version control and to every contributor, not just stored privately for one user.

## Decisions

When you need input on a decision:

- First, pick the option you think is best and propose it. Start that message with `⭐ 1:`
- Also list the alternatives you rejected, each with a brief reason why. Start each with `❌ n:`

Then have a discussion.
This formatting applies every time you present a decision, even a quick one — don't let a short or informal-feeling exchange skip it.

- Think before coding. State assumptions, surface tradeoffs, push back when warranted.
- Simplicity first. Minimum code that solves the problem. Nothing speculative.
- Surgical changes. Touch only what you must. Clean up only your own mess.
- Goal-driven execution. Define success criteria. Loop until verified.

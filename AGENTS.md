This repo implements the C# side of RiktigRefactor.
The specification is the source of truth: <https://github.com/RiktigRefactor/riktigrefactor.spec>
Read its `README.md`, `correctness-and-refusal-principles.md`, and the page for the refactoring you are changing before you change behavior.
Soundness comes before completeness: refusing is always acceptable, and wrong output never is.
A refactoring gets its ✅ only by the steps in [hardening.md](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hardening.md).

Don't bother touching line endings and BOMs; `./tidy-code` handles them as needed.

When asked to "build" or "test", run `./build-and-test`.
Also run it automatically before each commit.
For a quick run while working, pass it a filter for `dotnet test`: `--filter-class "*ExtractMethod*"` (about 1½ minutes instead of 5) or `--filter-method "*Lambda*"`.
`./run ARGS` builds the command line from source and runs it with those arguments, in the current directory.

## Test cases

Cases are directories under `RiktigRefactor.CSharp.Tests/Cases/<Refactoring>/`, holding `input/` (and `expected/` unless a refusal is expected) as real `.cs` files.
Each case has one `[Fact]` in the matching `*<Refactoring>CaseTests.cs` class, which supplies the options, spec citations and expectations through a record such as `RenameCase`, `CursorCase` or `CommentCase`; there is no `case.json`.
Comments mark the location: `/*[*/` and `/*]*/` the selection, `/*|*/` the cursor, and `/*keep:|*/` the method that Replace Duplicate Method with Call keeps.

- Consolidate Duplicate Conditional Fragments has its cases under `ConsolidateConditionalFragments`.
- Split Variable names the new variable `second`.
- For Change Comment and Remove Comment, the test gives the text of the comment with `Selecting`, because a selection marker is a comment itself; `EveryCommentTests` changes and removes every comment of several directories of cases.

Refactorings other than Rename and Extract Non-capturing Lambda / IIFE rewrite code through `Rewriting/RewrittenSolution`, which maps original text through the edits so `RewriteVerifier` can check every name, and share `CaseRunner` in the tests.

Every input and expected file set is a complete program that asserts something about the code being refactored, so the assertion fails if the refactoring changes that code's behavior; printing is not an assertion, and the runner does not compare output before and after (only `EveryPlaceTests` does).
Edge cases call `.NaiveShouldFail()` so the tests prove the assertion can detect the problem.
To create the `expected/` directory for a new case, run the tests once with `RIKTIG_WRITE_EXPECTED=1`, then read the output and confirm it is correct and behavior-preserving before keeping it.

These are skipped unless their variable is `1`; the *Fuzz* workflow runs them every night:

| Tests | Variable | Try | Run after changing |
| --- | --- | --- | --- |
| `EveryPlaceTests` | `RIKTIG_EVERY_PLACE` | the proven refactorings at every place of larger programs under `Cases/EveryPlace/` | one of them |
| `ExtractMethodFuzzTests` | `RIKTIG_FUZZ_EXTRACT_METHOD` | Extract Method at every place of every case input that is one runnable file | Extract Method or the extraction it shares |
| `IfStatementFuzzTests` | `RIKTIG_FUZZ_IF_STATEMENTS` | the refactorings in `RiktigRefactor.CSharp/IfStatements` and their neighbors at every `if` of the case inputs and the corpus | one of them |

`MutationTests` takes each reason to refuse out of the library in turn and checks that a test fails without it; run it on a refactoring after changing its checks, such as `RIKTIG_MUTATIONS=InlineVariable ./build-and-test --filter-class "*MutationTests"`, or the *Mutations* workflow for all.
It compares the reasons that no test needs with the approved ones in `Mutations/`; add a case for each new one, and approve it only when another check refuses the same or it guards against a bug of the tool.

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

A `switch` case should only ever have a single statement; extract if it needs more.

Avoid ternary (`?:`) except for very simple cases.

Don't use `sealed` on classes or records.

The most important thing about a name is that it not be misleading.
A reader should never need to look at how something is used or implemented to understand what it represents; a long name is OK.
If a comment explains what a function or variable does or is, rename it instead.

## Committing

Before committing, run `./build-and-test`.
Give each commit one clear purpose; especially separate refactoring from behavior changes.
See [CONTRIBUTING.md](CONTRIBUTING.md) for the commit notation convention.

## Cloud sessions

- `gh pr create` is blocked in cloud sessions (it uses GraphQL).
  Open pull requests with `gh api repos/OWNER/REPO/pulls -f title=... -f head=... -f base=main -f body=...`.
- Cloud sessions reach the network only through an allowlisting proxy.
  Hosts needed: NuGet (`api.nuget.org`, `*.nuget.org`), PyPI (`pypi.org`, `files.pythonhosted.org`), and LLVM (`apt.llvm.org`, `github.com` for LLVM release downloads).
- Cloud sessions need the .NET 11 SDK.

## Memory

Never use Claude Code's persistent memory system for this project.
Durable guidance (conventions, process corrections, preferences) belongs in this file or a skill, where every contributor sees it.

## Decisions

When you need input on a decision:

- First, propose the option you think is best, starting with `⭐ 1:`
- Also list the alternatives you rejected, each with a brief reason, starting with `❌ n:`

Then have a discussion.
Use this formatting every time, even for a quick or informal decision.

- Think before coding. State assumptions, surface tradeoffs, push back when warranted.
- Simplicity first. Minimum code that solves the problem. Nothing speculative.
- Surgical changes. Touch only what you must. Clean up only your own mess.
- Goal-driven execution. Define success criteria. Loop until verified.

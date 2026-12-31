# The attack corpus

The corpus keeps the programs that [adversarial passes](adversarial-pass.md) wrote to break the refactorings, including the ones that failed to.
What a refactoring handles today can break when a rule is relaxed or a check is rewritten, so the attacks are repeated instead of being invented again.

## Running it

```shell
mise run corpus
```

It takes five to ten minutes on two cores, so `./build-and-test` skips it; CI runs it every night.
Run it before you push a change to what a refactoring accepts or how it edits.
To run one refactoring, use `RIKTIG_CORPUS=1 ./build-and-test --filter-method "*CorpusTests.Rename"`.

Each program is compiled and run before and after each attack on it:

- An accepted attack whose program no longer compiles, or does something else, fails the test.
  Fix the refactoring; there is no way to approve it.
- Otherwise the verdicts are compared with `CorpusTests.*.verified.txt`: `accepted`, or `refused` with its codes.
  A difference is not always a bug, but it must be reviewed.
  When a refusal becomes accepted, check that there is an argument for why it is safe; when it is right, approve the new file.

## Format

The programs are in `RiktigRefactor.CSharp.Tests/Corpus/<refactoring>/`, one file per program:

```csharp
// ATTACK a Renamed
// ATTACK b Other
using System;
class P
{
    static int /*@a*/Count;
    static void Main() => Console.WriteLine(/*@b*/Helper.Twice(Count));
}
//// FILE Helper.cs
static class Helper { public static int Twice(int x) => 2 * x; }
```

- `// ATTACK <id> <argument> [options]` is one use of the refactoring.
  The argument is the new name, the destination type, or `-` for a refactoring that takes neither.
  The options are those of the command line.
- `/*@id*/` marks a position, and `/*[id*/` and `/*]id*/` a selection.
- `//// FILE <name>` starts another file of the same project; what comes before the first one is `Program.cs`.

A program must compile on its own, print what it observes, and print the same every time.
It runs inside the test process, so it must not end the process, overflow the stack, or replace `Console.Out`.

`mise run attack -- import` adds the programs of a [pass](adversarial-pass.md) and leaves out the ones it can tell do not belong.

Leave out:

- Attacks that need a project file, build options, a source generator or another encoding, which the runner does not have.
  When one finds something, it gets a workspace or command test.
- Changes of behavior that are documented [limitations](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md).
- Changes of behavior that are not fixed yet, because they wait for work or a decision in [TODO.md](../TODO.md), which names them.
  Their programs are kept whole in `docs/attack-ideas/deferred/<refactoring>/`, which nothing runs; when the refactoring refuses them, put them into the `corpus/<refactoring>/` of a new directory and import that.
- Programs that repeat another one exactly.
  One that differs only in layout or line endings is another attack.

Every behavior change that a pass finds also gets a test case of its own, which explains the hazard and runs on every build.

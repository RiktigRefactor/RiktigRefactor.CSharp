# Adversarial passes

The [process](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hardening.md#5-adversarial-pass) asks for passes by a different model than the one that wrote the checks, repeated until one is clean.
Each pass is recorded in [hazards.md](hazards.md#adversarial-passes).
`mise run attack` does the parts that need no judgment.

## Running a pass

1. Prepare it, for any refactoring but Remove Unused Using, such as `Rename` or `ExtractMethod` (a wrong name lists them all), in a new directory outside the repo:

   ```shell
   mise run attack -- start ExtractMethod ../passes/method-2026-12-22
   ```

   This freezes the tool, so that work in the repo during the pass does not change it, copies the pages of the specification that the attacker may read, and writes `brief.md`.
   The brief has what held in earlier passes, from [hazards.md](hazards.md#adversarial-passes), and the ideas in [attack-ideas](attack-ideas); add ideas there first if you have any.
   The name of the directory becomes the prefix of the programs in the corpus.
1. Give the brief to a fresh agent on another model than the one that wrote the checks (Fable so far), with no other context.
   To attack several refactorings at once, prepare a directory and start an agent for each.
1. Reproduce each finding, and before fixing it, write down what the code assumed that is not true, and which other findings and refactorings share that assumption.
   Fix the assumption where that fits in the pass, and otherwise refuse everything that relies on it, with a case, and put the design that is missing into [TODO.md](../TODO.md).
   A fix that adds the reported shape to a list invites the next pass to find the next shape.
   The pass is for accepted refactorings that change behavior, which must be refused or done differently; needless refusals matter much less, so note any it reports in [TODO.md](../TODO.md) but do not spend the pass on them.
1. Add the attacks to the [corpus](corpus.md), including those that found nothing, so that later changes are tested against them:

   ```shell
   mise run attack -- import ../passes/method-2026-12-22
   ```

   This tries every attack again with the fixes, and adds nothing while one still changes behavior.
   Pass `--limitation PROGRAM/ID` for each that shows a documented [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md), and for each that only changes what its option allows, such as caller information.
   One that is neither, and is not fixed in this pass, is passed the same way, but only after its program is copied to `docs/attack-ideas/deferred/` and [TODO.md](../TODO.md) names it, as the [corpus](corpus.md#format) says; the pass is then not clean.
   Programs that do not compile, do something else each time, or are in the corpus already are left out.
   Attacks in `special/`, which need a project of their own, are not imported; one that found something gets a workspace or command test.
1. Run `mise run corpus`, compare the new verdicts with `verdicts.*.txt` in the directory of the pass, and approve them.
1. Complete the row that `import` printed, and add it to [hazards.md](hazards.md#adversarial-passes).
   Keep its form, because the next brief is made from it: `on <refactoring> only` in the second column, or leave that out for a pass on all of them, and `What held:` followed by what was tried and held, up to the end of the row.

A pass is not finished until its attacks are in the corpus.

## Checking attacks

The attacker runs `check` from its frozen copy; in the repo, `mise run attack -- check DIRECTORY` tries the same attacks on the current code.
It compiles and runs each program before and after, in one process, which takes about a minute for a thousand attacks.
The verdicts are those of the [corpus](corpus.md), and for each attack that changes behavior, `details/` has the output before and after and the changed program.

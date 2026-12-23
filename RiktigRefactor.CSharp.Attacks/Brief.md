# Attack {TITLE}

You are making an adversarial pass on the {TITLE} refactoring of riktig-cs, a C# refactoring tool.
Its promise: it may always refuse, but a refactoring that it accepts never changes what the program does.
Find accepted refactorings that change behavior, crash the tool, or edit what they shouldn't.

## Rules

- Read the specification in `{DIRECTORY}/spec` first: `refactorings/{SPEC_PAGE}`, `behavior-change-hazards.md`, `correctness-and-refusal-principles.md` and `limitations.md`.
- Treat the tool as a black box.
  Do not read or decompile its source, tests or docs, there or in any other repo.
- Work only in `{DIRECTORY}`.
- Behavior is what `correctness-and-refusal-principles.md` says it is; do not report what `limitations.md` documents, such as reflection by name, stack traces and line numbers.
- Do not hunt for needless refusals.
  Mention one only if it is striking.

## Attacks

Write each program once, as `{DIRECTORY}/corpus/{NAME}/SHORT-NAME.cs`, and keep all of them, whatever they show: they become a regression corpus.

```csharp
// ATTACK a {EXAMPLE_ARGUMENT}
using System;
class P
{
    static int Twice(int x) => 2 * x;
    static void Main() { var count = 1; Console.WriteLine({EXAMPLE}); }
}
//// FILE Other.cs
class Q { }
```

- The first lines are `// ATTACK ID ARGUMENT [options]`, one for each attack on the program.
  An ID is letters, digits and `_`.
  The argument is {ARGUMENT}.
  Options: {OPTIONS}.
- Mark the place of each attack with {MARKER}.
- `//// FILE NAME` starts another file of the same project.
- A program must compile without a project file of its own, print what it observes, and print the same every time.
  Nothing is `using`ed implicitly; nullable is enabled and unsafe code allowed.
- It runs inside the checker's process, so it must not end the process, overflow the stack, or replace `Console.Out`.

Try them after each batch:

```shell
{DOTNET} {DIRECTORY}/checker/RiktigRefactor.CSharp.Attacks.dll check {DIRECTORY}
```

- It compiles and runs every program before and after each attack, and lists the ones to look at.
  Add `--only TEXT` to try only the programs whose name contains the text.
- `verdicts.{NAME}.txt` has the verdict of every attack, and `details/{NAME}/` the output before and after and the changed program, for each `CHANGED` or `CRASHED`.
- `CHANGED` can also mean that the option you passed allows the change, or that it is a documented limitation; check that first.
- Fix programs that do not compile: they test nothing.

Aim for several hundred attacks, many small programs rather than a few large ones.

## Attacks that need a project of their own

The checker compiles for .NET 10 with the default options of a console program.
For project options, several projects, source generators, encodings, a newer runtime or language preview, make a directory for each in `{DIRECTORY}/special/`, with `orig/` that you leave unchanged and `ref/` to refactor, restore both (`dotnet restore`; without it, the tool sees a program full of errors and refuses), and run the tool itself:

```shell
{DOTNET} {DIRECTORY}/tool/RiktigRefactor.CSharp.Tool.dll {COMMAND_LINE} --workspace P.csproj --file Program.cs --apply --json
```

Lines and columns are 1-based, and `--to` is exclusive.
Exit code 0 means accepted, 1 refused with a code, and 2 an error.
Then build and run both, and compare the output and exit code.

Confirm every finding this way too, with a real build, before you report it.

## What held in earlier passes

Go elsewhere, or combine these.

{WHAT_HELD}

## Ideas

{IDEAS}

## Report

End with a report under about 6000 characters, also saved as `{DIRECTORY}/REPORT.md`:

1. The number of attacks and of ways to change behavior.
1. Each finding, one for each root cause, with the smallest program, its attack, the output before and after, and the hazard number from `behavior-change-hazards.md`.
1. Every refusal with `internal-verification-failed`, which is a missing check, and every crash.
1. What held: a compact list of what you tried, with rough counts.
1. What you did not cover.

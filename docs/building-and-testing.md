# Building and testing

Install [Git](https://git-scm.com/) and [Mise](https://mise.jdx.dev/), which provides the .NET SDK pinned in `global.json`, and run `./build-and-test` (on Windows, `build-and-test.cmd`, which needs Git for Windows).
Run `./tidy-code` to format the code and update the Markdown snippets, as CI does in a workflow of its own.

Test cases live in `RiktigRefactor.CSharp.Tests/Cases`, in the [format defined by the specification](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/test-case-format.md).
Every input and expected program is compiled and run, and edge cases must fail under a deliberately naive rename.
[AGENTS.md](../AGENTS.md#test-cases) says where they are, and which fuzz tests to run after which change.

`mise run corpus` repeats the attacks of earlier [adversarial passes](adversarial-pass.md); see [the attack corpus](corpus.md).

## Code smells

`mise run habit-hooks` reports code smells with [Habit Hooks](https://github.com/habit-hooks/habit-hooks), configured in `.habit-hooks/config.toml`.
Pass options after `--`, for example `mise run habit-hooks -- --branch main` for only the files that changed since `main`.
On Windows it needs the Visual C++ runtime; without it, the `jscpd` sensor fails and the run is reported as incomplete.

## Publishing

Every push to `main` builds the NuGet and npm packages and uploads them as workflow artifacts, but publishes nothing.
`./release` publishes what `main` on `origin` holds, not your local commits; it needs a GitHub login, by `mise exec -- gh auth login` once.

- `./release prerelease` runs the workflows `prerelease.yml` (nuget.org, as `0.1.1-ci.9`) and `npm-publish.yml` (npm, as `0.1.1-main.9`).
- `./release 0.2.0` releases to both: it pushes the tag `v0.2.0`, and fails if the tag exists.

[MinVer](https://github.com/adamralph/minver) computes the version from the tags.
For nuget.org, both use `.github/workflows/_publish.yml`, with [NuGet trusted publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing) instead of a stored API key.
It needs a trusted publishing policy on nuget.org, and a `NUGET_USER` repository variable naming the nuget.org profile that owns the policy.

### Citing the C# specification

Every test case lists the sections it covers in its `spec` field, written as `C# spec §<number> <title>`, for example `C# spec §12.6.4 Overload resolution`.
The numbers and titles follow the draft published at [learn.microsoft.com](https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/), which is the `alpha-v13` branch of [csharpstandard](https://github.com/dotnet/csharpstandard).
Features that are not in the standard yet are cited as `C# feature: <name>`.

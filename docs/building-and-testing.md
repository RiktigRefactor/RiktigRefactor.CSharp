# Building and testing

Install [Git](https://git-scm.com/) and [Mise](https://mise.jdx.dev/).
Mise provides the .NET SDK pinned in `global.json`, so nothing else needs to be installed:

```shell
./build-and-test
```

`build-and-test` builds and runs every test case; `build-and-test.cmd` does the same on Windows through Git for Windows' Bash.
Run `./tidy-code` to format the code.
CI formats the code and updates the Markdown snippets in separate workflows.

The projects target .NET 10, and the tests roll forward to the runtime of the SDK.
`mise run build-and-test-on-dotnet-10` installs the .NET 10 runtime and runs the tests on it, as CI also does.
The runtime stays installed, so later runs of `./build-and-test` use it too.

Test cases live in `RiktigRefactor.CSharp.Tests/Cases`, in the [format defined by the specification](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/test-case-format.md).
Every input and expected program is compiled and run, and edge cases must fail under a deliberately naive rename.

`mise run corpus` repeats the attacks of earlier adversarial passes; see [the attack corpus](corpus.md).
`RIKTIG_FUZZ_IF_STATEMENTS=1 ./build-and-test --filter-class "*IfStatementFuzzTests"` tries the refactorings of `if` statements at every `if` of those programs and of the test cases, and checks that the results print the same; run it after changing one of them.
`mise run attack` prepares a new pass, tries its attacks, and adds them to the corpus; see [adversarial passes](adversarial-pass.md).

## Code smells

`mise run habit-hooks` reports code smells with [Habit Hooks](https://github.com/habit-hooks/habit-hooks), configured in `.habit-hooks/config.toml`.
Pass options after `--`, for example `mise run habit-hooks -- --branch main` for only the files that changed since `main`.
On Windows it needs the Visual C++ runtime; without it, the `jscpd` sensor fails and the run is reported as incomplete.

## Publishing

Every push to `main` builds the NuGet and npm packages and uploads them as workflow artifacts, but publishes nothing.
`./release` publishes what `main` on `origin` holds, not your local commits.
To publish a prerelease such as `0.1.1-ci.9`:

```shell
./release prerelease
```

It runs the workflows `prerelease.yml`, which publishes to nuget.org, and `npm-publish.yml`, which publishes to npm, as `0.1.1-main.9`.
Starting them needs a GitHub login: run `mise exec -- gh auth login` once.
To release to both, give the version:

```shell
./release 0.2.0
```

It pushes the tag `v0.2.0`, which starts the release, and fails if the tag exists.

[MinVer](https://github.com/adamralph/minver) computes the version from the tags.
For nuget.org, both cases use `.github/workflows/_publish.yml`.

Publishing uses [NuGet trusted publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing), so there is no stored API key.
It needs a trusted publishing policy on nuget.org, and a `NUGET_USER` repository variable naming the nuget.org profile that owns the policy.

### Citing the C# specification

Every test case lists the language-specification sections it covers in its `spec` field, written as `C# spec §<number> <title>`, for example `C# spec §12.6.4 Overload resolution`.
The numbers and titles follow the C# standard draft published at [learn.microsoft.com](https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/), which comes from the [csharpstandard](https://github.com/dotnet/csharpstandard) repository, at its `alpha-v13` branch, which is the one learn.microsoft.com currently renders from (see the `original_content_git_url` metadata on those pages).
Features that are not in the standard yet are cited as `C# feature: <name>`.

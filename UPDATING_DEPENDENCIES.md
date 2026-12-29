# Updating dependencies

Dependabot ([.github/dependabot.yml](.github/dependabot.yml)) updates the NuGet packages, the .NET tools, `global.json`, the npm packages and the GitHub Actions.
Update these by hand:

- `.mise.toml`: Node, jscpd and uv.
  Then run `mise lock` to update `mise.lock`.
- The .NET 10 runtime, pinned in the `build-and-test-on-dotnet-10` task of `.mise.toml`.
- `habit-hooks` and `habit-hooks-csharp`, pinned in the `habit-hooks` task of `.mise.toml`.
- `TargetFramework` in [Directory.Build.props](Directory.Build.props).
- The major version of npm that [npm-publish.yml](.github/workflows/npm-publish.yml) installs.

The projects in `perf/config.json` are pinned to commits so that timings stay comparable; they are not updates to make.

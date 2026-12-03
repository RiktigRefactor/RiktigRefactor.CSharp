# To do

## Remaining work

- Make the tool standalone (see [principles](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/principles.md#standalone)): publish self-contained and single-file, not Native AOT.
  Decide how to load a solution: `MSBuildLocator` against the repo's SDK, or shelling out to `dotnet msbuild` for sources, references and defines.
- Refuse cleanly when the repo uses a language version the bundled analyzer cannot parse, and when the repo's build tool is missing but needed.

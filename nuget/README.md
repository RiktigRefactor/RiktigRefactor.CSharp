# RiktigRefactor for C #

Behavior-preserving refactorings for C#, built for AI agents: `riktig-cs` refuses when it cannot prove that a change is safe.

It needs the .NET SDK 11 or later, to run it.
Your project can use an older SDK, 8 or later, and does not have to change.

```shell
dotnet tool install -g RiktigRefactor.CSharp.Tool
riktig-cs install
riktig-cs rename --workspace App.sln --file src/Order.cs --at 12:5 --new-name count
```

`riktig-cs install` prints instructions to give your AI agent.

See the [main README](https://github.com/RiktigRefactor/RiktigRefactor.CSharp#readme) for details.

# RiktigRefactor.CSharp

**Safe refactoring, built for AI agents.**

[![Build and test](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/actions/workflows/build-and-test.yml/badge.svg)](https://github.com/RiktigRefactor/RiktigRefactor.CSharp/actions/workflows/build-and-test.yml)
![Status: early development](https://img.shields.io/badge/status-early%20development-orange)
[![npm](https://img.shields.io/npm/v/riktig-cs)](https://www.npmjs.com/package/riktig-cs)

*Riktig* means "correct" in Swedish/Norwegian.

RiktigRefactor is a family of refactoring tools that always preserve behavior, including in weird edge cases, in untested code, and in very large and complicated code.<!-- include: https://raw.githubusercontent.com/RiktigRefactor/.github/main/profile/about.include.md -->
The bar: select an arbitrary chunk in the middle of a 10,000-line method, extract a new method, and ship to production without worry.

When Riktig cannot prove a transformation is safe, it refuses with a clear reason instead of guessing.<!-- endInclude -->

This is the C# implementation of the [RiktigRefactor specification](https://github.com/RiktigRefactor/riktigrefactor.spec).

## Install

It needs Node.js 22 or later, to install it, and the .NET SDK 11 or later, to run it.

```shell
npm install -g riktig-cs
riktig-cs install
```

`riktig-cs install` prints instructions to give your AI agent, for a `riktig-cs` skill that uses the tool.
The skill runs `riktig-cs skill`, which prints the instructions (`SKILL.md`) that match the installed version.

To try the latest prerelease, run `npm install -g riktig-cs@next`.

When npm has a newer version, `riktig-cs` says so on stderr after it runs; it checks at most once a day.
Set `RIKTIG_NO_UPDATE_CHECK=1` to turn that off.

`riktig-cs` runs with `dotnet` on the `PATH`, or `RIKTIG_DOTNET` if it is set.

### Which .NET SDK your project can use

`riktig-cs` loads your solution with the SDK that `dotnet build` would use there: the one that your `global.json` asks for, or else the newest one installed.
That can be the .NET SDK 8 or later, next to SDK 11 on the same machine; your `global.json` and target frameworks stay as they are.
`riktig-cs doctor` shows which one it used.

## What it can do

| Refactoring | Status | It |
| --- | :-: | --- |
| [Rename](docs/rename.md) | ✅ | renames a symbol and every reference to it across a whole solution or project |
| [Extract Non-capturing Lambda / IIFE](docs/extract-iife.md) | ✅ | wraps an expression or statements in an immediately-invoked `static` lambda |
| [Extract Method](docs/extract-method.md) | ✅ | moves an expression or statements into a new private method, and calls it in their place |
| [Move Static Member](docs/move-static-member.md) | ✅ | moves a static member to another type, which it can create |
| [Make Method Static](docs/make-method-static.md) | 🟡 | turns an instance method into a static one with the receiver as first parameter |
| [Convert Static Method to Instance Method](docs/convert-to-instance-method.md) | 🟡 | is the inverse of Make Method Static |
| [Extract Object from Arguments](docs/extract-object-from-arguments.md) | 🟡 | groups parameters into a new record |
| [Replace Duplicate Method with Call](docs/replace-duplicate-method.md) | 🟡 | deletes a method, and calls an identical one instead |
| [Replace Parameter with Value](docs/replace-parameter-with-value.md) | 🟡 | moves the literal that every call passes into the method |
| [Introduce Parameter](docs/introduce-parameter.md) | 🟡 | turns an expression of a method into a parameter |
| [Remove Unused Returned Value](docs/remove-unused-returned-value.md) | 🟡 | removes a value of a returned tuple that no caller reads |
| [Reorder Parameters](docs/reorder-parameters.md) | 🟡 | changes the order of parameters, and updates every call |
| [Return from Each Branch](docs/return-from-each-branch.md) | 🟡 | returns the value that each branch assigns, instead of after the `if` |
| [Unroll Loop](docs/unroll-loop.md) | 🟡 | replaces a loop over a few literals with copies of its body |
| [Split Variable](docs/split-variable.md) | 🟡 | gives one assignment and its reads a new variable |
| [Introduce Empty Conditional](docs/introduce-empty-conditional.md) | 🟡 | puts an empty `if`/`else` before a statement |
| [Replace Condition with Known Value](docs/replace-condition-with-known-value.md) | 🟡 | writes `true` or `false` for a condition that an outer `if` decided |
| [Simplify Constant Condition](docs/simplify-constant-condition.md) | 🟡 | replaces an `if` that literals decide with the branch that runs |
| [Extract Constant](docs/extract-constant.md) | 🟡 | moves a literal to a constant |
| [Extract Variable](docs/extract-variable.md) | 🟡 | assigns an expression to a new local |
| [Inline Function](docs/inline-function.md) | 🟡 | replaces a call with the body of the static method, with one `return`, at the end |
| [Remove Dead Assignment](docs/remove-dead-assignment.md) | 🟡 | deletes an assignment that nothing reads |
| [Inline Variable](docs/inline-variable.md) | 🟡 | replaces a local with its value |
| [Change Comment](docs/change-comment.md) | 🟡 | replaces a comment, and proves that the program stays the same |
| [Remove Comment](docs/change-comment.md) | 🟡 | deletes a comment, and proves the same |
| [Remove Unused Using](docs/remove-unused-using.md) | 🟡 | deletes an unnecessary `using` directive (Python: Remove Unused Import) |
| [Introduce Guard Clause](docs/introduce-guard-clause.md) | 🟡 | makes an `if` leave early, and un-nests its body |
| [Split And-Condition](docs/split-and-condition.md) | 🟡 | turns `if (a && b)` into nested `if`s |
| [Join Nested Ifs](docs/join-nested-ifs.md) | 🟡 | is the inverse of Split And-Condition |
| [Chain Exclusive Ifs](docs/chain-exclusive-ifs.md) | 🟡 | makes an `if` the `else if` of the one before it |
| [Consolidate Duplicate Conditional Fragments](docs/consolidate-duplicate-conditional-fragments.md) | 🟡 | moves a statement that ends every branch to after the `if` |
| [Move Statement into Branches](docs/move-statement-into-branches.md) | 🟡 | is the inverse of Consolidate Duplicate Conditional Fragments |
| Move to Module Level, Move to Module | N/A | C# has no modules or module-level functions; use Move Static Member. |
| Extract Generator | Not planned | C# has no `yield from`, so variables that the selection changes could not come back; use Extract Method on the code between the `yield` statements. |

✅ available · 🚧 in development · 🟡 experimental: may change behavior of your program, and needs `--experimental`

The latest adversarial pass over all four ✅ refactorings found no change of behavior that is not documented; later ones over Rename and Move Static Member did, and [hazards](docs/hazards.md#adversarial-passes) says what is not fixed yet.

For example, Extract Method turns

```csharp
public decimal Total(decimal price, int qty)
{
    var total = price * qty;
    return total;
}
```

into

```csharp
public decimal Total(decimal price, int qty)
{
    var total = Subtotal(price, qty);
    return total;
}

private static decimal Subtotal(decimal price, int qty) => price * qty;
```

## Using it

```shell
riktig-cs rename --workspace App.sln --file src/Foo.cs --at 12:5 --new-name count
```

See [the command line](docs/command-line.md) for the options, exit codes and refusal codes.

### MCP server

`riktig-cs mcp` runs an [MCP](https://modelcontextprotocol.io/) server on stdin and stdout, for clients of protocol version 2026-07-28 or 2025-11-25.
For Claude Code:

```shell
claude mcp add riktig-cs -- riktig-cs mcp
```

Or, for clients that take JSON:

```json
{ "mcpServers": { "riktig-cs": { "command": "riktig-cs", "args": ["mcp"] } } }
```

It has a tool for each refactoring, such as `extract_method`, plus `explain_refusal` and `list_refactorings`.
A call writes nothing unless it has `apply: true`.
But every call that loads the workspace, also a preview, may run part of its MSBuild build, and so code that the repository and its packages choose: use it only where you would build.

## Reporting issues

Report a problem at <https://github.com/RiktigRefactor/RiktigRefactor.CSharp/issues/new/choose>, or run `riktig-cs report-issue` to print a draft issue to fill in and file.
The command only prints; you decide what leaves your machine.

Run `riktig-cs doctor --workspace App.sln` to check that the tool can work in a workspace, and why not.
It changes nothing, and asks the npm registry whether a newer version exists.

## Building and testing

Run `./build-and-test`; see [CONTRIBUTING.md](CONTRIBUTING.md).

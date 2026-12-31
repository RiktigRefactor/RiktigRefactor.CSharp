# Replace Parameter with Value

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Replace Parameter with Value moves the literal that every call passes for a parameter into the method.
The parameter becomes a local variable with the same type and name, which is the first statement of the body, and every call in the workspace drops the argument.

## Before

```csharp
static string RunningScore(Game game, string result) { result += "-"; return result; }
var score = RunningScore(game, "");
```

## After

```csharp
static string RunningScore(Game game) { string result = ""; result += "-"; return result; }
var score = RunningScore(game);
```

The tool does not substitute the value for the uses, so a body that assigns the parameter still works; follow it with inlining the variable.
The literal converts exactly as it did as an argument, and the other arguments keep their order.

Public methods can have callers outside the workspace, which the tool can't see: check that nothing else calls the method.

The cursor is on the parameter in its declaration, or on a use of it in the body.
The method is an ordinary method or local function with a block body.

## What is refused

Besides the codes for [every refactoring](../refusal-codes.md):

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on a method parameter or a use of one. |
| `not-ordinary-parameter` | The parameter is `ref`, `out`, `in`, `params`, `this`, `scoped`, optional, or has a caller-information attribute. |
| `not-instance-method` | The method is `partial`, `extern`, has an expression body or no body, or is not an ordinary method or local function. |
| `dynamic-dispatch` | The method is virtual, abstract, an override, or implements an interface member, so not every call can be found. |
| `method-group-reference` | The method is used other than by calling it: as a delegate, a method group, or in `nameof`. |
| `call-does-not-bind` | A call does not pass the parameter, or can't be bound exactly. |
| `argument-not-literal` | An argument is not a number, string, character, boolean or null literal. |
| `arguments-differ` | The calls do not all pass the same literal with the same type (`1`, `1L` and `true` differ), or there are no calls. |
| `evaluation-order` | A user-defined conversion converts the literal to the parameter's type, and would run in the body, after the later arguments. |
| `preprocessor-region` | A directive is in the parameter list or next to an argument, or conditional code that is left out mentions the method. |
| `binding-would-change` | Also when the method with its new signature would implement an interface member. |
| `expression-tree-or-query` | A call is inside an expression tree or a query. |
| `implicit-reference`, `string-names-symbol`, `dynamic-access-possible`, `unsupported-attribute-or-modifier` | Something other than its written calls may call the method, such as by the name `Main` or `GetEnumerator`, reflection, a dynamically bound call or an attribute, or depend on its parameters. |

## Command

```shell
riktig-cs replace-parameter-with-value --workspace App.sln --file src/Foo.cs --at 3:37 --experimental
```

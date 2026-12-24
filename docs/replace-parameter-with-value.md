# Replace Parameter with Value

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Replace Parameter with Value moves the literal that every call passes for a parameter into the method.
The parameter becomes a local variable with the same type and name, which is the first statement of the body, and every call drops the argument.

```csharp
// Before
static string RunningScore(Game game, string result) { result += "-"; return result; }
var score = RunningScore(game, "");

// After
static string RunningScore(Game game) { string result = ""; result += "-"; return result; }
var score = RunningScore(game);
```

The tool does not substitute the value for the uses, so a body that assigns the parameter still works.
Follow it with inlining the variable to remove the local.
The local has the parameter's declared type, so the literal converts exactly as it did as an argument.
Calls in other files and projects of the workspace, calls with named arguments, and recursive calls are all updated.

The local is inserted right after the opening brace of the body, on the same line when the body is written on one line.
The other arguments stay in their written order, so their evaluation order does not change.
After rewriting, it checks that the result compiles and that every name binds as before.

Public methods can have callers outside the workspace, such as other assemblies, which the tool can't see.
Check that nothing else calls the method before changing a public one.

## Input

The cursor is on the parameter in its declaration, or on a use of it in the body.
The method is an ordinary method or local function with a block body.

## What is refused

It refuses when it can't prove that moving the value keeps behavior.

| Code | Reason |
| --- | --- |
| `no-symbol` | The cursor is not on a method parameter or a use of one. |
| `not-ordinary-parameter` | The parameter is `ref`, `out`, `in`, `params`, `this`, `scoped`, optional, or has a caller-information attribute. |
| `not-instance-method` | The method is `partial`, `extern`, has an expression body or no body, or is not an ordinary method or local function. |
| `dynamic-dispatch` | The method is virtual, abstract, an override, or implements an interface member, so not every call can be found. |
| `implicit-reference` | The method has a name the compiler looks up by pattern, such as `GetEnumerator`, or the runtime calls it, such as `Main`. Also a name that a common framework looks up, such as `Configure` or `ShouldSerializeTotal` beside a property `Total`, and any method of a type that derives from one of a game engine. |
| `method-group-reference` | The method is used other than by calling it: as a delegate, a method group, or in `nameof`. |
| `call-does-not-bind` | A call does not pass the parameter, or can't be bound exactly, such as a call the runtime binds. |
| `argument-not-literal` | An argument is not a number, string, character, boolean or null literal, such as a constant or an expression. |
| `arguments-differ` | The calls do not all pass the same literal with the same type (`1`, `1L` and `true` differ), or there are no calls. |
| `evaluation-order` | A user-defined conversion converts the literal to the parameter's type, and would run in the body, after the later arguments. |
| `preprocessor-region` | A directive is in the parameter list or next to an argument. Also when code that is conditionally compiled out mentions the method. |
| `binding-would-change` | After removing the parameter, a call binds to a different method, such as a different overload. |
| `would-introduce-errors` | The result doesn't compile, such as when the new signature collides with another overload. |
| `caller-info` | A call's caller information would change, unless `--allow-caller-info-changes` is given. |
| `dynamic-access-possible` | A dynamically bound call uses the name of the method. |
| `string-names-symbol` | Reflection is given the name of the method as a string, such as `GetMethod("Total")`, or an `[UnsafeAccessor]` names it. |
| `expression-tree-or-query` | A call is inside an expression tree or a query, whose shape would change. |
| `unsupported-attribute-or-modifier` | The method or a parameter has an attribute that may make something else call the method, such as one of a test framework, or depend on its parameters. |

## Command

Preview the change with the cursor on the parameter at line 3, column 37:

```shell
riktig-cs replace-parameter-with-value --workspace App.sln --file src/Foo.cs --at 3:37 --experimental
```

See [the command line](command-line.md) for the options every command accepts.

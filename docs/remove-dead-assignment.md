# Remove Dead Assignment

[Experimental](command-line.md): it may change behavior of your program, and needs `--experimental`.

Remove Dead Assignment deletes an assignment statement `name = value;`, or a declaration `T name = value;`, of a local variable that is never read, when evaluating the value has no effect and can't fail.

## Before

```csharp
var scratch = 0;
scratch = 42;
return n * 2;
```

## After

```csharp
var scratch = 0;
return n * 2;
```

Put the cursor on the assigned name to delete that assignment, or on the declared variable to delete its declaration, which only works when the variable is never used at all.
A value without effects is a literal, a signed literal, a constant, `this`, `typeof`, `default`, a tuple of such values, or a read of a local variable or parameter.

## What it refuses

Besides the codes for [every refactoring](../refusal-codes.md):

- `no-symbol`: the cursor is not on a local variable, or not on the target of an assignment statement or on a variable declared with an initializer.
- `variable-is-read`: the variable is read, passed by `ref` or `out`, incremented or compound-assigned anywhere in its scope, including in a lambda; or its declaration would go while other assignments exist.
- `value-has-effect`: the value could do something or fail, such as a method call, a property read, a division or a new object, or its conversion to the variable's type could, because it is user-defined or `dynamic`.
- `unsupported-layout`: the statement shares its line with other code or has a directive, or is not directly in a block.
- `method-identity-observable`: the statement is in a lambda or local function that captures a variable or `this` only for it, so without it, delegates that are made at different times would be equal.

## Command

```shell
riktig-cs remove-dead-assignment --workspace App.sln --file src/Foo.cs --at 12:9 --experimental
```

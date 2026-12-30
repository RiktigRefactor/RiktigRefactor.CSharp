# Extract Variable

This refactoring is [experimental](command-line.md): it may change behavior of your program, and it needs `--experimental`.

Extract Variable assigns a selected expression to a new local declared with `var`, and uses the local in its place.
The declaration goes in a statement inserted immediately before the statement that holds the expression.

## Before

```csharp
return price * qty + shipping;
```

## After

```csharp
var subtotal = price * qty;
return subtotal + shipping;
```

The selection must be exactly one expression, and the name must be a valid identifier that is not a keyword.
It refuses unless the expression is evaluated exactly once each time its statement runs, as the condition of an `if`, the collection of a `foreach` or the value of a `switch` is, and everything the statement evaluates before it is independent of it, so that either can come first.
One of the two must be fixed, which means that it does nothing, can't fail and gives the same whatever else runs, or neither may run code of the program and only one of them may fail.
Fixed are literals, `this`, constants, lambdas, private `readonly` fields and get-only properties of `this`, locals and parameters that nothing can write while the statement runs, and arithmetic on them that can't fail.
What a statement evaluates, and in which order, comes from the compiler, with what it does without saying so in the code, such as conversions, the collection of a `params` parameter and making the operands of a concatenation into text.
Each kind of operation is accepted only when it is in a list of those whose order and effects are known.
After extracting, it checks that the result compiles and that every name binds as before, which catches a new name that would hide or capture another.

## Several occurrences

`--all` (protocol option `allOccurrences`) replaces every occurrence of the expression in the function, or refuses, so that afterwards the expression is in one place.
The selection can be any of them.

### Before

```csharp
Log(price * qty);
if (price * qty > limit)
{
    return (price * qty) + shipping;
}
```

### After, with `--all`

```csharp
var subtotal = price * qty;
Log(subtotal);
if (subtotal > limit)
{
    return subtotal + shipping;
}
```

- An occurrence is the same expression in the syntax tree, whatever its formatting, comments and parentheses, in which every name means the same.
  A literal can be spelled in another way, `16` and `0x10`, and so can a member: `total` and `this.total`, or `Math.Max` and `System.Math.Max`.
  An expression that only looks the same, because a name in it means something else or its operands are the other way around (`2 * size` for `size * 2`), stays, and gets a `similar-expression-left` warning at its place.
- The variable is declared before the statement of the first occurrence, and has to reach every other: they are in that statement, or later in its block, also in the blocks inside it.
- The refusal has a reason with a location for each occurrence that can't be replaced and for each place that may change the value.
  It suggests only what was tried and succeeds, such as the `--also` options for the occurrences that are safe.
- The result has `replacedOccurrences`, and the command prints it; one is a success too.

`--also RANGE` (protocol option `additionalOccurrences`) replaces the given occurrences only, under the same rules.

### What may stand between the occurrences

- An expression that only computes with local variables and parameters, such as `price * qty`, is safe with any code in between that does not assign them.
  A variable that a lambda or local function assigns, or that has a reference to it, can change anywhere.
- For an expression that reads a property, field or element, such as `order.Total * 2`, the tool doesn't list the ways to change an object, since such a list never becomes complete.
  It accepts only what it knows to be harmless: assignments of local variables, computations with the types of the language, reads, and `if`, `switch`, `for`, `while`, `try`, and `foreach` over an array or a string.
  Any call is refused, and so is any assignment of a member or element, `await`, `yield`, `using`, `lock`, and a hole that is made into text.
- Code that leaves the function, such as a block that ends with `return` or `throw`, is not in between.
  Neither is code in one branch of a `?:` or `if` when every occurrence that is written after it is in the other branch, unless a loop or `goto` can run the other branch afterwards.
- An expression that can run code, or that makes an object, also a string, each time is refused.
  `--allow-fewer-evaluations` (protocol option `allowFewerEvaluations`) accepts it, with a `fewer-evaluations` warning; the program can behave differently then.
  With `--all`, what may change the value in between is still refused, and so is any read of a `volatile` field, or with `Volatile` or `Interlocked`, which another thread changes; with `--also`, only an assignment of a variable in the expression is.

## What is refused

| Code | Refused when |
| --- | --- |
| `invalid-identifier` | The name is not a valid identifier, or is a keyword. |
| `invalid-selection` | The selection is not one expression, is written to, also as a part of the target of a deconstruction, or is a `ref`, `out` or `in` argument, is not a value (a type or a method group), or its statement can't take a statement before it: a loop condition, an `else if` condition, a statement that is not directly in a block, or one that shares its line with other code. |
| `target-typed-expression` | The expression's meaning depends on where it is used: a lambda, `default`, a `throw` or `switch` expression, an expression with no type, or one converted to another type where it is used, unless it is not a constant and the conversion is a numeric, reference, boxing or nullable one, which a local of its type gets too. |
| `selection-is-variable` | The expression is a variable, an array element or what a pointer refers to, also in parentheses, and its type is a struct or a type parameter that may be one, so a local would hold a copy. Also a variable of any type that is passed itself, and not only its value: to an `in` parameter, as the receiver of an extension that takes it by reference, or as a number that a member with arguments is called on. |
| `ref-or-pointer-across-boundary` | The expression returns a `ref`, or chooses a variable, as `c ? ref a : ref b` does, which a local would copy. |
| `evaluation-order` | The expression might run zero or several times (in a lambda, after `??=`, after `&&`, ` | | ` or `??`, in a branch of`?:`, after`?.`, in an initializer), or something the statement evaluates before it, converts, or makes into text is not independent of it. The expression is in an interpolated string that becomes a handler of its own type, such as that of`Debug.Assert`, which runs code before the expression and can leave it out, or after a hole that is made into text first, or it is in`nameof`. |
| `conditional-call` | The expression is an argument of a call of a `[Conditional]` method, or of a partial method without a body, which can be left out with its arguments, so the expression would run where it did not. |
| `expression-tree-or-query` | The expression is inside an expression tree or a query expression. |
| `would-introduce-errors` | The result would not compile, such as when the name is already declared, or the expression is in `checked(...)`. |
| `occurrence-not-supported` | The variable can't stand for an occurrence: it doesn't reach it, as in another branch; it is in a function that can run when the value is another one, in an expression tree or query, a pattern, a `case` label, `nameof`, an attribute or a constant; it is the target of `+=` or `++`; it is converted in a way that a local is not; or it is a struct that one of the uses may change. |
| `variable-may-change` | Something [between the occurrences](#what-may-stand-between-the-occurrences) assigns a variable in the expression, or is not known to leave alone what it reads. |
| `value-not-stable` | The expression can run code or makes an object, so evaluating it once may not be the same. |
| `occurrence-differs` | An occurrence given with `--also` is not the same expression. |
| `binding-would-change` | The new name would hide or capture another name. Also when the expression is a constant in a `dynamic` operation, which converts a constant in more ways than a variable. |
| `preprocessor-region` | The member has an `#if` or `#elif` that depends on a symbol another configuration may define differently, such as `DEBUG`, so other code could be evaluated before the expression there. |
| `caller-info` | The expression is an argument whose text a `[CallerArgumentExpression]` parameter receives. |

With `--allow-caller-info-changes`, a `caller-info` refusal becomes a success that warns at each affected call.

## Command

Preview an Extract Variable of the text from line 12, column 19 up to (not including) column 30, naming the variable `subtotal`:

```shell
riktig-cs extract-variable --workspace App.sln --file src/Foo.cs --from 12:19 --to 12:30 --new-name subtotal --experimental
```

See [the command line](command-line.md) for the options every command accepts.

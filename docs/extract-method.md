# Extract Method

Extract Method moves a selected expression, or whole statements of one block or `switch` section, into a new private method right after the member that holds them, and calls it where the selection was.
It can also move the one statement that is the body of an `if`, `else`, loop, `using` or `lock` without braces.

**Before**:

```csharp
public decimal Total(decimal price, int qty)
{
    var total = price * qty;
    return total;
}
```

**After**:

```csharp
public decimal Total(decimal price, int qty)
{
    var total = Subtotal(price, qty);
    return total;
}

private static decimal Subtotal(decimal price, int qty) => price * qty;
```

It is [Extract Non-capturing Lambda / IIFE](extract-iife.md) with a name and a new home, and shares its analysis: parameters (in the order the selection first uses them), returned variables, `return`, nullable references, warnings and [selections that await](extract-iife.md#selections-that-await) work the same.
It never uses `ref` or `out` parameters.
So a branch of a long method that ends with `return` can become a method of its own, called as `return Endgame(first, second);`.

## The method

- It is `private static`, or a `private` instance method when the selection uses `this`, `base` or an instance member.
  An instance method runs on the same `this`, so nothing is copied, and `base` means the same.
- In a struct, a selection in an instance member always becomes an instance method, which is `readonly` when the member is.
- In a class with a static constructor, a selection directly in an instance member, not in a lambda or local function, becomes an instance method, whose call does not start the static constructor or wait for it.
- Type parameters of the method and local functions around the selection that it mentions, or that are in the type it returns, are declared again, with their constraints, and the call names them.
  A selection with a lambda, a local function or a method group gets all of them, because the compiler keeps one delegate for each set of type arguments.
- It is `unsafe` when a member, a local function or a statement around the selection is.

## What is refused

Everything that Extract Non-capturing Lambda / IIFE refuses is refused with the same code, except `base`, `this` of a struct, and a variable named `@this`.
In a `switch` section, a `goto case`, a `goto default` or a `goto` to a label before the selection in the same `switch` counts as one that can run the selection again.
Extract Method also refuses:

| Code | Refused when |
| --- | --- |
| `unsupported-place` | The selection is not in the body of a method, constructor, accessor, operator or local function of a class, struct or record, or in a lambda in one: it is in a field or property initializer, a constructor initializer, a default parameter value, top-level statements, an interface, an extension block or a finalizer. |
| `invalid-identifier` | The name is not an identifier, has a character that the compiler ignores, or is a keyword, a contextual keyword or another word that means something to the compiler, such as `nameof` or `var`. A word that is only the target of an attribute, such as `method` in `[method: Obsolete]`, is accepted. |
| `implicit-reference` | The compiler, the runtime or the standard library may look for a method with the name, such as `Main`, `Dispose`, `GetEnumerator` or `ShouldSerialize…`. |
| `name-collision` | The name is written anywhere in the type, in any of its parts, nested types and documentation comments, or it already means something where the method would be: a member of a base type, an interface or an enclosing type, a type, a namespace, an alias or an imported member. So the method never overloads or hides anything. |
| `dynamic-access-possible` | A `dynamic` operation looks up the name, and nothing binds to it. |
| `string-names-symbol` | An `[UnsafeAccessor]` method names the new name, by its attribute or by its own name, or a string constant anywhere in the workspace, generated code included, equals it, whether a literal, a `nameof` or constant strings joined together, so the runtime or reflection could find the new method. |
| `preprocessor-region` | Code that is conditionally compiled out mentions the name, or a `#pragma`, `#nullable` or `#line` directive is between the selection and the end of its member. |
| `binding-would-change` | The selection uses a variable whose type comes from the parameters of a lambda that does not write their types, and the lambda is in an argument of a call, object creation, indexer or collection initializer that has another candidate with as many parameters, in an operand of a user-defined operator, or in a collection expression or a call or indexer after `?.`; only the one that receives the lambda counts, and those around another lambda that holds it. The new method's parameter could make the lambda fit another overload. Also when the lambda around the selection is in such a place and the call would let it fit a delegate that returns nothing: the selection is its whole expression body and not a call, assignment, increment, `await` or object creation, or is statements whose end can't be reached. |
| `struct-this` | The method would be an instance method of a struct, and the selection is in a constructor, a lambda, a local function, or an `init` accessor of a readonly struct, or has `await`, because an async method works on a copy of `this`. |
| `initialization-order` | The method would be static, the type has a static constructor, and the selection is in a lambda, a local function, or a static async method or iterator, which can run while the static constructor does; a call of a static method would wait for it. |
| `arithmetic-context` | The selection is inside `checked` or `unchecked`, which would not cover the new method. |
| `unsupported-attribute-or-modifier` | A method, accessor, property, local function or lambda around the selection has an attribute of .NET that is not known to leave the code in its body alone, or a modifier that is not, or the member, a type around it or the module has `[SkipLocalsInit]`. |
| `uses-local-declaration` | The selection uses a local function or a local constant declared outside it, names a local only in `nameof`, or uses `field`. |
| `assigns-readonly-member` | The selection assigns a `readonly` field, or a property with no setter or an `init` one, which only a constructor or an `init` accessor may do. |
| `unsupported-construct` | The selection needs type parameters that one method can't declare, such as two with the same name, or one that `allows ref struct`. Also a whole `checked` or `unchecked` statement or expression, which the shared analysis can't compare. |
| `unsupported-layout` | There is no space between a keyword and the selection, as in `return-x`. |
| `method-identity-observable` | Also a static method group that depends on a type parameter of a method, when the member converts the same method elsewhere; a lambda in a generic method, when the member has another lambda or local function outside the selection; or a lambda in a generic local function, or in a function nested in one, which makes a new delegate each time it runs there, while the new method would keep one. |
| `caller-info` | A call in the selection would receive another `[CallerMemberName]`, because it moves into the new method. This includes the calls the compiler makes with no call in the code: `Dispose` at the end of `using`, `foreach` or a spread element, and the constructor and `Add` of a collection expression. |

Afterwards it also checks that the new method is the private method that was planned, and that the new call is the only thing that refers to it.
See [hazards](hazards.md) for why each known way to change behavior is ruled out.

It does not find other copies of the selected code.
A name that reflection computes at run time, or from constants with no literal that is part of the name, is not checked: if it equals the new name, reflection that found no method with that name will find the new one.

## Command

```shell
riktig-cs extract-method --workspace App.sln --file src/Foo.cs --from 12:19 --to 12:30 --new-name Subtotal
```

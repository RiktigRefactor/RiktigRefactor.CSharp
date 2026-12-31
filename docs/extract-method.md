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

It is [Extract Non-capturing Lambda / IIFE](extract-iife.md) with a name and a new home, and shares its analysis: returned variables, `return` and [selections that await](extract-iife.md#selections-that-await) work the same.

The method is `private static`, or a `private` instance method when the selection uses `this`, `base` or an instance member, or is directly in an instance member (not in a lambda or local function) of a class with a static constructor, or anywhere in an instance member of a struct.

## What is refused

Everything that Extract Non-capturing Lambda / IIFE refuses is refused with the same code, except `base`, `this` of a struct, and a variable named `@this`.
In a `switch` section, a `goto case`, a `goto default` or a `goto` to a label before the selection in the same `switch` counts as one that can run the selection again.
Extract Method also refuses:

| Code | Refused when |
| --- | --- |
| `unsupported-place` | The selection is not in the body of a method, constructor, accessor, operator or local function of a class, struct or record, or in a lambda in one: it is in a field or property initializer, a constructor initializer, a default parameter value, top-level statements, an interface, an extension block or a finalizer. |
| `invalid-identifier` | The name is not an identifier, has a character that the compiler ignores, or is a keyword, a contextual keyword or another word that means something to the compiler, such as `nameof` or `var`. A word that is only the target of an attribute, such as `method` in `[method: Obsolete]`, is accepted. |
| `implicit-reference` | The compiler, the runtime or the standard library may look for a method with the name, such as `Main`, `Dispose`, `GetEnumerator` or `ShouldSerialize…`. |
| `name-collision` | The name is written anywhere in the type, in any of its parts, nested types and documentation comments, or it already means something where the method would be: a member of a base type, an interface or an enclosing type, a type, a namespace, an alias or an imported member. |
| `dynamic-access-possible` | A `dynamic` operation looks up the name, and nothing binds to it. |
| `string-names-symbol` | An `[UnsafeAccessor]` method names the new name, by its attribute or by its own name, or a string constant anywhere in the workspace, generated code included, equals it, whether a literal, a `nameof` or constant strings joined together. |
| `preprocessor-region` | Code that is conditionally compiled out mentions the name, or a `#pragma`, `#nullable` or `#line` directive is between the selection and the end of its member. |
| `binding-would-change` | The selection uses a variable whose type comes from the parameters of a lambda that does not write their types, and the lambda is in an argument of a call, object creation, indexer or collection initializer that has another candidate with as many parameters, in an operand of a user-defined operator, or in a collection expression or a call or indexer after `?.`; only the one that receives the lambda counts, and those around another lambda that holds it. Also when the lambda around the selection is in such a place and the call would let it fit a delegate that returns nothing: the selection is its whole expression body and not a call, assignment, increment, `await` or object creation, or is statements whose end can't be reached. |
| `struct-this` | The method would be an instance method of a struct, and the selection is in a constructor, a lambda, a local function, or an `init` accessor of a readonly struct, or has `await`. |
| `initialization-order` | The method would be static, the type has a static constructor, and the selection is in a lambda, a local function, or a static async method or iterator. |
| `arithmetic-context` | The selection is inside `checked` or `unchecked`, which would not cover the new method. |
| `unsupported-attribute-or-modifier` | A method, accessor, property, local function or lambda around the selection has an attribute of .NET that is not known to leave the code in its body alone, or a modifier that is not, or the member, a type around it or the module has `[SkipLocalsInit]`. |
| `uses-local-declaration` | The selection uses a local function or a local constant declared outside it, names a local only in `nameof`, or uses `field`. |
| `assigns-readonly-member` | The selection assigns a `readonly` field, or a property with no setter or an `init` one, which only a constructor or an `init` accessor may do. |
| `unsupported-construct` | The selection needs type parameters that one method can't declare, such as two with the same name, or one that `allows ref struct`. Also a whole `checked` or `unchecked` statement or expression, which the shared analysis can't compare. |
| `unsupported-layout` | There is no space between a keyword and the selection, as in `return-x`. |
| `method-identity-observable` | Also a static method group that depends on a type parameter of a method, when the member converts the same method elsewhere; a lambda in a generic method, when the member has another lambda or local function outside the selection; or a lambda in a generic local function, or in a function nested in one. |
| `caller-info` | A call in the selection would receive another `[CallerMemberName]`. This includes the calls the compiler makes with no call in the code: `Dispose` at the end of `using`, `foreach` or a spread element, and the constructor and `Add` of a collection expression. |

It does not find other copies of the selected code.
A name that reflection computes at run time, or from constants with no literal that is part of the name, is not checked: if it equals the new name, reflection that found no method with that name will find the new one.

## Command

```shell
riktig-cs extract-method --workspace App.sln --file src/Foo.cs --from 12:19 --to 12:30 --new-name Subtotal
```

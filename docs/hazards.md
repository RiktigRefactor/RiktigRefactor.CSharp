# Hazards

How the four refactorings that claim to keep behavior answer every entry of the [hazard catalogue](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md); the experimental refactorings have no answers here.

- **Cannot arise**, **Refused**, **Preserved** and **Limitation** are the kinds of answer the catalogue defines.
- Test cases are directories under `RiktigRefactor.CSharp.Tests/Cases`, in the directory of the refactoring.
- `HazardAnswersTests` checks that every hazard has an answer for each refactoring, and that the cases and tests named here exist.

## What the answers rely on

1. The workspace compiles, and Roslyn binds its code as the compiler that builds it does.
1. Everything that runs the code is in the workspace, or uses it only through members the refactoring leaves alone.
1. The program has no data races on the state the refactoring touches.
1. Safe code does not keep a reference to a local variable after the call it was passed to returns.
   The methods of `Unsafe` and `MemoryMarshal` can, so a variable passed to them by reference counts as having its address taken.
   So can code that uses `unsafe`, `extern` methods, `Unsafe` or `MemoryMarshal`, and compiled assemblies outside the .NET libraries, which can't be read.
   So a variable passed by reference to a method of an assembly that has such code, or references one that does, counts as having its address taken, and so does a variable of a struct from such an assembly, whose members get a reference to it.
   An implementation chosen at run time, such as an override, an interface member or the target of a delegate, is taken to be in the assembly that calls it or one it references.

The [checks after the change](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/principles.md#verification-after-transformation) are a backstop for the answers, not a replacement.

## [H-1](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-1-capture-hiding-and-overloads): Capture, hiding and overloads

- Rename: **Refused** by `BindingVerifier`, which re-binds every name in the solution, as the compiler will read it from the changed files: names such as `field`, `not` and `_` are keywords in some places.
  Qualifying a name repairs some captures.
  Cases: `capture/type-captured-by-field`, `capture/local-renamed-to-field-name`, `overloads/rename-joins-overload-set`, `keyword/field`, `keyword/discard`, `keyword/not`, `keyword/global`.
- Extract Non-capturing Lambda / IIFE: **Refused** by `ExtractedNameVerifier` and the compiler: the only new names are the lambda's parameters, which have the names of the variables they replace, and `@this`.
  Cases: `refuse/variable-named-this`.
  A lambda around the selection that does not write its parameters' types, or whose body becomes a call, could fit other overloads after the change; `OverloadedLambdas` refuses it as in Extract Method below.
  Cases: `refuse/lambda-overload-instance-and-extension`, `refuse/lambda-expression-body-becomes-call`, `refuse/lambda-throw-only-body`.
  A named tuple literal declares its tuple type, which the lambda's return type then declares instead, so `ExtractedNameVerifier` compares a tuple type and its elements by type and names.
  Cases: `expression/named-tuple-literal`, `statements/named-tuple-literal-declared`.
- Extract Method: **Refused** by `MethodName`: the new name may not be written anywhere in the containing type, in any part or nested type, where a private method is visible, and may not already mean anything where the method would be.
  So the method hides nothing, overloads nothing, and no existing name can come to mean it. `MethodVerifier` checks that the new call is the only reference to the method, and `ExtractedNameVerifier` re-binds every other name in the file.
  The parameters have the names of the variables they replace.
  Cases: `name/local-in-enclosing-method`, `name/overload`, `name/name-used-in-nested-type`, `name/member-of-enclosing-type`, `name/inherited-member`, `name/type-in-namespace`, `name/using-static-member`, `name/alias`, `name/name-in-another-part`, `name/name-in-documentation-comment`.
  A named tuple literal declares its tuple type, which the method's return type then declares instead, so `ExtractedNameVerifier` compares a tuple type and its elements by type and names.
  Cases: `expression/named-tuple-literal`, `expression/inferred-tuple-name`, `statements/named-tuple-literal-declared`.
  A lambda that does not write its parameters' types gets them from the overload the compiler chose, and its body decides which overloads it fits, so a new method's parameter that accepts more types could make it fit another one.
  `OverloadedLambdas` refuses (`binding-would-change`) when the selection uses a variable declared in such a lambda, and the lambda is in an argument of a call, object creation, indexer or collection initializer that has another candidate with as many parameters, through base types and extension methods, in an operand of a user-defined operator, or in a collection expression or a call or indexer after `?.`.
  The call in place of the selection can also let the lambda around it fit a delegate that returns nothing: an expression body such as `s.Length`, which is not a statement, becomes a call, which is; and statements whose end can't be reached, such as a `throw`, become a call whose end can.
  So `OverloadedLambdas` refuses those too when the lambda is in such a place, as an instance method that takes an `Action` is chosen before an extension that takes a `Func<int>`.
  Only the call, object creation of a written type, indexer access or cast that receives the lambda matters, and those around another lambda that holds it, whose parameters they type: such an expression has one type wherever it is, so once it binds the same, the calls around it do too.
  Cases: `expression/lambda-in-one-overload-inside-overloaded-call`, `refuse/lambda-expression-body-becomes-call`, `refuse/lambda-throw-only-body`, `refuse/lambda-operand-of-user-defined-operator`, `refuse/lambda-overload-in-base-type`, `refuse/lambda-overload-instance-and-extension`, `refuse/lambda-overload-constructor`, `refuse/lambda-overload-indexer`, `refuse/lambda-overload-collection-initializer-add`, `expression/lambda-argument-of-one-overload`.
- Move static member: **Refused** by `RewriteVerifier`, which re-binds every name in the solution, moved or not.
  Cases: `refuse/overload-captured`, `refuse/import-captures-extension`, `refuse/hides-base-member`.

## [H-2](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-2-choices-made-without-a-name): Choices made without a name

- Rename: **Refused** by `OperationVerifier`, by `CompiledCodeVerifier`, which compares the code that the compiler writes for every method, so also choices that its analysis API does not tell, and by `RenamePreconditions` when the old or new name is one that a language construct looks up.
  Cases: `implicit-name/get-enumerator`, `implicit-name/deconstruct`, `capture/collection-initializer-add`, `implicit-name/namespace-spread`, `implicit-name/namespace-loop-deconstruction`, `implicit-name/namespace-tuple-equality`, `implicit-name/namespace-fixed`.
- Extract Non-capturing Lambda / IIFE: **Preserved** as `ExtractedOperationVerifier` checks: it compares every constructor, operator, conversion and pattern member inside and around the selection.
  Cases: `expression/whole-argument`, `expression/implicit-numeric-conversion`.
- Extract Method: **Preserved** as `ExtractedOperationVerifier` checks: it compares every constructor, operator, conversion and pattern member inside and around the selection.
  The call names its type arguments, so none is inferred, and the method returns the selection's own type, so every conversion stays at the call.
  Cases: `expression/whole-argument`, `expression/implicit-numeric-conversion`, `generic/type-parameter-only-in-body`.
- Move static member: **Refused** by `OperationVerifier`, which compares them in the whole solution, and by `CompiledCodeVerifier`, which compares the code that the compiler writes for every method, so also choices that its analysis API does not tell.
  Cases: `refuse/private-constructor-overload`, `refuse/widening-constructor-changes-overload`, `refuse/spread-with-other-usings`, `refuse/private-add`, `refuse/private-dispose-async`, `refuse/private-dispose-ref-struct`.

## [H-3](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-3-relationships-that-no-reference-names): Relationships that no reference names

- Rename: **Refused** by `DispatchVerifier`, which compares the member that fills every interface slot of every type, and what every member overrides.
  A member that implements one outside the workspace is not renamed.
  Cases: `dispatch/default-interface-method`, `dispatch/default-interface-property`, `dispatch/reimplemented-interface`, `dispatch/inherited-implementation-hidden`, `interface/implements-framework-interface`.
- Extract Non-capturing Lambda / IIFE: **Cannot arise** because the extraction declares no member and changes no signature.
- Extract Method: **Refused** when a base type or an interface of the containing type has a member with the new name.
  The method is private and not virtual, so it can't override or implement anything; `MethodVerifier` checks that, and `DispatchVerifier` compares what fills every interface slot and what every member overrides.
  Cases: `name/interface-member`, `name/inherited-private-member`.
- Move static member: **Refused** by `DispatchVerifier`.
  Cases: `refuse/static-virtual-slot`, `refuse/widening-implements-interface`.

## [H-4](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-4-names-the-language-or-runtime-looks-up-by-convention): Names the language or runtime looks up by convention

- Rename: **Refused** by `RenamePreconditions`, which knows the names each construct looks up, by `RecognizedNames`, which refuses `Finalize` and everything in `System` and the other namespaces where the compiler finds types by name, by a check for query variables, which become properties of objects that methods other than those of LINQ can look at, by `DispatchVerifier`, which compares the entry point and the member that holds each positional parameter of a record, and by `CompileErrors`, which writes the assembly, because the compiler looks up the members of an `async` method builder only then. `CompiledCodeVerifier` finds the constructs that use another member than before.
  A new name with a formatting character, which the compiler ignores, is refused.
  Cases: `implicit-name/dispose`, `implicit-name/record-equals`, `virtual/override-of-framework-member`, `recognized-name/conditional-attribute`, `recognized-name/namespace`, `recognized-name/finalize`, `implicit-name/query-variable-in-object`, `implicit-name/async-method-builder`, `implicit-name/positional-property`, `implicit-name/positional-parameter`, `implicit-name/positional-property-gained`, `implicit-name/positional-field`, `implicit-name/positional-inherited-property`, `implicit-name/union-member`, `invalid-identifier/formatting-character`.
- Extract Non-capturing Lambda / IIFE: **Cannot arise** because the extraction declares no member.
- Extract Method: **Refused** by `MethodName`, which knows the names the compiler, the runtime and common frameworks look up, and refuses every name in a type that derives from a game engine's, which calls private methods by names the tool does not know.
  A name with a formatting character, which the compiler ignores, is refused. `DispatchVerifier` compares the entry point.
  Cases: `name/convention-dispose`, `name/convention-main`, `name/convention-get-enumerator`, `name/convention-should-serialize`, `name/engine-calls-by-name`, `name/formatting-character`.
- Move static member: **Refused** by the planner: `Main`, module initializers, and extension methods with a looked-up name don't move. `CompileErrors` writes the assembly, because the compiler looks up the members of an `async` method builder only then.
  Cases: `refuse/module-initializer`, `refuse/widening-pattern-name`, `refuse/async-method-builder`.

## [H-5](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-5-binding-at-run-time): Binding at run time

- Rename: **Refused** by `DynamicAccess`, which finds `dynamic` calls, accesses and named arguments that use the old or new name.
  Cases: `dynamic/member-accessed-by-name`, `dynamic/named-argument-of-dynamic-receiver`, `dynamic/overload-chosen-by-dynamic-argument`, `dynamic/overload-added-to-unqualified-call`.
- Extract Non-capturing Lambda / IIFE: **Refused** by `MovableOperations`, which has no dynamic operation, and by the check for constants, which run-time binding treats specially.
  Cases: `refuse/dynamic-operation`, `refuse/constant-argument-of-dynamic-call`.
- Extract Method: **Refused** by `MovableOperations`, which has no dynamic operation, for the selection.
  A dynamic call binds to a private method only from inside its type, where the new name may not be written.
  From outside, it fails with another message when it finds the private method, so a member name that nothing binds to anywhere in the workspace refuses the new name too (`dynamic-access-possible`).
  Cases: `refuse/name-used-by-dynamic-call`.
  Cases: `refuse/dynamic-operation`, `refuse/constant-argument-of-dynamic-call`, `name/dynamic-call-with-the-name`.
- Move static member: **Refused** by `DynamicAccess` for uses of the member and of every member that is made more accessible, and by `MovableOperations` for the member's own code.
  Cases: `refuse/overload-chosen-by-dynamic-argument`, `refuse/dynamic-access-to-private-member`, `refuse/widened-overload-found-by-dynamic`, `refuse/widened-constructor-found-by-dynamic`.

## [H-6](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-6-names-in-strings): Names in strings

- Rename: **Refused** when the compiler or the runtime itself resolves the string: `[UnsafeAccessor]`, `[UnsafeAccessorType]`, `[CallerArgumentExpression]`, `[DllImport]`, `[Conditional]` and their like, also when the string is written with `nameof`, as `AttributeStrings` checks.
  A `[DllImport]` without an entry point gets the old name written out.
  A type or namespace is not renamed if the build names an embedded resource after it or like it (`EditedFilesTests.RenameRefusesWhenAResourceFileIsNamedAfterAClass`, `EditedFilesTests.RenameRefusesWhenAnEmbeddedResourceIsNamedLikeTheTypeOrNamespace`).
  Any other string equal to the old name gets a warning (`RenameWarningTests.WarnsWhenAStringEqualsTheOldName`), and names computed at run time are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access).
  Cases: `interop/unsafe-accessor`, `interop/dllimport-implicit-entry-point`, `caller-info/caller-argument-expression-parameter-name`, `interop/dllimport-entry-point-nameof`, `interop/dllimport-entry-point-constant`, `interop/dllimport-library-nameof`, `interop/conditional-nameof`, `caller-info/caller-argument-expression-other-nameof`, `interop/unsafe-accessor-type-names-namespace`.
- Extract Non-capturing Lambda / IIFE: **Cannot arise** because no declaration changes its name or its container.
- Extract Method: **Refused** when an `[UnsafeAccessor]` method names the new name, by its attribute or by its own name, and when any string constant in the workspace, generated code included, equals it, a literal, a `nameof` or constant strings joined together, because the runtime or reflection that looks a method up by it would find the new method.
  Names computed at run time are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access).
  Cases: `name/unsafe-accessor-names-the-name`, `name/unsafe-accessor-named-like-the-name`, `name/name-in-string`.
- Move static member: **Refused** when an attribute is given the member's `nameof`, which test frameworks look up in the type around it, and when an `[UnsafeAccessor]` names the member.
  A string equal to the member's name gets a warning (`MoveStaticMemberWarningTests.WarnsWhenAStringEqualsTheMembersName`), and names computed at run time are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access).
  Cases: `refuse/name-in-attribute`, `refuse/unsafe-accessor`.

## [H-7](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-7-order-and-count): Order and count

- Rename: **Cannot arise** because no expression moves; `DocumentChangeMap` refuses any other change of shape.
- Extract Non-capturing Lambda / IIFE: **Preserved** because the selection runs where it was, once each time it did.
  Passing variables and `this` runs no code, as `ExtractedOperationVerifier` checks.
  A tuple literal that converts to another tuple type, also inside a nullable conversion, is refused (`target-typed-expression`): it converts each element as soon as that is evaluated, while the tuple the lambda returns would convert after all of them.
  Cases: `expression/evaluation-order`, `statements/loop-carried-write`, `refuse/tuple-literal-converted-to-nullable-tuple`.
- Extract Method: **Preserved** because the call is where the selection was, and runs it once each time it ran.
  Passing variables and `this` runs no code, as `ExtractedOperationVerifier` checks.
  The call is one statement, so it can also replace statements of a `switch` section, or a statement that is the body of an `if`, `else`, loop, `using` or `lock` without braces; where it would have to declare a variable there, the result does not compile, and is refused.
  A tuple literal that converts to another tuple type is refused, as for Extract Non-capturing Lambda / IIFE.
  Cases: `expression/evaluation-order`, `statements/loop-carried-write`, `refuse/tuple-literal-converted-to-nullable-tuple`, `statements/switch-section`, `statements/unbraced-if-body`, `statements/unbraced-loop-body`, `refuse/break-in-switch-section`, `refuse/braced-if-body`.
- Move static member: **Cannot arise** for code in bodies, because a type name before a static member evaluates nothing.
  Initializers are under H-14.

## [H-8](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-8-arguments-that-are-not-always-evaluated): Arguments that are not always evaluated

- Rename: **Cannot arise** because no expression moves.
  A change of the interpolated-string handler or the called method is under H-2.
- Extract Non-capturing Lambda / IIFE: **Preserved** because the call is evaluated under the same conditions as the selection was.
  **Refused** when a call of a `[Conditional]` method in the selection may change a variable from outside through its arguments, or one outside the selection uses a variable that the selection assigns: where the call is left out, data-flow analysis sees nothing its arguments do, and another configuration may compile it.
  Cases: `expression/short-circuit`, `refuse/conditional-call-writes-argument`, `refuse/conditional-call-reads-after`.
- Extract Method: **Preserved** because the call is evaluated under the same conditions as the selection was, and the method is declared in the same file, with the same `#define` symbols.
  **Refused** when a call of a `[Conditional]` method in the selection may change a variable from outside through its arguments, by assigning it, passing it by `ref` or calling a member of a struct, or one outside the selection uses a variable that the selection assigns: where the call is left out, data-flow analysis sees nothing its arguments do, and another configuration may compile it, so the method would not return the variable.
  Cases: `expression/short-circuit`, `refuse/conditional-call-writes-argument`, `refuse/conditional-call-ref-argument`, `refuse/conditional-call-mutates-struct`, `refuse/conditional-call-reads-after`, `refuse/conditional-call-debug-assert`, `statements/conditional-call-reads-only`.
- Move static member: **Refused** when the member's or the target's file has `#define` or `#undef`, which decide whether calls to `[Conditional]` methods are compiled.
  Cases: `refuse/conditional-call-in-target-file`, `refuse/create-target-conditional-call`.

## [H-9](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-9-constants): Constants

- Rename: **Cannot arise** because an expression changes its constant value only by binding to something else (H-1), except `nameof`, which is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#rename-names-captured-as-strings-change).
- Extract Non-capturing Lambda / IIFE: **Refused** for a constant expression, and for a constant declared in the selection and used after it.
  Constants from outside stay constants in the lambda.
  Cases: `refuse/constant-sum-argument-of-dynamic-call`, `refuse/constant-string-in-constant-concatenation`, `refuse/constant-local-used-after`, `statements/constant-local-used-inside`.
- Extract Method: **Refused** for a constant expression, for a constant declared in the selection and used after it, and for a local constant from outside, which a method can't see and a parameter can't be.
  Cases: `refuse/constant-sum-argument-of-dynamic-call`, `refuse/constant-string-in-constant-concatenation`, `refuse/constant-local-used-after`, `scope/constant-local`.
- Move static member: **Preserved** because a moved constant is still a constant, as `OperationVerifier` checks at every use.
  Cases: `basic/constant`.

## [H-10](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-10-arithmetic-context): Arithmetic context

- Rename: **Cannot arise** because no expression moves.
- Extract Non-capturing Lambda / IIFE: **Preserved** because a lambda inherits the `checked` or `unchecked` context around it, as `ExtractedOperationVerifier` checks at every operator and conversion.
  Cases: `expression/checked-context`.
- Extract Method: **Refused** inside a `checked` or `unchecked` statement or expression, which a method declared elsewhere does not inherit.
  The method is in the same project, which has one overflow option, and `ExtractedOperationVerifier` compares every operator and conversion.
  Cases: `context/checked-expression-around`, `context/unchecked-statement-around`.
- Move static member: **Cannot arise** because a `checked` statement moves with the member, and the target is in the same project, which has one overflow option. `OperationVerifier` compares every operator.

## [H-11](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-11-copies-of-values): Copies of values

- Rename: **Cannot arise** because no variable is added or removed.
- Extract Non-capturing Lambda / IIFE: **Refused** for a variable that something other than the selected code can change or see while the lambda runs: captured variables, `this` of a struct, `ref` variables, and variables that `LastingReferences` finds a pointer or a reference to. `StructCopies` accepts only uses of a mutable struct that are known to read it, because patterns, loops and indices call members too.
  In a constructor that includes readonly fields, which a lambda can only copy.
  A variable pinned by `fixed`, or whose fixed-size buffer is read as a pointer, counts as having its address taken.
  A variable that the selection declares and a lambda or local function in it captures is refused when a `goto` can run the selection again without entering the variable's scope again: a `goto` to a label before the selection in the block that holds it.
  A variable is made when its scope is entered, so the lambdas of both runs share it, and the second run's assignment changes what the first lambda sees, while in the lambda each run would make its own.
  Their delegates, which were equal, would no longer be, so `--allow-delegate-identity-changes` does not allow it either.
  A label outside that block, or a loop, enters the block again, which makes a new variable, so they are not refused.
  Cases: `refuse/captured-declaration-run-again-by-goto`, `statements/captured-declaration-before-forward-goto`.
  Cases: `refuse/captured-variable`, `refuse/ref-local`, `refuse/address-stored-in-field`, `refuse/address-from-unsafe-class`, `refuse/address-kept-by-callee`, `refuse/address-returned-by-callee`, `refuse/address-kept-by-struct-member`, `refuse/address-kept-by-operator`, `refuse/address-pinned-through-get-pinnable-reference`, `refuse/fixed-size-buffer-read-as-pointer`, `refuse/struct-this`, `refuse/struct-variable-receiver`, `refuse/struct-changed-by-property-pattern`, `refuse/struct-changed-by-positional-pattern`, `refuse/struct-changed-by-index-from-end`, `refuse/type-parameter-changed-by-pattern`, `refuse/struct-changed-by-foreach`, `refuse/readonly-struct-field-in-constructor`, `refuse/static-readonly-struct-field-in-static-constructor`, `refuse/reference-kept-in-ref-struct`, `refuse/variable-with-ref-local`.
- Extract Method: **Refused** for a variable that something other than the selected code can change or see while the method runs, as for Extract Non-capturing Lambda / IIFE.
  `this` is not copied: an instance method runs on the same object, or in a struct on the same variable, and it is `readonly` exactly when the member is, so `this` is copied before the same calls as before.
  Where no instance method can be called on the same `this`, in a struct's constructor, lambdas and local functions, it is refused.
  A captured variable is not refused when nothing can change it: it is only read, and assigned only where it is declared, a local by its initializer or a parameter by the call, with no `goto` in the member that could run the declaration again; then the method's copy has the value that the variable keeps.
  A lambda in the selection that captures it would capture the copy, in an object of its own, so it is refused unless its delegate is passed to LINQ to Objects, which never compares it.
  Cases: `expression/captured-variable-never-changed`, `expression/captured-by-linq-lambda`, `refuse/captured-variable-declared-again-by-goto`, `refuse/captured-variable-never-changed-by-stored-lambda`.
  A variable that the selection declares and a lambda or local function in it captures is refused, as for Extract Non-capturing Lambda / IIFE, when a `goto` can run the selection again without entering the variable's scope again: a `goto` to a label before the selection in the block that holds it, or, in a `switch` section, to a label in the same `switch`, or any `goto case` or `goto default`.
  Cases: `refuse/captured-declaration-run-again-by-goto`, `refuse/captured-declaration-run-again-by-goto-case`, `statements/captured-declaration-before-forward-goto`, `statements/captured-declaration-in-block-entered-again-by-goto`.
  Cases: `refuse/captured-variable`, `refuse/ref-local`, `refuse/address-stored-in-field`, `refuse/address-kept-by-callee`, `refuse/struct-variable-receiver`, `refuse/struct-changed-by-property-pattern`, `refuse/struct-changed-by-foreach`, `refuse/readonly-struct-field-in-constructor`, `refuse/reference-kept-in-ref-struct`, `this/struct-writes-field`, `this/struct-readonly-member`, `this/struct-readonly-member-calls-mutator`, `this/struct-assigns-this`, `this/struct-constructor`, `this/struct-lambda`.
- Move static member: **Cannot arise** because a static field is one variable wherever it is declared.
  A readonly field that a static constructor mutates is refused under H-14.

## [H-12](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-12-identity-of-objects-and-functions): Identity of objects and functions

- Rename: **Refused** when a member of an anonymous type would get another name, by `AnonymousMemberNames`: two objects of anonymous types can be equal only if the types have the same member names.
  No other expression changes.
  Cases: `capture/anonymous-types-become-equal`.
- Extract Non-capturing Lambda / IIFE: **Refused** where the identity can change: for constant strings (H-9), and for lambdas and local functions that use `this`, whose delegates are equal when they capture nothing else.
  Also refused (`method-identity-observable`): a lambda or method group in a static constructor or the initializer of a static field or property, which makes a new delegate each time it runs there, while the compiler keeps the delegate that a lambda inside it makes; and a variable that the selection declares and a lambda captures while code outside the selection captures another, as the compiler may keep them in one object, the `Target` of the delegates.
  Other expressions in the selection create their objects as often as before.
  A lambda in a generic local function stays in it, inside the new lambda, so it still makes a new delegate each time.
  **Allowed** with `--allow-delegate-identity-changes`, with a `delegate-identity-changed` warning at the selection: the two `method-identity-observable` refusals, where delegates made by the same lambda still have the same method and a `Target` that is one object for both, so `==`, `Equals` and unsubscribing are unchanged and only `ReferenceEquals` could tell.
  A lambda that uses `this` is still refused, because its delegates would no longer be equal.
  Cases: `refuse/constant-string-in-constant-concatenation`, `refuse/delegate-that-captures-this`, `refuse/delegate-in-static-constructor`, `refuse/closure-shared-with-code-outside`, `delegate-identity/delegate-in-static-constructor`, `delegate-identity/closure-shared-with-code-outside`.
- Extract Method: **Preserved** for delegates: a lambda that uses `this` still captures the same `this`, and the method declares every type parameter around a lambda, local function or method group again, so the compiler still keeps one delegate for each set of type arguments, where it kept one before.
  **Refused** (`method-identity-observable`) where the compiler keeps delegates differently in the new method: a static method group that depends on a type parameter of a method, when the member converts the same method elsewhere, as the compiler then keeps the delegate for each method alone; a lambda or method group in a static constructor or static initializer, which makes a new delegate each time there; and a variable that the selection declares and a lambda captures while code outside the selection captures another, as the compiler may keep them in one object, the `Target` of the delegates.
  Constant strings are refused (H-9), and other expressions create their objects as often as before.
  So is a lambda in a generic method, when the member has another lambda or local function outside the selection, as the compiler keeps the delegates of a generic method's lambdas in an object for that method alone.
  So is a lambda in a generic local function, or in a lambda or local function nested in one, unless a generic local function in the selection holds it: the compiler gives the lambda's method the type parameters of the local functions around it, and keeps no delegate whose method is generic, so it makes a new one each time; in the new method it keeps one.
  A method group in a generic local function is kept as in any method, for each function whose type parameters it uses, so it is not refused there.
  **Allowed** with `--allow-delegate-identity-changes`, with a `delegate-identity-changed` warning at the selection: every one of these `method-identity-observable` refusals, because delegates made by the same lambda or method group still have the same method and a `Target` that is one object for both, or null, so `==`, `Equals` and unsubscribing are unchanged and only `ReferenceEquals` of a delegate or its `Target` could tell.
  Cases: `delegate-identity/delegate-in-static-constructor`, `delegate-identity/closure-shared-with-the-method`, `delegate-identity/method-group-shared-in-generic-method`, `delegate-identity/lambda-shared-in-generic-method`, `delegate-identity/lambda-in-generic-local-function`.
  Cases: `refuse/lambda-in-generic-local-function`, `refuse/lambda-argument-in-generic-local-function`, `refuse/lambda-in-local-function-in-generic-local-function`, `this/delegate-that-captures-this`, `generic/lambda-takes-every-type-parameter`, `generic/method-group-alone-in-generic-method`, `refuse/method-group-shared-in-generic-method`, `refuse/lambda-shared-in-generic-method`, `refuse/delegate-in-static-constructor`, `refuse/closure-shared-with-the-method`, `refuse/constant-string-in-constant-concatenation`.
- Move static member: **Cannot arise** because the compiler caches the delegate of a lambda or method group per place in the code, and the code is still in one place.

## [H-13](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-13-lifetime): Lifetime

- Rename: **Cannot arise** because no variable changes scope.
- Extract Non-capturing Lambda / IIFE: **Refused** for a `using` declaration, whose resource would be disposed when the lambda returns.
  Also for a local that the selection declares and that `LastingReferences` finds a pointer or a reference to that may be kept, as through `Unsafe.AsPointer`, a span over it, or a callee that may use pointers: it lives until the method around it returns, and in the lambda only until the lambda returns.
  Locals of lambdas and local functions in the selection move with them, so they are not refused.
  When garbage is collected is out of scope.
  Cases: `refuse/using-declaration`, `refuse/address-of-selection-local-kept-by-unsafe`, `refuse/address-of-selection-local-kept-by-callee`.
- Extract Method: **Refused** for a `using` declaration, whose resource would be disposed when the method returns, and for `stackalloc`, whose memory would be freed then.
  Also for a local that the selection declares and whose address may be kept, as for Extract Non-capturing Lambda / IIFE.
  When garbage is collected is out of scope.
  Cases: `refuse/using-declaration`, `refuse/address-of-selection-local-kept-by-unsafe`, `refuse/address-of-selection-local-kept-by-callee`, `refuse/address-of-selection-local-kept-through-span`.
- Move static member: **Cannot arise** because static state lives as long as before.

## [H-14](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-14-initialization-of-the-types-or-modules-involved): Initialization of the types or modules involved

- Rename: **Cannot arise** because no declaration changes its place in its file, and the compiler orders files by the project, not by name.
- Extract Non-capturing Lambda / IIFE: **Cannot arise** because the lambda's code uses the same types at the same points, and the class the compiler puts the lambda in initializes only itself.
- Extract Method: **Refused** when the call could start or wait for static initialization that the selection did not: the method would be static, the type has a static constructor, and the selection is in a lambda, a local function, or a static async method or iterator, whose code after it suspends runs in a type of its own, all of which can run while the static constructor does.
  In a struct, an instance member gets an instance method, and so does a selection directly in an instance member of a class with a static constructor: calling an instance method of a class is not a point where its static constructor runs (ECMA-335 §II.10.5.3.1), and the call runs on the same `this`.
  A lambda or local function in an instance member does not get one, because using `this` would change what its delegate captures.
  A static member runs only once the static constructor has started, and declaring a method runs nothing.
  Cases: `context/static-constructor-instance-member`, `context/static-constructor-lambda`, `context/static-constructor-static-member`, `this/struct-static-constructor-no-member`.
- Move static member: **Refused** by `StaticInitialization` when either type has a static constructor.
  Also refused, when the member is stored in a field, unless every static initializer is a constant that converts without running code.
  A method, or a property or event with written accessors that don't use `field`, is not stored in a field: without a static constructor, only an access to a static field starts a type's initializers (ECMA-335 §II.10.5.3.1), and the member's body accesses the same fields at the same points.
  Base types are not involved: using a static member initializes only the type that declares it.
  Cases: `refuse/source-static-constructor`, `refuse/target-static-constructor`, `refuse/non-constant-initializer`, `refuse/converted-initializer`, `refuse/converted-initializer-in-target`, `refuse/thread-static-initializer`, `refuse/field-beside-static-initializer`, `refuse/field-backed-property-beside-static-initializer`, `basic/method-beside-static-initializers`, `basic/method-reads-static-initializer`, `basic/computed-property-beside-static-initializers`, `basic/event-accessors-beside-static-initializers`.

## [H-15](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-15-failure): Failure

- Rename: **Cannot arise** because no expression moves.
- Extract Non-capturing Lambda / IIFE: **Refused** inside a `try`, when the selection writes a variable that is read anywhere outside it, because the lambda returns new values only when it completes.
  Cases: `refuse/writes-lost-on-exception`, `refuse/write-read-only-in-catch`.
- Extract Method: **Refused** inside a `try`, when the selection writes a variable that is read anywhere outside it, because the method returns new values only when it completes.
  The method has no handler of its own, so an exception reaches the same handlers.
  Cases: `refuse/writes-lost-on-exception`, `refuse/write-read-only-in-catch`.
- Move static member: **Cannot arise** because the same code runs.
  Exceptions from static initialization are under H-14.

## [H-16](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-16-suspension-and-concurrency): Suspension and concurrency

- Rename: **Cannot arise** because no expression moves.
- Extract Non-capturing Lambda / IIFE: **Refused** for `await` and `yield`, which can't suspend the method from inside the lambda.
  A `lock` around the selection is held by the same thread.
  Cases: `refuse/await-in-selection`.
- Extract Method: **Refused** for `await` and `yield`, which can't suspend the member from inside the method.
  A lock around the selection, also the one of `[MethodImpl(MethodImplOptions.Synchronized)]`, is held by the same thread while the method runs.
  Cases: `refuse/await-in-selection`, `context/synchronized-member`.
- Move static member: **Refused** for a lock on the type the member is in, also by `[MethodImpl]`.
  Cases: `refuse/lock-on-type`, `refuse/synchronized-as-number`.

## [H-17](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-17-access-linkage-and-scope-of-the-new-place): Access, linkage and scope of the new place

- Rename: **Cannot arise** because no code moves.
- Extract Non-capturing Lambda / IIFE: **Refused** for what a static lambda can't contain: `base`, `ref struct` and pointer variables, and types that can't be written.
  The lambda is in the same type, so access is the same.
  A nullable reference that is not null where the lambda returns it is returned as not nullable, so the nullable context after the call knows what it knew; a warning that the change still adds is not refused, because it changes nothing the program does, even where the project treats warnings as errors.
  Cases: `refuse/base-access`, `refuse/anonymous-type`, `statements/instance-members`, `statements/not-null-var-returned`.
- Extract Method: **Refused** where a method next to the member is not a place the selection can move to: outside a body, in an interface or extension block, when it uses a local function, a local constant or `field`, when it assigns what only a constructor may, when a `#pragma`, `#nullable` or `#line` directive is between the selection and the new method, and for types that can't be written.
  The method is in the same type, so access is the same; it is `unsafe` when the code around the selection is, and declares the type parameters the selection uses again with their constraints, as `MethodVerifier` checks.
  A nullable reference that is not null where the method returns it, a `var` local or an expression, is returned as not nullable, so the nullable context after the call knows what it knew; a warning that the change still adds, such as for a nullable value type, is not refused, because it changes nothing the program does, even where the project treats warnings as errors (`ExtractMethodWorkspaceTests.ExtractsWhenTheChangeAddsAWarningThatTheProjectMakesAnError`).
  Cases: `context/not-null-var-returned`, `context/not-null-assigned-returned`, `context/not-null-tuple-returned`, `context/nullable-value-returned-with-warning`, `expression/not-null-nullable-expression`, `place/field-initializer`, `place/constructor-initializer`, `place/interface-member`, `place/top-level-statement`, `scope/local-function-called`, `scope/field-keyword`, `scope/readonly-field-in-constructor`, `scope/init-only-property-in-constructor`, `context/pragma-before-end-of-member`, `context/nullable-directive-before-end-of-member`, `context/line-directive-before-end-of-member`, `context/unsafe-member`, `context/unsafe-statement`, `generic/constraints`, `generic/allows-ref-struct`, `refuse/anonymous-type`.
- Move static member: **Refused** when the member or something it uses would not be accessible, and for generic types, whose type parameters and state belong to the type.
  Cases: `refuse/inaccessible`, `refuse/private-members`, `refuse/generic-source`.

## [H-18](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-18-attributes-and-markers-tied-to-a-declaration): Attributes and markers tied to a declaration

- Rename: **Cannot arise** because attributes stay where they are.
  Attributes that name something in a string are under H-6.
- Extract Non-capturing Lambda / IIFE: **Cannot arise** because the attributes that change how a method's code runs, `[SkipLocalsInit]` and `[MethodImpl(Synchronized)]`, also cover the lambdas in it and the calls it makes.
  What analyzers conclude from an attribute is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#analyzers).
- Extract Method: **Refused** for `[SkipLocalsInit]` on the member, a type around it or the module, and for every attribute on a function around the selection that is not on the list of those known to act only around the body, on callers, or on tools.
  The new method has no attributes.
  What analyzers conclude from an attribute is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#analyzers).
  Cases: `context/skip-locals-init-member`, `context/skip-locals-init-type`, `context/skip-locals-init-module`, `context/unknown-attribute`, `context/unknown-attribute-on-lambda`, `context/unknown-attribute-on-property`, `context/attribute-that-allows-api`, `context/synchronized-member`.
- Move static member: **Refused** when only one of the types has `[SkipLocalsInit]` or an attribute that lets its code use some APIs, such as `[SupportedOSPlatform]`, for `[MethodImpl(Synchronized)]`, and for a `[ThreadStatic]` field with an initializer.
  Cases: `refuse/skip-locals-init`, `refuse/lock-on-type`, `refuse/thread-static-initializer`, `refuse/requires-preview-features`.
  Attributes whose meaning depends on the containing type, such as test framework lifecycle attributes like MSTest's `[ClassInitialize]`, are moved with the member and not checked, so the caller must check them; this is a limitation.

## [H-19](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-19-code-the-tool-does-not-see-in-this-configuration): Code the tool does not see in this configuration

- Rename: **Refused** when a disabled region mentions the old or new name, also written with escapes (`IdentifierTextTests.MentionsTheIdentifier`) or as an attribute without its suffix, when generated code would change or uses the name, and when copies of a shared file would differ.
  Every loaded project and target framework is checked.
  A file in the `obj` directory (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileInTheObjDirectory`), or that the build files name as something the build may write (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileThatTheBuildMayWrite`), is not edited.
  Nor is a file outside the directory of the workspace, such as one that a project links from elsewhere, which projects that are not loaded may compile too (`file-outside-workspace`, `ExtractMethodCommandTests.EditOfALinkedFileOutsideTheWorkspaceIsRefused`).
  A project is refused when what chooses its files depends on anything but the target framework and values that are the same in every configuration (`ConditionalSourceFilesTests.EveryProvenRefactoringRefuses`), and so is one whose targets may give the compiler files or options that are not loaded (`ConditionalSourceFilesTests.Refuses`); what else depends on the configuration is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).
  Cases: `preprocessor/disabled-region-mentions-name`, `preprocessor/escaped-name-in-disabled-region`, `preprocessor/attribute-in-disabled-region`.
- Extract Non-capturing Lambda / IIFE: **Refused** when the selection or the method around it is partly compiled conditionally, when generated code would change, and when projects that share the file would need different changes (`ExtractIifeWorkspaceTests.RefusesWhenProjectsSharingTheFileNeedDifferentLambdas`).
  A file in the `obj` directory (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileInTheObjDirectory`), or that the build files name as something the build may write (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileThatTheBuildMayWrite`), is not edited.
  Nor is a file outside the directory of the workspace, such as one that a project links from elsewhere, which projects that are not loaded may compile too (`file-outside-workspace`, `ExtractMethodCommandTests.EditOfALinkedFileOutsideTheWorkspaceIsRefused`).
  A project is refused when what chooses its files depends on anything but the target framework and values that are the same in every configuration (`ConditionalSourceFilesTests.EveryProvenRefactoringRefuses`), and so is one whose targets may give the compiler files or options that are not loaded (`ConditionalSourceFilesTests.Refuses`); what else depends on the configuration is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).
  Also refused when the project, or a project it uses, has an `#if` or `#elif` anywhere whose condition depends on a symbol other than those of the target framework and platform and those its file defines: code that another configuration compiles can give the selection's code other types or members there, so the lambda's types and the variables it returns, worked out in this configuration, could convert or lose a value.
  Cases: `refuse/preprocessor-directive`, `refuse/variable-read-in-conditional-region`, `refuse/conditional-type-outside-member`.
- Extract Method: **Refused** when a conditionally compiled region anywhere in the workspace mentions the new name, when the selection or the member around it is partly compiled conditionally, when generated code would change or a generated part of the type uses the name (`ExtractMethodWorkspaceTests.RefusesANameThatAGeneratedPartOfTheTypeUses`), and when projects that share the file would need different changes or one of them refuses (`ExtractMethodWorkspaceTests.RefusesWhenProjectsSharingTheFileNeedDifferentMethods`, `ExtractMethodWorkspaceTests.RefusesANameThatIsTakenInAnotherProjectSharingTheFile`).
  A file in the `obj` directory (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileInTheObjDirectory`), or that the build files name as something the build may write (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileThatTheBuildMayWrite`), is not edited.
  Nor is a file outside the directory of the workspace, such as one that a project links from elsewhere, which projects that are not loaded may compile too (`file-outside-workspace`, `ExtractMethodCommandTests.EditOfALinkedFileOutsideTheWorkspaceIsRefused`).
  A project is refused when what chooses its files depends on anything but the target framework and values that are the same in every configuration (`ConditionalSourceFilesTests.EveryProvenRefactoringRefuses`), and so is one whose targets may give the compiler files or options that are not loaded (`ConditionalSourceFilesTests.Refuses`); what else depends on the configuration is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).
  Also refused when the project, or a project it uses, has an `#if` or `#elif` anywhere whose condition depends on a symbol other than those of the target framework and platform and those its file defines, such as `DEBUG`: code that another configuration compiles can give the selection's code other types, overloads or members there, so the method's types and the variables it returns, worked out in this configuration, could convert or lose a value (`ExtractMethodWorkspaceTests.RefusesWhenAReferencedProjectHasCodeThatAnotherConfigurationCompiles`).
  Cases: `name/conditionally-excluded-code`, `refuse/preprocessor-directive`, `refuse/variable-read-in-conditional-region`, `place/conditionally-compiled-member`, `refuse/conditional-type-outside-member`, `refuse/conditional-struct-member`, `refuse/conditional-overload-in-other-file`, `statements/framework-conditional-elsewhere`, `statements/file-defined-symbol-elsewhere`.
- Move static member: **Refused** when the member or the target is conditionally compiled, when a disabled region mentions the member, also written with escapes, and when generated code would change or refers to the member.
  A file in the `obj` directory (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileInTheObjDirectory`), or that the build files name as something the build may write (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileThatTheBuildMayWrite`), is not edited.
  Nor is a file outside the directory of the workspace, such as one that a project links from elsewhere, which projects that are not loaded may compile too (`file-outside-workspace`, `ExtractMethodCommandTests.EditOfALinkedFileOutsideTheWorkspaceIsRefused`).
  A project is refused when what chooses its files depends on anything but the target framework and values that are the same in every configuration (`ConditionalSourceFilesTests.EveryProvenRefactoringRefuses`), and so is one whose targets may give the compiler files or options that are not loaded (`ConditionalSourceFilesTests.Refuses`); what else depends on the configuration is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).
  Cases: `refuse/preprocessor`, `refuse/create-target-member-in-conditional-region`, `refuse/conditional-usings`, `refuse/escaped-name-in-disabled-region`.
- Inline variable: **Refused** when the project, or a project it uses, has an `#if` or `#elif` whose condition depends on a symbol other than those of the target framework and platform and those its file defines: there the initializer could have another type, which the declaration converted and the use would not.
  Cases: `refuse/conditional-type-elsewhere`.
- Inline function: **Refused** for the same reason: there the expression could have another type, which the method's return type converted and the call would not.
  Cases: `refuse/conditional-type-elsewhere`.
- Extract variable: **Preserved** because the local is declared with `var`, so it takes the expression's type in every configuration.
  Cases: `success/conditional-type-elsewhere`.

## [H-20](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/hazards.md#h-20-where-code-runs-seen-from-inside): Where code runs, seen from inside

- Rename: **Limitation** see [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change) and [names captured as strings](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#rename-names-captured-as-strings-change), which include caller information.
  An interceptor, which names a call by its position, is refused, also when an alias names its attribute (`EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptor`, `EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptorThroughAnAlias`).
- Extract Non-capturing Lambda / IIFE: **Limitation** see [stack traces](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#not-part-of-behavior), [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change) and [reflection](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access): `MethodBase.GetCurrentMethod()` in the selection gives the lambda's method.
  Other caller information is refused by `CallerInfoChanges`.
  An interceptor, which names a call by its position, is refused, also when an alias names its attribute (`EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptor`, `EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptorThroughAnAlias`).
  Cases: `refuse/caller-argument-expression`.
- Extract Method: **Limitation** see [stack traces](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#not-part-of-behavior), [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change) and [reflection](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access), which includes `MethodBase.GetCurrentMethod`: in the selection, it gives the new method, so `GetCurrentMethod()!.Name` is the new method's name.
  It is not refused, as a stack frame is not behavior; only the caller information that the compiler writes into the code is.
  Other caller information is refused by `CallerInfoChanges`: a `[CallerMemberName]` in the selection would be the new method's name.
  An interceptor, which names a call by its position, is refused, also when an alias names its attribute (`EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptor`, `EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptorThroughAnAlias`).
  Cases: `context/caller-member-name`, `refuse/caller-argument-expression`.
- Move static member: **Limitation** see [the container is visible](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#moved-members-the-container-is-visible) and [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change).
  Other caller information is refused by `CallerInfoChanges`.
  An interceptor, which names a call by its position, is refused, also when an alias names its attribute (`EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptor`, `EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptorThroughAnAlias`).
  Cases: `refuse/create-target-caller-file-path`.

## Adversarial passes

A pass is made by a different model than the one that wrote the checks, which sees the specification and the built tool, but not the source, the tests or this page.

| Date | Attacks | Found |
| --- | --: | --- |
| 2026-12-04 | 459 | 7 ways to change behavior and a crash, in all three refactorings. Each has a case above or in `interop/dllimport-local-function`. |
| 2026-12-04 | about 350 | 6 ways to change behavior, one of them in all three refactorings. Each has a case or test above. |
| 2026-12-04 | 405 | 2 ways to change behavior, a crash, and 4 kinds of edits that no longer build. All but one have a case or test above; what analyzers report is a limitation. |
| 2026-12-04 | 1975 | 1 way for Rename to change behavior, which has cases above. Nothing in Extract Non-capturing Lambda / IIFE and Move static member. |
| 2026-12-04 | about 2000 | 5 ways to change behavior: 3 in Rename and 2 in Move static member, nothing in Extract Non-capturing Lambda / IIFE. Each has a case above. Most were choices of the compiler that its analysis API does not tell, so the compiled code is compared now. |
| 2026-12-04 | about 2050 | 2 ways to change behavior, both through project files and in Rename and Move static member: a file that only some configurations compile, and a file that the build writes. Each has a test above. Nothing in Extract Non-capturing Lambda / IIFE, and nothing through the language. |
| 2026-12-04 | 440 | 5 ways to change behavior: files and options that only a build gives the compiler (Rename, Move static member), a project file imported by a wildcard or a property (Rename), an escaped name in a disabled region (Rename, Move static member), a type named in an `[UnsafeAccessorType]` (Rename), and a file that the project reads in another encoding (all three). Each has a case or test above, or in `RenameCommandTests`. |
| 2026-12-05 | about 160 of an interrupted pass | 2 ways for Rename to change behavior: the member names of anonymous types, and a resource that the build names after a class. Each has a case or test above. |
| 2026-12-05 | about 340, by Sonnet instead of Fable | Nothing through the language. 3 ways for Rename to change behavior through names that libraries derive from a type: resources named like a type or namespace are refused now; an `EventSource` named after its class is reflection, a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access). |
| 2026-12-05 | about 590, by Sonnet instead of Fable | Nothing through the language. A file that another process held open was skipped, so its references were not updated, and a solution with a Visual Basic or F# project crashed the tool. Both now end with an error and change nothing (`RenameCommandTests`). |
| 2026-12-05 | 473, by Sonnet instead of Fable | Nothing. Two renames of enum members changed what `ToString` prints, which is a documented limitation. |
| 2026-12-05 | 302, by Sonnet instead of Fable | Nothing. A rename changed what `GetType().Name` prints, and an extraction changed when the garbage collector ran a finalizer; both are documented limitations. |
| 2026-12-14 | about 880 programs, by Fable, on Extract Method only | 3 ways to change behavior, and a needless refusal. A nullable reference known not to be null was returned as nullable, and the warning it caused failed a build that treats warnings as errors: it is returned as not nullable now, and a warning is no longer a reason to refuse. A `[Conditional]` call's arguments, which data-flow analysis does not see where the call is left out, could change or read a variable that crosses the boundary; this also moved code into or out of such calls in Extract variable and Inline variable. An `#if DEBUG` outside the member could give the selection other types, overloads or struct members in another configuration; this also applied to Inline variable and Inline function. A named tuple literal failed internal verification. Each has a case or test above. What held: copies of struct values, through members, aliases, `ref` and pointers; closures and delegate identity; writes in `try`; evaluation order and typing, including overloads, lambdas, interpolated strings, `dynamic` and expression trees; lifetimes of `using`, `stackalloc`, `fixed` and inline arrays; struct and static initialization; `await`, `return`, `goto` and loops; `checked`, `#pragma` and `#nullable` context, `[Obsolete]` and `[Experimental]`; names, keywords and convention names; `#if` in the member, multi-targeting and linked files; caller information and `#line`; places such as accessors, operators, constructors, field initializers and extension blocks; and the text of strings, line endings, comments and bad input. `MethodBase.GetCurrentMethod` naming the new method is a documented limitation. Some needless refusals remain: statements in a `switch` section or a braceless `if` body, a parenthesized operand, a `foreach` whose body calls a method, reads of primary-constructor parameters, captured variables in a lambda, local functions used only in the selection, and `allows ref struct`. |
| 2026-12-14 | about 320 programs, by Fable, on Extract Method only | 3 ways to change the identity of delegates, and an edit outside the workspace. A static method group that depends on a type parameter of the method shared its delegate with the same conversion elsewhere in the method, but not from the new method; a lambda or method group in a static constructor made a new delegate each time, but not in the new method; and a variable that the selection declares and a lambda captures was kept in its own object, apart from those captured outside, so the delegates' `Target` differed. The last two also applied to Extract Non-capturing Lambda / IIFE. With a project as the workspace, a file that it links from outside its directory was edited, though a project that was not loaded compiled it too. Each has a case or test above. What held: copies of struct values (mutating calls, getters, indexers, events, patterns, deconstruction, `foreach` and `using` on readonly fields in constructors, static constructors and `init`; `in`, `ref` and `out`; constrained calls); aliasing through address-taken and `ref` locals, `Unsafe`, spans, pointers, `__makeref`, `stackalloc`, inline arrays and fixed buffers; closures, stored delegates and deferred queries; one delegate per instantiation; constants and typing, target-typed expressions, interpolated-string handlers, expression trees, queries and `dynamic`; generics and constraints; names, including escaped, keyword-like and convention names, reflection strings and `[UnsafeAccessor]`; caller information through many forms; `checked`, `unsafe`, `[Obsolete]`, `[Experimental]`, `field`, `#line`, `LangVersion`; control and data flow; places such as operators, indexers, accessors and constructors; conditional and linked files in a loaded solution; and text and encodings. Some needless refusals remain: any input that a lambda captures, even if never written; an iterator local function wholly in the selection; `goto case` in a selected `switch`; `var (a, b) = o;` with a user `Deconstruct`; a finalizer body; and an instance member of a class with a static constructor. `Delegate d = () => 1;` is refused only by the check after the edit (`internal-verification-failed`). |
| 2026-12-14 | about 890 programs, by Fable, on Extract Method only | 4 ways to change behavior. A static async method or iterator of a class with a static constructor runs its code after it suspends in a type of its own, so on another thread a call of the new static method waited for the static constructor, which could deadlock. An interceptor whose attribute was named through a `using` alias was not seen. A lambda in a generic method moved to the new method no longer shared its delegate's `Target` with the method's other lambdas. And a `dynamic` call of the new name from outside the class failed with another message. Each has a case or test above. `internal-verification-failed` caught a selection in a lambda whose parameter types overload resolution chose, where the new method's parameter made the lambda fit another overload. What held: data flow and aliasing (about 150); struct copies (about 120); constants and typing (55); names (about 90), including convention names reached through extensions and `[UnsafeAccessor]` strings; attributes (30); static-constructor timing (45) through lambdas, local functions, threads, timers and PLINQ; the types in the signature (56); text (30); places and shapes of the selection (about 190), including C# 14 and 15 constructs, `Lock` and `AsyncLocal`; and the command line. Some needless refusals remain: a statement directly in a `switch` section or an unbraced embedded statement; a `void` call as an expression body; an instance member of a class with a static constructor that does not use `this`; a lambda that reads a variable never written again; an unknown attribute on the member; `Take(in _field)` in a constructor; and assigning a `catch` variable. |
| 2026-12-15 | 433 programs, by Fable, on Extract Method only | 1 way to change behavior: a lambda in a generic local function, or in a function nested in one, makes a new delegate each time it runs, as the compiler keeps no delegate whose method is generic, but in the new method it keeps one, so delegates that were different became the same one. It has cases above; Extract Non-capturing Lambda / IIFE leaves the lambda in the local function, so it did not share it. `internal-verification-failed` caught 4 more, now refused before the edit: an expression body that is not a statement, which became a call that also fits `Action`; a body that always throws, whose end became reachable; and a lambda as the operand of a user-defined operator; Extract Non-capturing Lambda / IIFE shared all of these, and also the check of lambda parameters, which it now makes too. The fourth, an unbraced statement that declares a pattern variable, is extracted now. What held: captured variables and their hidden writes (40); classes with a static constructor (48); unbraced bodies and switch sections (45); lambdas in overloaded calls, constructors, indexers, `Add` and operators (85); convention names and `dynamic` (16); struct copies in constructors (9); hidden aliases (10); `[SkipLocalsInit]` (26); delegate caches in static constructors, generic methods and classes, and method groups (14); odd selections (45); and other places and features (60), including C# 14 constructs, `Lock`, `Interlocked` and ref structs. A needless refusal is gone: a lambda parameter used in the selection when an enclosing call that does not receive the lambda is overloaded. Some remain: `Sum`, `ContinueWith` and `Sort` with a lambda whose result type is the same under every candidate it fits; a lambda in the selection that reads a captured variable that never changes; the body of an expression-bodied `void` method or lambda; `nameof` of a type parameter in a generic method; and `stackalloc` or `Unsafe.SkipInit` that never leaves the selection. |
| 2026-12-15 | 732 programs, by Fable, on Extract Method only | 1 way to change behavior: a local that the selection declares, whose address `Unsafe.AsPointer`, `Unsafe.AsRef`, a span made from a reference, or a callee given it by `ref` or `in` may keep, ended its life when the new method returned, so the kept address read other data. Only locals declared outside the selection were refused; now those inside are too, in Extract Non-capturing Lambda / IIFE as well. `internal-verification-failed` caught 2 more, now refused before the edit: a tuple literal converted to a nullable tuple type whose element converts by a user-defined operator, which runs that operator before the next element is evaluated, and a tuple literal whose element names differ from those of the type it converts to. Also found, and documented in the specification as a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#when-the-runtime-prepares-code): the runtime loads the types and assemblies a method names, and interns its string literals, when it compiles the method, so moving code into a new method moves that to its first call, or skips it when the call is not reached. What held: primary constructor parameters and readonly fields (28); overrides and interface implementations with constraints (10); delegate identity with and without `--allow-delegate-identity-changes`, which never let `==` change (66); writes in loops, lost on exceptions, and through aliasing parameters, ref locals, pointers and spans (56); odd selections and text (60); names (54); readonly members, `in` operators and ref returns (40); conversions and overloads, tuples, interpolated strings, `with`, `params` spans (111); static constructors (40); attributes, member kinds, struct contexts, `Lock`, `AsyncLocal` and events (166). |
| 2026-12-16 | about 290 programs, by Sonnet (Fable's limit had run out), on Extract Method only | Nothing. What held: overloads and conversions at the new method's boundary, such as `0` to an enum or `object`, `b ? 1 : 'a'`, small constants, `params`, `null`, method groups, lambdas, spans and user-defined operators (30, almost all refused); ref returns and fields, `Lock`, `lock`, `Monitor`, `Interlocked`, `Volatile` and `[ThreadStatic]` (25); writes lost on an exception, with 20 kinds of implicit throw, `finally`, filters, `using` and `foreach` (38, all refused); the new name against locals, parameters, pattern and `foreach` variables, extensions, `using static`, outer, base and nested types (22, all refused); locals declared in the selection and used after (18); aliasing through `in`, pointers and spans (15); `dynamic` inside other types; and about 75 extractions that kept behavior, in accessors, partial methods, generic math, explicit implementations, records, ref structs, catch filters, switch arms, iterators, `async` methods, raw strings and `with`, and with more than seven results. No crash and no `internal-verification-failed`. |

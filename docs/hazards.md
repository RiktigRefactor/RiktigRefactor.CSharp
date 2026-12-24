# Hazards

How the core refactorings, and the five that restructure `if` statements, answer every entry of the [hazard catalogue](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md); the other experimental refactorings have no answers here.

- **Cannot arise**, **Refused**, **Preserved** and **Limitation** are the kinds of answer the catalogue defines.
- Test cases are directories under `RiktigRefactor.CSharp.Tests/Cases`, in the directory of the refactoring; those of Consolidate Duplicate Conditional Fragments are in `ConsolidateConditionalFragments`.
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

The [checks after the change](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/correctness-and-refusal-principles.md#verification-after-transformation) are a backstop for the answers, not a replacement.

## [H-1](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-1-capture-hiding-and-overloads): Capture, hiding and overloads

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
- Move Static Member: **Refused** by `RewriteVerifier`, which re-binds every name in the solution, moved or not.
  Cases: `refuse/overload-captured`, `refuse/import-captures-extension`, `refuse/hides-base-member`.
- Split And-Condition: **Refused** by `ConditionVariables`, which refuses when the name of a variable that a later operand declares is written anywhere in its scope outside the `if`; a variable of the first operand keeps its scope.
  `RewriteVerifier` re-binds every name in the solution.
  Cases: `refuse/variable-assigned-after`, `refuse/variable-named-in-local-function`, `basic/first-operand-variable-used-after`.
- Join Nested Ifs: **Refused** by `ConditionVariables`, which refuses when the name of a variable that the inner condition declares is written anywhere in the scope that it joins, and by `RewriteVerifier`, which re-binds every name in the solution.
  Cases: `refuse/variable-named-like-assigned-field`, `refuse/variable-named-in-outer-condition`, `refuse/variable-declared-by-later-if`.
- Chain Exclusive Ifs: **Cannot arise** because no name moves to another scope: `else` goes before the second `if`, whose conditions declare no variable.
  `RewriteVerifier` re-binds every name in the solution anyway.
- Consolidate Duplicate Conditional Fragments: **Refused** by `MovableStatement` when the statement declares a name into its block, and by the comparison of the copies when a name in one refers to something else than in another; `RewriteVerifier` re-binds every name at its new place.
  Cases: `refuse/local-of-branch`, `refuse/last-branch-uses-field`, `refuse/out-variable`, `refuse/pattern-variable-of-else-if`.
- Move Statement into Branches: **Refused** by `RewriteVerifier`, as every name of every copy must refer to what it did after the `if`, and by `MovableStatement` when the statement declares a name into its block.
  Cases: `refuse/local-named-like-assigned-field`, `refuse/local-function-of-branch`, `refuse/pattern-variable-of-else-if`, `refuse/out-variable`.

## [H-2](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-2-choices-made-without-a-name): Choices made without a name

- Rename: **Refused** by `OperationVerifier`, by `CompiledCodeVerifier`, which compares the code that the compiler writes for every method, so also choices that its analysis API does not tell, and by `RenamePreconditions` when the old or new name is one that a language construct looks up.
  Cases: `implicit-name/get-enumerator`, `implicit-name/deconstruct`, `capture/collection-initializer-add`, `implicit-name/namespace-spread`, `implicit-name/namespace-loop-deconstruction`, `implicit-name/namespace-tuple-equality`, `implicit-name/namespace-fixed`.
- Extract Non-capturing Lambda / IIFE: **Preserved** as `ExtractedOperationVerifier` checks: it compares every constructor, operator, conversion and pattern member inside and around the selection.
  A selection that returns from the function around it is in a lambda that returns the type that function returns, or the type its task holds, so each `return` in it converts as it did, and the verifier checks that the call is returned without another conversion.
  A lambda around the selection still returns values of the type the compiler gave it, so it fits the delegate that was chosen; if it now fits another overload too, the result does not compile or the verifier finds another choice.
  Cases: `tail-return/converted-to-return-type`, `tail-return/target-typed-values`, `tail-return/chosen-overload-kept`, `tail-return/lambda-with-value`.
  Cases: `expression/whole-argument`, `expression/implicit-numeric-conversion`.
- Extract Method: **Preserved** as `ExtractedOperationVerifier` checks: it compares every constructor, operator, conversion and pattern member inside and around the selection.
  The call names its type arguments, so none is inferred, and the method returns the selection's own type, so every conversion stays at the call.
  A selection that returns from the function around it is in a method that returns the type that function returns, or the type its task holds, so each `return` in it converts as it did, and the verifier checks that the call is returned without another conversion.
  A lambda around the selection still returns values of the type the compiler gave it, so it fits the delegate that was chosen; if it now fits another overload too, the result does not compile or the verifier finds another choice.
  Cases: `tail-return/converted-to-return-type`, `tail-return/target-typed-values`, `tail-return/chosen-overload-kept`, `tail-return/lambda-with-value`.
  Cases: `expression/whole-argument`, `expression/implicit-numeric-conversion`, `generic/type-parameter-only-in-body`.
- Move Static Member: **Refused** by `OperationVerifier`, which compares them in the whole solution, and by `CompiledCodeVerifier`, which compares the code that the compiler writes for every method, so also choices that its analysis API does not tell.
  Cases: `refuse/private-constructor-overload`, `refuse/widening-constructor-changes-overload`, `refuse/spread-with-other-usings`, `refuse/private-add`, `refuse/private-dispose-async`, `refuse/private-dispose-ref-struct`.
- Split And-Condition: **Refused** by `AndOperands`, which accepts only the predefined `&&` on operands whose own type is `bool`, so that no operator or conversion tests them.
  `RestructuringVerifier` compares every other choice of the compiler in the member.
  Cases: `refuse/user-defined-and`, `refuse/converted-operand`.
- Join Nested Ifs: **Refused** by `AndOperands`, as in Split And-Condition; `RestructuringVerifier` compares every other choice of the compiler in the member.
  Cases: `refuse/user-defined-true`, `refuse/converted-condition`.
- Chain Exclusive Ifs: **Refused** by `ConstantTest`, which accepts only the predefined `==` on built-in types, and by `UnwrittenReferences` when an operator, a conversion, a pattern, a deconstruction or a loop calls a member that gets a reference to the variable, which can change it.
  Cases: `refuse/user-defined-equality`, `refuse/user-defined-conversion`, `refuse/conversion-with-in-parameter`, `refuse/operator-with-in-parameter`, `refuse/compound-operator-with-in-parameter`, `refuse/positional-pattern-with-in-receiver`, `refuse/property-pattern-with-ref-receiver`, `refuse/property-pattern-in-tuple`, `refuse/foreach-with-in-receiver`, `basic/members-that-take-the-value`.
- Consolidate Duplicate Conditional Fragments: **Preserved** as `RestructuringVerifier` checks: it compares every constructor, operator, conversion and pattern member of each copy with those of the statement that stays, and of the rest of the member.
  Cases: `basic/nested-declarations`, `basic/discards-and-anonymous-types`.
- Move Statement into Branches: **Preserved** as `RestructuringVerifier` checks: it compares every constructor, operator, conversion and pattern member of the statement with those of each copy, and of the rest of the member.
  Cases: `basic/declarations-of-many-kinds`, `basic/named-arguments-and-generics`.

## [H-3](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-3-relationships-that-no-reference-names): Relationships that no reference names

- Rename: **Refused** by `DispatchVerifier`, which compares the member that fills every interface slot of every type, and what every member overrides.
  It also finds virtual methods with the name and arity of a slot that differ from it only in `ref`, `out` or `in`: C# does not count them as implementing it, but the runtime does not tell them apart.
  A member that implements one outside the workspace is not renamed.
  Cases: `dispatch/default-interface-method`, `dispatch/default-interface-property`, `dispatch/reimplemented-interface`, `dispatch/inherited-implementation-hidden`, `dispatch/runtime-ignores-ref-kind`, `dispatch/ref-kinds-that-match-no-slot`, `dispatch/same-signature-from-type-argument`, `dispatch/other-signature-from-type-argument`, `interface/implements-framework-interface`.
- Extract Non-capturing Lambda / IIFE: **Cannot arise** because the extraction declares no member and changes no signature.
- Extract Method: **Refused** when a base type or an interface of the containing type has a member with the new name.
  The method is private and not virtual, so it can't override or implement anything; `MethodVerifier` checks that, and `DispatchVerifier` compares what fills every interface slot and what every member overrides.
  Cases: `name/interface-member`, `name/inherited-private-member`.
- Move Static Member: **Refused** by `DispatchVerifier`.
  Cases: `refuse/static-virtual-slot`, `refuse/widening-implements-interface`.
- Split And-Condition: **Cannot arise** because the refactoring declares no member, and changes no name, signature or container of one.
- Join Nested Ifs: **Cannot arise** because the refactoring declares no member, and changes no name, signature or container of one.
- Chain Exclusive Ifs: **Cannot arise** because the refactoring declares no member, and changes no name, signature or container of one.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because the refactoring declares no member, and changes no name, signature or container of one.
- Move Statement into Branches: **Cannot arise** because the refactoring declares no member, and changes no name, signature or container of one.

## [H-4](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-4-names-the-language-or-runtime-looks-up-by-convention): Names the language or runtime looks up by convention

- Rename: **Refused** by `RenamePreconditions`, which knows the names each construct looks up, by `RecognizedNames`, which refuses `Finalize`, the `GetInstance` that the runtime calls to get a custom marshaler, and everything in `System` and the other namespaces where the compiler finds types by name, by a check for query variables, which become properties of objects that methods other than those of LINQ can look at, by `DispatchVerifier`, which compares the entry point and the member that holds each positional parameter of a record, and by `CompileErrors`, which writes the assembly, because the compiler looks up the members of an `async` method builder only then. `CompiledCodeVerifier` finds the constructs that use another member than before.
  A new name with a formatting character, which the compiler ignores, is refused.
  Cases: `implicit-name/dispose`, `implicit-name/record-equals`, `virtual/override-of-framework-member`, `recognized-name/conditional-attribute`, `recognized-name/namespace`, `recognized-name/finalize`, `recognized-name/marshaler-factory`, `recognized-name/equality-operator-dynamic`, `recognized-name/equality-operator-expression-tree`, `implicit-name/query-variable-in-object`, `implicit-name/async-method-builder`, `implicit-name/positional-property`, `implicit-name/positional-parameter`, `implicit-name/positional-property-gained`, `implicit-name/positional-field`, `implicit-name/positional-inherited-property`, `implicit-name/union-member`, `invalid-identifier/formatting-character`.
- Extract Non-capturing Lambda / IIFE: **Cannot arise** because the extraction declares no member.
- Extract Method: **Refused** by `MethodName`, which knows the names the compiler, the runtime and common frameworks look up, and refuses every name in a type that derives from a game engine's, which calls private methods by names the tool does not know.
  A name with a formatting character, which the compiler ignores, is refused. `DispatchVerifier` compares the entry point.
  Cases: `name/convention-dispose`, `name/convention-main`, `name/convention-get-enumerator`, `name/convention-should-serialize`, `name/engine-calls-by-name`, `name/formatting-character`.
- Move Static Member: **Refused** by the planner: `Main`, module initializers, and extension methods with a looked-up name don't move. `CompileErrors` writes the assembly, because the compiler looks up the members of an `async` method builder only then.
  Cases: `refuse/module-initializer`, `refuse/widening-pattern-name`, `refuse/async-method-builder`.
- Split And-Condition: **Cannot arise** because the refactoring declares no member, and changes no name, signature or container of one.
- Join Nested Ifs: **Cannot arise** because the refactoring declares no member, and changes no name, signature or container of one.
- Chain Exclusive Ifs: **Cannot arise** because the refactoring declares no member, and changes no name, signature or container of one.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because the refactoring declares no member, and changes no name, signature or container of one.
- Move Statement into Branches: **Cannot arise** because the refactoring declares no member, and changes no name, signature or container of one.

## [H-5](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-5-binding-at-run-time): Binding at run time

- Rename: **Refused** by `DynamicAccess`, which finds `dynamic` calls, accesses and named arguments that use the old or new name.
  Cases: `dynamic/member-accessed-by-name`, `dynamic/named-argument-of-dynamic-receiver`, `dynamic/overload-chosen-by-dynamic-argument`, `dynamic/overload-added-to-unqualified-call`.
- Extract Non-capturing Lambda / IIFE: **Refused** by `MovableOperations`, which has no dynamic operation, and by the check for constants, which run-time binding treats specially.
  Cases: `refuse/dynamic-operation`, `refuse/constant-argument-of-dynamic-call`.
- Extract Method: **Refused** by `MovableOperations`, which has no dynamic operation, for the selection.
  A dynamic call binds to a private method only from inside its type, where the new name may not be written.
  From outside, it fails with another message when it finds the private method, so a member name that nothing binds to anywhere in the workspace refuses the new name too (`dynamic-access-possible`).
  Cases: `refuse/name-used-by-dynamic-call`.
  Cases: `refuse/dynamic-operation`, `refuse/constant-argument-of-dynamic-call`, `name/dynamic-call-with-the-name`.
- Move Static Member: **Refused** by `DynamicAccess` for uses of the member and of every member that is made more accessible, and by `MovableOperations` for the member's own code.
  Cases: `refuse/overload-chosen-by-dynamic-argument`, `refuse/dynamic-access-to-private-member`, `refuse/widened-overload-found-by-dynamic`, `refuse/widened-constructor-found-by-dynamic`.
- Split And-Condition: **Refused** for an operand that is `dynamic`, whose truth is tested by operators found at run time.
  A `dynamic` call elsewhere in the `if` binds in the same type and with the same arguments.
  Cases: `refuse/dynamic-operand`.
- Join Nested Ifs: **Refused** for a condition that is `dynamic`, as in Split And-Condition.
  Cases: `refuse/dynamic-condition`.
- Chain Exclusive Ifs: **Refused** by `ConstantTest` when the variable is `dynamic`, and by `UnchangedVariable` when it is used in a dynamic operation.
  Cases: `refuse/dynamic`.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because a `dynamic` call in the statement binds from the same type, with arguments of the same types, wherever in the method it is.
- Move Statement into Branches: **Preserved** because a `dynamic` call in the statement binds from the same type, with arguments of the same types, wherever in the method it is.
  Cases: `basic/names-without-declaration`.

## [H-6](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-6-names-in-strings): Names in strings

- Rename: **Refused** when the compiler or the runtime itself resolves the string: `[UnsafeAccessor]`, `[UnsafeAccessorType]`, `[CallerArgumentExpression]`, `[DllImport]`, `[Conditional]` and their like, also when the string is written with `nameof`, as `AttributeStrings` checks.
  `[UnsafeAccessor]` also finds the accessors of a property or event, such as `get_Total`, by the name.
  A `[DllImport]` without an entry point gets the old name written out, on whichever part of a partial method it is; `NativeEntryPoints` refuses the rename when that is not possible, as for an accessor.
  A type or namespace is not renamed if the build names an embedded resource after it or like it (`EditedFilesTests.RenameRefusesWhenAResourceFileIsNamedAfterAClass`, `EditedFilesTests.RenameRefusesWhenAnEmbeddedResourceIsNamedLikeTheTypeOrNamespace`).
  Any other string equal to the old name gets a warning (`RenameWarningTests.WarnsWhenAStringEqualsTheOldName`), and names computed at run time are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access).
  Cases: `interop/unsafe-accessor`, `interop/dllimport-implicit-entry-point`, `caller-info/caller-argument-expression-parameter-name`, `interop/dllimport-entry-point-nameof`, `interop/dllimport-entry-point-constant`, `interop/dllimport-library-nameof`, `interop/conditional-nameof`, `caller-info/caller-argument-expression-other-nameof`, `interop/unsafe-accessor-type-names-namespace`, `interop/unsafe-accessor-property`, `interop/unsafe-accessor-event`, `interop/marshal-type-names-type`, `interop/dllimport-partial-method`, `interop/dllimport-property-accessor`.
- Extract Non-capturing Lambda / IIFE: **Cannot arise** because no declaration changes its name or its container.
- Extract Method: **Refused** when an `[UnsafeAccessor]` method names the new name, by its attribute or by its own name, and when any string constant in the workspace, generated code included, equals it, a literal, a `nameof` or constant strings joined together, because the runtime or reflection that looks a method up by it would find the new method.
  Names computed at run time are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access).
  Cases: `name/unsafe-accessor-names-the-name`, `name/unsafe-accessor-named-like-the-name`, `name/name-in-string`.
- Move Static Member: **Refused** when an attribute is given the member's `nameof`, which test frameworks look up in the type around it, and when an `[UnsafeAccessor]` names the member.
  A string equal to the member's name gets a warning (`MoveStaticMemberWarningTests.WarnsWhenAStringEqualsTheMembersName`), and names computed at run time are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access).
  Cases: `refuse/name-in-attribute`, `refuse/unsafe-accessor`.
- Split And-Condition: **Cannot arise** because no declaration changes its name or its container.
- Join Nested Ifs: **Cannot arise** because no declaration changes its name or its container.
- Chain Exclusive Ifs: **Cannot arise** because no declaration changes its name or its container.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because no declaration changes its name or its container.
- Move Statement into Branches: **Cannot arise** because no declaration changes its name or its container.

## [H-7](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-7-order-and-count): Order and count

- Rename: **Cannot arise** because no expression moves; `DocumentChangeMap` refuses any other change of shape.
- Extract Non-capturing Lambda / IIFE: **Preserved** because the selection runs where it was, once each time it did.
  Passing variables and `this` runs no code, as `ExtractedOperationVerifier` checks.
  A tuple literal that converts to another tuple type, also inside a nullable conversion, is refused (`target-typed-expression`): it converts each element as soon as that is evaluated, while the tuple the lambda returns would convert after all of them.
  A `return` that leaves the selection now leaves the lambda, so it is **refused** (`non-local-control-flow`) unless the selection is the end of the body of the function around it and nothing but `return` and exceptions leaves it: then every path through it ended that function, and returning the call, or ending with the call where the function returns no value, ends it at the same point.
  Cases: `tail-return/guard-then-return`, `tail-return/void-return`, `tail-return/returns-from-loop-switch-and-try`, `tail-return/end-not-reachable-without-final-return`, `refuse/return-in-selection`, `refuse/return-before-other-statements`, `refuse/return-in-nested-block-at-end`, `refuse/return-and-break-leave`, `refuse/yield-break-at-end`.
  Cases: `expression/evaluation-order`, `statements/loop-carried-write`, `refuse/tuple-literal-converted-to-nullable-tuple`, `refuse/range-of-implicit-indexer`.
- Extract Method: **Preserved** because the call is where the selection was, and runs it once each time it ran.
  Passing variables and `this` runs no code, as `ExtractedOperationVerifier` checks.
  The call is one statement, so it can also replace statements of a `switch` section, or a statement that is the body of an `if`, `else`, loop, `using` or `lock` without braces; where it would have to declare a variable there, the result does not compile, and is refused.
  A tuple literal that converts to another tuple type is refused, as for Extract Non-capturing Lambda / IIFE.
  A `return` that leaves the selection now leaves the method, so it is **refused** (`non-local-control-flow`) unless the selection is the end of the body of the function around it and nothing but `return` and exceptions leaves it: then every path through it ended that function, and returning the call, or ending with the call where the function returns no value, ends it at the same point.
  Cases: `tail-return/guard-then-return`, `tail-return/void-return`, `tail-return/returns-from-loop-switch-and-try`, `tail-return/end-not-reachable-without-final-return`, `refuse/return-in-selection`, `refuse/return-before-other-statements`, `refuse/return-in-nested-block-at-end`, `refuse/return-and-break-leave`, `refuse/yield-break-at-end`.
  Cases: `expression/evaluation-order`, `statements/loop-carried-write`, `refuse/tuple-literal-converted-to-nullable-tuple`, `refuse/range-of-implicit-indexer`, `statements/switch-section`, `statements/unbraced-if-body`, `statements/unbraced-loop-body`, `refuse/break-in-switch-section`, `refuse/braced-if-body`.
- Move Static Member: **Cannot arise** for code in bodies, because a type name before a static member evaluates nothing.
  Initializers are under H-14.
- Split And-Condition: **Preserved** because nested `if` statements evaluate the same operands in the same order, each only when those before it are true, and testing a `bool` runs no code.
  A `bool` that is neither 0 nor 1, which only unsafe code, overlapping fields or native code make, can be true in one form and false in the other; that is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#values-that-the-language-does-not-allow).
  Cases: `basic/two-operands`, `basic/three-operands`, `basic/and-in-argument`, `basic/await-in-operand`.
- Join Nested Ifs: **Preserved** because `&&` evaluates the same conditions in the same order, the inner one only when the outer one is true; a condition that binds less tightly gets parentheses.
  A `bool` that is neither 0 nor 1, which only unsafe code, overlapping fields or native code make, can be true in one form and false in the other; that is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#values-that-the-language-does-not-allow).
  Cases: `basic/two-conditions`, `basic/or-in-outer`, `basic/coalesce`, `basic/assignment`, `basic/query-as-condition`.
- Chain Exclusive Ifs: **Refused** unless the comparisons that the chain skips would have been false and have no effect: `ConstantTest` accepts only a variable compared with a constant, and the constants must differ.
  Cases: `refuse/same-constant`, `refuse/same-constant-in-else-if`, `refuse/second-has-else`, `refuse/field`, `basic/body-that-leaves`.
- Consolidate Duplicate Conditional Fragments: **Preserved** because exactly one branch runs, and the statement ran at its end and runs right after it now; a branch that leaves before its end skips the statement either way.
  A chain without `else` is refused.
  Cases: `basic/branch-that-can-leave`, `basic/in-try-in-loop`, `refuse/no-else`, `refuse/chain-without-else`, `refuse/branch-returns`.
- Move Statement into Branches: **Preserved** because exactly one branch runs, and has a copy at its end unless the compiler finds its end unreachable.
  A chain without `else` is refused.
  Cases: `basic/branch-that-returns`, `basic/goto`, `basic/endless-loop`, `basic/in-try-in-loop`, `refuse/no-else`, `refuse/chain-without-else`.

## [H-8](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-8-arguments-that-are-not-always-evaluated): Arguments that are not always evaluated

- Rename: **Cannot arise** because no expression moves.
  A change of the interpolated-string handler or the called method is under H-2.
- Extract Non-capturing Lambda / IIFE: **Preserved** because the call is evaluated under the same conditions as the selection was.
  **Refused** when a call of a `[Conditional]` method in the selection may change a variable from outside through its arguments, or one outside the selection uses a variable that the selection assigns: where the call is left out, data-flow analysis sees nothing its arguments do, and another configuration may compile it.
  Cases: `expression/short-circuit`, `refuse/conditional-call-writes-argument`, `refuse/conditional-call-reads-after`.
- Extract Method: **Preserved** because the call is evaluated under the same conditions as the selection was, and the method is declared in the same file, with the same `#define` symbols.
  **Refused** when a call of a `[Conditional]` method in the selection may change a variable from outside through its arguments, by assigning it, passing it by `ref` or calling a member of a struct, or one outside the selection uses a variable that the selection assigns: where the call is left out, data-flow analysis sees nothing its arguments do, and another configuration may compile it, so the method would not return the variable.
  Cases: `expression/short-circuit`, `refuse/conditional-call-writes-argument`, `refuse/conditional-call-ref-argument`, `refuse/conditional-call-mutates-struct`, `refuse/conditional-call-reads-after`, `refuse/conditional-call-debug-assert`, `statements/conditional-call-reads-only`.
- Move Static Member: **Refused** when the member's or the target's file has `#define` or `#undef`, which decide whether calls to `[Conditional]` methods are compiled.
  Cases: `refuse/conditional-call-in-target-file`, `refuse/create-target-conditional-call`.
- Split And-Condition: **Preserved** because an operand after `&&` becomes a condition in the outer `if`, which is evaluated under the same condition.
  Nothing moves into or out of an argument.
  Cases: `basic/three-operands`, `basic/grouped-rest`, `refuse/or-with-and-inside`.
- Join Nested Ifs: **Preserved** because the inner condition becomes an operand after `&&`, which is evaluated under the same condition.
  Nothing moves into or out of an argument.
  Cases: `basic/and-chains`, `basic/conditional-in-inner`.
- Chain Exclusive Ifs: **Cannot arise** because no expression moves; the conditions that the chain does not evaluate are under H-7.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because a whole statement moves, with everything that decides whether its parts are evaluated.
- Move Statement into Branches: **Cannot arise** because a whole statement moves, with everything that decides whether its parts are evaluated.

## [H-9](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-9-constants): Constants

- Rename: **Cannot arise** because an expression changes its constant value only by binding to something else (H-1), except `nameof`, which is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#rename-names-captured-as-strings-change).
- Extract Non-capturing Lambda / IIFE: **Refused** for a constant expression, and for a constant declared in the selection and used after it.
  Constants from outside stay constants in the lambda.
  Cases: `refuse/constant-sum-argument-of-dynamic-call`, `refuse/constant-string-in-constant-concatenation`, `refuse/constant-local-used-after`, `statements/constant-local-used-inside`.
- Extract Method: **Refused** for a constant expression, for a constant declared in the selection and used after it, and for a local constant from outside, which a method can't see and a parameter can't be.
  Cases: `refuse/constant-sum-argument-of-dynamic-call`, `refuse/constant-string-in-constant-concatenation`, `refuse/constant-local-used-after`, `scope/constant-local`.
- Move Static Member: **Preserved** because a moved constant is still a constant, as `OperationVerifier` checks at every use.
  Cases: `basic/constant`.
- Split And-Condition: **Refused** when an operand has a constant value, which decides what the compiler finds reachable and assigned.
  Cases: `refuse/constant-operand`.
- Join Nested Ifs: **Refused** when a condition or an operand of it has a constant value.
  Cases: `refuse/constant-condition`.
- Chain Exclusive Ifs: **Refused** when two constants are equal after conversion to the type they are compared in, or when a constant is a named one, whose value can change.
  Cases: `refuse/character-and-its-code`, `refuse/enumeration-members-with-one-value`, `refuse/uint-with-negative`, `refuse/named-constant`.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because the statement keeps its text, so an expression in it that is a constant stays one; `RestructuringVerifier` compares the constants.
- Move Statement into Branches: **Cannot arise** because the statement keeps its text, so an expression in it that is a constant stays one; `RestructuringVerifier` compares the constants.

## [H-10](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-10-arithmetic-context): Arithmetic context

- Rename: **Cannot arise** because no expression moves.
- Extract Non-capturing Lambda / IIFE: **Preserved** because a lambda inherits the `checked` or `unchecked` context around it, as `ExtractedOperationVerifier` checks at every operator and conversion.
  Cases: `expression/checked-context`.
- Extract Method: **Refused** inside a `checked` or `unchecked` statement or expression, which a method declared elsewhere does not inherit.
  The method is in the same project, which has one overflow option, and `ExtractedOperationVerifier` compares every operator and conversion.
  Cases: `context/checked-expression-around`, `context/unchecked-statement-around`.
- Move Static Member: **Cannot arise** because a `checked` statement moves with the member, and the target is in the same project, which has one overflow option. `OperationVerifier` compares every operator.
- Split And-Condition: **Cannot arise** because the operands stay in the same `checked` or `unchecked` context, which `RestructuringVerifier` compares.
- Join Nested Ifs: **Cannot arise** because the conditions stay in the same `checked` or `unchecked` context, which `RestructuringVerifier` compares.
- Chain Exclusive Ifs: **Refused** for `float`, `double` and `decimal` variables, and for an integer that is compared as one, as rounding can make different constants equal.
  Cases: `refuse/double-variable`, `refuse/decimal-variable`, `refuse/int-compared-as-float`.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because a `checked` or `unchecked` statement around the copy would be the branch itself, which must be a plain block; `RestructuringVerifier` compares the context of every operation.
- Move Statement into Branches: **Cannot arise** because every branch that gets a copy is a plain block; `RestructuringVerifier` compares the context of every operation.

## [H-11](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-11-copies-of-values): Copies of values

- Rename: **Cannot arise** because no variable is added or removed.
- Extract Non-capturing Lambda / IIFE: **Refused** for a variable that something other than the selected code can change or see while the lambda runs: captured variables, `this` of a struct, `ref` variables, and variables that `LastingReferences` finds a pointer or a reference to. `StructCopies` accepts only uses of a mutable struct that are known to read it, because patterns, loops and indices call members too.
  Also refused: a variable that a member of an `extension(ref …)` block is called on, which gets a reference to it; `ToString`, `Equals` and `GetHashCode` of a nullable struct, which call the struct's own in place; and a pattern on a union whose own members may change it.
  In a constructor that includes readonly fields, which a lambda can only copy.
  A variable pinned by `fixed`, or whose fixed-size buffer is read as a pointer, counts as having its address taken.
  A variable that the selection declares and a lambda or local function in it captures is refused when a `goto` can run the selection again without entering the variable's scope again: a `goto` to a label before the selection in the block that holds it.
  A variable is made when its scope is entered, so the lambdas of both runs share it, and the second run's assignment changes what the first lambda sees, while in the lambda each run would make its own.
  Their delegates, which were equal, would no longer be.
  A label outside that block, or a loop, enters the block again, which makes a new variable, so they are not refused.
  Cases: `refuse/captured-declaration-run-again-by-goto`, `statements/captured-declaration-before-forward-goto`.
  A lambda that returns from the function around it returns no variables, because only disposal and the caller run after the call; what they can see, captured variables, `ref` and `out` parameters, and variables that a reference may be kept to, also one that a conversion, an indexer or a range takes, is refused as above.
  Cases: `tail-return/variable-written-and-not-returned`, `refuse/tail-return-writes-captured-variable`, `refuse/tail-return-writes-ref-parameter`, `refuse/tail-return-assigns-out-parameter`, `refuse/tail-return-of-reference`, `refuse/write-seen-through-indexer`, `refuse/write-seen-through-conversion`, `refuse/write-seen-through-indexer-of-struct`.
  Cases: `refuse/captured-variable`, `refuse/ref-local`, `refuse/address-stored-in-field`, `refuse/using-variable-changed-before-dispose`, `refuse/address-from-unsafe-class`, `refuse/address-kept-by-callee`, `refuse/address-returned-by-callee`, `refuse/address-kept-by-struct-member`, `refuse/address-kept-by-operator`, `refuse/address-pinned-through-get-pinnable-reference`, `refuse/fixed-size-buffer-read-as-pointer`, `refuse/struct-this`, `refuse/struct-variable-receiver`, `refuse/struct-changed-by-property-pattern`, `refuse/struct-changed-by-positional-pattern`, `refuse/struct-changed-by-index-from-end`, `refuse/type-parameter-changed-by-pattern`, `refuse/struct-changed-by-foreach`, `refuse/readonly-struct-field-in-constructor`, `refuse/static-readonly-struct-field-in-static-constructor`, `refuse/reference-kept-in-ref-struct`, `refuse/variable-with-ref-local`, `refuse/extension-block-changes-receiver`, `refuse/extension-block-returns-reference`, `refuse/nullable-calls-value-in-place`, `refuse/union-changed-by-pattern`.
- Extract Method: **Refused** for a variable that something other than the selected code can change or see while the method runs, as for Extract Non-capturing Lambda / IIFE.
  `this` is not copied: an instance method runs on the same object, or in a struct on the same variable, and it is `readonly` exactly when the member is, so `this` is copied before the same calls as before.
  Where no instance method can be called on the same `this`, in a struct's constructor, lambdas and local functions, it is refused.
  A captured variable is not refused when nothing can change it: it is only read, and assigned only where it is declared, a local by its initializer or a parameter by the call, with no `goto` in the member that could run the declaration again; then the method's copy has the value that the variable keeps.
  A lambda in the selection that captures it would capture the copy, in an object of its own, so it is refused unless its delegate is passed to LINQ to Objects, which never compares it.
  Cases: `expression/captured-variable-never-changed`, `expression/captured-by-linq-lambda`, `refuse/captured-variable-declared-again-by-goto`, `refuse/captured-variable-never-changed-by-stored-lambda`.
  A variable that the selection declares and a lambda or local function in it captures is refused, as for Extract Non-capturing Lambda / IIFE, when a `goto` can run the selection again without entering the variable's scope again: a `goto` to a label before the selection in the block that holds it, or, in a `switch` section, to a label in the same `switch`, or any `goto case` or `goto default`.
  Cases: `refuse/captured-declaration-run-again-by-goto`, `refuse/captured-declaration-run-again-by-goto-case`, `statements/captured-declaration-before-forward-goto`, `statements/captured-declaration-in-block-entered-again-by-goto`.
  A method that returns from the function around it returns no variables, because only disposal and the caller run after the call; what they can see, captured variables, `ref` and `out` parameters, and variables that a reference may be kept to, also one that a conversion, an indexer or a range takes, is refused as above.
  Cases: `tail-return/variable-written-and-not-returned`, `refuse/tail-return-writes-captured-variable`, `refuse/tail-return-writes-ref-parameter`, `refuse/tail-return-assigns-out-parameter`, `refuse/tail-return-of-reference`, `refuse/write-seen-through-indexer`, `refuse/write-seen-through-conversion`, `refuse/write-seen-through-indexer-of-struct`.
  Cases: `refuse/captured-variable`, `refuse/ref-local`, `refuse/address-stored-in-field`, `refuse/using-variable-changed-before-dispose`, `refuse/address-kept-by-callee`, `refuse/struct-variable-receiver`, `refuse/struct-changed-by-property-pattern`, `refuse/struct-changed-by-foreach`, `refuse/readonly-struct-field-in-constructor`, `refuse/reference-kept-in-ref-struct`, `this/struct-writes-field`, `this/struct-readonly-member`, `this/struct-readonly-member-calls-mutator`, `this/struct-assigns-this`, `this/struct-constructor`, `this/struct-lambda`.
- Move Static Member: **Cannot arise** because a static field is one variable wherever it is declared.
  A readonly field that a static constructor mutates is refused under H-14.
- Split And-Condition: **Refused** by `ConditionVariables` when a lambda, a local function, a query, a `ref` local or a pointer can keep a variable that a later operand declares, as a `goto` back to before the `if` would make a new one.
  Cases: `refuse/variable-captured-with-goto`, `refuse/variable-aliased-by-ref-local`, `refuse/variable-aliased-by-pointer`, `basic/first-operand-variable-captured`.
- Join Nested Ifs: **Refused** by `ConditionVariables`, as in Split And-Condition: a `goto` back to before the `if` made a new variable, and would reuse it.
  Cases: `refuse/variable-captured-with-goto`.
- Chain Exclusive Ifs: **Refused** by `UnchangedVariable` unless every use of the variable in the function is a read of its value, or an assignment outside the first `if` and outside every lambda, local function and query.
  An `out` argument counts as an assignment when the call can't return or store the reference.
  A read in an expression tree is accepted like any other read; code that takes the tree apart and rewrites it into an assignment is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#expression-trees-rewritten-into-assignments).
  A pointer that unsafe code keeps from an `out` argument, and a string whose characters are overwritten, are [limitations](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#values-that-the-language-does-not-allow).
  Cases: `refuse/body-assigns-variable`, `refuse/closure-that-assigns`, `refuse/query-that-assigns`, `refuse/local-function-that-assigns`, `refuse/ref-local-made-before`, `refuse/pointer-made-before`, `refuse/reference-kept-by-out-call`, `refuse/extension-with-ref-this`, `refuse/extension-block-with-ref-receiver`, `refuse/primary-constructor-parameter`, `refuse/expression-tree-that-passes-by-reference`, `basic/expression-tree-that-reads`, `basic/query-as-expression-tree`, `basic/closure-that-reads`, `basic/query-that-reads`.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because no variable is replaced or copied: a statement that declares or uses a variable of its branch is refused, as H-1 tells.
- Move Statement into Branches: **Cannot arise** because no variable is replaced or copied: a statement that declares a variable into its block is refused, as H-1 tells.

## [H-12](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-12-identity-of-objects-and-functions): Identity of objects and functions

- Rename: **Refused** when a member of an anonymous type would get another name, by `AnonymousMemberNames`: two objects of anonymous types can be equal only if the types have the same member names.
  No other expression changes.
  Cases: `capture/anonymous-types-become-equal`.
- Extract Non-capturing Lambda / IIFE: **Refused** where the identity can change: for constant strings (H-9), and for lambdas and local functions that use `this`, whose delegates are equal when they capture nothing else.
  Those passed to LINQ to Objects as a function are accepted, as it does not compare them or hand them out, but not those passed as an element, a default or a seed, as in `Append`.
  Also refused (`method-identity-observable`): a lambda or method group in a static constructor or the initializer of a static field or property, which makes a new delegate each time it runs there, while the compiler keeps the delegate that a lambda inside it makes; and a variable that the selection declares and a lambda captures while code outside the selection captures another, as the compiler may keep them in one object, the `Target` of the delegates.
  Other expressions in the selection create their objects as often as before.
  A lambda in a generic local function stays in it, inside the new lambda, so it still makes a new delegate each time.
  Cases: `refuse/constant-string-in-constant-concatenation`, `refuse/delegate-that-captures-this`, `refuse/delegate-becomes-sequence-element`, `refuse/delegate-in-static-constructor`, `refuse/closure-shared-with-code-outside`.
- Extract Method: **Preserved** for delegates: a lambda that uses `this` still captures the same `this`, and the method declares every type parameter around a lambda, local function or method group again, so the compiler still keeps one delegate for each set of type arguments, where it kept one before.
  **Refused** (`method-identity-observable`) where the compiler keeps delegates differently in the new method: a static method group that depends on a type parameter of a method, when the member converts the same method elsewhere, as the compiler then keeps the delegate for each method alone; a lambda or method group in a static constructor or static initializer, which makes a new delegate each time there; and a variable that the selection declares and a lambda captures while code outside the selection captures another, as the compiler may keep them in one object, the `Target` of the delegates.
  Constant strings are refused (H-9), and other expressions create their objects as often as before.
  So is a lambda in a generic method, when the member has another lambda or local function outside the selection, as the compiler keeps the delegates of a generic method's lambdas in an object for that method alone.
  So is a lambda in a generic local function, or in a lambda or local function nested in one, unless a generic local function in the selection holds it: the compiler gives the lambda's method the type parameters of the local functions around it, and keeps no delegate whose method is generic, so it makes a new one each time; in the new method it keeps one.
  A method group in a generic local function is kept as in any method, for each function whose type parameters it uses, so it is not refused there.
  Cases: `refuse/lambda-in-generic-local-function`, `refuse/lambda-shares-with-query-in-generic-method`, `refuse/lambda-argument-in-generic-local-function`, `refuse/lambda-in-local-function-in-generic-local-function`, `this/delegate-that-captures-this`, `generic/lambda-takes-every-type-parameter`, `generic/method-group-alone-in-generic-method`, `refuse/method-group-shared-in-generic-method`, `refuse/lambda-shared-in-generic-method`, `refuse/delegate-in-static-constructor`, `refuse/closure-shared-with-the-method`, `refuse/constant-string-in-constant-concatenation`.
- Move Static Member: **Refused** (`method-identity-observable`) by `SharedDelegates` when the member makes a delegate that shares something with one made elsewhere in the source or the target: the lambdas of a type that capture nothing have one object as their `Target`, and the places in a type that convert the same static method get the same delegate.
  Delegates passed to LINQ to Objects are not refused, as it does not compare them or hand them out, nor is a lambda that captures a variable, whose object belongs to the method around it.
  Cases: `refuse/lambda-shares-target`, `refuse/lambda-would-share-target`, `refuse/query-lambda-shares-target`, `refuse/method-group-shares-delegate`, `basic/lambdas-that-share-nothing`.
- Split And-Condition: **Cannot arise** because every function and object creation is written as often as before, and in the scope of the same captured variables.
- Join Nested Ifs: **Cannot arise** because every function and object creation is written as often as before, and in the scope of the same captured variables.
- Chain Exclusive Ifs: **Cannot arise** because every function and object creation is written as often as before, and in the scope of the same captured variables.
- Consolidate Duplicate Conditional Fragments: **Refused** when the statement has a lambda, an anonymous method, a query or a local function: the delegates of several copies differ, and those of one are equal.
  Cases: `refuse/lambda`, `refuse/query`, `refuse/local-function`, `basic/discards-and-anonymous-types`.
- Move Statement into Branches: **Refused** when the statement has a lambda, an anonymous method, a query or a local function, and more than one branch gets a copy.
  Cases: `refuse/lambda`, `refuse/local-function`, `basic/lambda-in-only-copy`.

## [H-13](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-13-lifetime): Lifetime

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
- Move Static Member: **Cannot arise** because static state lives as long as before.
- Split And-Condition: **Cannot arise** because no `using` declaration, whose block decides when it disposes, moves to another block: the body stays as it is, and the new block has only the inner `if`.
- Join Nested Ifs: **Cannot arise** because no `using` declaration, whose block decides when it disposes, moves to another block: the body stays as it is, and the outer block has only the inner `if`.
- Chain Exclusive Ifs: **Cannot arise** because the bodies stay as they are, and the second `if` was not in the scope of anything the first one disposes.
- Consolidate Duplicate Conditional Fragments: **Refused** by `UsingDeclarations` when a branch directly has a `using` or `await using` declaration, with a label or without, as the statement would run after the disposal.
  Cases: `refuse/using-declaration`, `refuse/await-using-declaration`, `refuse/labeled-using-declaration`, `refuse/labeled-await-using-declaration`, `basic/using-statement-in-branch`.
- Move Statement into Branches: **Refused** by `UsingDeclarations` when a branch that gets a copy directly has a `using` or `await using` declaration, with a label or without, as the copy would run before the disposal.
  Cases: `refuse/using-declaration`, `refuse/labeled-using-declaration`, `refuse/using-declaration-as-statement`, `basic/using-declaration-in-branch-that-returns`.

## [H-14](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-14-initialization-of-the-types-or-modules-involved): Initialization of the types or modules involved

- Rename: **Cannot arise** because no declaration changes its place in its file, and the compiler orders files by the project, not by name.
- Extract Non-capturing Lambda / IIFE: **Cannot arise** because the lambda's code uses the same types at the same points, and the class the compiler puts the lambda in initializes only itself.
- Extract Method: **Refused** when the call could start or wait for static initialization that the selection did not: the method would be static, the type has a static constructor, and the selection is in a lambda, a local function, or a static async method or iterator, whose code after it suspends runs in a type of its own, all of which can run while the static constructor does.
  In a struct, an instance member gets an instance method, and so does a selection directly in an instance member of a class with a static constructor: calling an instance method of a class is not a point where its static constructor runs (ECMA-335 §II.10.5.3.1), and the call runs on the same `this`.
  A lambda or local function in an instance member does not get one, because using `this` would change what its delegate captures.
  A static member runs only once the static constructor has started, and declaring a method runs nothing.
  Cases: `context/static-constructor-instance-member`, `context/static-constructor-lambda`, `context/static-constructor-static-member`, `this/struct-static-constructor-no-member`.
- Move Static Member: **Refused** by `StaticInitialization` when either type has a static constructor.
  Also refused, when the member is stored in a field, unless every static initializer is a constant that converts without running code.
  An interpolated string converted to `FormattableString` or `IFormattable` is not one: the compiler calls a factory, which it finds by name and the workspace may declare.
  A method, or a property or event with written accessors that don't use `field`, is not stored in a field: without a static constructor, only an access to a static field starts a type's initializers (ECMA-335 §II.10.5.3.1), and the member's body accesses the same fields at the same points.
  Base types are not involved: using a static member initializes only the type that declares it.
  Cases: `refuse/source-static-constructor`, `refuse/target-static-constructor`, `refuse/non-constant-initializer`, `refuse/converted-initializer`, `refuse/converted-initializer-in-target`, `refuse/formattable-string-initializer`, `refuse/thread-static-initializer`, `refuse/field-beside-static-initializer`, `refuse/field-backed-property-beside-static-initializer`, `basic/method-beside-static-initializers`, `basic/method-reads-static-initializer`, `basic/computed-property-beside-static-initializers`, `basic/event-accessors-beside-static-initializers`.
- Split And-Condition: **Cannot arise** because the same code runs in the same order in the same method, so every type is first used at the same time.
- Join Nested Ifs: **Cannot arise** because the same code runs in the same order in the same method, so every type is first used at the same time.
- Chain Exclusive Ifs: **Refused** for a constant that is read when the program runs, such as a `static readonly` field; reading a literal or a member of an enumeration initializes no type.
  Cases: `refuse/named-constant`, `basic/enumeration`.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because the same code runs in the same order in the same method, so every type is first used at the same time.
- Move Statement into Branches: **Cannot arise** because the same code runs in the same order in the same method, so every type is first used at the same time.

## [H-15](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-15-failure): Failure

- Rename: **Cannot arise** because no expression moves.
- Extract Non-capturing Lambda / IIFE: **Refused** inside a `try`, when the selection writes a variable that is read anywhere outside it, because the lambda returns new values only when it completes.
  Cases: `refuse/writes-lost-on-exception`, `refuse/write-read-only-in-catch`.
- Extract Method: **Refused** inside a `try`, when the selection writes a variable that is read anywhere outside it, because the method returns new values only when it completes.
  The method has no handler of its own, so an exception reaches the same handlers.
  Cases: `refuse/writes-lost-on-exception`, `refuse/write-read-only-in-catch`.
- Move Static Member: **Cannot arise** because the same code runs.
  Exceptions from static initialization are under H-14.
- Split And-Condition: **Preserved** because the same expressions run in the same order inside the same `try` statements, so an exception leaves the same state and reaches the same handler.
  Cases: `basic/two-operands`, `basic/await-in-operand`.
- Join Nested Ifs: **Preserved** because the same expressions run in the same order inside the same `try` statements, so an exception leaves the same state and reaches the same handler.
  Cases: `basic/two-conditions`.
- Chain Exclusive Ifs: **Refused** for comparisons that could throw, as the chain can skip them: only those of a variable of a built-in type are accepted.
  Cases: `refuse/user-defined-equality`, `refuse/object-variable`.
- Consolidate Duplicate Conditional Fragments: **Preserved** because the same expressions run in the same order inside the same `try` statements, so an exception leaves the same state and reaches the same handler.
  Cases: `basic/in-try-in-loop`.
- Move Statement into Branches: **Preserved** because the same expressions run in the same order inside the same `try` statements, so an exception leaves the same state and reaches the same handler.
  Cases: `basic/in-try-in-loop`.

## [H-16](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-16-suspension-and-concurrency): Suspension and concurrency

- Rename: **Cannot arise** because no expression moves.
- Extract Non-capturing Lambda / IIFE: **Refused** for `await` and `yield`, which can't suspend the method from inside the lambda.
  A `lock` around the selection is held by the same thread.
  A `return` of an async function becomes a `return` of the value in a lambda that is not async, and an exception in it still ends in the task; an async function with another task type is refused.
  Cases: `tail-return/async-value`, `tail-return/async-without-value`, `refuse/tail-return-from-async-function-with-own-task-type`.
  Cases: `refuse/await-in-selection`.
- Extract Method: **Refused** for `await` and `yield`, which can't suspend the member from inside the method.
  A lock around the selection, also the one of `[MethodImpl(MethodImplOptions.Synchronized)]`, is held by the same thread while the method runs.
  A `return` of an async function becomes a `return` of the value in a method that is not async, and an exception in it still ends in the task; an async function with another task type is refused.
  Cases: `tail-return/async-value`, `tail-return/async-without-value`, `refuse/tail-return-from-async-function-with-own-task-type`.
  Cases: `refuse/await-in-selection`, `context/synchronized-member`.
- Move Static Member: **Refused** for a lock on the type the member is in, also by `[MethodImpl]`.
  Cases: `refuse/lock-on-type`, `refuse/synchronized-as-number`.
- Split And-Condition: **Preserved** because no code moves across an `await`, a `yield` or a `lock`: everything runs in the same order.
  Cases: `basic/await-in-operand`.
- Join Nested Ifs: **Preserved** because no code moves across an `await`, a `yield` or a `lock`: everything runs in the same order.
  Cases: `basic/two-conditions`.
- Chain Exclusive Ifs: **Preserved** because an `await` in the first body can't change the variable, which no other code can write.
  Another thread that writes a variable without synchronization is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#threads).
  Cases: `basic/await-in-body`.
- Consolidate Duplicate Conditional Fragments: **Preserved** because no code moves across an `await`, a `yield` or a `lock`: everything runs in the same order.
  Cases: `basic/await`.
- Move Statement into Branches: **Preserved** because no code moves across an `await`, a `yield` or a `lock`: everything runs in the same order.
  Cases: `basic/yield-break`.

## [H-17](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-17-access-linkage-and-scope-of-the-new-place): Access, linkage and scope of the new place

- Rename: **Cannot arise** because no code moves.
- Extract Non-capturing Lambda / IIFE: **Refused** for what a static lambda can't contain: `base`, `ref struct` and pointer variables, and types that can't be written.
  The lambda is in the same type, so access is the same.
  A nullable reference that is not null where the lambda returns it is returned as not nullable, so the nullable context after the call knows what it knew; a warning that the change still adds is not refused, because it changes nothing the program does, even where the project treats warnings as errors.
  Cases: `refuse/base-access`, `refuse/anonymous-type`, `statements/instance-members`, `statements/not-null-var-returned`.
- Extract Method: **Refused** where a method next to the member is not a place the selection can move to: outside a body, in an interface or extension block, when it uses a local function, a local constant or `field`, when it assigns what only a constructor may, when a `#pragma`, `#nullable` or `#line` directive is between the selection and the new method, and for types that can't be written.
  The method is in the same type, so access is the same; it is `unsafe` when the code around the selection is, and declares the type parameters the selection uses again with their constraints, as `MethodVerifier` checks.
  A nullable reference that is not null where the method returns it, a `var` local or an expression, is returned as not nullable, so the nullable context after the call knows what it knew; a warning that the change still adds, such as for a nullable value type, is not refused, because it changes nothing the program does, even where the project treats warnings as errors (`ExtractMethodWorkspaceTests.ExtractsWhenTheChangeAddsAWarningThatTheProjectMakesAnError`).
  Cases: `context/not-null-var-returned`, `context/not-null-assigned-returned`, `context/not-null-tuple-returned`, `context/nullable-value-returned-with-warning`, `expression/not-null-nullable-expression`, `place/field-initializer`, `place/constructor-initializer`, `place/interface-member`, `place/top-level-statement`, `scope/local-function-called`, `scope/field-keyword`, `scope/readonly-field-in-constructor`, `scope/init-only-property-in-constructor`, `context/pragma-before-end-of-member`, `context/nullable-directive-before-end-of-member`, `context/line-directive-before-end-of-member`, `context/unsafe-member`, `context/unsafe-statement`, `generic/constraints`, `generic/allows-ref-struct`, `refuse/anonymous-type`.
- Move Static Member: **Refused** when the member or something it uses would not be accessible, and for generic types, whose type parameters and state belong to the type.
  Cases: `refuse/inaccessible`, `refuse/private-members`, `refuse/generic-source`.
- Split And-Condition: **Cannot arise** because everything stays in the same member, so access, `unsafe` contexts and type parameters are the same.
  A `#pragma` or `#nullable` inside the `if` is refused.
- Join Nested Ifs: **Cannot arise** because everything stays in the same member, so access, `unsafe` contexts and type parameters are the same.
  A `#pragma` or `#nullable` inside the `if` is refused.
- Chain Exclusive Ifs: **Cannot arise** because everything stays in the same member, so access, `unsafe` contexts and type parameters are the same.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because everything stays in the same member, so access, `unsafe` contexts and type parameters are the same.
  A `#pragma` or `#nullable` inside the `if` is refused.
- Move Statement into Branches: **Cannot arise** because everything stays in the same member, so access, `unsafe` contexts and type parameters are the same.
  A `#pragma` or `#nullable` inside the `if` or before the statement is refused.

## [H-18](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-18-attributes-and-markers-tied-to-a-declaration): Attributes and markers tied to a declaration

- Rename: **Cannot arise** because attributes stay where they are.
  Attributes that name something in a string are under H-6.
- Extract Non-capturing Lambda / IIFE: **Cannot arise** because the attributes that change how a method's code runs, `[SkipLocalsInit]` and `[MethodImpl(Synchronized)]`, also cover the lambdas in it and the calls it makes.
  What analyzers conclude from an attribute is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#static-analyzers).
- Extract Method: **Refused** for `[SkipLocalsInit]` on the member, a type around it or the module, and for every attribute on a function around the selection that is not on the list of those known to act only around the body, on callers, or on tools.
  The new method has no attributes.
  What analyzers conclude from an attribute is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#static-analyzers).
  Cases: `context/skip-locals-init-member`, `context/skip-locals-init-type`, `context/skip-locals-init-module`, `context/unknown-attribute`, `context/unknown-attribute-on-lambda`, `context/unknown-attribute-on-property`, `context/attribute-that-allows-api`, `context/synchronized-member`.
- Move Static Member: **Refused** when only one of the types has `[SkipLocalsInit]` or an attribute that lets its code use some APIs, such as `[SupportedOSPlatform]`, for `[MethodImpl(Synchronized)]`, and for a `[ThreadStatic]` field with an initializer.
  Cases: `refuse/skip-locals-init`, `refuse/lock-on-type`, `refuse/thread-static-initializer`, `refuse/thread-static-property-initializer`, `refuse/synchronized-local-function`, `refuse/requires-preview-features`.
  Attributes whose meaning depends on the containing type, such as test framework lifecycle attributes like MSTest's `[ClassInitialize]`, are moved with the member and not checked, so the caller must check them; this is a limitation.
- Split And-Condition: **Cannot arise** because no declaration changes or moves.
- Join Nested Ifs: **Cannot arise** because no declaration changes or moves.
- Chain Exclusive Ifs: **Cannot arise** because no declaration changes or moves.
- Consolidate Duplicate Conditional Fragments: **Cannot arise** because no declaration of a member or a type changes or moves; a statement with a local function is refused.
- Move Statement into Branches: **Cannot arise** because no declaration of a member or a type changes or moves; a local function as the statement, or in one that is copied more than once, is refused.

## [H-19](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-19-code-the-tool-does-not-see-in-this-configuration): Code the tool does not see in this configuration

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
- Move Static Member: **Refused** when the member or the target is conditionally compiled, when a disabled region mentions the member, also written with escapes, and when generated code would change or refers to the member.
  A file in the `obj` directory (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileInTheObjDirectory`), or that the build files name as something the build may write (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileThatTheBuildMayWrite`), is not edited.
  Nor is a file outside the directory of the workspace, such as one that a project links from elsewhere, which projects that are not loaded may compile too (`file-outside-workspace`, `ExtractMethodCommandTests.EditOfALinkedFileOutsideTheWorkspaceIsRefused`).
  A project is refused when what chooses its files depends on anything but the target framework and values that are the same in every configuration (`ConditionalSourceFilesTests.EveryProvenRefactoringRefuses`), and so is one whose targets may give the compiler files or options that are not loaded (`ConditionalSourceFilesTests.Refuses`); what else depends on the configuration is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).
  Also refused when the project, a project it uses, or a project that uses it, has an `#if` or `#elif` whose condition depends on a symbol other than those of the target framework and platform and those its file defines: there either type could have a static constructor, or a name that the move writes or moves could mean something else.
  Cases: `refuse/preprocessor`, `refuse/create-target-member-in-conditional-region`, `refuse/conditional-usings`, `refuse/escaped-name-in-disabled-region`, `refuse/configuration-dependent-alias`, `refuse/configuration-dependent-static-constructor`.
- Inline Variable: **Refused** when the project, or a project it uses, has an `#if` or `#elif` whose condition depends on a symbol other than those of the target framework and platform and those its file defines: there the initializer could have another type, which the declaration converted and the use would not.
  Cases: `refuse/conditional-type-elsewhere`.
- Inline Function: **Refused** for the same reason: there the expression could have another type, which the method's return type converted and the call would not.
  Cases: `refuse/conditional-type-elsewhere`.
- Extract Variable: **Preserved** because the local is declared with `var`, so it takes the expression's type in every configuration.
  Cases: `success/conditional-type-elsewhere`.
- Split And-Condition: **Refused** when a directive is inside the `if`, or when code that is left out mentions a variable that a later operand declares.
  `OtherConfigurations` parses the file with every combination of the symbols that decide about the code around the change, and refuses unless each statement is the same there and has the same around it.
  A project that compiles other files in another configuration (`ConditionalSourceFilesTests.EveryOtherRefactoringRefuses`), generated files (`IfStatementWorkspaceTests.GeneratedCodeIsRefused`), and a file that several projects would change differently are refused.
  What `#if` changes elsewhere, such as the method that a call means, is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).
  Cases: `refuse/directive-in-body`, `refuse/pragma-in-body`, `refuse/variable-mentioned-in-left-out-code`, `refuse/else-in-other-configuration`, `refuse/braces-in-one-configuration`, `refuse/argument-around-if-in-other-configuration`, `basic/conditional-code-around`.
- Join Nested Ifs: **Refused** when a directive is inside the outer `if`, or when code that is left out mentions a variable that the inner condition declares.
  `OtherConfigurations` parses the file with every combination of the symbols that decide about the code around the change, and refuses unless each statement is the same there and has the same around it.
  A project that compiles other files in another configuration (`ConditionalSourceFilesTests.EveryOtherRefactoringRefuses`), generated files (`IfStatementWorkspaceTests.GeneratedCodeIsRefused`), and a file that several projects would change differently are refused.
  What `#if` changes elsewhere, such as the method that a call means, is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).
  Cases: `refuse/directive-in-body`, `refuse/pragma-between-ifs`, `refuse/else-in-other-configuration`.
- Chain Exclusive Ifs: **Refused** when a directive is between the statements, a conditional one is in them, or code of the function that is left out mentions the variable, and when a constant is a member of an enumeration in a project where `#if` depends on the configuration, as two members could have one value there.
  `OtherConfigurations` parses the file with every combination of the symbols that decide about the code around the change, and refuses unless each statement is the same there and has the same around it.
  A project that compiles other files in another configuration (`ConditionalSourceFilesTests.EveryOtherRefactoringRefuses`), generated files (`IfStatementWorkspaceTests.GeneratedCodeIsRefused`), and a file that several projects would change differently are refused.
  What `#if` changes elsewhere, such as the method that a call means, is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).
  Cases: `refuse/if-directive-between`, `refuse/region-between`, `refuse/variable-mentioned-in-left-out-code`, `refuse/enumeration-value-depends-on-configuration`, `refuse/else-in-other-configuration`.
- Consolidate Duplicate Conditional Fragments: **Refused** when a directive is inside the `if`.
  `OtherConfigurations` parses the file with every combination of the symbols that decide about the code around the change, and refuses unless each statement is the same there and has the same around it.
  A project that compiles other files in another configuration (`ConditionalSourceFilesTests.EveryOtherRefactoringRefuses`), generated files (`IfStatementWorkspaceTests.GeneratedCodeIsRefused`), and a file that several projects would change differently are refused.
  What `#if` changes elsewhere, such as the method that a call means, is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).
  Cases: `refuse/directive-in-branch`, `refuse/loop-around-if-in-other-configuration`.
- Move Statement into Branches: **Refused** when a directive is inside the `if` or the statement, or between them.
  `OtherConfigurations` parses the file with every combination of the symbols that decide about the code around the change, and refuses unless each statement is the same there and has the same around it.
  A project that compiles other files in another configuration (`ConditionalSourceFilesTests.EveryOtherRefactoringRefuses`), generated files (`IfStatementWorkspaceTests.GeneratedCodeIsRefused`), and a file that several projects would change differently are refused.
  What `#if` changes elsewhere, such as the method that a call means, is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).
  Cases: `refuse/directive-in-branch`, `refuse/directive-between`, `refuse/loop-around-if-in-other-configuration`, `refuse/else-in-other-configuration`.

## [H-20](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-20-where-code-runs-seen-from-inside): Where code runs, seen from inside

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
- Move Static Member: **Limitation** see [the container is visible](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#moved-members-the-container-is-visible) and [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change).
  Other caller information is refused by `CallerInfoChanges`.
  An interceptor, which names a call by its position, is refused, also when an alias names its attribute (`EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptor`, `EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptorThroughAnAlias`).
  Cases: `refuse/create-target-caller-file-path`, `refuse/caller-file-path-dispose-async`.
- Split And-Condition: **Limitation** see [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change).
  Caller information is refused by `CallerInfoChanges`, also when an argument that spans lines, or one that has the whole `if` in a lambda, gets another text.
  An interceptor, which names a call by its position, is refused (`IfStatementWorkspaceTests.AnInterceptorIsRefusedBecauseItNamesItsCallByPosition`).
  Cases: `refuse/caller-argument-expression`, `basic/caller-argument-expression-allowed`, `basic/multiline-strings`.
- Join Nested Ifs: **Limitation** see [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change).
  Caller information is refused by `CallerInfoChanges`, also when an argument that spans lines, or one that has the whole `if` in a lambda, gets another text.
  An interceptor, which names a call by its position, is refused (`IfStatementWorkspaceTests.AnInterceptorIsRefusedBecauseItNamesItsCallByPosition`).
  Cases: `refuse/caller-argument-expression`, `basic/caller-argument-expression-allowed`, `basic/multiline-strings`.
- Chain Exclusive Ifs: **Limitation** see [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change), though only columns change.
  Nothing is indented again, and `CallerInfoChanges` refuses a call around the statements that receives their text.
  An interceptor is refused, as in Split And-Condition.
- Consolidate Duplicate Conditional Fragments: **Limitation** see [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change).
  Caller information is refused by `CallerInfoChanges`, also when an argument that spans lines, or one that has the whole `if` in a lambda, gets another text.
  An interceptor, which names a call by its position, is refused (`IfStatementWorkspaceTests.AnInterceptorIsRefusedBecauseItNamesItsCallByPosition`).
  Cases: `refuse/caller-argument-expression`, `refuse/caller-argument-expression-spaced-differently`, `basic/caller-argument-expression-on-one-line`.
- Move Statement into Branches: **Limitation** see [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change).
  Caller information is refused by `CallerInfoChanges`, also when an argument that spans lines, or one that has the whole `if` in a lambda, gets another text.
  An interceptor, which names a call by its position, is refused (`IfStatementWorkspaceTests.AnInterceptorIsRefusedBecauseItNamesItsCallByPosition`).
  Cases: `refuse/caller-argument-expression`, `basic/caller-argument-expression-allowed`.

## Adversarial passes

A pass is made by a different model than the one that wrote the checks, which sees the specification and the built tool, but not the source, the tests or this page.

| Date | Attacks | Found |
| --- | --: | --- |
| 2026-12-04 | 459 | 7 ways to change behavior and a crash, in all three refactorings. Each has a case above or in `interop/dllimport-local-function`. |
| 2026-12-04 | about 350 | 6 ways to change behavior, one of them in all three refactorings. Each has a case or test above. |
| 2026-12-04 | 405 | 2 ways to change behavior, a crash, and 4 kinds of edits that no longer build. All but one have a case or test above; what analyzers report is a limitation. |
| 2026-12-04 | 1975 | 1 way for Rename to change behavior, which has cases above. Nothing in Extract Non-capturing Lambda / IIFE and Move Static Member. |
| 2026-12-04 | about 2000 | 5 ways to change behavior: 3 in Rename and 2 in Move Static Member, nothing in Extract Non-capturing Lambda / IIFE. Each has a case above. Most were choices of the compiler that its analysis API does not tell, so the compiled code is compared now. |
| 2026-12-04 | about 2050 | 2 ways to change behavior, both through project files and in Rename and Move Static Member: a file that only some configurations compile, and a file that the build writes. Each has a test above. Nothing in Extract Non-capturing Lambda / IIFE, and nothing through the language. |
| 2026-12-04 | 440 | 5 ways to change behavior: files and options that only a build gives the compiler (Rename, Move Static Member), a project file imported by a wildcard or a property (Rename), an escaped name in a disabled region (Rename, Move Static Member), a type named in an `[UnsafeAccessorType]` (Rename), and a file that the project reads in another encoding (all three). Each has a case or test above, or in `RenameCommandTests`. |
| 2026-12-05 | about 160 of an interrupted pass | 2 ways for Rename to change behavior: the member names of anonymous types, and a resource that the build names after a class. Each has a case or test above. |
| 2026-12-05 | about 340, by Sonnet instead of Fable | Nothing through the language. 3 ways for Rename to change behavior through names that libraries derive from a type: resources named like a type or namespace are refused now; an `EventSource` named after its class is reflection, a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access). |
| 2026-12-05 | about 590, by Sonnet instead of Fable | Nothing through the language. A file that another process held open was skipped, so its references were not updated, and a solution with a Visual Basic or F# project crashed the tool. Both now end with an error and change nothing (`RenameCommandTests`). |
| 2026-12-05 | 473, by Sonnet instead of Fable | Nothing. Two renames of enum members changed what `ToString` prints, which is a documented limitation. |
| 2026-12-05 | 302, by Sonnet instead of Fable | Nothing. A rename changed what `GetType().Name` prints, and an extraction changed when the garbage collector ran a finalizer; both are documented limitations. |
| 2026-12-14 | about 880 programs, by Fable, on Extract Method only | 3 ways to change behavior, and a needless refusal. A nullable reference known not to be null was returned as nullable, and the warning it caused failed a build that treats warnings as errors: it is returned as not nullable now, and a warning is no longer a reason to refuse. A `[Conditional]` call's arguments, which data-flow analysis does not see where the call is left out, could change or read a variable that crosses the boundary; this also moved code into or out of such calls in Extract Variable and Inline Variable. An `#if DEBUG` outside the member could give the selection other types, overloads or struct members in another configuration; this also applied to Inline Variable and Inline Function. A named tuple literal failed internal verification. Each has a case or test above. What held: copies of struct values, through members, aliases, `ref` and pointers; closures and delegate identity; writes in `try`; evaluation order and typing, including overloads, lambdas, interpolated strings, `dynamic` and expression trees; lifetimes of `using`, `stackalloc`, `fixed` and inline arrays; struct and static initialization; `await`, `return`, `goto` and loops; `checked`, `#pragma` and `#nullable` context, `[Obsolete]` and `[Experimental]`; names, keywords and convention names; `#if` in the member, multi-targeting and linked files; caller information and `#line`; places such as accessors, operators, constructors, field initializers and extension blocks; and the text of strings, line endings, comments and bad input. `MethodBase.GetCurrentMethod` naming the new method is a documented limitation. Some needless refusals remain: statements in a `switch` section or a braceless `if` body, a parenthesized operand, a `foreach` whose body calls a method, reads of primary-constructor parameters, captured variables in a lambda, local functions used only in the selection, and `allows ref struct`. |
| 2026-12-14 | about 320 programs, by Fable, on Extract Method only | 3 ways to change the identity of delegates, and an edit outside the workspace. A static method group that depends on a type parameter of the method shared its delegate with the same conversion elsewhere in the method, but not from the new method; a lambda or method group in a static constructor made a new delegate each time, but not in the new method; and a variable that the selection declares and a lambda captures was kept in its own object, apart from those captured outside, so the delegates' `Target` differed. The last two also applied to Extract Non-capturing Lambda / IIFE. With a project as the workspace, a file that it links from outside its directory was edited, though a project that was not loaded compiled it too. Each has a case or test above. What held: copies of struct values (mutating calls, getters, indexers, events, patterns, deconstruction, `foreach` and `using` on readonly fields in constructors, static constructors and `init`; `in`, `ref` and `out`; constrained calls); aliasing through address-taken and `ref` locals, `Unsafe`, spans, pointers, `__makeref`, `stackalloc`, inline arrays and fixed buffers; closures, stored delegates and deferred queries; one delegate per instantiation; constants and typing, target-typed expressions, interpolated-string handlers, expression trees, queries and `dynamic`; generics and constraints; names, including escaped, keyword-like and convention names, reflection strings and `[UnsafeAccessor]`; caller information through many forms; `checked`, `unsafe`, `[Obsolete]`, `[Experimental]`, `field`, `#line`, `LangVersion`; control and data flow; places such as operators, indexers, accessors and constructors; conditional and linked files in a loaded solution; and text and encodings. Some needless refusals remain: any input that a lambda captures, even if never written; an iterator local function wholly in the selection; `goto case` in a selected `switch`; `var (a, b) = o;` with a user `Deconstruct`; a finalizer body; and an instance member of a class with a static constructor. `Delegate d = () => 1;` is refused only by the check after the edit (`internal-verification-failed`). |
| 2026-12-14 | about 890 programs, by Fable, on Extract Method only | 4 ways to change behavior. A static async method or iterator of a class with a static constructor runs its code after it suspends in a type of its own, so on another thread a call of the new static method waited for the static constructor, which could deadlock. An interceptor whose attribute was named through a `using` alias was not seen. A lambda in a generic method moved to the new method no longer shared its delegate's `Target` with the method's other lambdas. And a `dynamic` call of the new name from outside the class failed with another message. Each has a case or test above. `internal-verification-failed` caught a selection in a lambda whose parameter types overload resolution chose, where the new method's parameter made the lambda fit another overload. What held: data flow and aliasing (about 150); struct copies (about 120); constants and typing (55); names (about 90), including convention names reached through extensions and `[UnsafeAccessor]` strings; attributes (30); static-constructor timing (45) through lambdas, local functions, threads, timers and PLINQ; the types in the signature (56); text (30); places and shapes of the selection (about 190), including C# 14 and 15 constructs, `Lock` and `AsyncLocal`; and the command line. Some needless refusals remain: a statement directly in a `switch` section or an unbraced embedded statement; a `void` call as an expression body; an instance member of a class with a static constructor that does not use `this`; a lambda that reads a variable never written again; an unknown attribute on the member; `Take(in _field)` in a constructor; and assigning a `catch` variable. |
| 2026-12-15 | 433 programs, by Fable, on Extract Method only | 1 way to change behavior: a lambda in a generic local function, or in a function nested in one, makes a new delegate each time it runs, as the compiler keeps no delegate whose method is generic, but in the new method it keeps one, so delegates that were different became the same one. It has cases above; Extract Non-capturing Lambda / IIFE leaves the lambda in the local function, so it did not share it. `internal-verification-failed` caught 4 more, now refused before the edit: an expression body that is not a statement, which became a call that also fits `Action`; a body that always throws, whose end became reachable; and a lambda as the operand of a user-defined operator; Extract Non-capturing Lambda / IIFE shared all of these, and also the check of lambda parameters, which it now makes too. The fourth, an unbraced statement that declares a pattern variable, is extracted now. What held: captured variables and their hidden writes (40); classes with a static constructor (48); unbraced bodies and switch sections (45); lambdas in overloaded calls, constructors, indexers, `Add` and operators (85); convention names and `dynamic` (16); struct copies in constructors (9); hidden aliases (10); `[SkipLocalsInit]` (26); delegate caches in static constructors, generic methods and classes, and method groups (14); odd selections (45); and other places and features (60), including C# 14 constructs, `Lock`, `Interlocked` and ref structs. A needless refusal is gone: a lambda parameter used in the selection when an enclosing call that does not receive the lambda is overloaded. Some remain: `Sum`, `ContinueWith` and `Sort` with a lambda whose result type is the same under every candidate it fits; a lambda in the selection that reads a captured variable that never changes; the body of an expression-bodied `void` method or lambda; `nameof` of a type parameter in a generic method; and `stackalloc` or `Unsafe.SkipInit` that never leaves the selection. |
| 2026-12-15 | 732 programs, by Fable, on Extract Method only | 1 way to change behavior: a local that the selection declares, whose address `Unsafe.AsPointer`, `Unsafe.AsRef`, a span made from a reference, or a callee given it by `ref` or `in` may keep, ended its life when the new method returned, so the kept address read other data. Only locals declared outside the selection were refused; now those inside are too, in Extract Non-capturing Lambda / IIFE as well. `internal-verification-failed` caught 2 more, now refused before the edit: a tuple literal converted to a nullable tuple type whose element converts by a user-defined operator, which runs that operator before the next element is evaluated, and a tuple literal whose element names differ from those of the type it converts to. Also found, and documented in the specification as a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#when-the-runtime-prepares-code): the runtime loads the types and assemblies a method names, and interns its string literals, when it compiles the method, so moving code into a new method moves that to its first call, or skips it when the call is not reached. What held: primary constructor parameters and readonly fields (28); overrides and interface implementations with constraints (10); delegate identity with and without `--allow-delegate-identity-changes`, which never let `==` change (66); writes in loops, lost on exceptions, and through aliasing parameters, ref locals, pointers and spans (56); odd selections and text (60); names (54); readonly members, `in` operators and ref returns (40); conversions and overloads, tuples, interpolated strings, `with`, `params` spans (111); static constructors (40); attributes, member kinds, struct contexts, `Lock`, `AsyncLocal` and events (166). |
| 2026-12-16 | about 290 programs, by Sonnet (Fable's limit had run out), on Extract Method only | Nothing. What held: overloads and conversions at the new method's boundary, such as `0` to an enum or `object`, `b ? 1 : 'a'`, small constants, `params`, `null`, method groups, lambdas, spans and user-defined operators (30, almost all refused); ref returns and fields, `Lock`, `lock`, `Monitor`, `Interlocked`, `Volatile` and `[ThreadStatic]` (25); writes lost on an exception, with 20 kinds of implicit throw, `finally`, filters, `using` and `foreach` (38, all refused); the new name against locals, parameters, pattern and `foreach` variables, extensions, `using static`, outer, base and nested types (22, all refused); locals declared in the selection and used after (18); aliasing through `in`, pointers and spans (15); `dynamic` inside other types; and about 75 extractions that kept behavior, in accessors, partial methods, generic math, explicit implementations, records, ref structs, catch filters, switch arms, iterators, `async` methods, raw strings and `with`, and with more than seven results. No crash and no `internal-verification-failed`. |
| 2026-12-22 | about 4100, by Fable, on all four core refactorings, one attacker for each | Rename (890): 5 ways to change behavior, all through the runtime: a `[DllImport]` accessor, or partial method whose attribute is on the other part; an accessor that an `[UnsafeAccessor]` names; the `GetInstance` of a custom marshaler; and an interface slot that the runtime fills with a method that differs only in `ref` or `out`. Extract Non-capturing Lambda / IIFE (1135): 5: the receiver of an `extension(ref …)` block, and one that a reference returned from an `in` or `ref` block refers to; `ToString` of a nullable struct; a pattern on a union whose getter changes it; and a delegate that becomes an element through `Append`. Extract Method uses the same checks for the first four, so it has cases for them too. Move Static Member (970): 3: conditional code elsewhere in the project; an interpolated string that a declared `FormattableStringFactory` builds; and delegates that share their object or `Target` with others in the type. Extract Method (1110): nothing. Each has a case above. `internal-verification-failed` caught 4 kinds of extraction, listed in [TODO.md](../TODO.md). What held: static initialization (560); struct copies (200); closures and delegate equality (200); names, conventions and duck typing (300); target typing and constants (135); writes lost on exceptions (65); dispatch and signatures (35); `dynamic` (50); preprocessor, text and encodings (150); projects, linked files and generators (125); accessibility widening and created targets (90); and 520 selections in four long methods. Not tried: NativeAOT, F#, ASP.NET conventions, versioned `[InterceptsLocation]`, and `--commit`. The attacks are in the [corpus](corpus.md). |
| 2026-12-22 | 526, by Fable, on Rename only | 4 ways to change behavior, 3 of them through the runtime: a static method named like an operator (`op_Equality`), which `dynamic` and expression trees find; a slot of a generic base type whose signature comes from its type arguments; and a type named in `[MarshalAs(MarshalType = "…")]`. The fourth was `--commit`, which committed a rename without an edited file that git did not track. Each has a case above or a test in `RenameCommitTests`. All three attackers of this day also found that `--commit` checks the files on disk but commits only those it edits, so uncommitted changes in other files could give the commit other behavior; it refuses then now, as `RenameCommitTests` checks. What held: members that the compiler finds by name, gained and lost (110), and through `dynamic` (35); members that the compiler makes (35); slots that the runtime matches (45); names that the runtime looks up (60); types known by name (23); contextual keywords and odd names (70); implicit names (30); merged namespaces (9); 60 kinds of token under the cursor. Not tried: versioned `[InterceptsLocation]`, `[NativeMarshalling]`, NativeAOT, F#, ASP.NET conventions. The attacks are in the [corpus](corpus.md). |
| 2026-12-22 | 6214, by Fable, on Extract Non-capturing Lambda / IIFE only | 2 ways to change behavior: a `using` variable of a struct type changed in the selection, whose change `Dispose` no longer saw; and a range given to an indexer that the compiler makes from `Length` and `Slice`, which then read the length another number of times. Extract Method shared both, and Extract Variable the second. Each has a case above. `internal-verification-failed` caught 2 kinds of extraction, listed in [TODO.md](../TODO.md). What held: every expression and every run of up to three statements in 14 programs (4364); aliases and copies (110); constants and target typing (75); writes, among them 68 kinds of implicit throw in a `try` (100); closures and delegates (45); names and text (45); unions (87); language versions 7.3 to 9.0 (6). Not tried: NativeAOT, F#, ASP.NET conventions, source generators. The attacks are in the [corpus](corpus.md). |
| 2026-12-22 | 1782, by Fable, on Move Static Member only | 4 ways to change behavior: a `[field: ThreadStatic]` property with an initializer; a synchronized local function or lambda in the member; the lambdas of query clauses, which share their `Target` with the other lambdas of the type; and caller information that `await using` gives `DisposeAsync`. Replace Duplicate Method shared the second. Each has a case above. `internal-verification-failed` caught 1 kind of move, listed in [TODO.md](../TODO.md). What held: static initialization (470); 60 places of a reference in 12 spellings (720); choices made without a name (90); names that enter the target's scope (70); 40 forms of delegates; caller information in 30 forms; `dynamic` (25); widening (20); `[SkipLocalsInit]`, module initializers, `#line`, file-local types, static virtual members and `--create-target`. Not tried: NativeAOT, F#, ASP.NET conventions, source generators. The attacks are in the [corpus](corpus.md). |
| 2026-12-22 | 6216: the attacks on Extract Non-capturing Lambda / IIFE of the same day, rewritten, and two more, on Extract Method only | 1 way to change behavior beyond those that it shared: a lambda in a generic method that shares its `Target` with the lambda of a query clause outside the selection. It has a case above, and was found by asking whether a problem of Move Static Member was also here. What held: everything that the pass it comes from lists. The attacks are in the [corpus](corpus.md). |
| 2026-12-23 | 525, by Fable, on Split And-Condition only | 1 way to change behavior and a crash. Conditional code next to the `if` was ignored: an `else` that is left out, braces that only one configuration has, or a call around the `if` in another configuration. The other four, Introduce Guard Clause and Return from Each Branch shared it. An `if` in a lambda in the base arguments of a primary constructor crashed the tool, also in Consolidate Duplicate Conditional Fragments. Each has a case above. What held: variables of the later operands named elsewhere, in 41 ways to declare one and every place of a mention (115); captures with a `goto` back, and aliases (40); operators, conversions, `dynamic` and constants as operands (55); which `if` an `else` belongs to, labels, sections, tabs, line endings and up to 4000 operands (90); strings of every kind over lines (40); caller information (55); accessors, iterators, `async`, extension blocks and other contexts (85); directives inside the `if`, generated files, encodings, linked files and two target frameworks. Not tried: source generators, older language versions, warnings as errors. The attacks are in the [corpus](corpus.md). |
| 2026-12-23 | 1730, by Fable, on Join Nested Ifs only | 1 way to change behavior, a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#values-that-the-language-does-not-allow) that Split And-Condition shares: a `bool` that is neither 0 nor 1, which `&&` may combine with a bitwise `and`. A needless refusal of a query as a condition is fixed. What held: 61 forms of condition as the outer, the inner and both (190); the scope of the inner variable against everything that can have its name (150); 18 ways to capture or alias it with 5 ways to loop (93); caller information in 45 shapes of call and 5 styles of indentation (200); strings (110); 60 layouts with 7 line endings (420); conditions that are not plainly `bool` (32); constants (147); directives in 9 positions (70); bodies and contexts (115); interceptors, encodings, linked files, two target frameworks, a chain of 10 000 operands and 600 nested ifs. Not tried: source generators, warnings as errors, older language versions. The attacks are in the [corpus](corpus.md), without those that show the limitation. |
| 2026-12-23 | 817, by Fable, on Chain Exclusive Ifs only | 3 ways to change behavior: a user-defined operator or conversion with an `in` parameter that gets the variable; a query clause that assigns it, which Convert Static Method to Instance Method shared; and a pattern or `foreach` that calls an extension whose receiver is a reference. Each has a case above. Four more are limitations: a pointer that unsafe code keeps from an `out` argument, a string whose [characters are overwritten](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#values-that-the-language-does-not-allow), a `using` alias that names another type in [another configuration](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations), and an [expression tree rewritten into an assignment](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#expression-trees-rewritten-into-assignments). What held: constants that are equal after conversion, in every type and spelling (240); which `==` is used (20); conditions that are not `v == constant` (60); direct writes in the first body (45); lambdas and local functions (25); references that the code spells, from `&v` to interpolated-string handlers (60); every kind of variable (50); where the statements are, unbraced bodies, labels and directives (130). Not tried: source generators, linked files, older language versions, threads. The attacks are in the [corpus](corpus.md), without those that show a limitation. |
| 2026-12-23 | 459, by Fable, on Consolidate Duplicate Conditional Fragments only | 1 way to change behavior, a `using` declaration with a label, which Move Statement into Branches shared, and the crash that the pass on Split And-Condition found. Each has a case above. What held: branches that are not blocks (20); disposal (12); declarations that escape (35); the same text with another meaning (30); identity of delegates (20); caller information (75); strings and layout (70); directives (13); jumps, places and flow (110); statements of every kind, 61 branches and 25 levels of nesting (60); two target frameworks, interceptors and encodings. Not tried: source generators, linked files, the current form of `[InterceptsLocation]`, warnings as errors. The attacks are in the [corpus](corpus.md). |
| 2026-12-23 | 648, by Fable, on Move Statement into Branches only | 2 ways to change behavior: a `using` declaration with a label, and a project that compiles other files in another configuration, which every refactoring but the four core ones accepted. Each has a case or test above. What held: capture by names of the branch (75); reachability (80); disposal (30); identity of delegates (45); caller information (45); comments, layout and line endings (70); statements of every kind (70) in every place (40); 220 random combinations in a loop inside `try` and `finally`; encodings, linked and generated files. Not tried: interceptors, source generators, several target frameworks, older language versions. The attacks are in the [corpus](corpus.md). |
| 2026-12-23 | 39, by Sonnet, which saw the source, on selections that return, in both extractions | 1 way to change behavior, which was not particular to these selections but which they opened: a `ref struct` kept a reference to a variable that a conversion, an indexer, or a range on a struct took by reference with nothing at the use to show it, and a `using` disposed it after the selection had assigned the variable, so it saw the old value. It has cases above. What held: references kept through methods, constructors, operators, extensions, local functions and delegates with `in` parameters, `[UnscopedRef]` methods and inline arrays; deconstruction and query patterns over `in` receivers; and tail returns in extensions, interfaces, records, initializers, `checked` and `unchecked` lambdas, async methods and closures. |

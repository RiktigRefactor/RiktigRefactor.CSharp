# Hazards

How the core refactorings, the five that restructure `if` statements, Introduce Parameter, Remove Unused Returned Value, Introduce Empty Conditional, Replace Condition with Known Value, Change Comment and Remove Comment answer every entry of the [hazard catalogue](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md); the other experimental refactorings have no answers here.

- **Cannot arise**, **Refused**, **Preserved** and **Limitation** are the kinds of answer the catalogue defines.
- One answer can be for several refactorings.
  Its cases are examples, in the directory of each under `RiktigRefactor.CSharp.Tests/Cases`; those of Consolidate Duplicate Conditional Fragments are in `ConsolidateConditionalFragments`.
- `HazardAnswersTests` checks that every hazard has an answer for each refactoring, and that the cases and tests named here exist.
- "Same tokens" means that the compiler reads the same tokens and the same syntax tree before and after, which `CodeOutsideComments` compares.

## What the answers rely on

1. The workspace compiles, and Roslyn binds its code as the compiler that builds it does.
   `InputErrors` refuses every refactoring where it does not compile, or where packages are missing (`InputErrorsTests.EveryRefactoringRefusesAProjectThatDoesNotCompile`, `MissingPackagesTests.APackageThatWasNeverRestoredIsMissing`).
1. Everything that runs the code is in the workspace, or uses it only through members the refactoring leaves alone.
1. The program has no data races on the state the refactoring touches.
1. Safe code does not keep a reference to a local variable after the call it was passed to returns.
   Code that uses `unsafe`, `extern` methods, `Unsafe` or `MemoryMarshal` can, and so can compiled assemblies outside the .NET libraries, which can't be read.
   So a variable counts as having its address taken when it is passed by reference to the methods of `Unsafe` or `MemoryMarshal`, or to a method of an assembly that has such code or references one that does, or when its type is a struct from such an assembly.
   An implementation chosen at run time (an override, an interface member, the target of a delegate) is taken to be in the assembly that calls it or one it references.

The [checks after the change](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/correctness-and-refusal-principles.md#verification-after-transformation) are a backstop for the answers, not a replacement.
`RewriteVerifier` re-binds every name in the solution, and `RestructuringVerifier` compares every constructor, operator, conversion, pattern member, constant and `checked` context of the member.

## [H-1](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-1-capture-hiding-and-overloads): Capture, hiding and overloads

- Rename: **Refused** by `BindingVerifier`, which re-binds every name in the solution, as the compiler will read it from the changed files: `field`, `not` and `_` are keywords in some places.
  Qualifying a name repairs some captures.
  `NamesWithoutMeaning` refuses when the old or new name is written where the compiler's API tells nothing about it, as in the size of a `fixed` buffer.
  Cases: `capture/size-of-fixed-buffer`, `capture/type-captured-by-field`, `overloads/rename-joins-overload-set`, `keyword/field`.
- Extract Non-capturing Lambda / IIFE: **Refused** by `ExtractedNameVerifier` and the compiler: the only new names are the lambda's parameters, which have the names of the variables they replace, and `@this`.
  Cases: `refuse/variable-named-this`.
  `ExtractedNameVerifier` and `OverloadedLambdas` work as for Extract Method.
- Extract Method: **Refused** by `MethodName`: the new name may not be written anywhere in the containing type, in any part or nested type, and may not already mean anything where the method would be, so the method hides and overloads nothing.
  `MethodVerifier` checks that the new call is the only reference to the method, and `ExtractedNameVerifier` re-binds every other name in the file; it compares a tuple type and its elements by type and names, since the return type now declares that of a named tuple literal.
  The parameters have the names of the variables they replace.
  Cases: `name/overload`, `name/name-used-in-nested-type`, `name/inherited-member`, `name/using-static-member`, `expression/named-tuple-literal`.
  `OverloadedLambdas` refuses (`binding-would-change`) when a lambda around the selection could fit another overload afterwards, as [the page](extract-method.md#what-is-refused) says: only the expression that receives the lambda matters, and those around another lambda that holds it, whose parameters they type, as any other has one type wherever it is.
  Cases: `refuse/lambda-expression-body-becomes-call`, `refuse/lambda-throw-only-body`, `refuse/lambda-overload-in-base-type`, `expression/lambda-argument-of-one-overload`.
- Move Static Member: **Refused** by `RewriteVerifier`, for moved names or not, and by `NamesWithoutMeaning`, as in Rename, for the name of the member or of one that is made more accessible.
  Cases: `refuse/name-in-size-of-fixed-buffer`, `refuse/widened-name-in-size-of-fixed-buffer`, `refuse/overload-captured`, `refuse/hides-base-member`.
- Split And-Condition: **Refused** by `ConditionVariables` when the name of a variable that a later operand declares is written anywhere in its scope outside the `if` (a variable of the first operand keeps its scope), and by `RewriteVerifier`.
  Cases: `refuse/variable-assigned-after`, `basic/first-operand-variable-used-after`.
- Join Nested Ifs: **Refused** by `ConditionVariables` when the name of a variable that the inner condition declares is written anywhere in the scope that it joins, and by `RewriteVerifier`.
  Cases: `refuse/variable-named-like-assigned-field`, `refuse/variable-declared-by-later-if`.
- Chain Exclusive Ifs: **Cannot arise**: no name moves to another scope: `else` goes before the second `if`, whose conditions declare no variable.
- Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Refused** by `MovableStatement` when the statement declares a name into its block; by the comparison of the copies when a name in one refers to something else than in another; and by `RewriteVerifier` when a name would mean something else at its new place.
  Cases: `refuse/out-variable`, `refuse/pattern-variable-of-else-if`.
- Introduce Parameter: **Refused** by `RewriteVerifier`: the names of the expression at each call, those that the new parameter could hide, and the calls, which could choose another overload.
  Cases: `refuse/name-means-something-else-at-a-call`, `refuse/name-that-the-function-uses`, `refuse/other-overload`.
- Remove Unused Returned Value: **Refused** by `ReceivedValues` when the variable that a caller no longer declares is named anywhere, and by `RewriteVerifier`.
  A discard stays one: `var (a, _) = F()` becomes `_ = F()`, and is refused where `_` is a variable.
  Cases: `refuse/value-is-read-in-a-lambda`, `basic/value-that-is-left-is-discarded`.
- Introduce Empty Conditional: **Refused** by `RewriteVerifier` when a name of the condition would not mean what it means before the statement, and by the compiler when it would hide or meet another; the change declares nothing.
  Cases: `refuse/variable-declared-later`, `refuse/unknown-name`.
- Replace Condition with Known Value: **Cannot arise**: the change writes no name, and an operand that declares a variable is not taken away.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-2](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-2-choices-made-without-a-name): Choices made without a name

- Rename: **Refused** by `OperationVerifier`; by `CompiledCodeVerifier`, which compares the code that the compiler writes for every method, so also choices that its analysis API does not tell; and by `RenamePreconditions` when the old or new name is one that a language construct looks up.
  Cases: `implicit-name/get-enumerator`, `capture/collection-initializer-add`, `implicit-name/namespace-spread`.
- Extract Non-capturing Lambda / IIFE, Extract Method: **Preserved** as `ExtractedOperationVerifier` checks: it compares every constructor, operator, conversion and pattern member inside and around the selection.
  The function returns the selection's own type, so every conversion stays at the call; Extract Method's call names its type arguments, so none is inferred.
  With a `return` in the selection, it returns the type that the function around it returns, or the type its task holds, so each `return` converts as it did, and the call is returned without another conversion.
  A lambda around the selection still returns values of the type the compiler gave it; if it now fits another overload too, the result does not compile or the verifier finds another choice.
  Cases: `tail-return/converted-to-return-type`, `tail-return/chosen-overload-kept`, `expression/implicit-numeric-conversion`.
- Move Static Member: **Refused** by `OperationVerifier`, in the whole solution, and by `CompiledCodeVerifier`, as in Rename.
  Cases: `refuse/private-constructor-overload`, `refuse/spread-with-other-usings`, `refuse/private-add`.
- Split And-Condition: **Refused** by `AndOperands`, which accepts only the predefined `&&` on operands whose own type is `bool`, and by `RestructuringVerifier`.
  Cases: `refuse/user-defined-and`, `refuse/converted-operand`.
- Join Nested Ifs: **Refused** by `AndOperands` and `RestructuringVerifier`, as in Split And-Condition.
  Cases: `refuse/user-defined-true`, `refuse/converted-condition`.
- Chain Exclusive Ifs: **Refused** by `ConstantTest`, which accepts only the predefined `==` on built-in types, and by `UnwrittenReferences` when an operator, a conversion, a pattern, a deconstruction or a loop calls a member that gets a reference to the variable, which can change it.
  Cases: `refuse/user-defined-equality`, `refuse/operator-with-in-parameter`, `refuse/foreach-with-in-receiver`, `basic/members-that-take-the-value`.
- Consolidate Duplicate Conditional Fragments: **Preserved** as `RestructuringVerifier` checks, for each copy, the statement that stays and the rest of the member.
  Cases: `basic/nested-declarations`, `basic/discards-and-anonymous-types`.
- Move Statement into Branches: **Preserved** as `RestructuringVerifier` checks, for the statement, each copy and the rest of the member.
  Cases: `basic/declarations-of-many-kinds`, `basic/named-arguments-and-generics`.
- Introduce Parameter: **Preserved**: the parameter has the type of the expression, so what converts it or chooses an operator stays in the function; `IntroducedParameterCheck` compares what the compiler chose everywhere.
  A number has the type that it is converted to, as a constant converts in more ways than a variable, and an argument that the call converts to the type of its parameter is not written twice.
  Cases: `constant/a-literal`, `constant/boxed-number`, `refuse/argument-that-is-converted`.
- Remove Unused Returned Value: **Preserved**: each value that is left is converted to the return type and to the variable that receives it as before; `RemovedValueCheck` compares this and what the compiler chose everywhere else.
  Cases: `basic/conversion-of-what-is-left`.
- Introduce Empty Conditional: **Refused** by `HarmlessCondition` unless every operator is a built-in one, and nothing converts the variable to `bool`.
  Cases: `refuse/operator-of-the-program`, `refuse/conversion-of-the-program`.
- Replace Condition with Known Value: **Refused** by `VariableTest`, which reads only tests by built-in operators and patterns for `null` (an operand that never runs can have any operator), and by `ReplacedConditionVerifier` when the constant leads the compiler to another choice in the code around it.
  Cases: `refuse/operator-of-the-program`, `refuse/operator-that-takes-a-constant`.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-3](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-3-relationships-that-no-reference-names): Relationships that no reference names

- Rename: **Refused** by `DispatchVerifier`, which compares the member that fills every interface slot of every type, and what every member overrides.
  It also finds virtual methods that differ from a slot only in `ref`, `out` or `in`: C# does not count them as implementing it, but the runtime does not tell them apart.
  A member that implements one outside the workspace is not renamed.
  Cases: `dispatch/default-interface-method`, `dispatch/runtime-ignores-ref-kind`, `interface/implements-framework-interface`.
- Extract Method: **Refused** when a base type or an interface of the containing type has a member with the new name.
  The method is private and not virtual, so it can't override or implement anything, as `MethodVerifier` and `DispatchVerifier` check.
  Cases: `name/interface-member`, `name/inherited-private-member`.
- Move Static Member: **Refused** by `DispatchVerifier`.
  Cases: `refuse/static-virtual-slot`, `refuse/widening-implements-interface`.
- Introduce Parameter, Remove Unused Returned Value: **Refused** by `FunctionPreconditions` when the function is virtual, overrides, or implements an interface member, and for Introduce Parameter by `DispatchVerifier` when another member would take such a place after the change.
  Cases: `refuse/virtual`.
- Extract Non-capturing Lambda / IIFE, Split And-Condition, Join Nested Ifs, Chain Exclusive Ifs, Consolidate Duplicate Conditional Fragments, Move Statement into Branches, Introduce Empty Conditional, Replace Condition with Known Value: **Cannot arise**: no member is declared, and none changes its name, signature or container.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-4](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-4-names-the-language-or-runtime-looks-up-by-convention): Names the language or runtime looks up by convention

- Rename: **Refused** by `RenamePreconditions`, which knows the names each construct looks up; by `RecognizedNames`, for `Finalize`, the `GetInstance` that the runtime calls to get a custom marshaler, and everything in `System` and the other namespaces where the compiler finds types by name; by a check for query variables, which become properties of objects that methods other than those of LINQ can look at; by `DispatchVerifier`, which compares the entry point and the member that holds each positional parameter of a record; and by `CompileErrors`, which writes the assembly, because the compiler looks up the members of an `async` method builder only then.
  `CompiledCodeVerifier` finds the constructs that use another member than before.
  A new name with a formatting character, which the compiler ignores, is refused.
  `NamesMadeFromOtherNames` refuses the names that .NET's libraries make from the name of a property and look for (`ShouldSerializeTotal`, `ResetTotal`, `TotalSpecified`, `TotalChanged`), the property that has such a member, and every declaration in an `EventSource`, unless `--allow-reflection-access` is given; the list is not complete, and [TODO.md](../TODO.md) says how it should be made.
  Cases: `dynamic/name-made-from-property`, `dynamic/method-of-event-source`, `implicit-name/dispose`, `recognized-name/finalize`, `implicit-name/async-method-builder`, `implicit-name/positional-property`, `invalid-identifier/formatting-character`.
- Extract Method: **Refused** by `MethodName`, which knows the names the compiler, the runtime and the standard library look up, and refuses a formatting character; `DispatchVerifier` compares the entry point.
  Names that only a framework looks up are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md), with the warning `framework-may-use`.
  Cases: `name/convention-dispose`, `name/convention-main`, `name/engine-calls-by-name`, `name/formatting-character`.
- Move Static Member: **Refused** by the planner: `Main`, module initializers, and extension methods with a looked-up name don't move; by `CompileErrors`, as in Rename; and by `NamesMadeFromOtherNames` in an `EventSource`, which finds its keywords, tasks and opcodes by where they are.
  Cases: `refuse/keyword-of-event-source`, `refuse/module-initializer`, `refuse/widening-pattern-name`, `refuse/async-method-builder`.
- Introduce Parameter: **Refused** by `FunctionPreconditions` for the names that the compiler, the runtime or the standard library look up, such as `Main` (`RefusalReorderParametersCaseTests`), and for constructors.
  Cases: `refuse/found-by-the-compiler`, `refuse/constructor`.
- Remove Unused Returned Value: **Refused** by `FunctionPreconditions`, as in Introduce Parameter; an `async` method, which something else awaits, is refused too.
  Cases: `refuse/async`.
- Extract Non-capturing Lambda / IIFE, Split And-Condition, Join Nested Ifs, Chain Exclusive Ifs, Consolidate Duplicate Conditional Fragments, Move Statement into Branches, Introduce Empty Conditional, Replace Condition with Known Value: **Cannot arise**: no member is declared, none changes its name, signature or container, and no call is added.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-5](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-5-binding-at-run-time): Binding at run time

- Rename: **Refused** by `DynamicAccess`, which finds `dynamic` calls, accesses and named arguments that use the old or new name.
  `ReflectionLookups` finds one of the names as a constant string in calls of the reflection API (anywhere in the argument, such as in `?:` or an array, but not in a lambda; ignoring case where the call does), in attributes that make the standard library look for a type or member, in the indexers of property and event descriptors, in binders of `Microsoft.CSharp.RuntimeBinder` that a program makes itself, and, for a parameter, among the names of arguments given to `InvokeMember` and `CSharpArgumentInfo.Create`.
  `AttributePropertiesSetByName` refuses when an attribute sets a property of a base class, as in `[Title(Order = 3)]`, and a class nearer to the attribute's would have a property of that name: the compiler passes over one that the place may not access, but the runtime looks for the name in the attribute's class first.
  Cases: `dynamic/reflection-uses-old-name`, `dynamic/reflection-ignores-case`, `dynamic/type-named-in-attribute`, `dynamic/binder-made-by-hand`, `dynamic/attribute-property-hidden-at-run-time`, `dynamic/member-accessed-by-name`, `dynamic/overload-chosen-by-dynamic-argument`.
- Extract Non-capturing Lambda / IIFE, Extract Method: **Refused** by `MovableOperations`, which has no dynamic operation, and by the check for constants, which run-time binding treats specially.
  A dynamic call binds to Extract Method's private method only from inside its type, where the new name may not be written; from outside, it fails with another message when it finds it, so a member name that nothing binds to anywhere in the workspace refuses the new name too (`dynamic-access-possible`).
  Cases: `refuse/dynamic-operation`, `refuse/constant-argument-of-dynamic-call`.
- Move Static Member: **Refused** by `DynamicAccess` for uses of the member and of every member that is made more accessible, and by `MovableOperations` for the member's own code.
  Cases: `refuse/overload-chosen-by-dynamic-argument`, `refuse/widened-constructor-found-by-dynamic`.
- Split And-Condition: **Refused** for an operand that is `dynamic`, whose truth is tested by operators found at run time.
  Cases: `refuse/dynamic-operand`.
- Join Nested Ifs: **Refused** for a condition that is `dynamic`, as in Split And-Condition.
  Cases: `refuse/dynamic-condition`.
- Chain Exclusive Ifs: **Refused** by `ConstantTest` when the variable is `dynamic`, and by `UnchangedVariable` when it is used in a dynamic operation.
  Cases: `refuse/dynamic`.
- Consolidate Duplicate Conditional Fragments: **Cannot arise**: a `dynamic` call in the statement binds from the same type, with arguments of the same types, wherever in the method it is.
- Move Statement into Branches: **Preserved** for the same reason.
  Cases: `basic/names-without-declaration`.
- Introduce Parameter: **Refused** when a dynamic operation may call the function by its name, and when the expression is a constant in a dynamic operation.
  Cases: `refuse/dynamic-call`, `refuse/number-in-a-dynamic-operation`.
- Remove Unused Returned Value: **Refused** by `FunctionPreconditions` when a dynamic operation may call the method by its name; a dynamic use of the result is no deconstruction in a statement.
  Cases: `refuse/dynamic-call`, `refuse/tuple-as-a-whole`.
- Introduce Empty Conditional: **Refused** by `HarmlessCondition` for a `dynamic` variable.
  Cases: `refuse/dynamic`.
- Replace Condition with Known Value: **Refused** by `HarmlessCondition` for a `dynamic` variable, and by `RunTimeBinding` when the value goes to a dynamic operation, which would see a constant.
  Cases: `refuse/value-in-a-dynamic-call`.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-6](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-6-names-in-strings): Names in strings

- Rename: **Refused** when the compiler or the runtime itself resolves the string, also when it is written with `nameof`, as `AttributeStrings` checks: `[UnsafeAccessor]` (also for the accessors of a property or event), `[UnsafeAccessorType]`, `[CallerArgumentExpression]`, `[DllImport]`, `[Conditional]` and their like.
  A `[DllImport]` without an entry point gets the old name written out, on whichever part of a partial method it is; `NativeEntryPoints` refuses when that is not possible, as for an accessor.
  A type or namespace is refused if the build names an embedded resource after it or like it (`EditedFilesTests.RenameRefusesWhenAPatternEmbedsAResourceNamedLikeTheNamespace`).
  `FullNamesInTexts` and `NamesAsTexts` refuse the full name, or the name and nothing else, in any string, since it can be kept before a lookup gets it, and no list of lookups is complete; [full names in strings](rename.md#full-names-in-strings) has the exceptions, which `TextsForPeople` lists, and the limitation for names put together at run time.
  `NameTextConsumers` knows which strings that `nameof` and caller information make are [not data](rename.md#names-that-may-become-data) (`NameTextRenameTests`).
  Cases: `interop/unsafe-accessor`, `interop/dllimport-implicit-entry-point`, `interop/dllimport-property-accessor`, `interop/conditional-nameof`, `caller-info/caller-argument-expression-parameter-name`, `dynamic/name-kept-before-lookup`, `dynamic/name-that-is-only-shown`, and those in `full-name/`.
- Extract Method: **Refused** when an `[UnsafeAccessor]` method names the new name, by its attribute or by its own name; when any string constant in the workspace, generated code included, equals it (a literal, a `nameof`, or constant strings joined together); and when a reflection call that may ignore case is given it in another case, as the runtime or reflection would find the new method.
  Names computed at run time are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access).
  Cases: `name/unsafe-accessor-names-the-name`, `name/name-in-string`, `name/name-in-string-in-other-case`.
- Move Static Member: **Refused** when an attribute that the workspace declares, or that the compiler or the runtime acts on, is given the member's `nameof` (a framework's attribute is a limitation, with a warning); when an `[UnsafeAccessor]` names the member; and, as in Rename, when `ReflectionLookups` finds its name, when strings anywhere have its name and the full name of the type that has it or gets it, and when a string, also a `nameof` outside an attribute, is its name and nothing else (`NamesAsTexts`).
  A string that is only compared gets a warning, and names computed at run time are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access).
  Cases: `refuse/name-in-attribute`, `refuse/unsafe-accessor`, `refuse/name-in-reflection`, `refuse/name-kept-by-nameof`, `refuse/name-and-type-kept-apart`.
- Introduce Parameter, Remove Unused Returned Value: **Refused** by `FunctionPreconditions` when a string that is given to reflection, or in an attribute, names the function.
  The names of the tuple's elements are read nowhere, as every caller takes the tuple apart by position.
  Cases: `refuse/name-in-reflection`.
- Extract Non-capturing Lambda / IIFE, Split And-Condition, Join Nested Ifs, Chain Exclusive Ifs, Consolidate Duplicate Conditional Fragments, Move Statement into Branches, Introduce Empty Conditional, Replace Condition with Known Value: **Cannot arise**: no declaration changes its name or its container.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-7](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-7-order-and-count): Order and count

- Rename: **Cannot arise**: no expression moves; `DocumentChangeMap` refuses any other change of shape.
- Extract Non-capturing Lambda / IIFE, Extract Method: **Preserved**: the call is where the selection was, and runs it once each time it ran.
  Passing variables and `this` runs no code, as `ExtractedOperationVerifier` checks.
  A tuple literal that converts to another tuple type, also inside a nullable conversion, is refused (`target-typed-expression`): it converts each element as soon as that is evaluated, while a returned tuple would convert after all of them.
  A `return` that leaves the selection is **refused** (`non-local-control-flow`) unless nothing but `return` and exceptions leaves it and the compiler finds that its end can't be reached, or that reaching it ends the function: then returning the call ends it at the same point.
  Extract Method's call is one statement, so it can also replace statements of a `switch` section or an unbraced body; where it would have to declare a variable there, the result does not compile, and is refused.
  Cases: `tail-return/guard-then-return`, `tail-return/void-return`, `refuse/return-in-selection`, `refuse/return-and-break-leave`, `return-anywhere/branch-before-other-code`, `expression/evaluation-order`, `statements/loop-carried-write`, `refuse/tuple-literal-converted-to-nullable-tuple`, `refuse/range-of-implicit-indexer`.
- Move Static Member: **Cannot arise** for code in bodies, because a type name before a static member evaluates nothing.
  Initializers are under H-14.
- Split And-Condition: **Preserved**: nested `if` statements evaluate the same operands in the same order, each only when those before it are true, and testing a `bool` runs no code.
  A `bool` that is neither 0 nor 1, which only unsafe code, overlapping fields or native code make, can be true in one form and false in the other; that is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#values-that-the-language-does-not-allow).
  Cases: `basic/three-operands`, `basic/await-in-operand`.
- Join Nested Ifs: **Preserved**: `&&` evaluates the same conditions in the same order, the inner one only when the outer one is true; a condition that binds less tightly gets parentheses.
  The [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#values-that-the-language-does-not-allow) of Split And-Condition applies.
  Cases: `basic/two-conditions`, `basic/or-in-outer`, `basic/assignment`.
- Chain Exclusive Ifs: **Refused** unless the comparisons that the chain skips would have been false and have no effect: `ConstantTest` accepts only a variable compared with a constant, and the constants must differ.
  Cases: `refuse/same-constant`, `refuse/second-has-else`, `refuse/field`, `basic/body-that-leaves`.
- Consolidate Duplicate Conditional Fragments: **Preserved**: exactly one branch runs, and the statement ran at its end and runs right after it now; a branch that leaves before its end skips the statement either way.
  A chain without `else` is refused.
  Cases: `basic/branch-that-can-leave`, `refuse/no-else`, `refuse/branch-returns`.
- Move Statement into Branches: **Preserved**: exactly one branch runs, and has a copy at its end unless the compiler finds its end unreachable.
  A chain without `else` is refused.
  Cases: `basic/branch-that-returns`, `basic/endless-loop`, `refuse/no-else`.
- Introduce Parameter: **Refused** by `MovedExpression` unless the function evaluates the expression exactly once in each call, before all else that it does, and by `IntroducedArgument` when something in the call would come after it: another argument, or the check of the object that the call is on.
  A constant can be evaluated anywhere.
  An argument that is written twice is a literal, or a variable that nothing else in the call changes.
  Cases: `first/clock`, `refuse/evaluated-in-a-branch`, `refuse/after-another-effect`, `refuse/argument-that-another-changes`, `refuse/optional-argument-after-it`.
- Remove Unused Returned Value: **Refused** unless the value is a constant, or a variable whose reading does nothing, and what receives the value that is left is a variable or a field of the same object, whose evaluation does nothing either.
  The other values are evaluated in the same order.
  Cases: `refuse/value-with-an-effect`, `refuse/property-receives-what-is-left`.
- Introduce Empty Conditional: **Refused** by `HarmlessCondition` unless evaluating the condition does nothing: it reads local variables and parameters, compares them with constants by built-in operators, and tests them for `null`.
  Cases: `refuse/property`, `refuse/call`, `refuse/assignment`.
- Replace Condition with Known Value: **Refused** by `KnownConditions` unless everything that no longer runs did nothing, and by `UnchangedVariable` when anything in the outer `if` could assign a variable that the answer relies on.
  Cases: `refuse/operand-with-an-effect-before-it`, `refuse/assigned-later-in-a-loop`.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-8](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-8-arguments-that-are-not-always-evaluated): Arguments that are not always evaluated

- Rename: **Cannot arise**: no expression moves.
  A change of the interpolated-string handler or the called method is under H-2.
- Extract Non-capturing Lambda / IIFE, Extract Method: **Preserved**: the call is evaluated under the same conditions as the selection was, in the same file, with the same `#define` symbols.
  **Refused** when a call of a `[Conditional]` method in the selection may change a variable from outside through its arguments, by assigning it, passing it by `ref` or calling a member of a struct, or one outside the selection uses a variable that the selection assigns: where the call is left out, data-flow analysis sees nothing its arguments do, and another configuration may compile it.
  Cases: `expression/short-circuit`, `refuse/conditional-call-writes-argument`, `refuse/conditional-call-reads-after`.
- Move Static Member: **Refused** when the member's or the target's file has `#define` or `#undef`, which decide whether calls to `[Conditional]` methods are compiled.
  Cases: `refuse/conditional-call-in-target-file`.
- Split And-Condition: **Preserved**: an operand after `&&` becomes a condition in the outer `if`, which is evaluated under the same condition.
  Cases: `basic/grouped-rest`, `refuse/or-with-and-inside`.
- Join Nested Ifs: **Preserved**: the inner condition becomes an operand after `&&`, which is evaluated under the same condition.
  Cases: `basic/and-chains`, `basic/conditional-in-inner`.
- Chain Exclusive Ifs: **Cannot arise**: no expression moves; the conditions that the chain does not evaluate are under H-7.
- Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Cannot arise**: a whole statement moves, with everything that decides whether its parts are evaluated.
- Introduce Parameter: **Refused** when the expression is an operand that is not always evaluated, or an argument of a `[Conditional]` method (`PlacementChecks`).
  Where the call itself is such an argument, the function did not run before, and the expression does not run now.
  Cases: `refuse/not-always-evaluated`.
- Remove Unused Returned Value: **Cannot arise**: no expression moves; a call that is not always evaluated is no statement of its own, and so is refused.
- Introduce Empty Conditional: **Cannot arise**: no expression moves.
- Replace Condition with Known Value: **Preserved**: an operand after the one that decides never ran.
  Cases: `known/false-operand-first`.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-9](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-9-constants): Constants

- Rename: **Cannot arise**: an expression changes its constant value only by binding to something else (H-1), except `nameof`, which is [refused where it may be data](rename.md#names-that-may-become-data).
- Extract Non-capturing Lambda / IIFE, Extract Method: **Refused** for a constant expression, and for a constant declared in the selection and used after it.
  Extract Method also refuses a local one from outside, which a method can't see and a parameter can't be.
  Cases: `refuse/constant-sum-argument-of-dynamic-call`, `refuse/constant-string-in-constant-concatenation`, `refuse/constant-local-used-after`.
- Move Static Member: **Preserved**: a moved constant is still a constant, as `OperationVerifier` checks at every use.
  Cases: `basic/constant`.
- Split And-Condition: **Refused** when an operand has a constant value, which decides what the compiler finds reachable and assigned.
  Cases: `refuse/constant-operand`.
- Join Nested Ifs: **Refused** when a condition or an operand of it has a constant value.
  Cases: `refuse/constant-condition`.
- Chain Exclusive Ifs: **Refused** when two constants are equal after conversion to the type they are compared in, or when a constant is a named one, whose value can change.
  Cases: `refuse/character-and-its-code`, `refuse/enumeration-members-with-one-value`, `refuse/named-constant`.
- Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Cannot arise**: the statement keeps its text, so an expression in it that is a constant stays one, as `RestructuringVerifier` checks.
- Introduce Parameter: **Refused** by the compiler, or by the check of the place, where a constant is needed, and in a dynamic operation.
  A default value is a literal, which a caller in another assembly copies when it is compiled.
  Cases: `refuse/pattern`, `refuse/number-in-a-dynamic-operation`.
- Remove Unused Returned Value: **Preserved**: a constant that is left stays in its `return`, and is converted to the same type there.
  Cases: `basic/middle-of-three`.
- Introduce Empty Conditional: **Cannot arise**: a constant is only compared, and every test has a variable, so the compiler finds the same code reachable.
- Replace Condition with Known Value: **Refused** when a constant of the program could have another value in another configuration; two constants are compared by the value that the comparison gives them, and the result has the same type and value.
  A constant condition changes what the compiler finds reachable, which is refused if the code no longer compiles.
  Cases: `refuse/constant-of-another-configuration`, `known/another-constant`.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-10](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-10-arithmetic-context): Arithmetic context

- Rename: **Cannot arise**: no expression moves.
- Extract Non-capturing Lambda / IIFE: **Preserved**: a lambda inherits the `checked` or `unchecked` context around it, as `ExtractedOperationVerifier` checks at every operator and conversion.
  Cases: `expression/checked-context`.
- Extract Method: **Refused** inside a `checked` or `unchecked` statement or expression, which a method declared elsewhere does not inherit.
  The method is in the same project, which has one overflow option, and `ExtractedOperationVerifier` compares every operator and conversion.
  Cases: `context/checked-expression-around`, `context/unchecked-statement-around`.
- Move Static Member: **Cannot arise**: a `checked` statement moves with the member, and the target is in the same project, which has one overflow option; `OperationVerifier` compares every operator.
- Split And-Condition, Join Nested Ifs, Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Cannot arise**: everything stays in the same `checked` or `unchecked` context, as `RestructuringVerifier` checks; a branch must be a plain block.
- Chain Exclusive Ifs: **Refused** for `float`, `double` and `decimal` variables, and for an integer that is compared as one, as rounding can make different constants equal.
  Cases: `refuse/double-variable`, `refuse/int-compared-as-float`.
- Introduce Parameter: **Refused** when the expression is not a constant and it, or the call, is in `checked` or `unchecked`, or the call is in another project, whose options can differ; a constant that overflows does not compile outside its `unchecked`.
  Cases: `refuse/checked-call`, `refuse/unchecked-constant`.
- Remove Unused Returned Value: **Cannot arise**: no arithmetic moves: every value that is left stays in its statement.
- Introduce Empty Conditional, Replace Condition with Known Value: **Cannot arise**: the conditions have no arithmetic, and the constants of a comparison are converted without loss.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-11](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-11-copies-of-values): Copies of values

- Rename: **Cannot arise**: no variable is added or removed.
- Extract Non-capturing Lambda / IIFE, Extract Method: **Refused** for a variable that something other than the selected code can change or see while the new function runs: captured variables, `ref` variables, variables that `LastingReferences` finds a pointer or a reference to, and `this` of a struct in a lambda.
  A variable pinned by `fixed`, or whose fixed-size buffer is read as a pointer, counts as having its address taken.
  `StructCopies` accepts only uses of a mutable struct that are known to read it, because patterns, loops and indices call members too.
  It refuses a receiver of a member of an `extension(ref …)` block; `ToString`, `Equals` and `GetHashCode` of a nullable struct, which call the struct's own in place; a pattern on a union whose own members may change it; and, in a constructor, readonly fields, which a lambda can only copy.
  So is a variable that the compiler passes by reference where the code does not say so: to an extension member with a `ref` receiver that a pattern reads, and, when it may use pointers, to one with an `in` receiver that a pattern or `foreach` calls, or to the `Add` of a collection initializer.
  Cases: `refuse/captured-variable`, `refuse/ref-local`, `refuse/address-stored-in-field`, `refuse/address-kept-by-callee`, `refuse/struct-variable-receiver`, `refuse/struct-changed-by-property-pattern`, `refuse/readonly-struct-field-in-constructor`, `refuse/variable-changed-by-extension-property`, `refuse/variable-changed-by-collection-initializer`.
  Extract Method does not copy `this`: an instance method runs on the same object, or in a struct on the same variable, and is `readonly` exactly when the member is; where none can be called on the same `this`, in a struct's constructor, lambdas and local functions, it is refused.
  Captured variables that never change, or that the selection declares and only code after it captures, are accepted where `captured-variable` in [refusal codes](../refusal-codes.md) and [the page](extract-iife.md#what-is-refused) say: the copy then has the value that the variable keeps, and no delegate was equal to another or had the same `Target`.
  A variable that the selection declares and a function in it captures is refused when a `goto` can run the selection again without entering the variable's scope again: the functions of both runs share that variable, while each run of the new function would make its own.
  A function that returns from the function around it returns no variables, because only disposal, `finally` clauses, handlers and the caller run after it; what they can see is refused: a variable that the selection writes in a `try` and that is read elsewhere, captured variables, `ref` and `out` parameters, and variables that a reference may be kept to, also one that a conversion, an indexer or a range takes.
  Cases: `refuse/captured-declaration-run-again-by-goto`, `statements/captured-declaration-before-forward-goto`, `tail-return/variable-written-and-not-returned`, `refuse/return-with-write-that-finally-reads`, `refuse/tail-return-writes-captured-variable`, `refuse/write-seen-through-indexer`.
- Move Static Member: **Cannot arise**: a static field is one variable wherever it is declared.
  A readonly field that a static constructor mutates is refused under H-14.
- Split And-Condition, Join Nested Ifs: **Refused** by `ConditionVariables` when a lambda, a local function, a query, a `ref` local or a pointer can keep a variable that a later operand, or the inner condition, declares: a `goto` back to before the `if` makes a new one in one form and reuses it in the other.
  Cases: `refuse/variable-captured-with-goto`.
- Chain Exclusive Ifs: **Refused** by `UnchangedVariable` unless every use of the variable in the function is a read of its value, or an assignment outside the first `if` and outside every lambda, local function and query.
  An `out` argument, also the one that a positional pattern gives `Deconstruct`, counts as an assignment when the call can't return or store the reference.
  A lambda or local function that returns the variable by reference is refused.
  A read in an expression tree is accepted; code that rewrites the tree into an assignment is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#expression-trees-rewritten-into-assignments), and so are a pointer that unsafe code keeps from an `out` argument, and a string whose [characters are overwritten](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#values-that-the-language-does-not-allow).
  Cases: `refuse/body-assigns-variable`, `refuse/closure-that-assigns`, `refuse/ref-local-made-before`, `refuse/reference-kept-by-out-call`, `refuse/extension-with-ref-this`, `basic/expression-tree-that-reads`.
- Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Cannot arise**: no variable is replaced or copied: a statement that declares a variable into its block, or for Consolidate Duplicate Conditional Fragments uses one of its branch, is refused, as H-1 tells.
- Introduce Parameter: **Refused** when the expression uses a parameter of a struct type or one that is passed by reference, or the struct that the function is called on, as the caller would use another copy, and when it is a variable of a struct type.
  Cases: `refuse/struct-parameter`, `refuse/copy-of-a-struct`, `refuse/reference-to-a-field`.
- Remove Unused Returned Value: **Preserved**: a value that is left is copied out of the function and into a variable once, as from the tuple.
  Cases: `basic/literal-and-instance-method`.
- Introduce Empty Conditional: **Refused** for a reference, which can refer to anything; reading any other local variable copies its value.
  Cases: `refuse/reference`.
- Replace Condition with Known Value: **Refused** by `UnchangedVariable` for a reference, and where a reference to the variable is taken.
  Cases: `refuse/assigned-by-the-outer-condition`.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-12](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-12-identity-of-objects-and-functions): Identity of objects and functions

- Rename: **Refused** by `AnonymousMemberNames` when a member of an anonymous type would get another name: two objects of anonymous types can be equal only if the types have the same member names.
  Cases: `capture/anonymous-types-become-equal`.
- Extract Non-capturing Lambda / IIFE: **Refused** for constant strings (H-9), and for lambdas and local functions that use `this`, whose delegates are equal when they capture nothing else.
  Those passed to LINQ to Objects as a function are accepted, as it does not compare them or hand them out, but not those passed as an element, a default or a seed, as in `Append`.
  Other expressions create their objects as often as before.
  A lambda in a generic local function stays in it, inside the new lambda, so it still makes a new delegate each time.
  Cases: `refuse/delegate-that-captures-this`, `refuse/delegate-becomes-sequence-element`.
  The refusals with `method-identity-observable` in static constructors and initializers, for a shared closure, and by `DelegatesOfThis` are those of Extract Method.
- Extract Method: **Refused** for constant strings (H-9), and with `method-identity-observable` where the compiler keeps delegates differently in the new method:

  - a function that uses only `this`, in the selection or outside it, is a method of `this`, unless a function in the member, or a query, captures a parameter or an outermost local: then it is a method of the object that holds that variable and `this`, of which each run of the member makes a new one; `DelegatesOfThis` refuses when the change would make it the other one;
  - a lambda or method group in a static constructor or the initializer of a static field or property makes a new delegate each time it runs there;
  - a variable that the selection declares and a lambda captures, while code outside the selection captures another, may be kept in one object with it, the `Target` of the delegates;
  - a static method group that depends on a type parameter of a method, when the member converts the same method elsewhere, has a delegate for each method alone;
  - a lambda in a generic method, when the member has another lambda or local function outside the selection, has a delegate in an object for that method alone;
  - a lambda in a generic local function, or in a function nested in one, makes a new delegate each time, unless a generic local function in the selection holds it; a method group there is kept as in any method.

  **Preserved** for other delegates: the method declares every type parameter around a lambda, local function or method group again, so the compiler still keeps one delegate for each set of type arguments.
  Cases: `refuse/delegate-of-this-left-behind`, `refuse/delegate-in-static-constructor`, `refuse/closure-shared-with-the-method`, `refuse/method-group-shared-in-generic-method`, `refuse/lambda-shared-in-generic-method`, `refuse/lambda-in-generic-local-function`, `generic/lambda-takes-every-type-parameter`.
- Move Static Member: **Refused** (`method-identity-observable`) by `SharedDelegates` when the member makes a delegate that shares something with one made elsewhere in the source or the target: the lambdas of a type that capture nothing have one object as their `Target`, and the places in a type that convert the same static method get the same delegate.
  Not refused are delegates passed to LINQ to Objects, and a lambda that captures a variable, whose object belongs to the method around it.
  Cases: `refuse/lambda-shares-target`, `refuse/method-group-shares-delegate`, `basic/lambdas-that-share-nothing`.
- Split And-Condition, Join Nested Ifs, Chain Exclusive Ifs: **Cannot arise**: every function and object creation is written as often as before, and in the scope of the same captured variables.
- Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Refused** when the statement has a lambda, an anonymous method, a query or a local function, and the number of copies changes: the delegates of several copies differ, and those of one are equal.
  Cases: `refuse/lambda`, `refuse/local-function`.
- Introduce Parameter: **Refused** for an expression in a lambda, which would capture the parameter and be a new delegate for each call.
  An object that the expression creates is created once for each call, as before, and a number is boxed where it was.
  Cases: `refuse/in-a-lambda`, `constant/boxed-number`.
- Remove Unused Returned Value: **Refused** when a caller uses the tuple as an object; otherwise no object or delegate is created more or less often.
  Cases: `refuse/tuple-as-a-whole`.
- Introduce Empty Conditional: **Cannot arise**: the condition creates no object and captures nothing.
- Replace Condition with Known Value: **Cannot arise**: the selection creates nothing, and a function in an operand that never runs is not taken away.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-13](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-13-lifetime): Lifetime

- Rename: **Cannot arise**: no variable changes scope.
- Extract Non-capturing Lambda / IIFE, Extract Method: **Refused** for a `using` declaration, whose resource would be disposed when the new function returns; in Extract Method also for `stackalloc`, whose memory would be freed then.
  Also for a local that the selection declares and that `LastingReferences` finds a pointer or a reference to that may be kept, as through `Unsafe.AsPointer`, a span over it, or a callee that may use pointers: it would live only until the new function returns.
  Locals of functions in the selection move with them, so they are not refused.
  When garbage is collected is out of scope.
  Cases: `refuse/using-declaration`, `refuse/address-of-selection-local-kept-by-unsafe`, `refuse/address-of-selection-local-kept-by-callee`.
- Move Static Member: **Cannot arise**: static state lives as long as before.
- Split And-Condition, Join Nested Ifs: **Cannot arise**: no `using` declaration, whose block decides when it disposes, moves to another block: the body stays as it is, and the outer block has only the inner `if`.
- Chain Exclusive Ifs: **Cannot arise**: the bodies stay as they are, and the second `if` was not in the scope of anything the first one disposes.
- Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Refused** by `UsingDeclarations` when a branch that has or gets a copy directly has a `using` or `await using` declaration, with a label or without, as the statement would run on the other side of the disposal.
  Cases: `refuse/using-declaration`, `refuse/labeled-using-declaration`.
- Introduce Parameter: **Limitation** see [when the runtime frees an object](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#when-the-runtime-frees-an-object): the caller, and not the function, makes the object.
  A `using` declaration is not replaced by a parameter.
- Remove Unused Returned Value: **Refused** by `ReleasedValues` unless the value, and what the variable of the caller could hold before, are numbers, strings or other plain values, which do nothing when they are freed.
  Cases: `refuse/object-that-may-do-something-when-freed`, `refuse/variable-that-may-hold-another-object`.
- Introduce Empty Conditional: **Cannot arise**: the condition holds nothing, and the `if` has no variable; the compiler can keep the object that a variable refers to until the condition has read it, as it can for any later use.
- Replace Condition with Known Value: **Cannot arise**: a variable is only read less, which can let go of an object earlier, as the compiler can at any time after its last use.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-14](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-14-initialization-of-the-types-or-modules-involved): Initialization of the types or modules involved

- Rename: **Cannot arise**: no declaration changes its place in its file, and the compiler orders files by the project, not by name.
- Extract Non-capturing Lambda / IIFE: **Cannot arise**: the lambda's code uses the same types at the same points, and the class the compiler puts the lambda in initializes only itself.
- Extract Method: **Refused** when the call could start or wait for static initialization that the selection did not: the method would be static, the type has a static constructor, and the selection is in a lambda, a local function, or a static async method or iterator, whose code after it suspends runs in a type of its own, all of which can run while the static constructor does.
  A selection directly in an instance member of a struct, or of a class with a static constructor, gets an instance method: calling one of a class is not a point where its static constructor runs (ECMA-335 §II.10.5.3.1).
  A function in an instance member does not get one, because using `this` would change what its delegate captures.
  A static member runs only once the static constructor has started, and declaring a method runs nothing.
  Cases: `context/static-constructor-instance-member`, `context/static-constructor-lambda`, `context/static-constructor-static-member`.
- Move Static Member: **Refused** by `StaticInitialization` when either type has a static constructor.
  Also, when the member is stored in a field, unless every static initializer is a constant that converts without running code; an interpolated string converted to `FormattableString` or `IFormattable` is not one, as the compiler calls a factory that the workspace may declare.
  A method, or a property or event with written accessors that don't use `field`, is not stored in a field: without a static constructor, only an access to a static field starts a type's initializers (ECMA-335 §II.10.5.3.1), and the member's body accesses the same fields at the same points.
  Base types are not involved: using a static member initializes only the type that declares it.
  Cases: `refuse/source-static-constructor`, `refuse/non-constant-initializer`, `refuse/formattable-string-initializer`, `refuse/field-beside-static-initializer`, `basic/method-beside-static-initializers`.
- Split And-Condition, Join Nested Ifs, Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Cannot arise**: the same code runs in the same order in the same method, so every type is first used at the same time.
- Chain Exclusive Ifs: **Refused** for a constant that is read when the program runs, such as a `static readonly` field; reading a literal or a member of an enumeration initializes no type.
  Cases: `refuse/named-constant`, `basic/enumeration`.
- Introduce Parameter: **Refused** by `IntroducedArgument` when the type of the function has a static constructor, which the call starts, the call is not in that type, and the expression is not a constant.
  Cases: `refuse/static-constructor`, `refuse/static-constructor-changes-what-it-reads`.
- Remove Unused Returned Value: **Cannot arise**: every call stays where it is, and the value that goes away is a constant or a variable, whose reading starts no type.
- Introduce Empty Conditional, Replace Condition with Known Value: **Refused** for a static member, whose reading could start its type; a member of an enumeration starts none.
  Cases: `refuse/field`.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-15](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-15-failure): Failure

- Rename: **Cannot arise**: no expression moves.
- Extract Non-capturing Lambda / IIFE, Extract Method: **Refused** inside a `try`, when the selection writes a variable that is read anywhere outside it, because the new function returns new values only when it completes.
  It has no handler of its own, so an exception reaches the same handlers.
  Cases: `refuse/writes-lost-on-exception`, `refuse/write-read-only-in-catch`.
- Move Static Member: **Cannot arise**: the same code runs.
  Exceptions from static initialization are under H-14.
- Split And-Condition: **Preserved**: the same expressions run in the same order inside the same `try` statements, so an exception leaves the same state and reaches the same handler.
  Cases: `basic/two-operands`.
- Join Nested Ifs: **Preserved** as in Split And-Condition.
  Cases: `basic/two-conditions`.
- Chain Exclusive Ifs: **Refused** for comparisons that could throw, as the chain can skip them: only those of a variable of a built-in type are accepted.
  Cases: `refuse/user-defined-equality`, `refuse/object-variable`.
- Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Preserved** as in Split And-Condition.
  Cases: `basic/in-try-in-loop`.
- Introduce Parameter: **Preserved**: the expression is in no `try` of the function, and nothing that can be seen happens between it and the start of the function.
  A call on `null` fails after its arguments are evaluated, so an expression that runs code is refused where the object of the call may be null.
  Cases: `first/exception-in-the-caller-try`, `refuse/receiver-may-be-null`.
- Remove Unused Returned Value: **Preserved**: the value that goes away can't fail, and a conversion of it by code of the program is refused.
  Cases: `refuse/value-that-is-converted`.
- Introduce Empty Conditional: **Refused** by `HarmlessCondition` for everything that can throw, and by the compiler for a variable that may be unassigned.
  Cases: `refuse/maybe-unassigned`.
- Replace Condition with Known Value: **Cannot arise**: evaluating the condition can't fail, and an operand that could was never evaluated.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-16](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-16-suspension-and-concurrency): Suspension and concurrency

- Rename: **Cannot arise**: no expression moves.
- Extract Non-capturing Lambda / IIFE, Extract Method: **Refused** for `yield`, which can't suspend the member from inside the new function.
  A selection with `await` becomes an async function that is awaited, which suspends the function where the selection did; [Selections that await](extract-iife.md#selections-that-await) says where the code after it goes on, what is refused (`contains-await`), and the limitation for a context that copies itself for each callback.
  A lock around the selection, also the one of `[MethodImpl(MethodImplOptions.Synchronized)]`, is held by the same thread.
  A `return` of an async function becomes a `return` of the value in a function that is not async, and an exception in it still ends in the task; an async function with another task type is refused.
  Cases: `tail-return/async-value`, `refuse/tail-return-from-async-function-with-own-task-type`, `await/goes-on-anywhere`, `refuse/await-with-and-without-context`, `refuse/await-under-exception-filter`, `refuse/await-with-ambient-value`.
- Move Static Member: **Refused** for a lock on the type the member is in, also by `[MethodImpl]`.
  Cases: `refuse/lock-on-type`, `refuse/synchronized-as-number`.
- Split And-Condition: **Preserved**: no code moves across an `await`, a `yield` or a `lock`: everything runs in the same order.
  Cases: `basic/await-in-operand`.
- Join Nested Ifs: **Preserved** as in Split And-Condition.
  Cases: `basic/two-conditions`.
- Chain Exclusive Ifs: **Preserved**: an `await` in the first body can't change the variable, which no other code can write.
  Another thread that writes a variable without synchronization is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#threads).
  Cases: `basic/await-in-body`.
- Consolidate Duplicate Conditional Fragments: **Preserved** as in Split And-Condition.
  Cases: `basic/await`.
- Move Statement into Branches: **Preserved** as in Split And-Condition.
  Cases: `basic/yield-break`.
- Introduce Parameter: **Refused** for an `async` function, an iterator or a synchronized one, unless the expression is a constant, which the function then keeps with its other parameters.
  Cases: `refuse/async`, `constant/in-an-iterator`.
- Remove Unused Returned Value: **Refused** for an `async` method and an iterator; a caller can be one, as its statement still has one call.
  Cases: `refuse/async`.
- Introduce Empty Conditional: **Preserved**: the condition reads variables once more and writes nothing, also where a lambda or another thread writes them.
  Cases: `basic/captured-variable`.
- Replace Condition with Known Value: **Refused** by `UnchangedVariable` when a lambda or a local function assigns the variable, and by `KnownConditions` when the selection is in one, which can run later.
  Cases: `refuse/assigned-in-a-lambda`, `refuse/in-a-lambda`.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-17](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-17-access-linkage-and-scope-of-the-new-place): Access, linkage and scope of the new place

- Rename: **Cannot arise**: no code moves.
- Extract Non-capturing Lambda / IIFE: **Refused** for what a static lambda can't contain: `base`, `ref struct` and pointer variables, and types that can't be written.
  The lambda is in the same type, so access is the same.
  A nullable reference that is not null where the new function returns it is returned as not nullable, so the nullable context after the call knows what it knew; a warning that the change still adds changes nothing the program does, so it is not refused, even where the project treats warnings as errors.
  Cases: `refuse/base-access`, `refuse/anonymous-type`, `statements/not-null-var-returned`.
- Extract Method: **Refused** where a method next to the member is not a place the selection can move to: outside a body, in an interface or extension block, when it uses a local function, a local constant or `field`, when it assigns what only a constructor may, when a `#pragma`, `#nullable` or `#line` directive is between the selection and the new method, and for types that can't be written.
  The method is in the same type, so access is the same; it is `unsafe` when the code around the selection is, and declares the type parameters the selection uses again with their constraints, as `MethodVerifier` checks.
  Nullable references and warnings are as in Extract Non-capturing Lambda / IIFE (`ExtractMethodWorkspaceTests.ExtractsWhenTheChangeAddsAWarningThatTheProjectMakesAnError`).
  Cases: `place/field-initializer`, `scope/local-function-called`, `scope/field-keyword`, `scope/readonly-field-in-constructor`, `context/nullable-directive-before-end-of-member`, `context/unsafe-member`, `generic/constraints`.
- Move Static Member: **Refused** when the member or something it uses would not be accessible, and for generic types, whose type parameters and state belong to the type.
  Cases: `refuse/inaccessible`, `refuse/private-members`, `refuse/generic-source`.
- Split And-Condition, Join Nested Ifs, Chain Exclusive Ifs, Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Cannot arise**: everything stays in the same member, so access, `unsafe` contexts and type parameters are the same.
  Except in Chain Exclusive Ifs, a `#pragma` or `#nullable` inside the `if`, or before the statement to move, is refused.
- Introduce Parameter: **Refused** by the compiler where a call can't use what the expression names, or the type of the parameter is less accessible than the function; pointers are not accepted.
  Cases: `refuse/private-member`, `refuse/generic-type-parameter`.
- Remove Unused Returned Value: **Preserved**: the type of the value that is left was a part of the return type already, so it is as accessible.
  Cases: `basic/first-of-two`.
- Introduce Empty Conditional: **Refused** by the compiler where a member of an enumeration can't be used; all else that the condition names is a variable of the function.
  Cases: `refuse/unknown-name`.
- Replace Condition with Known Value: **Cannot arise**: the change names nothing.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-18](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-18-attributes-and-markers-tied-to-a-declaration): Attributes and markers tied to a declaration

- Rename: **Cannot arise**: attributes stay where they are.
  Attributes that name something in a string are under H-6.
- Extract Non-capturing Lambda / IIFE: **Cannot arise**: the attributes that change how a method's code runs, `[SkipLocalsInit]` and `[MethodImpl(Synchronized)]`, also cover the lambdas in it and the calls it makes.
  What analyzers conclude from an attribute is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#static-analyzers), also in Extract Method.
- Extract Method: **Refused** for `[SkipLocalsInit]` on the member, a type around it or the module, and for every attribute of .NET on a function around the selection, or one derived from it, that is not on the list of those known to act only around the body, on callers, or on tools.
  Any other attribute has rules of its library or of a tool, which are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access); there is no warning, as it stays on the function, whose name and signature do not change (`FrameworkWarningTests`).
  The new method has no attributes.
  Cases: `context/skip-locals-init-type`, `context/attribute-that-allows-api`, `context/synchronized-member`.
- Move Static Member: **Refused** when only one of the types has `[SkipLocalsInit]` or an attribute that lets its code use some APIs, such as `[SupportedOSPlatform]`, for `[MethodImpl(Synchronized)]`, and for a `[ThreadStatic]` field with an initializer.
  Attributes whose meaning depends on the containing type, such as MSTest's `[ClassInitialize]`, are moved with the member and not checked, so the caller must check them; this is a limitation.
  Cases: `refuse/skip-locals-init`, `refuse/lock-on-type`, `refuse/thread-static-initializer`, `refuse/requires-preview-features`.
- Split And-Condition, Join Nested Ifs, Chain Exclusive Ifs, Introduce Empty Conditional, Replace Condition with Known Value: **Cannot arise**: no declaration changes or moves.
- Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Cannot arise**: no declaration of a member or a type changes or moves.
  Refused are a statement with a local function in Consolidate Duplicate Conditional Fragments, and a local function as the statement, or in one that is copied more than once, in Move Statement into Branches.
- Introduce Parameter, Remove Unused Returned Value: **Refused** by `FunctionPreconditions` for an attribute that is not known to ignore the parameters, or the method's type.
  Cases: `refuse/attribute-of-the-program`.
- Change Comment, Remove Comment: **Cannot arise**: same tokens.

## [H-19](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-19-code-the-tool-does-not-see-in-this-configuration): Code the tool does not see in this configuration

Every refactoring below, except as said for the comments, refuses:

- to edit a file in the `obj` directory (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileInTheObjDirectory`), one that the build files name as something the build may write (`EditedFilesTests.EveryProvenRefactoringRefusesToEditAFileThatTheBuildMayWrite`) or other generated code (`IfStatementWorkspaceTests.GeneratedCodeIsRefused`), and one outside the directory of the workspace, which projects that are not loaded may compile too (`ExtractMethodCommandTests.EditOfALinkedFileOutsideTheWorkspaceIsRefused`);
- a change that would differ between the projects or target frameworks that compile the file (`SharedThroughLinksTests.AChangeThatDiffersBetweenTheProjectsIsRefused`, `SharedFileTests.ARefusalInEitherProjectIsOne`); a file that projects share through links counts as one;
- a project where what chooses its files depends on anything but the target framework and values that are the same in every configuration, or whose targets may give the compiler files or options that are not loaded (`ConditionalSourceFilesTests.EveryProvenRefactoringRefuses`, `ConditionalSourceFilesTests.EveryOtherRefactoringRefuses`, `ConditionalSourceFilesTests.Refuses`).

Inline Variable and Inline Function do not look for generated code yet.
What else depends on the configuration, such as the method that a call means, is a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations).

A *symbol that matters* is one other than those that only the SDK defines, for the target framework, those that the build files define in the same way for every configuration (`ConfigurationDependentCodeTests.AConfigurationCanDefineTheSymbol`), and those its file defines.
An `#if` on one that only changes statements in the bodies of other members makes no difference, because no code binds to them: `DeclarationsByConfiguration` parses the file with every combination of the symbols, and compares all that is not in a body.

`OtherConfigurations` parses the file with every combination of the symbols that its directives test, and refuses unless each statement is the same there and has the same around it (`OtherConfigurationsTests.AnElseOfAConfigurationThatNeedsAnotherSymbolIsRefused`).

- Rename: **Refused** when a disabled region mentions the old or new name, also written with escapes or as an attribute without its suffix, or has a construct that may look either up without naming it, such as a `foreach` for `GetEnumerator`, and when generated code would change or uses the name.
  Every loaded project and target framework is checked.
  Cases: `preprocessor/disabled-region-mentions-name`, `preprocessor/escaped-name-in-disabled-region`, `preprocessor/attribute-in-disabled-region`.
- Extract Non-capturing Lambda / IIFE, Extract Method: **Refused** when the selection or the member around it is partly compiled conditionally, and when the project, or a project it uses, has an `#if` or `#elif` anywhere on a symbol that matters: code that another configuration compiles can give the selection's code other types, overloads or members, so the types and the variables that the new function returns, worked out in this configuration, could convert or lose a value.
  Extract Method also refuses when a conditionally compiled region anywhere in the workspace mentions the new name, or a generated part of the type uses it (`ExtractMethodWorkspaceTests.RefusesANameThatAGeneratedPartOfTheTypeUses`).
  Cases: `refuse/preprocessor-directive`, `refuse/variable-read-in-conditional-region`, `refuse/conditional-type-outside-member`.
- Move Static Member: **Refused** when the member or the target is conditionally compiled, when a disabled region mentions the member, also written with escapes, and when generated code refers to the member.
  Also when the project, a project it uses, or one that uses it, has an `#if` or `#elif` on a symbol that matters: there either type could have a static constructor, or a name that the move writes or moves could mean something else.
  One in a body of the source or the target type is refused too, because it could make a delegate that shares something with one of the member.
  Cases: `refuse/preprocessor`, `refuse/conditional-usings`, `refuse/configuration-dependent-static-constructor`, `refuse/configuration-dependent-delegate`.
- Inline Variable, Inline Function: **Refused** when the project, or a project it uses, has an `#if` or `#elif` on a symbol that matters: there the initializer or expression could have another type, which the declaration or return type converted and the use would not.
  Inline Variable also refuses one in the member itself (`refuse/used-in-other-configuration`).
  Cases: `refuse/conditional-type-elsewhere`.
- Extract Variable: **Preserved**: the local is declared with `var`, so it takes the expression's type in every configuration.
  Cases: `success/conditional-type-elsewhere`.
- Split And-Condition, Join Nested Ifs: **Refused** by `OtherConfigurations`, when a directive is inside the (outer) `if`, and when code that is left out mentions a variable that a later operand, or the inner condition, declares.
  Cases: `refuse/directive-in-body`, `refuse/else-in-other-configuration`.
- Chain Exclusive Ifs: **Refused** by `OtherConfigurations`, when a directive is between the statements, a conditional one is in them, or code of the function that is left out mentions the variable, and when a constant is a member of an enumeration in a project where `#if` depends on the configuration, as two members could have one value there.
  Cases: `refuse/if-directive-between`, `refuse/variable-mentioned-in-left-out-code`, `refuse/enumeration-value-depends-on-configuration`.
- Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Refused** by `OtherConfigurations`, and when a directive is inside the `if` or the statement, or between them.
  Cases: `refuse/directive-in-branch`, `refuse/loop-around-if-in-other-configuration`.
- Introduce Parameter: **Refused** by `ConfigurationDependentCode` when an `#if` in the member, or one that could give the expression another type, is in the project, and by `FunctionPreconditions` when code that is left out may call the function.
  Every target framework is changed alike, or none (`EveryTargetFrameworkTests.EveryFileIsChangedOnceForAllTargetFrameworks`).
  Cases: `refuse/type-in-another-configuration`.
- Remove Unused Returned Value: **Refused** by `FunctionPreconditions` when code that is left out may call the method, when a directive is in the code that changes, and by `ConfigurationDependentCode` for a conditional region in the method.
  Cases: `refuse/other-configuration`.
- Introduce Empty Conditional, Replace Condition with Known Value: **Refused** by `OtherConfigurations`; Replace Condition with Known Value also when code that a configuration leaves out mentions the variable.
  Cases: `refuse/other-configuration`.
- Change Comment, Remove Comment: **Refused** when every loaded project leaves the comment out, and by `CommentsInEveryConfiguration` when the old or the new comment has a line that a configuration without the code around it reads as a directive, or when a comment or string of the file goes on past a line that a configuration can read as a directive.
  All else reads the same in every configuration, since the code between two directives is either read as it is here or not at all.
  Where several projects compile the file, the code is compared in each.
  A project that may compile files that are not loaded is accepted, but `UnloadedCode` refuses [what could read the text of the file there](change-comment.md#files-that-are-not-loaded).
  Cases: `refuse/line-with-number-sign-between-if-and-endif`.
  Tests: `ChangeCommentTests.ADirectiveInANewCommentThatOnlyAnotherConfigurationWouldReadIsRefused`, `EveryCommentTests.EveryLanguageVersionReadsTheSameCodeAfterIt`, `ChangeCommentConditionalFilesTests.ACommentInAnExpressionThatACallMayReceiveAsTextIsRefused`, `ChangeCommentConditionalFilesTests.ABuildThatMayAddWhatReadsTheFileIsRefused`.

## [H-20](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-20-where-code-runs-seen-from-inside): Where code runs, seen from inside

Changed line and column numbers are a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change) of every refactoring.
An interceptor, which names a call by its position, is refused by the core refactorings, also when an alias names its attribute (`EditedFilesTests.EveryProvenRefactoringRefusesWhenTheWorkspaceHasAnInterceptorThroughAnAlias`), and by the five that restructure `if` statements (`IfStatementWorkspaceTests.AnInterceptorIsRefusedBecauseItNamesItsCallByPosition`).

- Rename: **Limitation** see [names captured as strings](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#rename-names-captured-as-strings-change), which include caller information.
- Extract Non-capturing Lambda / IIFE, Extract Method: **Limitation** see [stack traces](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#not-part-of-behavior) and [reflection](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#reflection-and-dynamic-access): `MethodBase.GetCurrentMethod()` in the selection gives the new function, as a stack frame is not behavior.
  `CallerInfoChanges` refuses the caller information that the compiler writes into the code, such as a `[CallerMemberName]`, which would be the name of Extract Method's new method.
  Cases: `refuse/caller-argument-expression`.
- Move Static Member: **Limitation** see [the container is visible](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#moved-members-the-container-is-visible).
  Other caller information is refused by `CallerInfoChanges`.
  Cases: `refuse/create-target-caller-file-path`, `refuse/caller-file-path-dispose-async`.
- Split And-Condition, Join Nested Ifs, Consolidate Duplicate Conditional Fragments, Move Statement into Branches: **Limitation** see [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change).
  Caller information is refused by `CallerInfoChanges`, also when an argument that spans lines, or one that has the whole `if` in a lambda, gets another text.
  Cases: `refuse/caller-argument-expression`.
- Chain Exclusive Ifs: **Limitation** see [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change), though only columns change.
  Nothing is indented again, and `CallerInfoChanges` refuses a call around the statements that receives their text.
- Introduce Parameter: **Refused** for an expression that tells which function runs it, or that gets its name by caller information, and when the text of the expression is caller information itself.
  The stack trace of an exception that the expression throws has one frame less, which is [not behavior](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#not-part-of-behavior).
  Cases: `refuse/current-method`, `refuse/caller-name`, `refuse/text-of-the-expression`.
- Remove Unused Returned Value: **Limitation** see [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change), though only columns change.
- Introduce Empty Conditional: **Limitation** see [line numbers](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#line-numbers-change).
- Replace Condition with Known Value: **Refused** when the text of the condition is caller information, unless `allowCallerInfoChanges` is given.
  Cases: `refuse/text-of-the-condition`.
- Change Comment, Remove Comment: **Refused** when the comment is in the text of an argument that is caller information, unless `allowCallerInfoChanges` is given, and by `InterceptorLocations` when a file of the workspace names a place by `[InterceptsLocation]`; an interceptor that a source generator writes again has a hash of the file, so it is refused too (`ChangeCommentTests.ASourceGeneratorThatReadsTheFileIsAReasonToRefuse`).
  Only the loaded configurations show the caller information.
  Cases: `refuse/text-of-an-argument`.

## [H-21](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/behavior-change-hazards.md#h-21-comments-that-something-reads): Comments that something reads

- Change Comment, Remove Comment: **Refused** when the old or the new comment marks the file as generated, by the rule of Roslyn's `GeneratedCodeUtilities`; when the new text would not be one whole comment, or would change the code around it.
  The other comments keep their place before or after the first code of the file, so none starts or stops to be such a mark.
  Where a removed comment separates two tokens, a space stays.
  Cases: `refuse/mark-of-a-generated-file`.

## Adversarial passes

A pass is made by a different model than the one that wrote the checks, which sees the specification and the built tool, but not the source, the tests or this page, unless the row says otherwise.
Each way to change behavior that a pass found is refused now, has a case or test, or is a documented limitation, unless the row says otherwise.
Most attacks since 2026-12-22 are in the [corpus](corpus.md).

| Date | Attacks | Found |
| --- | --: | --- |
| 2026-12-04 and 05 | about 9,500 in 12 passes, 4 of them by Sonnet, on Rename, Extract Non-capturing Lambda / IIFE and Move Static Member | About 30 ways to change behavior, and 3 crashes; the last two passes found nothing. |
| 2026-12-14 | about 880, by Fable, on Extract Method only | 3 ways: nullable references returned as nullable, arguments of a `[Conditional]` call, and an `#if` outside the member. What held: struct copies, closures and delegates, writes in `try`, evaluation order and typing, lifetimes, static initialization, jumps, contexts, names, linked files, caller information, places, text |
| 2026-12-14 | about 320, by Fable, on Extract Method only | 3 ways to change the identity of delegates, and an edit outside the workspace. What held: struct copies by implicit member calls, aliases, constants and typing, queries and `dynamic`, generics, names, caller information, control and data flow, places, text and encodings |
| 2026-12-14 | about 890, by Fable, on Extract Method only | 4 ways: a deadlock on a static constructor in async code, an interceptor named by an alias, a shared `Target` in a generic method, and a `dynamic` call of the new name. What held: data flow and aliases, struct copies, typing, names, attributes, static constructors, signatures, places |
| 2026-12-15 | 433, by Fable, on Extract Method only | 1 way: a lambda in a generic local function. What held: captured variables, static constructors, unbraced bodies and `switch` sections, overloaded lambdas, hidden aliases, `[SkipLocalsInit]`, delegate caches, odd selections, other places |
| 2026-12-15 | 732, by Fable, on Extract Method only | 1 way: a kept address of a local in the selection; also a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#when-the-runtime-prepares-code) on when the runtime loads types. What held: readonly fields, delegate identity, writes in loops and through aliases, odd selections, names, readonly members and ref returns, conversions and overloads, static constructors, attributes, events, `Lock` and `AsyncLocal` |
| 2026-12-16 | about 290, by Sonnet, on Extract Method only | Nothing. What held: conversions at the boundary, ref returns and locks, writes lost on exceptions, collisions of the name, locals used after, aliases, `dynamic`, and 75 accepted in many places |
| 2026-12-22 | about 4100, by Fable, on all four core refactorings | Rename (890): 5 ways, all through the runtime: `[DllImport]` on accessors and partial methods, accessors that an `[UnsafeAccessor]` names, a marshaler's `GetInstance`, slots that differ in `ref`. Extract Non-capturing Lambda / IIFE (1135): 5: `extension(ref …)` receivers and references from them, nullable structs, unions, `Append` of a delegate. Move Static Member (970): 3: conditional code elsewhere, a declared `FormattableStringFactory`, shared delegates. Extract Method (1110): nothing. What held: static initialization, struct copies, closures and delegates, names and duck typing, typing and constants, writes lost on exceptions, dispatch, `dynamic`, preprocessor, text and encodings, projects and generators, widening and created targets, 520 selections in long methods. Not tried: NativeAOT, F#, ASP.NET conventions, versioned `[InterceptsLocation]` |
| 2026-12-22 | 526, by Fable, on Rename only | 4 ways: `op_Equality` found at run time, slots of a generic base, `[MarshalAs(MarshalType = …)]`, and `--commit` with untracked or uncommitted files. What held: members that the compiler finds or makes, `dynamic`, slots, names that the runtime looks up, types known by name, keywords, implicit names, 60 kinds of token under the cursor. Not tried: `[NativeMarshalling]`, NativeAOT, F#, ASP.NET conventions |
| 2026-12-22 | 6214, by Fable, on Extract Non-capturing Lambda / IIFE only | 2 ways: a `using` struct changed in the selection, and a range given to an implicit indexer. What held: every expression and run of up to three statements in 14 programs, aliases and copies, constants and typing, writes, closures, names and text, unions, language versions 7.3 to 9.0. Not tried: NativeAOT, F#, ASP.NET conventions, source generators |
| 2026-12-22 | 1782, by Fable, on Move Static Member only | 4 ways: `[field: ThreadStatic]`, synchronized local functions, lambdas of queries, caller information in `await using`. What held: static initialization, places of a reference, choices without a name, names in the target, 40 forms of delegates, caller information, `dynamic`, widening, `#line`, file-local types. Not tried: NativeAOT, F#, ASP.NET conventions, source generators |
| 2026-12-22 | 6216: those on Extract Non-capturing Lambda / IIFE of that day, rewritten, on Extract Method only | 1 more way: a `Target` shared with a query's lambda in a generic method. What held: as in that pass |
| 2026-12-23 | 525, by Fable, on Split And-Condition only | 1 way, conditional code next to the `if`, and a crash. What held: mentions of the variables, captures and aliases, operand types, `else` binding and layout, strings, caller information, contexts. Not tried: source generators, older language versions, warnings as errors |
| 2026-12-23 | 1730, by Fable, on Join Nested Ifs only | 1 way, a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#values-that-the-language-does-not-allow): a `bool` that is neither 0 nor 1. What held: forms of condition, scopes, captures in loops, caller information, strings, layouts, constants, directives, contexts, very long chains. Not tried: source generators, warnings as errors, older language versions |
| 2026-12-23 | 817, by Fable, on Chain Exclusive Ifs only | 3 ways: `in` operators, a query that assigns, and extensions with a reference receiver; 4 more are limitations. What held: equal constants, which `==`, other conditions, writes, functions, references, kinds of variable, places. Not tried: source generators, linked files, older language versions, threads |
| 2026-12-23 | 459, by Fable, on Consolidate Duplicate Conditional Fragments only | 1 way, a labeled `using` declaration, and a crash. What held: branches that are not blocks, disposal, declarations, same text with another meaning, delegates, caller information, layout, directives, jumps, kinds of statement. Not tried: source generators, linked files, warnings as errors |
| 2026-12-23 | 648, by Fable, on Move Statement into Branches only | 2 ways: a labeled `using` declaration, and files of another configuration. What held: capture by names, reachability, disposal, delegates, caller information, layout, statements, places, 220 random combinations. Not tried: interceptors, source generators, several target frameworks, older language versions |
| 2026-12-23 | 466, by Fable, on Split And-Condition only | 1 way: an `else` or scope of a configuration that needs a second symbol. What held: spellings of a mention, scopes, captures with `goto`, caller information, interceptors, linked files. Not tried: source generators, analyzers, configurations of several projects |
| 2026-12-23 | 1423, by Fable, on Join Nested Ifs only | Nothing. What held: operators, declarations and mentions, scopes, captures, keywords as names, caller information, forms of condition, `else` and assignment, strings, layouts, configurations, places, warnings as errors. Not tried: source generators, analyzers, very large inputs |
| 2026-12-23 | 775, by Fable, on Chain Exclusive Ifs only | 2 ways: a `Deconstruct` that keeps a reference, and a function that returns the variable by reference. What held: caller information, structure, kinds of variable, constants, which `==`, writes and aliases, flow, nesting, linked files, interceptors. Not tried: source generators, older language versions, threads, configurations built for real |
| 2026-12-23 | 605, by Fable, on Consolidate Duplicate Conditional Fragments only | Nothing. What held: copies that differ in tokens, caller information, declarations that leak, places, directives, layout, strings, disposal, delegates, jumps and references, same text with another meaning, kinds of statement, generated files. Not tried: source generators, warnings as errors, project options, several target frameworks |
| 2026-12-23 | 355, by Fable, on Move Statement into Branches only | 1 way, the second symbol as in Split And-Condition. What held: names, caller information, delegates, disposal, reachability, layout, directives, places, 120 combinations in an iterator, two target frameworks. Not tried: source generators, analyzers, several projects with different symbols, conditional items in build files |
| 2026-12-23 | 39, by Sonnet, which saw the source, on selections that return, in both extractions | 1 way: a `ref struct` that kept a reference taken by a conversion, an indexer or a range. What held: references kept through other calls and inline arrays, deconstruction and query patterns, tail returns in many places |
| 2026-12-24 | 287, by Opus, which saw the source and fixed what it found, on the other experimental refactorings only | 52 programs changed behavior, in 12 of 16 refactorings. What held: Return from Each Branch, methods that differ in conversions, defaults or parameter kinds, struct receivers of Make Method Static, strings over lines, evaluation order in Extract Variable |
| 2026-12-24 | 576 and about 40 projects, by an independent tester, on 12 refactorings of both kinds | 5 ways: a workspace that is not restored, a symbolic link, a use inside the next statement and an `in` parameter in Inline Variable, and a symbol defined by operating system, a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#other-build-configurations). What held: Reorder Parameters, Extract Variable, Inline Function, Extract Constant, Make Method Static, Convert Static Method to Instance Method, extension operators in Move Static Member, record members and `field` in Rename, Remove Dead Assignment, Return from Each Branch, Unroll Loop |
| 2026-12-24 | 257 and 38 projects, by a second independent tester, on six refactorings | 5 causes: in Extract Variable, Inline Variable and Inline Function, implicit evaluations and changes without a write, now decided from lists of what is safe (`ReviewedOperations`); in Extract Method, a lambda that shares its object with one that uses only `this`; in Extract Variable and Rename, an `#if` in the member. What held: several target frameworks, implicitly looked-up names, calls that are left out, captured variables. Not tried: Move Static Member, Make Method Static, the `if` refactorings |
| 2026-12-24 | 238, by Opus, which wrote the checks, on the evaluation order of Extract Variable and Inline Variable only | 1 way: the index of an element that a deconstruction assigns. What held: readonly fields, targets of assignments, struct receivers, operators and conversions, what fails first, captured variables, `out` variables, named arguments |
| 2026-12-24 | about 2,200, by a third independent tester, on the evaluation order of Extract Variable, Inline Variable and Inline Function | 3 causes: struct receivers that the compiler copies or boxes, readonly members in initializers and constructors, and `#if LINUX`. What held: typing of the variable, `checked`, assignments, identity, closures, 84 kinds of place |
| 2026-12-24 | 9,324 generated: statements with two operands, and calls of 15 functions, on the same three refactorings | Nothing. |
| 2026-12-24 | 277, by Opus, which wrote the checks, on struct receivers and members written late, for the same three refactorings | Nothing. What held: receivers of every kind, also around an `await`; fields that a constructor lends, assigns twice or writes after a base constructor called a method |
| 2026-12-24 | 193 and a project with common packages, by Opus, which wrote the checks, on Rename only | 1 way: `[CallerMemberName]` in an attribute on a property or event. What held: `nameof` and caller information in every place, lookups that lead elsewhere, wrappers around `ThrowIfNull`, loggers and `PropertyChanged` |
| 2026-12-25 | 186 and about 2900 generated, by Opus, which wrote the refactoring, on Simplify Constant Condition only | 1 way, a branch without braces after a label, and a crash. What held: conditions, scopes, `goto`, `else` binding, iterators and async methods, lambda overloads, captures, top-level statements, layout |
| 2026-12-25 | 25, by Opus, which wrote the change, on attributes of the workspace in Extract Method only | Nothing. What held: attributes on every kind of member and function, reflection that reads them |
| 2026-12-25 | about 11,600 in 820 random programs, by Opus, which wrote the refactoring, on Split Variable only | Nothing. What held: which values reach a read, types, names, aliases and structs, parameters, iterators and async methods |
| 2026-12-26 | 52 and some projects, by an independent tester, on Simplify Constant Condition only | 1 way: `nameof` of a primary constructor parameter. What held: scopes, `else` binding, iterators, async methods, lambda overloads, delegates, text, caller information, top-level statements |
| 2026-12-26 | 70 and some projects, by an independent tester, then 6476 random ones by the author, on Split Variable only | 4 ways: a filter that assigns, an argument that is left out, a struct member called while arguments assign, and `Unsafe.AsPointer`. What held: loops, `finally`, aliases, `ref` fields, `[UnscopedRef]`, queries, names, tuples, `dynamic`, nullable values |
| 2026-12-26 | about 13,000 in 1350 random programs, by Opus, which wrote the change, on the new forms of Introduce Guard Clause only | Nothing. What held: copied jumps, scopes, order of disposal, captures, user operators, text |
| 2026-12-26 | 103 and 7 in two configurations, by an independent tester, on the new forms of Introduce Guard Clause only | 3 ways, all in a configuration that is not loaded, and a crash. What held: scopes, disposal, lambdas in loops, conditions, strings, every kind of function |
| 2026-12-26 | about 4,750 in 1450 random programs, by Opus, which wrote the change, on methods with statements in Inline Function only | Nothing. What held: variables used as they are, hidden names, captures in loops, exceptions halfway, named arguments, inlining all calls |
| 2026-12-26 | 184 and 23 in several projects, by an independent tester, on methods with statements in Inline Function only | A crash on named tuple elements, a missing warning with `inlineAll`, and string constants that are joined after inlining, which only `ReferenceEquals` sees. What held: evaluation order, names in another file, hiding, precedence, `inlineAll` with other uses, several projects |
| 2026-12-26 | about 6,900 in 1,210 random programs, by Opus, which wrote the change, on selections with `await` in both extractions only | Nothing. What held: `ConfigureAwait(false)`, exceptions around a suspension, `AsyncLocal`, disposal, selections that return |
| 2026-12-26 | 162, by an independent tester, on selections with `await` in both extractions only | 2 ways: a change of an `AsyncLocal` in implicitly called code, so everything not known to be harmless counts now; and a context that is not current in its callbacks, which is documented. What held: `ConfigureAwait(false)`, task types, async lambdas and iterators, exceptions, cancellation, names |
| 2026-12-26 | about 54,000 in 1,000 random programs, by Opus, which wrote the change, on `allOccurrences` in Extract Variable only | 1 way: two equal strings became one object. What held: changes of variables and objects by any path, code that leaves the function, struct copies, primary constructor parameters |
| 2026-12-26 | 149 and 95 projects, by an independent tester, on several occurrences in Extract Variable only | Nothing without `allowFewerEvaluations`; with it, a `volatile` field, refused now for `allOccurrences`. What held: code between the occurrences, writes through another name, places without room for a variable, conversions, identity |
| 2026-12-26 | 711, by Opus, which wrote the change, on collections in Extract Constant only | Nothing. What held: elements written or passed by reference, collections that escape, repeated keys, comparers, static initializers |
| 2026-12-26 | 95 and 5 with the command line, by an independent tester, on collections in Extract Constant only | 1 way: an array that reached the program's comparer. What held: as in the row above, ranges, generic, nested and partial types, literals over lines |
| 2026-12-26 | 603 random batches on 110 programs, by Opus, which wrote the change, on Batch only | Nothing. What held: swapped and freed names, extractions of renamed code, conflicts |
| 2026-12-26 | 84 batches with 189 actions, by another agent, on Batch only | Nothing without its warning; a name in an option that was read after the renames conflicts now. |
| 2026-12-26 | 30 variants of build files, by another agent, on `#if` in Inline Function only | 2 ways to break a build that was not loaded: a platform or a configuration that only the solution names. |
| 2026-12-26 | 29 variants of build files, by another agent, on Move Static Member to a new file only | Nothing. |
| 2026-12-26 | 477 (141 accepted), 210 of them random ones on Stateless and Sprache, by Fable, on all four core refactorings | Nothing undocumented. What held: discards, names found by the compiler, module initializers, `static virtual` slots, caller information, expression trees, primary constructors, extensions through `using`, several target frameworks, linked files, generators. Not tried: `await`, blocks where every path returns, `--commit`, MCP and `request`, files that are not source, WPF and ASP.NET, analyzers as errors, NativeAOT and trimming, F# and Visual Basic, Windows |
| 2026-12-26 | about 440 and 5 workspaces, by Opus, which checked each answer above against the code, on all four core refactorings | 4 kinds, and a crash: reflection that ignores case, `Marshal.OffsetOf`, attributes and descriptors of the standard library; resources that a pattern embeds; the `Target` of lambdas that use only `this`; and an extraction with `await` under a context that copies itself, a [limitation](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/limitations.md#code-after-an-extracted-await-can-run-one-callback-later). What held: conversions, patterns, loops and filters, struct receivers, method groups, iterators and locks, static initialization, extension methods and queries, records, unions, partial members |
| 2026-12-26 | 189 (97 accepted), by Fable, on all four core refactorings | Clean. What held: reflection, names with a silent fallback, overloads and hiding, delegates, typing at the boundary, moves of extension, generic and nested members, initialization order, linked files, two target frameworks, generated files. Not tried: nullable warnings as errors, generators that run in the build, pattern resources, interceptors, `--all` and `--inline-all`, Windows, large random programs |
| 2026-12-30 | 561, about 20 projects and 25 `--commit` runs, by Opus, on Rename only | Not clean, 5 causes: lookups known only by lists (`NamesAsTexts` now), names that .NET makes from others (`NamesMadeFromOtherNames`, not complete), attribute properties resolved again at run time (`AttributePropertiesSetByName`), and `--commit` with files that git's index hides. Not fixed: [generated text](https://github.com/RiktigRefactor/riktigrefactor.spec/blob/main/refactorings/rename.md#generated-text) (60 attacks, in `docs/attack-ideas/deferred/Rename`). What is missing, and the decisions, are in [TODO.md](../TODO.md). What held: slots, also across assemblies, `dynamic`, reflection by a literal, `[UnsafeAccessor]` and `[DllImport]`, names that the compiler finds, C# 14 and 15, keywords and `nameof`, source generators, Razor and resources, encodings, `--commit` with worktrees, submodules, hooks and merges. Not tried: a valid versioned `[InterceptsLocation]`, sparse checkouts, ASP.NET routing, configuration binding, COM, NativeAOT, F#, Visual Basic, several target frameworks, Windows, large programs |
| 2026-12-30 | 2503 (1306 accepted), 43 projects and 59 `--commit` scenarios, by Opus, on Move Static Member only | Not clean, 2 causes in the refactoring: the size of a `fixed` buffer (`NamesWithoutMeaning`) and names in attributes of the standard library; and 2 in `--commit`: git's index, and build files that it did not know. What held: initialization, captures of names, choices through a new `using` or namespace, delegates, members that the compiler looks up, caller information, widening, slots, 190 fields of wrapping types, text and encodings, about 75 places for a constant, linked files, `extern alias`, generators, configurations, `--commit` with many states of the repository. Not tried: Windows, NativeAOT, trimming, F# and Visual Basic, ASP.NET and WPF, interceptors, analyzers as errors, several target frameworks, `fixed` buffers in other refactorings, MCP and `request`, races between threads |

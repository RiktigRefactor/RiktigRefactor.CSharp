using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class NameExtractMethodCaseTests
{
    // An imported name: the method would hide the alias for the code of this type.
    [Fact]
    [Spec("C# spec §14.5.2 Using alias directives")]
    public Task Alias()
        => ExtractMethodCase.InDirectory("name/alias")
            .Named("Number")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // `method` is a keyword only in front of an attribute, where no name of a method can stand.
    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task AttributeTarget()
        => ExtractMethodCase.InDirectory("name/attribute-target")
            .Named("method")
            .RunAsync();

    // In the configuration that compiles the region, `Scale(1)` could mean the new method.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionallyExcludedCode()
        => ExtractMethodCase.InDirectory("name/conditionally-excluded-code")
            .Named("Scale")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // `await` is a keyword in an async function, where the name could stand.
    [Fact]
    [Spec("C# spec §6.4.4 Keywords")]
    public Task ContextualKeyword()
        => ExtractMethodCase.InDirectory("name/contextual-keyword")
            .Named("await")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // A `using` finds a method named `Dispose` on a ref struct by its name.
    [Fact]
    [Spec("C# feature: pattern-based disposal")]
    public Task ConventionDispose()
        => ExtractMethodCase.InDirectory("name/convention-dispose")
            .Named("Dispose")
            .ExpectRefusal("implicit-reference")
            .RunAsync();

    // A `foreach` over the type would find the method by its name.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task ConventionGetEnumerator()
        => ExtractMethodCase.InDirectory("name/convention-get-enumerator")
            .Named("GetEnumerator")
            .ExpectRefusal("implicit-reference")
            .RunAsync();

    // A method named `Main` can become the entry point.
    [Fact]
    [Spec("C# spec §7.1 Application startup")]
    public Task ConventionMain()
        => ExtractMethodCase.InDirectory("name/convention-main")
            .Named("Main")
            .ExpectRefusal("implicit-reference")
            .RunAsync();

    // Serializers and designers call `ShouldSerialize…` methods they find by name, also private ones.
    [Fact]
    [Spec(".NET API System.ComponentModel.DefaultValueAttribute")]
    public Task ConventionShouldSerialize()
        => ExtractMethodCase.InDirectory("name/convention-should-serialize")
            .Named("ShouldSerializeValue")
            .ExpectRefusal("implicit-reference")
            .RunAsync();

    // `_` is a discard in many places.
    [Fact]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task Discard()
        => ExtractMethodCase.InDirectory("name/discard")
            .Named("_")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // The dynamic call is bound at run time, from inside the type, where it would find the new private method.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task DynamicCallWithTheName()
        => ExtractMethodCase.InDirectory("name/dynamic-call-with-the-name")
            .Named("Scale")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    // A game engine calls methods such as `Update` on types that derive from its own, by name, which the tool does not account for.
    [Fact]
    [Spec("C# spec §15.6.1 Methods")]
    public Task EngineCallsByName()
        => ExtractMethodCase.InDirectory("name/engine-calls-by-name")
            .Named("Helper")
            .RunAsync();

    // The tool takes the name as it is, without `@`.
    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task EscapedKeyword()
        => ExtractMethodCase.InDirectory("name/escaped-keyword")
            .Named("@class")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // A type can't have a field and a method with the same name.
    [Fact]
    [Spec("C# spec §15.3 Class members")]
    public Task Field()
        => ExtractMethodCase.InDirectory("name/field")
            .Named("count")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // The compiler ignores formatting characters in an identifier, so this name is the same as one without it.
    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task FormattingCharacter()
        => ExtractMethodCase.InDirectory("name/formatting-character")
            .Named("Dou\u200Dble")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // The method would hide the inherited one for the code of this type and its nested types.
    [Fact]
    [Spec("C# spec §7.7.2.3 Hiding through inheritance")]
    public Task InheritedMember()
        => ExtractMethodCase.InDirectory("name/inherited-member")
            .Named("Describe")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // The name is in a base type, also when this type can't access the member there.
    [Fact]
    [Spec("C# spec §7.7.2.3 Hiding through inheritance")]
    [Spec("C# spec §7.5.3 Accessibility domains")]
    public Task InheritedPrivateMember()
        => ExtractMethodCase.InDirectory("name/inherited-private-member")
            .Named("Secret")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // A method with the name of an interface member could fill its slot; the tool keeps the name out.
    [Fact]
    [Spec("C# spec §19.6.5 Interface mapping")]
    public Task InterfaceMember()
        => ExtractMethodCase.InDirectory("name/interface-member")
            .Named("Area")
            .ExpectRefusal("name-collision")
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.4.4 Keywords")]
    public Task Keyword()
        => ExtractMethodCase.InDirectory("name/keyword")
            .Named("class")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // The name is used somewhere in the type, which is enough to refuse.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    public Task LocalInAnotherMember()
        => ExtractMethodCase.InDirectory("name/local-in-another-member")
            .Named("total")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // A local with the name would hide the method at the call.
    [Fact]
    [Spec("C# spec §7.7 Scopes")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task LocalInEnclosingMethod()
        => ExtractMethodCase.InDirectory("name/local-in-enclosing-method")
            .Named("total")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    // The method would hide the enclosing type's member for the code of the nested type.
    [Fact]
    [Spec("C# spec §15.3.9 Nested types")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task MemberOfEnclosingType()
        => ExtractMethodCase.InDirectory("name/member-of-enclosing-type")
            .Named("Scale")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // The other part of the type, in another file, uses the name.
    [Fact]
    [Spec("C# spec §15.2.7 Partial type declarations")]
    public Task NameInAnotherPart()
        => ExtractMethodCase.InDirectory("name/name-in-another-part")
            .Named("Scale")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // A `cref` in the type names `Scale`, and would start to mean the new method.
    [Fact]
    [Spec("C# spec §D Documentation comments")]
    public Task NameInDocumentationComment()
        => ExtractMethodCase.InDirectory("name/name-in-documentation-comment")
            .Named("Scale")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // Reflection can look a method up by a string, and would find the new one.
    [Fact]
    [Spec("C# spec §6.4.5.6 String literals")]
    [Spec(".NET API System.Type.GetMethod")]
    public Task NameInString()
        => ExtractMethodCase.InDirectory("name/name-in-string")
            .Named("Scale")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // With `BindingFlags.IgnoreCase`, reflection would find the new method by its name in another case.
    [Fact]
    [Spec(".NET API System.Type.GetMethod")]
    public Task NameInStringInOtherCase()
        => ExtractMethodCase.InDirectory("name/name-in-string-in-other-case")
            .Named("Scale")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // `nameof` is a string constant too, here naming a member of another type.
    [Fact]
    [Spec("C# spec §12.8.23 The nameof operator")]
    [Spec(".NET API System.Type.GetMethod")]
    public Task NameInNameof()
        => ExtractMethodCase.InDirectory("name/name-in-nameof")
            .Named("Scale")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The compiler joins constant strings into one constant, which is the name.
    [Fact]
    [Spec("C# spec §12.23 Constant expressions")]
    [Spec(".NET API System.Type.GetMethod")]
    public Task NameInConstantConcatenation()
        => ExtractMethodCase.InDirectory("name/name-in-constant-concatenation")
            .Named("Scale")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // The name is used only where a private method is not visible, so nothing there can come to mean it.
    [Fact]
    [Spec("C# spec §7.5.3 Accessibility domains")]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task NameOnlyInAnotherType()
        => ExtractMethodCase.InDirectory("name/name-only-in-another-type")
            .Named("Scale")
            .RunAsync();

    // The call in the innermost type finds `Scale` in the outermost one.
    // A `Scale` in the type between them would be found first.
    [Fact]
    [Spec("C# spec §15.3.9 Nested types")]
    [Spec("C# spec §12.5 Member lookup")]
    public Task NameUsedInNestedType()
        => ExtractMethodCase.InDirectory("name/name-used-in-nested-type")
            .Named("Scale")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    [Fact]
    [Spec("C# spec §6.4.3 Identifiers")]
    public Task NotAnIdentifier()
        => ExtractMethodCase.InDirectory("name/not-an-identifier")
            .Named("2x")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // The new `Format(int)` would be a better overload for the existing call `Format(4)` than `Format(long)`.
    [Fact]
    [Spec("C# spec §12.6.4 Overload resolution")]
    [Spec("C# spec §15.3.3 Signatures and overloading")]
    public Task Overload()
        => ExtractMethodCase.InDirectory("name/overload")
            .Named("Format")
            .ExpectRefusal("name-collision")
            .NaiveShouldFail()
            .RunAsync();

    // A global name: the method would hide the type `Helper` for the code of this type.
    [Fact]
    [Spec("C# spec §7.8 Namespace and type names")]
    [Spec("C# spec §12.8.4 Simple names")]
    public Task TypeInNamespace()
        => ExtractMethodCase.InDirectory("name/type-in-namespace")
            .Named("Helper")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // A member can't have the name of its type.
    [Fact]
    [Spec("C# spec §15.3 Class members")]
    public Task TypeName()
        => ExtractMethodCase.InDirectory("name/type-name")
            .Named("Program")
            .ExpectRefusal("name-collision")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task TypeParameterOfType()
        => ExtractMethodCase.InDirectory("name/type-parameter-of-type")
            .Named("T")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // An imported name: the method would hide `Math.Abs` for the code of this type.
    [Fact]
    [Spec("C# spec §14.5.4 Using static directives")]
    public Task UsingStaticMember()
        => ExtractMethodCase.InDirectory("name/using-static-member")
            .Named("Abs")
            .ExpectRefusal("name-collision")
            .RunAsync();

    // A method named `nameof` would be called by every `nameof(...)` in the type.
    [Fact]
    [Spec("C# spec §12.8.23 Nameof expressions")]
    public Task WordWithMeaning()
        => ExtractMethodCase.InDirectory("name/word-with-meaning")
            .Named("nameof")
            .ExpectRefusal("invalid-identifier")
            .RunAsync();

    // The runtime looks for a private method named by the attribute, and would find the new one.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.UnsafeAccessorAttribute")]
    public Task UnsafeAccessorNamesTheName()
        => ExtractMethodCase.InDirectory("name/unsafe-accessor-names-the-name")
            .Named("Subtotal")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();

    // Without a name in the attribute, the runtime looks for a method named like the accessor.
    [Fact]
    [Spec(".NET API System.Runtime.CompilerServices.UnsafeAccessorAttribute")]
    public Task UnsafeAccessorNamedLikeTheName()
        => ExtractMethodCase.InDirectory("name/unsafe-accessor-named-like-the-name")
            .Named("Subtotal")
            .ExpectRefusal("string-names-symbol")
            .NaiveShouldFail()
            .RunAsync();
}

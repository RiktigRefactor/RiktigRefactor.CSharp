using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Strings with the full name of a type, which code can keep first and look up later.</summary>
public class FullNameRenameCaseTests
{
    // The full name of the type is kept in an array, and looked up later.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TypeInAnArray()
        => RenameCase.InDirectory("full-name/type-in-an-array")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The full name of the type is a value of a dictionary.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TypeInADictionary()
        => RenameCase.InDirectory("full-name/type-in-a-dictionary")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The full name of the type is kept in a static field.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TypeInAStaticField()
        => RenameCase.InDirectory("full-name/type-in-a-static-field")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The full name of the type is the result of a `switch`.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TypeThatASwitchGives()
        => RenameCase.InDirectory("full-name/type-that-a-switch-gives")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection writes `+` before the name of a nested type.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task NestedType()
        => RenameCase.InDirectory("full-name/nested-type")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The full name of a nested type has that of the type around it.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TypeAroundANestedType()
        => RenameCase.InDirectory("full-name/type-around-a-nested-type")
            .RenameTo("Store")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection writes the number of type parameters after the name of the type around it.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TypeNestedInAGenericType()
        => RenameCase.InDirectory("full-name/type-nested-in-a-generic-type")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection writes the number of type parameters after the name.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task GenericType()
        => RenameCase.InDirectory("full-name/generic-type")
            .RenameTo("Crate")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The type is an argument in the full name of a generic type.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TypeArgument()
        => RenameCase.InDirectory("full-name/type-argument")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The string is a raw one, and has the assembly too.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task AssemblyQualifiedNameInRawString()
        => RenameCase.InDirectory("full-name/assembly-qualified-name-in-raw-string")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The string is a verbatim one.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task VerbatimString()
        => RenameCase.InDirectory("full-name/verbatim-string")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Constants and a character are joined to the full name.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task JoinedConstants()
        => RenameCase.InDirectory("full-name/joined-constants")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Constants in an interpolated string make the full name.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task InterpolatedConstants()
        => RenameCase.InDirectory("full-name/interpolated-constants")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The string is written as bytes.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task Utf8String()
        => RenameCase.InDirectory("full-name/utf8-string")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // An attribute that the workspace declares has the full name, and the program reads it.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task AttributeOfTheWorkspace()
        => RenameCase.InDirectory("full-name/attribute-of-the-workspace")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The lookup ignores case, and the string that it gets is in another one.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TypeInOtherCase()
        => RenameCase.InDirectory("full-name/type-in-other-case")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The full name of a type without a namespace is its simple name.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TypeWithoutNamespace()
        => RenameCase.InDirectory("full-name/type-without-namespace")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The full name is compared with that of the type.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TypeInComparedText()
        => RenameCase.InDirectory("full-name/type-in-compared-text")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The string has the new name, which nothing is found by before.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task NewName()
        => RenameCase.InDirectory("full-name/new-name")
            .RenameTo("Purchase")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The full name of a type starts with that of its namespace.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task Namespace()
        => RenameCase.InDirectory("full-name/namespace")
            .RenameTo("Store")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // A namespace of one word is found by the type after it.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task NamespaceOfOneWord()
        => RenameCase.InDirectory("full-name/namespace-of-one-word")
            .RenameTo("Store")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // One string has the full name of the type, and another one the name of the member.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task MemberApartFromItsType()
        => RenameCase.InDirectory("full-name/member-apart-from-its-type")
            .RenameTo("Amount")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // One string has the full name of the type and the name of the member.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task MemberAlongWithItsType()
        => RenameCase.InDirectory("full-name/member-along-with-its-type")
            .RenameTo("Amount")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The string has the full name of a type that inherits the member.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task MemberFoundInDerivedType()
        => RenameCase.InDirectory("full-name/member-found-in-derived-type")
            .RenameTo("Amount")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // Reflection finds a property by the name of its accessor too.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task AccessorApartFromItsType()
        => RenameCase.InDirectory("full-name/accessor-apart-from-its-type")
            .RenameTo("Amount")
            .ExpectRefusal("dynamic-access-possible")
            .NaiveShouldFail()
            .RunAsync();

    // The full name is in texts that are only shown, and in longer names.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task TextForPeople()
        => RenameCase.InDirectory("full-name/text-for-people")
            .RenameTo("Purchase")
            .RunAsync();

    // The name of the member is in a longer string, and no string has the full name of its type.
    [Fact]
    [Spec(".NET API System.Type.GetType")]
    public Task MemberWithoutItsType()
        => RenameCase.InDirectory("full-name/member-without-its-type")
            .RenameTo("Amount")
            .RunAsync();
}

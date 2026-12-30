using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class BasicRenameCaseTests
{
    // `[My(...)]` binds to the attribute's implicit constructor, which is declared at the class name.
    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task AttributeClassWithNamedArgument()
        => RenameCase.InDirectory("basic/attribute-class-with-named-argument")
            .RenameTo("TagAttribute")
            .RunAsync();

    // The named argument `Value = 5` sets the renamed property.
    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task AttributeNamedArgument()
        => RenameCase.InDirectory("basic/attribute-named-argument")
            .RenameTo("Size")
            .RunAsync();

    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task AttributeNamedArgumentExplicitConstructor()
        => RenameCase.InDirectory("basic/attribute-named-argument-explicit-constructor")
            .RenameTo("Size")
            .RunAsync();

    // The cursor is on the declaration; the only reference is in another file.
    [Fact]
    [Spec("C# spec §12.8.10 Invocation expressions")]
    public Task CrossFileMethod()
        => RenameCase.InDirectory("basic/cross-file-method")
            .RenameTo("Twice")
            .RunAsync();

    // A cref in a documentation comment is a reference and is renamed with the symbol.
    // Comment text is not.
    [Fact]
    [Spec("C# spec §D Documentation comments")]
    public Task DocCommentCref()
        => RenameCase.InDirectory("basic/doc-comment-cref")
            .RenameTo("Compute")
            .RunAsync();

    [Fact]
    [Spec("C# spec §20.4 Enum members")]
    public Task EnumMember()
        => RenameCase.InDirectory("basic/enum-member")
            .RenameTo("Lime")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.6.10 Extension methods")]
    public Task ExtensionMethod()
        => RenameCase.InDirectory("basic/extension-method")
            .RenameTo("Doubled")
            .RunAsync();

    // An anonymous type has no name, so the verifier must match it by position and member names rather than by name.
    [Fact]
    [Spec("C# spec §12.8.17.3 Anonymous object creation expressions")]
    public Task FileWithAnonymousTypeLocal()
        => RenameCase.InDirectory("basic/file-with-anonymous-type-local")
            .RenameTo("Compute")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.2.3 Type parameters")]
    public Task GenericMethodTypeParameter()
        => RenameCase.InDirectory("basic/generic-method-type-parameter")
            .RenameTo("TItem")
            .RunAsync();

    [Fact]
    [Spec("C# spec §13.5 Labeled statements")]
    public Task GotoLabel()
        => RenameCase.InDirectory("basic/goto-label")
            .RenameTo("Again")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task LambdaParameter()
        => RenameCase.InDirectory("basic/lambda-parameter")
            .RenameTo("x")
            .RunAsync();

    // Simple rename of a local from its declaration.
    [Fact]
    [Spec("C# spec §7.6 Scopes")]
    public Task LocalVariable()
        => RenameCase.InDirectory("basic/local-variable")
            .RenameTo("sum")
            .RunAsync();

    // The named argument at the call site must be renamed with the parameter; if it were not, the call would not compile.
    [Fact]
    [Spec("C# spec §12.6.2 Argument lists")]
    public Task NamedArgument()
        => RenameCase.InDirectory("basic/named-argument")
            .RenameTo("start")
            .RunAsync();

    // nameof tracks the rename, so the reflection lookup by the nameof string still finds the property.
    [Fact]
    [Spec("C# spec §12.8.23 The nameof operator")]
    public Task Nameof()
        => RenameCase.InDirectory("basic/nameof")
            .RenameTo("Quantity")
            .RunAsync();

    [Fact]
    [Spec("C# spec §14 Namespaces")]
    public Task Namespace()
        => RenameCase.InDirectory("basic/namespace")
            .RenameTo("Forms")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.7 Properties")]
    [Spec("C# spec §11.2.6 Property pattern")]
    public Task PropertyInitializerAndPattern()
        => RenameCase.InDirectory("basic/property-initializer-and-pattern")
            .RenameTo("FullName")
            .RunAsync();

    [Fact]
    [Spec("C# spec §12.23 Query expressions")]
    public Task QueryRangeVariable()
        => RenameCase.InDirectory("basic/query-range-variable")
            .RenameTo("n")
            .RunAsync();

    // The positional parameter and the property it generates are the same symbol for rename purposes.
    // The record's synthesized ToString now prints the new name, which is intended (see the spec's limitations.md).
    [Fact]
    [Spec("C# spec §15.16 Record classes")]
    public Task RecordPositionalParameter()
        => RenameCase.InDirectory("basic/record-positional-parameter")
            .RenameTo("Horizontal")
            .RunAsync();

    // Renaming from a constructor call renames the type.
    [Fact]
    [Spec("C# spec §12.8.17.2 Object creation expressions")]
    public Task TypeViaConstructorCall()
        => RenameCase.InDirectory("basic/type-via-constructor-call")
            .RenameTo("Gadget")
            .RunAsync();

    // Renaming from a constructor declaration renames the type.
    [Fact]
    [Spec("C# spec §15.11 Instance constructors")]
    public Task TypeViaConstructorDeclaration()
        => RenameCase.InDirectory("basic/type-via-constructor-declaration")
            .RenameTo("Gadget")
            .RunAsync();

    [Fact]
    [Spec("C# spec §14.6.2 Using alias directives")]
    public Task UsingAlias()
        => RenameCase.InDirectory("basic/using-alias")
            .RenameTo("Numbers")
            .RunAsync();

    // The methods of LINQ do not look at the objects that hold the variables.
    [Fact]
    [Spec("C# spec §12.23.3.5 From, let, where, join and orderby clauses")]
    public Task QueryVariableOfLinq()
        => RenameCase.InDirectory("basic/query-variable-of-linq")
            .RenameTo("number")
            .RunAsync();

    // Another member than the renamed one uses `value` and `field`.
    [Fact]
    [Spec("C# feature: field-backed properties")]
    public Task SetterWithFieldKeyword()
        => RenameCase.InDirectory("basic/setter-with-field-keyword")
            .RenameTo("Title")
            .RunAsync();

    // The compiler declares two `Equals` methods at the name of a derived record, which must not be mistaken for each other.
    [Fact]
    [Spec("C# feature: records")]
    public Task UnrelatedDerivedRecord()
        => RenameCase.InDirectory("basic/unrelated-derived-record")
            .RenameTo("Total")
            .RunAsync();

    // The lambdas have delegate types that the compiler makes, and that no token declares.
    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task LambdaWithDefaultParameter()
        => RenameCase.InDirectory("basic/lambda-with-default-parameter")
            .RenameTo("Doubled")
            .RunAsync();

    // No token declares the tuple element `Name`.
    [Fact]
    [Spec("§12.8.6 Tuple literals")]
    public Task TupleElementNamedByMemberAccess()
        => RenameCase.InDirectory("basic/tuple-element-named-by-member-access")
            .RenameTo("Twofold")
            .RunAsync();

    // The tuple element `Name` would get the new name, too.
    [Fact]
    [Spec("§12.8.6 Tuple literals")]
    public Task TupleElementNamedByRenamedMember()
        => RenameCase.InDirectory("basic/tuple-element-named-by-renamed-member")
            .RenameTo("Title")
            .ExpectRefusal("would-introduce-errors")
            .RunAsync();

    // The compiler declares the called members at the record's name, where no token has their names.
    [Fact]
    [Spec("C# spec §15.16 Record classes")]
    public Task UnrelatedToCalledRecordMembers()
        => RenameCase.InDirectory("basic/unrelated-to-called-record-members")
            .RenameTo("Total")
            .RunAsync();

    // The called members have the location of the record's name, which changes.
    [Fact]
    [Spec("C# spec §15.16 Record classes")]
    public Task RecordWhoseSynthesizedMembersAreCalled()
        => RenameCase.InDirectory("basic/record-whose-synthesized-members-are-called")
            .RenameTo("Parcel")
            .RunAsync();

    // The compiler declares `Invoke` at the name of the delegate.
    [Fact]
    [Spec("C# spec §21.2 Delegate declarations")]
    public Task DelegateCalledWithInvoke()
        => RenameCase.InDirectory("basic/delegate-called-with-invoke")
            .RenameTo("Operation")
            .RunAsync();
}

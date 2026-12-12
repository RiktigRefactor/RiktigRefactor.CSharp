using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

public class PlaceExtractMethodCaseTests
{
    // An attribute argument must be a constant expression, and Roslyn analyzes no data flow for it.
    [Fact]
    [Spec("C# spec §23.3 Attribute specification")]
    public Task AttributeArgument()
        => ExtractMethodCase.InDirectory("place/attribute-argument")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // A comment on the line where the member ends stays with the member.
    [Fact]
    [Spec("C# spec §6.3.3 Comments")]
    public Task CommentAfterMember()
        => ExtractMethodCase.InDirectory("place/comment-after-member").RunAsync();

    // The shared analysis refuses a member that is partly compiled conditionally, also when the directive is before it.
    [Fact]
    [Spec("C# spec §6.5.5 Conditional compilation directives")]
    public Task ConditionallyCompiledMember()
        => ExtractMethodCase.InDirectory("place/conditionally-compiled-member")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();

    // A constructor of a class can call an instance method: `this` is the object being constructed.
    [Fact]
    [Spec("C# spec §15.11 Instance constructors")]
    public Task Constructor()
        => ExtractMethodCase.InDirectory("place/constructor").RunAsync();

    // A constructor initializer runs before `this` exists.
    [Fact]
    [Spec("C# spec §15.11.2 Constructor initializers")]
    public Task ConstructorInitializer()
        => ExtractMethodCase.InDirectory("place/constructor-initializer")
            .ExpectRefusal("unsupported-place")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.10.4 Conversion operators")]
    public Task ConversionOperator()
        => ExtractMethodCase.InDirectory("place/conversion-operator").RunAsync();

    // A default value must be a constant expression.
    [Fact]
    [Spec("C# spec §15.6.2 Method parameters")]
    public Task DefaultParameterValue()
        => ExtractMethodCase.InDirectory("place/default-parameter-value")
            .ExpectRefusal("unsupported-place")
            .RunAsync();

    [Fact]
    [Spec("C# spec §20.4 Enum members")]
    public Task EnumMember()
        => ExtractMethodCase.InDirectory("place/enum-member")
            .ExpectRefusal("unsupported-place")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.8.3 Event accessors")]
    public Task EventAccessor()
        => ExtractMethodCase.InDirectory("place/event-accessor").RunAsync();

    [Fact]
    [Spec("C# spec §15.7 Properties")]
    public Task ExpressionBodiedProperty()
        => ExtractMethodCase.InDirectory("place/expression-bodied-property").RunAsync();

    [Fact]
    [Spec("C# 14 extension members")]
    public Task ExtensionBlock()
        => ExtractMethodCase.InDirectory("place/extension-block")
            .ExpectRefusal("unsupported-place")
            .RunAsync();

    // A field initializer runs before the constructor body, as part of every constructor.
    [Fact]
    [Spec("C# spec §15.5.6 Variable initializers")]
    public Task FieldInitializer()
        => ExtractMethodCase.InDirectory("place/field-initializer")
            .ExpectRefusal("unsupported-place")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.13 Finalizers")]
    public Task Finalizer()
        => ExtractMethodCase.InDirectory("place/finalizer")
            .ExpectRefusal("unsupported-place")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.9 Indexers")]
    public Task Indexer()
        => ExtractMethodCase.InDirectory("place/indexer").RunAsync();

    // A method in an interface is a member that implementing types and other interfaces can see.
    [Fact]
    [Spec("C# spec §19.4 Interface members")]
    public Task InterfaceMember()
        => ExtractMethodCase.InDirectory("place/interface-member")
            .ExpectRefusal("unsupported-place")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.5.6 Variable initializers")]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task LambdaInFieldInitializer()
        => ExtractMethodCase.InDirectory("place/lambda-in-field-initializer")
            .ExpectRefusal("unsupported-place")
            .RunAsync();

    // The lambda captures `this`, and calls the instance method on it.
    [Fact]
    [Spec("C# spec §12.22.6.2 Captured outer variables")]
    [Spec("C# spec §12.8.14 This access")]
    public Task LambdaInInstanceMethodUsingThis()
        => ExtractMethodCase.InDirectory("place/lambda-in-instance-method-using-this").RunAsync();

    // The parameters of the lambda are passed like locals.
    [Fact]
    [Spec("C# spec §12.22 Anonymous function expressions")]
    public Task LambdaParameters()
        => ExtractMethodCase.InDirectory("place/lambda-parameters").RunAsync();

    // The parameters of the local function are passed like locals, and the method goes after the member, not after the local function.
    [Fact]
    [Spec("C# spec §13.6.4 Local function declarations")]
    public Task LocalFunctionParameters()
        => ExtractMethodCase.InDirectory("place/local-function-parameters").RunAsync();

    // The method goes between two members that share a line.
    [Fact]
    [Spec("C# spec §15.6.1 Methods")]
    public Task MembersOnOneLine()
        => ExtractMethodCase.InDirectory("place/members-on-one-line").RunAsync();

    // Statements from a nested block lose the indentation the block gave them.
    [Fact]
    [Spec("C# spec §13.3 Blocks")]
    public Task NestedStatementsReindented()
        => ExtractMethodCase.InDirectory("place/nested-statements-reindented").RunAsync();

    // The method is declared in the nested type, with its indentation.
    [Fact]
    [Spec("C# spec §15.3.9 Nested types")]
    public Task NestedType()
        => ExtractMethodCase.InDirectory("place/nested-type").RunAsync();

    // Nullable annotations are part of the parameter and return types.
    [Fact]
    [Spec("C# spec §8.9 Reference types and nullability")]
    public Task NullableTypes()
        => ExtractMethodCase.InDirectory("place/nullable-types").RunAsync();

    [Fact]
    [Spec("C# spec §15.10 Operators")]
    public Task Operator()
        => ExtractMethodCase.InDirectory("place/operator").RunAsync();

    [Fact]
    [Spec("C# spec §15.11.6 Primary constructors")]
    public Task PrimaryConstructorBaseArgument()
        => ExtractMethodCase.InDirectory("place/primary-constructor-base-argument")
            .ExpectRefusal("unsupported-place")
            .RunAsync();

    // The method follows the whole property, not the accessor.
    [Fact]
    [Spec("C# spec §15.7.3 Accessors")]
    public Task PropertyGetter()
        => ExtractMethodCase.InDirectory("place/property-getter").RunAsync();

    [Fact]
    [Spec("C# spec §15.7.4 Automatically implemented properties")]
    public Task PropertyInitializer()
        => ExtractMethodCase.InDirectory("place/property-initializer")
            .ExpectRefusal("unsupported-place")
            .RunAsync();

    // The implicit parameter `value` of a setter is passed like any other parameter.
    [Fact]
    [Spec("C# spec §15.7.3 Accessors")]
    public Task PropertySetterValue()
        => ExtractMethodCase.InDirectory("place/property-setter-value").RunAsync();

    [Fact]
    [Spec("C# spec §15.16 Record classes")]
    public Task Record()
        => ExtractMethodCase.InDirectory("place/record").RunAsync();

    // The example from the specification: the selection uses no member, so the method is static, and it is declared right after the member.
    [Fact]
    [Spec("C# spec §15.6.3 Static and instance methods")]
    public Task SpecExample()
        => ExtractMethodCase.InDirectory("place/spec-example")
            .Named("ComputeTax")
            .RunAsync();

    [Fact]
    [Spec("C# spec §15.2.2.4 Static classes")]
    public Task StaticClass()
        => ExtractMethodCase.InDirectory("place/static-class").RunAsync();

    // The static constructor is already running when it calls the static method, so the call starts nothing.
    [Fact]
    [Spec("C# spec §15.12 Static constructors")]
    public Task StaticConstructor()
        => ExtractMethodCase.InDirectory("place/static-constructor").RunAsync();

    // A file indented with tabs gets a method body indented with a tab.
    [Fact]
    [Spec("C# spec §6.3.4 White space")]
    public Task TabIndentation()
        => ExtractMethodCase.InDirectory("place/tab-indentation").RunAsync();

    // Top-level statements are in no type that the tool could add a method to.
    [Fact]
    [Spec("C# spec §7.1.3 Using top-level statements")]
    public Task TopLevelStatement()
        => ExtractMethodCase.InDirectory("place/top-level-statement")
            .ExpectRefusal("unsupported-place")
            .RunAsync();
}

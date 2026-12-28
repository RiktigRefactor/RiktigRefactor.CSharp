using RiktigRefactor.CSharp.Tests.Infrastructure;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>Extract Constant for arrays, dictionaries and sets.</summary>
public class CollectionExtractConstantCaseTests
{
    // Nothing can change the array or keep it.
    [Fact]
    [Spec("C# spec §12.8.12.2 Array access")]
    public Task ArrayElement()
        => ExtractConstantCase.InDirectory("success/array-element", "Names")
            .RunAsync();

    // The lines keep their indentation, and the comment moves along.
    [Fact]
    [Spec("C# spec §12.8.17.2.3 Collection initializers")]
    public Task DictionaryOfSeveralLines()
        => ExtractConstantCase.InDirectory("success/dictionary-of-several-lines", "Names")
            .RunAsync();

    // Each only asks for a value.
    [Fact]
    [Spec("C# spec §12.8.17.2.3 Collection initializers")]
    public Task DictionaryLookups()
        => ExtractConstantCase.InDirectory("success/dictionary-lookups", "Names")
            .RunAsync();

    // `Contains` keeps nothing.
    [Fact]
    [Spec("C# spec §12.8.10.3 Extension method invocations")]
    public Task ArrayMembership()
        => ExtractConstantCase.InDirectory("success/array-membership", "Names")
            .RunAsync();

    // `Contains` keeps nothing.
    [Fact]
    [Spec("C# spec §12.8.17.2.3 Collection initializers")]
    public Task SetMembership()
        => ExtractConstantCase.InDirectory("success/set-membership", "Names")
            .RunAsync();

    // The range makes a new array, which the caller changes.
    [Fact]
    [Spec("C# spec §12.8.12.3 Element access for arrays with ranges")]
    public Task ArrayRangeIsCopy()
        => ExtractConstantCase.InDirectory("success/array-range-is-copy", "Names")
            .RunAsync();

    // The loop variable gets a copy of each element.
    [Fact]
    [Spec("C# spec §13.9.5 The foreach statement")]
    public Task ForeachOverArray()
        => ExtractConstantCase.InDirectory("success/foreach-over-array", "Names")
            .RunAsync();

    // Nothing can tell when an empty object is made.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task TypeWithHarmlessStaticFields()
        => ExtractConstantCase.InDirectory("success/type-with-harmless-static-fields", "Names")
            .RunAsync();

    // The field is in the innermost type.
    [Fact]
    [Spec("C# spec §15.5.3 Readonly fields")]
    public Task ArrayInNestedType()
        => ExtractConstantCase.InDirectory("success/array-in-nested-type", "Names")
            .RunAsync();

    // The comparer of the set gets the array, and changes it.
    [Fact]
    [Spec("C# spec §12.8.10.2 Method invocations")]
    public Task ArrayAsItemToLookFor()
        => ExtractConstantCase.InDirectory("refuse/array-as-item-to-look-for", "Names")
            .ExpectRefusal("mutable-literal-may-escape")
            .RunAsync();

    // The caller changes the array that it gets.
    [Fact]
    [Spec("C# spec §8.2.1 Reference types: General")]
    public Task ArrayChangedByCaller()
        => ExtractConstantCase.InDirectory("refuse/array-changed-by-caller", "Names")
            .ExpectRefusal("mutable-literal-may-escape")
            .RunAsync();

    // The next run would see the change.
    [Fact]
    [Spec("C# spec §12.21.4 Compound assignment")]
    public Task ArrayElementAssigned()
        => ExtractConstantCase.InDirectory("refuse/array-element-assigned", "Names")
            .ExpectRefusal("mutable-literal-may-escape")
            .RunAsync();

    // An `in` parameter gets the element itself.
    [Fact]
    [Spec("C# spec §15.6.2.3.2 Input parameters")]
    public Task ArrayElementPassedByReference()
        => ExtractConstantCase.InDirectory("refuse/array-element-passed-by-reference", "Names")
            .ExpectRefusal("mutable-literal-may-escape")
            .RunAsync();

    // `Add` changes the dictionary.
    [Fact]
    [Spec("C# spec §12.8.17.2.3 Collection initializers")]
    public Task DictionaryChanged()
        => ExtractConstantCase.InDirectory("refuse/dictionary-changed", "Names")
            .ExpectRefusal("mutable-literal-may-escape")
            .RunAsync();

    // A method of LINQ can keep the array.
    [Fact]
    [Spec("C# spec §12.8.10.3 Extension method invocations")]
    public Task ArrayIteratedByLibrary()
        => ExtractConstantCase.InDirectory("refuse/array-iterated-by-library", "Names")
            .ExpectRefusal("mutable-literal-may-escape")
            .RunAsync();

    // The elements can be changed.
    [Fact]
    [Spec("C# spec §8.2.1 Reference types: General")]
    public Task ArrayOfArrays()
        => ExtractConstantCase.InDirectory("refuse/array-of-arrays", "Names")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // It is another array each time.
    [Fact]
    [Spec("C# spec §12.8.17.4 Array creation expressions")]
    public Task ArrayWithVariable()
        => ExtractConstantCase.InDirectory("refuse/array-with-variable", "Names")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // Making it fails each time, and in a field, it would fail once, with another exception.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task DictionaryWithKeyTwice()
        => ExtractConstantCase.InDirectory("refuse/dictionary-with-key-twice", "Names")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // The comparer can be one of the program.
    [Fact]
    [Spec("C# spec §12.8.17.2.3 Collection initializers")]
    public Task DictionaryWithComparer()
        => ExtractConstantCase.InDirectory("refuse/dictionary-with-comparer", "Names")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // Reading a field initializes the type, which nothing else in the method does.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task CollectionInTypeWithStaticInitializer()
        => ExtractConstantCase.InDirectory("refuse/collection-in-type-with-static-initializer", "Names")
            .ExpectRefusal("initialization-order")
            .RunAsync();

    // The tree would show the field instead of the array.
    [Fact]
    [Spec("C# spec §8.6 Expression tree types")]
    public Task CollectionInExpressionTree()
        => ExtractConstantCase.InDirectory("refuse/collection-in-expression-tree", "Names")
            .ExpectRefusal("mutable-literal-may-escape")
            .RunAsync();

    // The element is added by a call that is bound at run time, and is another one each time.
    [Fact]
    [Spec("C# spec §12.3.3 Dynamic binding")]
    public Task SetWithDynamicElement()
        => ExtractConstantCase.InDirectory("refuse/set-with-dynamic-element", "Numbers")
            .ExpectRefusal("invalid-selection")
            .RunAsync();

    // In another configuration, the type has a static initializer that writes to the console, which reading the field would run.
    [Fact]
    [Spec("C# spec §15.5.6.2 Static field initialization")]
    public Task CollectionInTypeWithInitializerOfOtherConfiguration()
        => ExtractConstantCase.InDirectory("refuse/collection-in-type-with-initializer-of-other-configuration", "Numbers")
            .ExpectRefusal("preprocessor-region")
            .RunAsync();
}

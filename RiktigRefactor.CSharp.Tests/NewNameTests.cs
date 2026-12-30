using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Tests;

public class NewNameTests
{
    // `field` also means the field of a property, and the others that are left out are reserved.
    [Fact]
    public void TheTargetsOfAttributesAreNames()
    {
        var targets = Enum.GetValues<SyntaxKind>().Where(SyntaxFacts.IsAttributeTargetSpecifier).Select(SyntaxFacts.GetText);

        Assert.Equal(["assembly", "method", "module", "param", "property", "type", "typevar"], targets.Where(NewNameLookups.IsPlainIdentifier).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void NoOtherContextualKeywordIsAName()
    {
        var keywords = SyntaxFacts.GetContextualKeywordKinds().Where(kind => !SyntaxFacts.IsAttributeTargetSpecifier(kind)).Select(SyntaxFacts.GetText);

        Assert.DoesNotContain(keywords, NewNameLookups.IsPlainIdentifier);
    }
}

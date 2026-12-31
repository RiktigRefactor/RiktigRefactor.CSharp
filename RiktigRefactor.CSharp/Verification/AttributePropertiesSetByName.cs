using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.Verification;

/// <summary>
/// Checks the properties that attributes set by name, as in `[Column(Order = 1)]`.
/// The compiler passes over a property that the place may not access and takes one of a base class, but it stores only the name.
/// When the program runs, the name is looked up in the attribute's class first, where the property that was passed over hides the other one.
/// </summary>
public static class AttributePropertiesSetByName
{
    /// <summary>Refuses when an attribute sets a property named <paramref name="newName"/> that a class nearer to the attribute's has too.</summary>
    /// <param name="newSolution">The solution with the names changed.</param>
    public static async Task<RefusalReason?> FindHiddenAsync(Solution newSolution, string newName, CancellationToken cancellationToken)
    {
        foreach (var document in newSolution.Projects.SelectMany(project => project.Documents))
        {
            var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
            var settings = root.DescendantNodes().OfType<AttributeArgumentSyntax>().Where(argument => argument.NameEquals?.Name.Identifier.ValueText == newName).ToList();
            if (settings.Count == 0)
            {
                continue;
            }

            var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            foreach (var setting in settings)
            {
                if (FindHiding(model, setting, cancellationToken) is { } hiding)
                {
                    return new RefusalReason(
                        RefusalCodes.BindingWouldChange,
                        $"`{setting}` sets a property of a base class, because it may not access `{hiding.ToDisplayString()}`. When the program runs, the property is looked for by its name, and the one that is not accessible would be found.",
                        Ranges.FromSpan(setting.SyntaxTree, setting.Span),
                        null);
                }
            }
        }

        return null;
    }

    /// <summary>A property with the name that <paramref name="setting"/> sets, in the attribute's class or between it and the class of the property that is set.</summary>
    static IPropertySymbol? FindHiding(SemanticModel model, AttributeArgumentSyntax setting, CancellationToken cancellationToken)
    {
        if (model.GetSymbolInfo(setting.NameEquals!.Name, cancellationToken).Symbol is not IPropertySymbol set || setting.Parent?.Parent is not AttributeSyntax attribute)
        {
            return null;
        }

        for (var type = model.GetTypeInfo(attribute, cancellationToken).Type; type is not null && !SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, set.ContainingType.OriginalDefinition); type = type.BaseType)
        {
            if (type.GetMembers(set.Name).OfType<IPropertySymbol>().FirstOrDefault() is { } hiding)
            {
                return hiding;
            }
        }

        return null;
    }
}

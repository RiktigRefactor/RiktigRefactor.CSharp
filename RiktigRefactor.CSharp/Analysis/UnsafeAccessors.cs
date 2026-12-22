using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds the attributes that make the runtime look for a declaration by a name in a string: <c>[UnsafeAccessor]</c>, <c>[UnsafeAccessorType]</c> and <c>[MarshalAs]</c>.</summary>
public static class UnsafeAccessors
{
    const string AccessorAttribute = "System.Runtime.CompilerServices.UnsafeAccessorAttribute";
    const string AccessorTypeAttribute = "System.Runtime.CompilerServices.UnsafeAccessorTypeAttribute";

    const string MarshalAsAttribute = "System.Runtime.InteropServices.MarshalAsAttribute";

    /// <summary>The argument of a <c>[MarshalAs]</c> that names the type of a custom marshaler.</summary>
    const string MarshalerTypeArgument = "MarshalType";

    static readonly string[] AccessorPrefixes = ["get_", "set_", "add_", "remove_"];

    /// <summary>
    /// Refuses when the runtime finds a member or type with the old or new name for an <c>[UnsafeAccessor]</c> method or a custom marshaler.
    /// It does so by the attribute's string, by the method's own name, or by the type name in an <c>[UnsafeAccessorType]</c> or <c>[MarshalAs]</c>.
    /// </summary>
    public static async Task<RefusalReason?> FindAsync(Solution solution, string oldName, string newName, CancellationToken cancellationToken)
    {
        foreach (var project in solution.Projects)
        {
            var generated = await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false);
            foreach (var document in project.Documents.Concat(generated))
            {
                var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
                var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
                var found = root.DescendantNodes().OfType<AttributeSyntax>()
                    .FirstOrDefault(attribute => NamesFoundAtRunTime(model, attribute, cancellationToken).Any(text => MentionsMember(text, oldName) || MentionsMember(text, newName)));
                if (found is not null)
                {
                    return new RefusalReason(
                        RefusalCodes.StringNamesSymbol,
                        $"`[{found}]` makes the runtime find a declaration by its name, which the change would not update.",
                        Ranges.FromSpan(found.SyntaxTree, found.Span),
                        null);
                }
            }
        }

        return null;
    }

    /// <summary>True if <paramref name="text"/> has the name, or the name of an accessor of a property or event with it.</summary>
    static bool MentionsMember(string text, string name)
        => IdentifierText.Mentions(text, name) || AccessorPrefixes.Any(prefix => IdentifierText.Mentions(text, prefix + name));

    static IEnumerable<string> NamesFoundAtRunTime(SemanticModel model, AttributeSyntax attribute, CancellationToken cancellationToken)
    {
        var type = model.GetSymbolInfo(attribute, cancellationToken).Symbol?.ContainingType.ToDisplayString();
        if (type == MarshalAsAttribute)
        {
            return Strings(attribute.ArgumentList?.Arguments.Where(argument => argument.NameEquals?.Name.Identifier.ValueText == MarshalerTypeArgument) ?? []);
        }

        if (type is not (AccessorAttribute or AccessorTypeAttribute))
        {
            return [];
        }

        var written = Strings(attribute.ArgumentList?.Arguments ?? []);
        return written.Count > 0 || type == AccessorTypeAttribute ? written : [NameOfMethod(attribute)];

        List<string> Strings(IEnumerable<AttributeArgumentSyntax> arguments)
            => [.. arguments.Select(argument => model.GetConstantValue(argument.Expression, cancellationToken).Value).OfType<string>()];
    }

    static string NameOfMethod(AttributeSyntax attribute) => attribute.Parent?.Parent switch
    {
        MethodDeclarationSyntax method => method.Identifier.ValueText,
        LocalFunctionStatementSyntax function => function.Identifier.ValueText,
        _ => string.Empty,
    };
}

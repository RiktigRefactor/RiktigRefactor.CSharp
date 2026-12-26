using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>When a type's static state is initialized is observable unless it has no static constructor and every static initializer is a constant.</summary>
public static class StaticInitialization
{
    /// <summary>
    /// Finds what makes calling a static method of <paramref name="type"/> initialize it.
    /// Without a static constructor, only an access to a static field starts the static initializers (ECMA-335 §II.10.5.3.1), so a call can't.
    /// </summary>
    public static Location? FindStaticConstructor(INamedTypeSymbol type)
        => type.StaticConstructors.FirstOrDefault(constructor => !constructor.IsImplicitlyDeclared)?.Locations[0];

    /// <param name="isHarmless">Tells which other values the caller accepts.</param>
    /// <returns>The type's static constructor, or a static initializer that is not a constant, other than the initializer of <paramref name="excluded"/>; null if there is none.</returns>
    public static Location? FindNonConstant(INamedTypeSymbol type, ISymbol? excluded, Compilation compilation, CancellationToken cancellationToken, Func<IOperation, SemanticModel, bool>? isHarmless = null)
    {
        if (FindStaticConstructor(type) is { } constructor)
        {
            return constructor;
        }

        foreach (var member in type.GetMembers().Where(member => member.IsStatic && !SymbolEqualityComparer.Default.Equals(member, excluded)))
        {
            foreach (var reference in member.DeclaringSyntaxReferences)
            {
                var initializer = reference.GetSyntax(cancellationToken) switch
                {
                    VariableDeclaratorSyntax variable => variable.Initializer?.Value,
                    PropertyDeclarationSyntax property => property.Initializer?.Value,
                    _ => null,
                };
                if (initializer is not null && !IsConstant(member, initializer, compilation, cancellationToken, isHarmless))
                {
                    return initializer.GetLocation();
                }
            }
        }

        return null;
    }

    /// <summary>
    /// True if nothing can observe when <paramref name="initializer"/> runs: it is a constant, `null` or `default`, converted without calling any code.
    /// An interpolated string converted to `FormattableString` calls a factory, which the workspace may declare.
    /// The initializer of a <c>[ThreadStatic]</c> field runs only for the thread that initializes the type, so when it runs is observable.
    /// </summary>
    public static bool IsConstant(ISymbol member, ExpressionSyntax initializer, Compilation compilation, CancellationToken cancellationToken, Func<IOperation, SemanticModel, bool>? isHarmless = null)
    {
        var isThreadStatic = new[] { member, BackingFieldOf(member) }.OfType<ISymbol>().SelectMany(storage => storage.GetAttributes()).Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.ThreadStaticAttribute");
        var model = compilation.GetSemanticModel(initializer.SyntaxTree);
        var value = initializer.Parent is { } clause ? (model.GetOperation(clause, cancellationToken) as ISymbolInitializerOperation)?.Value : null;
        while (value is IConversionOperation { OperatorMethod: null, ConstantValue.HasValue: false } conversion && !conversion.GetConversion().IsInterpolatedString)
        {
            value = conversion.Operand;
        }

        return !isThreadStatic && (value is { ConstantValue.HasValue: true } or IDefaultValueOperation || (value is not null && isHarmless?.Invoke(value, model) == true));
    }

    /// <summary>The field that the compiler makes for a property, which has the attributes written as `[field: …]`.</summary>
    static IFieldSymbol? BackingFieldOf(ISymbol member)
        => member is IPropertySymbol ? member.ContainingType.GetMembers().OfType<IFieldSymbol>().FirstOrDefault(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, member)) : null;
}

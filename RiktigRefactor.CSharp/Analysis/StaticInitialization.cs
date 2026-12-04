using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>When a type's static state is initialized is observable unless it has no static constructor and every static initializer is a constant.</summary>
public static class StaticInitialization
{
    /// <returns>The type's static constructor, or a static initializer that is not a constant, other than the initializer of <paramref name="excluded"/>; null if there is none.</returns>
    public static Location? FindNonConstant(INamedTypeSymbol type, ISymbol? excluded, Compilation compilation, CancellationToken cancellationToken)
    {
        if (type.StaticConstructors.FirstOrDefault(constructor => !constructor.IsImplicitlyDeclared) is { } constructor)
        {
            return constructor.Locations[0];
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
                if (initializer is not null && !IsConstant(member, initializer, compilation, cancellationToken))
                {
                    return initializer.GetLocation();
                }
            }
        }

        return null;
    }

    /// <summary>
    /// True if nothing can observe when <paramref name="initializer"/> runs: it is a constant, `null` or `default`, converted without calling any code.
    /// The initializer of a <c>[ThreadStatic]</c> field runs only for the thread that initializes the type, so when it runs is observable.
    /// </summary>
    public static bool IsConstant(ISymbol member, ExpressionSyntax initializer, Compilation compilation, CancellationToken cancellationToken)
    {
        var isThreadStatic = member.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.ThreadStaticAttribute");
        var model = compilation.GetSemanticModel(initializer.SyntaxTree);
        var value = initializer.Parent is { } clause ? (model.GetOperation(clause, cancellationToken) as ISymbolInitializerOperation)?.Value : null;
        while (value is IConversionOperation { OperatorMethod: null, ConstantValue.HasValue: false } conversion)
        {
            value = conversion.Operand;
        }

        return !isThreadStatic && (value is { ConstantValue.HasValue: true } or IDefaultValueOperation);
    }
}

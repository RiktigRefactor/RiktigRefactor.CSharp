using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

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
                if (initializer is not null && !IsConstant(initializer, compilation, cancellationToken))
                {
                    return initializer.GetLocation();
                }
            }
        }

        return null;
    }

    public static bool IsConstant(ExpressionSyntax expression, Compilation compilation, CancellationToken cancellationToken)
    {
        if (expression is LiteralExpressionSyntax or DefaultExpressionSyntax)
        {
            return true;
        }

        var model = compilation.GetSemanticModel(expression.SyntaxTree);
        return model.GetConstantValue(expression, cancellationToken).HasValue;
    }
}

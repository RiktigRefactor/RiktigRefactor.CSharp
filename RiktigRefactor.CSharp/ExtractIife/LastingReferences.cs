using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.ExtractIife;

/// <summary>
/// Finds the variables that code may use through a pointer or a reference, which data flow analysis doesn't count as a use:
/// the operands of <c>&amp;</c> and <c>ref</c>, and the variables passed by reference to something that can keep the reference after the call.
/// </summary>
public class LastingReferences(SemanticModel model, CancellationToken cancellationToken)
{
    public HashSet<ISymbol> FindVariables(SyntaxNode code)
        => code.DescendantNodes()
            .Select(FindReferencedExpression)
            .Select(FindVariable)
            .Where(variable => variable is not null)
            .Select(variable => variable!)
            .ToHashSet<ISymbol>(SymbolEqualityComparer.Default);

    ExpressionSyntax? FindReferencedExpression(SyntaxNode node) => node switch
    {
        PrefixUnaryExpressionSyntax prefix when prefix.IsKind(SyntaxKind.AddressOfExpression) => prefix.Operand,
        RefExpressionSyntax reference => reference.Expression,
        ArgumentSyntax argument when IsKeptByCall(argument) => argument.Expression,
        MemberAccessExpressionSyntax access when IsReceiverKept(access) => access.Expression,
        ExpressionSyntax expression when IsInlineArrayUsedAsSpan(expression) => expression,
        _ => null,
    };

    /// <summary>The variable that holds the value <paramref name="expression"/> denotes, if that is a local or a parameter, or a part of one.</summary>
    ISymbol? FindVariable(ExpressionSyntax? expression) => expression switch
    {
        ParenthesizedExpressionSyntax parenthesized => FindVariable(parenthesized.Expression),
        MemberAccessExpressionSyntax access when IsValueType(access.Expression) => FindVariable(access.Expression),
        ElementAccessExpressionSyntax access when IsValueType(access.Expression) => FindVariable(access.Expression),
        IdentifierNameSyntax name => model.GetSymbolInfo(name, cancellationToken).Symbol is ISymbol symbol and (ILocalSymbol or IParameterSymbol) ? symbol : null,
        _ => null,
    };

    bool IsValueType(ExpressionSyntax expression) => model.GetTypeInfo(expression, cancellationToken).Type is { IsReferenceType: false };

    bool IsKeptByCall(ArgumentSyntax argument)
        => model.GetOperation(argument, cancellationToken) is IArgumentOperation { Parameter: { RefKind: not RefKind.None, ContainingSymbol: IMethodSymbol method } }
            && (CanKeepReference(method) || method.ContainingType.ToDisplayString() is "System.Runtime.CompilerServices.Unsafe" or "System.Runtime.InteropServices.MemoryMarshal");

    /// <summary>Safe code can keep a reference only in a <c>ref struct</c>, or return it.</summary>
    static bool CanKeepReference(IMethodSymbol method)
        => method.RefKind != RefKind.None
            || method.ReturnType.IsRefLikeType
            || method.ContainingType.IsRefLikeType
            || method.Parameters.Any(parameter => parameter.Type.IsRefLikeType);

    bool IsReceiverKept(MemberAccessExpressionSyntax access) => model.GetSymbolInfo(access, cancellationToken).Symbol switch
    {
        IMethodSymbol { ReducedFrom: { } extension } => extension.Parameters[0].RefKind != RefKind.None && CanKeepReference(extension),
        IMethodSymbol method => IsUnscoped(method),
        IPropertySymbol property => IsUnscoped(property) || (property.GetMethod is { } getter && IsUnscoped(getter)),
        _ => false,
    };

    static bool IsUnscoped(ISymbol member)
        => member.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Diagnostics.CodeAnalysis.UnscopedRefAttribute");

    bool IsInlineArrayUsedAsSpan(ExpressionSyntax expression)
    {
        var type = model.GetTypeInfo(expression, cancellationToken);
        var isInlineArray = type.Type is { IsValueType: true } valueType
            && valueType.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Runtime.CompilerServices.InlineArrayAttribute");
        return isInlineArray
            && (type.ConvertedType is { IsRefLikeType: true }
                || (expression.Parent is ElementAccessExpressionSyntax slice && model.GetTypeInfo(slice, cancellationToken).Type is { IsRefLikeType: true }));
    }
}

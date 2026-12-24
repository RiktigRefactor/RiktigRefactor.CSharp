using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Finds conversions that a value of the expression's own type gets too, so that the expression can be evaluated elsewhere and its value be converted where it is used.</summary>
public static class PlainConversions
{
    /// <summary>
    /// True for a numeric, reference, boxing or nullable conversion of an expression that is not a constant.
    /// They depend only on the type, run no code of the program, and are made after the expression is evaluated.
    /// A constant converts in more ways than another value of its type, and a tuple literal, an interpolated string, a conditional expression or a user-defined conversion can do more than convert a finished value.
    /// </summary>
    public static bool IsPlainImplicit(SemanticModel model, ExpressionSyntax expression, CancellationToken cancellationToken)
    {
        var typeInfo = model.GetTypeInfo(expression, cancellationToken);
        var conversion = model.GetConversion(expression, cancellationToken);
        return typeInfo is { Type: not null, ConvertedType: not null }
            && !IsTupleLiteralConvertedToAnotherTupleType(expression, typeInfo)
            && !model.GetConstantValue(expression, cancellationToken).HasValue
            && conversion.IsImplicit
            && !conversion.IsUserDefined
            && (conversion.IsNumeric || conversion.IsReference || conversion.IsBoxing || conversion.IsNullable);
    }

    /// <summary>
    /// A tuple literal converts each element to the element type of the tuple type it converts to as soon as the element is evaluated, and takes that type's element names,
    /// even inside a nullable conversion, which Roslyn reports as the only conversion.
    /// A value of a tuple type that a function returns converts its elements after all of them are evaluated, and keeps its own names.
    /// </summary>
    public static bool IsTupleLiteralConvertedToAnotherTupleType(ExpressionSyntax expression, TypeInfo typeInfo)
    {
        var target = typeInfo.ConvertedType is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : typeInfo.ConvertedType;
        return WithoutParentheses(expression) is TupleExpressionSyntax
            && target is { IsTupleType: true }
            && typeInfo.Type?.ToDisplayString() != target.ToDisplayString();
    }

    static ExpressionSyntax WithoutParentheses(ExpressionSyntax expression)
        => expression is ParenthesizedExpressionSyntax parenthesized ? WithoutParentheses(parenthesized.Expression) : expression;
}

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Rename;

/// <summary>
/// Recognizes what takes the string of a name and does not use it as data.
/// This is a list of what is known: anything else may keep, compare, print or send the string.
/// </summary>
/// <param name="lookups">Tells whether a lookup by name finds what is renamed.</param>
public class NameTextConsumers(RenamedMemberLookups lookups)
{
    const string CallerArgumentExpressionAttribute = "System.Runtime.CompilerServices.CallerArgumentExpressionAttribute";

    /// <summary>Attributes that only the compiler's analysis or a debugger reads.</summary>
    static readonly HashSet<string> AttributesForToolsOnly = new(StringComparer.Ordinal)
    {
        "System.Diagnostics.DebuggerDisplayAttribute",
        "System.Diagnostics.CodeAnalysis.MemberNotNullAttribute",
        "System.Diagnostics.CodeAnalysis.MemberNotNullWhenAttribute",
        "System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute",
    };

    public async Task<bool> IsKnownNotToBeDataAsync(NameTextChange change, CancellationToken cancellationToken)
    {
        if (change.CallerInfoParameter is { } parameter)
        {
            return OnlyChecksOrThrows(parameter);
        }

        if (change.Operation is not INameOfOperation nameOf)
        {
            return false;
        }

        if (AttributeAround(nameOf) is { } attribute)
        {
            return IsReadByToolsOnly(attribute) || await lookups.FindsFromAttributeAsync(attribute, nameOf, cancellationToken).ConfigureAwait(false);
        }

        return nameOf.Parent is IArgumentOperation { Parameter: { } receiver } argument
            ? OnlyChecksOrThrows(receiver) || lookups.FindsByReflection(argument, nameOf)
            : TextAround(nameOf).Parent is IArgumentOperation { Parameter: { } receiverOfText } && IsConstructorOfLibraryException(receiverOfText);
    }

    /// <summary>The whole text that <paramref name="nameOf"/> is written into, such as <c>$"{nameof(count)} is negative."</c> or <c>nameof(count) + " is negative."</c>.</summary>
    static IOperation TextAround(IOperation nameOf)
    {
        var text = nameOf;
        while (IsPartOfText(text))
        {
            text = text.Parent!;
        }

        return text;
    }

    static bool IsPartOfText(IOperation operation) => operation switch
    {
        { Parent: IInterpolationOperation interpolation } => interpolation.Expression == operation,
        { Parent: IInterpolatedStringOperation { Type.SpecialType: SpecialType.System_String } } => true,
        { Parent: IBinaryOperation { OperatorKind: BinaryOperatorKind.Add, OperatorMethod: null, Type.SpecialType: SpecialType.System_String } } => true,
        _ => false,
    };

    static IAttributeOperation? AttributeAround(IOperation operation)
    {
        var current = operation;
        while (current is not (null or IAttributeOperation))
        {
            current = current.Parent;
        }

        return (IAttributeOperation?)current;
    }

    static bool IsReadByToolsOnly(IAttributeOperation attribute)
        => attribute.Operation.Type is INamedTypeSymbol type
            && (AttributesForToolsOnly.Contains(type.ToDisplayString()) || Verification.AttributeStrings.IsInActingNamespace(type));

    /// <summary>Whether a library declares the method that <paramref name="parameter"/> belongs to, and gives the string to an exception at most.</summary>
    static bool OnlyChecksOrThrows(IParameterSymbol parameter)
    {
        if (IsConstructorOfLibraryException(parameter))
        {
            return true;
        }

        if (!IsStringOfLibrary(parameter) || parameter.ContainingSymbol is not IMethodSymbol { ContainingType: { } type } method)
        {
            return false;
        }

        return ChecksByItsName(type, method)
            && (parameter.Name == "paramName" || TakesTextOfArgument(parameter) || type.ToDisplayString() == "System.Diagnostics.Debug");
    }

    /// <summary>
    /// The compiler knows nothing of what a library's method does, so its name has to say that it checks a value and throws, as <c>ThrowIfNull</c>, or a method of <c>Assert</c> or <c>Guard</c>.
    /// This holds for any library: none is known by its own rules.
    /// </summary>
    static bool ChecksByItsName(INamedTypeSymbol type, IMethodSymbol method)
        => method.Name.StartsWith("ThrowIf", StringComparison.Ordinal)
            || method.Name.StartsWith("Assert", StringComparison.Ordinal)
            || type.Name.StartsWith("Guard", StringComparison.Ordinal)
            || type.Name.EndsWith("Assert", StringComparison.Ordinal);

    static bool IsConstructorOfLibraryException(IParameterSymbol parameter)
        => IsStringOfLibrary(parameter) && parameter.ContainingSymbol is IMethodSymbol { MethodKind: MethodKind.Constructor, ContainingType: { } type } && IsException(type);

    static bool IsStringOfLibrary(IParameterSymbol parameter)
        => parameter.Type.SpecialType == SpecialType.System_String && !parameter.ContainingSymbol.Locations.Any(location => location.IsInSource);

    static bool TakesTextOfArgument(IParameterSymbol parameter)
        => parameter.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == CallerArgumentExpressionAttribute);

    static bool IsException(INamedTypeSymbol type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            if (current.ToDisplayString() == "System.Exception")
            {
                return true;
            }
        }

        return false;
    }
}

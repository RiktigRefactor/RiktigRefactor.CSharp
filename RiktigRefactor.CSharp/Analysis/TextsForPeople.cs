using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>The places where a library only shows a text to people, so that nothing looks up a name in it. A place is added here only after its documentation was read.</summary>
public static class TextsForPeople
{
    /// <summary>Attributes whose strings are text for people, or the name of an assembly.</summary>
    public static readonly HashSet<string> Attributes = new(StringComparer.Ordinal)
    {
        "System.ObsoleteAttribute",
        "System.ComponentModel.CategoryAttribute",
        "System.ComponentModel.DescriptionAttribute",
        "System.ComponentModel.DisplayNameAttribute",
        "System.Reflection.AssemblyCompanyAttribute",
        "System.Reflection.AssemblyDescriptionAttribute",
        "System.Reflection.AssemblyProductAttribute",
        "System.Reflection.AssemblyTitleAttribute",
        "System.Runtime.CompilerServices.InternalsVisibleToAttribute",
    };

    static readonly HashSet<string> Printing = new(StringComparer.Ordinal) { "Write", "WriteLine", "WriteAsync", "WriteLineAsync" };

    static readonly HashSet<string> Tracing = new(StringComparer.Ordinal)
    {
        "Write", "WriteLine", "WriteIf", "WriteLineIf", "Print", "Assert", "Fail", "TraceError", "TraceWarning", "TraceInformation",
    };

    static readonly HashSet<string> Logging = new(StringComparer.Ordinal) { "Log", "LogTrace", "LogDebug", "LogInformation", "LogWarning", "LogError", "LogCritical" };

    /// <summary>What an exception of a library calls the parameters whose texts it shows in its message.</summary>
    static readonly HashSet<string> PartsOfMessages = new(StringComparer.Ordinal) { "message", "paramName", "objectName" };

    /// <summary>Whether the text is written directly as an argument of a call or attribute that only shows it.</summary>
    public static bool Has(SemanticModel model, ExpressionSyntax text, CancellationToken cancellationToken)
    {
        SyntaxNode written = text;
        while (written.Parent is ParenthesizedExpressionSyntax)
        {
            written = written.Parent;
        }

        return written.Parent switch
        {
            ArgumentSyntax { Parent: ArgumentListSyntax { Parent: { } call } } argument => IsShownBy(model, call, argument, cancellationToken),
            AttributeArgumentSyntax { Parent.Parent: AttributeSyntax attribute } => LibraryMethod(model, attribute, cancellationToken) is { } constructor && Attributes.Contains(TypeOf(constructor)),
            _ => false,
        };
    }

    static bool IsShownBy(SemanticModel model, SyntaxNode call, ArgumentSyntax argument, CancellationToken cancellationToken)
    {
        if (LibraryMethod(model, call, cancellationToken) is not { } method)
        {
            return false;
        }

        if (method.MethodKind == MethodKind.Constructor)
        {
            return IsException(method.ContainingType)
                && model.GetOperation(argument, cancellationToken) is IArgumentOperation { Parameter.Name: var parameter }
                && PartsOfMessages.Contains(parameter);
        }

        return TypeOf(method) switch
        {
            "System.Console" => Printing.Contains(method.Name),
            "System.IO.TextWriter" => Printing.Contains(method.Name) && IsCalledOnConsole(model, call, cancellationToken),
            "System.Diagnostics.Debug" or "System.Diagnostics.Trace" => Tracing.Contains(method.Name),
            "Microsoft.Extensions.Logging.LoggerExtensions" => Logging.Contains(method.Name),
            _ => false,
        };
    }

    static IMethodSymbol? LibraryMethod(SemanticModel model, SyntaxNode call, CancellationToken cancellationToken)
        => model.GetSymbolInfo(call, cancellationToken).Symbol is IMethodSymbol method && !method.ContainingType.Locations.Any(location => location.IsInSource) ? method : null;

    static string TypeOf(IMethodSymbol method) => method.ContainingType.ToDisplayString();

    /// <summary>`Console.Out` or `Console.Error`; another writer can keep what it gets.</summary>
    static bool IsCalledOnConsole(SemanticModel model, SyntaxNode call, CancellationToken cancellationToken)
        => call is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Expression: var writer } }
            && model.GetSymbolInfo(writer, cancellationToken).Symbol is IPropertySymbol property
            && property.ContainingType.ToDisplayString() == "System.Console";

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

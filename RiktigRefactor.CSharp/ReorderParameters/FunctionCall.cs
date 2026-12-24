using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.ReorderParameters;

/// <summary>A call of the function: an invocation, an object creation, or <c>this(...)</c> or <c>base(...)</c>.</summary>
/// <param name="Operations">The arguments in the order they are evaluated, with those that the compiler fills in.</param>
public record FunctionCall(DocumentId Document, SemanticModel Model, SyntaxNode Node, IReadOnlyList<ArgumentSyntax> Arguments, ImmutableArray<IArgumentOperation> Operations)
{
    /// <summary>What passes <paramref name="argument"/>; for an element of a <c>params</c> collection, that is the collection.</summary>
    public IArgumentOperation? OperationOf(ArgumentSyntax argument)
        => Operations.FirstOrDefault(operation => IsFor(operation, argument))
            ?? Operations.FirstOrDefault(operation => operation.ArgumentKind is ArgumentKind.ParamArray or ArgumentKind.ParamCollection);

    public bool IsElement(ArgumentSyntax argument) => !Operations.Any(operation => IsFor(operation, argument));

    /// <summary>True if the operation passes the receiver of an extension method that is called like an instance method.</summary>
    public bool IsReceiver(IArgumentOperation operation)
        => operation.ArgumentKind == ArgumentKind.Explicit && !Arguments.Any(argument => IsFor(operation, argument));

    /// <summary>The syntax of the operation is not the argument when its value is in parentheses, or in <c>checked(...)</c>.</summary>
    static bool IsFor(IArgumentOperation operation, ArgumentSyntax argument)
        => operation.ArgumentKind == ArgumentKind.Explicit && argument.Span.Contains(operation.Syntax.Span);
}

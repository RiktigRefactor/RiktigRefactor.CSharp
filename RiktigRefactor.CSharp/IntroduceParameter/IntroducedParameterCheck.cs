using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReorderParameters;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.IntroduceParameter;

/// <summary>
/// Compares everything that the compiler chose, where the parameter stands for the expression, or for the local that it replaces, and the calls have one argument more.
/// </summary>
public class IntroducedParameterCheck(IntroducedExpression expression)
{
    const string Introduced = "introduced parameter";

    public async Task<RefusalReason?> FindProblemAsync(RewrittenSolution rewrite, CancellationToken cancellationToken)
    {
        var function = expression.Function;
        var location = SymbolIdentity.PreferredSourceLocation(rewrite.OldSolution, function)!;
        var document = SymbolIdentity.RegularDocumentId(rewrite.OldSolution, location.SourceTree)!;
        if (rewrite.MapOld(document, location.SourceSpan.Start) is not var (newDocument, newStart) || rewrite.FindDeclaration(IntroduceParameterRefactoring.Anchor) is not { } declared)
        {
            return new RefusalReason(RefusalCodes.InternalVerificationFailed, "The declaration of the function could not be found after the change.", null, "Please report this as a bug.");
        }

        var before = ReorderedFunction.Create(rewrite.OldSolution, function);
        var after = before with { Solution = rewrite.NewSolution, Id = SymbolIdentity.SourceId(function, newDocument, newStart) };
        bool IsNewParameter(ISymbol? symbol) => symbol is IParameterSymbol { Locations: [{ SourceTree: { } tree } place, ..] } && rewrite.NewSolution.GetDocumentId(tree) == declared.Document && place.SourceSpan.Start == declared.Start;

        return await DispatchVerifier.FindChangeAsync(rewrite.OldSolution, rewrite.NewSolution, rewrite.MapOld, cancellationToken).ConfigureAwait(false)
            ?? await OperationVerifier.FindChangeAsync(
                rewrite.OldSolution,
                rewrite.NewSolution,
                rewrite.MapOld,
                new OperationDescriber(rewrite.OldSolution, rewrite.MapOld, operation => IsReplaced(operation) ? Introduced : DescribeArgument(operation, before, ordinal => ordinal), compareStrings: false, compareOtherConstants: false),
                new OperationDescriber(rewrite.NewSolution, (id, start) => (id, start), operation => IsUse(operation, IsNewParameter) ? Introduced : DescribeArgument(operation, after, OldOrdinal), compareStrings: false, compareOtherConstants: false),
                root => OperationDescriber.Flatten(root, parent => IsReplaced(parent) ? [] : parent.ChildOperations.Where(child => !IsReplacedDeclaration(child))),
                root => OperationDescriber.Flatten(root, parent => IsUse(parent, IsNewParameter) ? [] : parent.ChildOperations.Where(child => !(child is IArgumentOperation argument && IsNewParameter(argument.Parameter?.OriginalDefinition)))),
                cancellationToken).ConfigureAwait(false)
            ?? await GeneratedFiles.FindEditedAsync(rewrite.OldSolution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false)
            ?? await CompileErrors.FindNewOnEmitAsync(rewrite.OldSolution, rewrite.NewSolution, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The expression, with the conversion of a number to the type of the parameter, or a use of the local that the parameter replaces.</summary>
    bool IsReplaced(IOperation operation)
        => expression.ReplacedLocal is { } local
            ? operation is ILocalReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Local, local)
            : IsSelected(operation) || (operation is IConversionOperation { IsImplicit: true } conversion && IsSelected(conversion.Operand) && SymbolEqualityComparer.Default.Equals(conversion.Type, expression.Type));

    bool IsSelected(IOperation operation)
    {
        var syntax = operation.Syntax;
        while (syntax is ParenthesizedExpressionSyntax parenthesized && syntax != expression.Selected)
        {
            syntax = parenthesized.Expression;
        }

        // An argument is as long as its value.
        return syntax is ExpressionSyntax
            && syntax.SyntaxTree == expression.Selected.SyntaxTree
            && expression.Selected.Span.Contains(syntax.Span)
            && (operation is not IConversionOperation { IsImplicit: true } || SymbolEqualityComparer.Default.Equals(operation.Type, expression.Type));
    }

    bool IsReplacedDeclaration(IOperation operation)
        => operation is IVariableDeclarationGroupOperation && expression.ReplacedDeclaration is { } declaration && operation.Syntax == declaration;

    static bool IsUse(IOperation operation, Func<ISymbol?, bool> isNewParameter)
        => operation is IParameterReferenceOperation reference && isNewParameter(reference.Parameter.OriginalDefinition);

    int OldOrdinal(int ordinal) => ordinal > expression.Ordinal ? ordinal - 1 : ordinal;

    static string? DescribeArgument(IOperation operation, ReorderedFunction function, Func<int, int> oldOrdinalOf)
        => operation is IArgumentOperation argument && FunctionReferences.CallOf(operation.Parent) is var (called, _) && function.Is(called)
            ? $"argument {oldOrdinalOf(ArgumentPlan.ParameterIndexOf(argument))} {argument.ArgumentKind} {argument.Parameter!.RefKind}"
            : null;
}

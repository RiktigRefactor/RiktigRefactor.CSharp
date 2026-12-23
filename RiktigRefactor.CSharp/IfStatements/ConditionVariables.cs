using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.IfStatements;

/// <summary>
/// Checks the variables that a condition declares, such as <c>out var x</c> and <c>is T x</c>, when the condition moves between a block and a block inside it.
/// Such a variable is in scope in the whole block that contains the <c>if</c>, so moving the condition changes where its name means the variable, and when a jump back makes a new one.
/// </summary>
public static class ConditionVariables
{
    /// <param name="conditions">The expressions that move.</param>
    /// <param name="ifThatKeepsThem">The statement whose code can use the variables before and after the change.</param>
    /// <param name="outermostIf">The statement that the block, whose scope the variables join or leave, contains.</param>
    public static RefusalReason? FindProblem(SemanticModel model, IEnumerable<ExpressionSyntax> conditions, IfStatementSyntax ifThatKeepsThem, IfStatementSyntax outermostIf, CancellationToken cancellationToken)
        => conditions
            .SelectMany(condition => condition.DescendantNodesAndSelf(node => node is not AnonymousFunctionExpressionSyntax).OfType<SingleVariableDesignationSyntax>())
            .Select(designation => model.GetDeclaredSymbol(designation, cancellationToken))
            .OfType<ILocalSymbol>()
            .Select(variable => FindProblem(model, variable, ifThatKeepsThem, outermostIf, cancellationToken))
            .FirstOrDefault(problem => problem is not null);

    static RefusalReason? FindProblem(SemanticModel model, ILocalSymbol variable, IfStatementSyntax ifThatKeepsThem, IfStatementSyntax outermostIf, CancellationToken cancellationToken)
    {
        foreach (var scope in ScopeAround(outermostIf))
        {
            var mention = scope.DescendantTokens().FirstOrDefault(token => token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText == variable.Name && !ifThatKeepsThem.Span.Contains(token.Span));
            if (mention != default)
            {
                return CursorContext.RefuseAt(mention.GetLocation(), RefusalCodes.VariableScope, $"The scope of `{variable.Name}`, which the condition declares, would change, and its name is also used here.");
            }

            if (TriviaInside.LeftOutCodeMentions(scope, variable.Name))
            {
                return CursorContext.RefuseAt(variable.Locations[0], RefusalCodes.PreprocessorRegion, $"The scope of `{variable.Name}`, which the condition declares, would change, and code that this configuration leaves out mentions its name.");
            }
        }

        return ifThatKeepsThem.DescendantNodes().OfType<IdentifierNameSyntax>()
            .Where(name => name.Identifier.ValueText == variable.Name && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, variable))
            .Select(name => FindProblem(model, name, ifThatKeepsThem, cancellationToken))
            .FirstOrDefault(problem => problem is not null);
    }

    static RefusalReason? FindProblem(SemanticModel model, IdentifierNameSyntax use, IfStatementSyntax ifStatement, CancellationToken cancellationToken)
    {
        if (use.Ancestors().TakeWhile(ancestor => ancestor != ifStatement).Any(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or QueryExpressionSyntax))
        {
            return CursorContext.RefuseAt(use, RefusalCodes.CapturedVariable, $"A lambda, local function or query captures `{use}`, which the condition declares, and a jump back to before the `if` would give it another variable.");
        }

        return IsAliased(model, use, cancellationToken)
            ? CursorContext.RefuseAt(use, RefusalCodes.RefOrPointerAcrossBoundary, $"A reference or a pointer may refer to `{use}`, which the condition declares, and whose scope would change.")
            : null;
    }

    static bool IsAliased(SemanticModel model, ExpressionSyntax use, CancellationToken cancellationToken)
    {
        var variable = use;
        while (variable.Parent is MemberAccessExpressionSyntax or ElementAccessExpressionSyntax or ParenthesizedExpressionSyntax or PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression })
        {
            if (model.GetSymbolInfo(variable.Parent, cancellationToken).Symbol is { } member && member.GetAttributes().Any(attribute => attribute.AttributeClass?.Name == "UnscopedRefAttribute"))
            {
                return true;
            }

            variable = (ExpressionSyntax)variable.Parent;
        }

        return variable.Parent is RefExpressionSyntax or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.AddressOfExpression }
            || (model.GetOperation(variable.Parent!, cancellationToken) is IArgumentOperation { Parameter.RefKind: not RefKind.None } argument && ReferencesPassed.MayOutliveCall(argument));
    }

    /// <summary>The code in which a variable that the condition of <paramref name="ifStatement"/> declares is in scope.</summary>
    static IEnumerable<SyntaxNode> ScopeAround(StatementSyntax ifStatement) => ifStatement.Parent switch
    {
        BlockSyntax block => [block],
        SwitchSectionSyntax section => [section.Parent!],
        LabeledStatementSyntax labeled => ScopeAround(labeled),
        GlobalStatementSyntax global => global.Parent!.ChildNodes().OfType<GlobalStatementSyntax>(),
        _ => [ifStatement],
    };
}

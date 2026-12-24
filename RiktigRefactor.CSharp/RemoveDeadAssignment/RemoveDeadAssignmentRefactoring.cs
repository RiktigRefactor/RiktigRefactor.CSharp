using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.RemoveDeadAssignment;

/// <summary>
/// Remove Dead Assignment: deletes an assignment statement <c>name = value;</c>, or a declaration with an initializer, of a local variable that is never read,
/// when evaluating the value does nothing and can't fail.
/// </summary>
public static class RemoveDeadAssignmentRefactoring
{
    public static Task<RefactoringResult> RemoveAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Remove Dead Assignment", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => RemoveInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> RemoveInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));
        RefactoringResult Refuse(string code, string message) => RefactoringResult.Refuse(code, message, location);

        var symbol = await SymbolFinder.FindSymbolAtPositionAsync(document, position, cancellationToken).ConfigureAwait(false);
        if (symbol is not ILocalSymbol { IsConst: false, IsRef: false, IsFixed: false } local || local.DeclaringSyntaxReferences.Length != 1)
        {
            return Refuse(RefusalCodes.NoSymbol, "The cursor is not on a local variable.");
        }

        var statement = FindStatement(root, position, local, model, cancellationToken);
        if (statement is null)
        {
            return Refuse(RefusalCodes.NoSymbol, "The cursor is not on the target of an assignment statement `name = value;`, or on a variable declared with an initializer.");
        }

        var (assignedValue, scope, isDeclaration) = statement.Value;
        var allStatement = isDeclaration ? (StatementSyntax)assignedValue.Ancestors().OfType<LocalDeclarationStatementSyntax>().First() : assignedValue.Ancestors().OfType<ExpressionStatementSyntax>().First();
        var uses = scope.DescendantNodes().OfType<IdentifierNameSyntax>().Where(name => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, local)).ToList();
        foreach (var use in uses)
        {
            if (!IsPlainAssignmentTarget(use))
            {
                return Refuse(RefusalCodes.VariableIsRead, "The variable is read, passed by reference, or changed in another way.");
            }
        }

        if (isDeclaration && uses.Count > 0)
        {
            return Refuse(RefusalCodes.VariableIsRead, "The variable is assigned elsewhere, so only its assignments can be removed, not its declaration.");
        }

        if (!IsEffectFree(model, assignedValue, cancellationToken))
        {
            return Refuse(RefusalCodes.ValueHasEffect, "Evaluating the value, or converting it to the variable's type, might do something, or fail.");
        }

        if (allStatement.Parent is not BlockSyntax || StatementDeletion.LinesOf(text, allStatement) is not { } deletion)
        {
            return Refuse(RefusalCodes.UnsupportedLayout, "The statement shares its line with other code or has a directive, or is not directly in a block.");
        }

        if (LostCaptures.FindDelegate(model, allStatement.Ancestors().OfType<MemberDeclarationSyntax>().First(), [allStatement], null, cancellationToken) is not null)
        {
            return Refuse(RefusalCodes.MethodIdentityObservable, "The function around the statement captures something only for it, and without that, its delegates made at different times could be equal.");
        }

        var tree = root.SyntaxTree;
        var removed = allStatement.Span;
        return await RewriteAndVerify.RunAsync(solution, [SourceEdit.Delete(documentId, deletion)], (name, _) => name.SyntaxTree == tree && removed.Contains(name.Identifier.Span), new Dictionary<string, string>(), allowCallerInfoChanges, cancellationToken).ConfigureAwait(false);
    }

    static (ExpressionSyntax Value, BlockSyntax Scope, bool IsDeclaration)? FindStatement(SyntaxNode root, int position, ILocalSymbol local, SemanticModel model, CancellationToken cancellationToken)
    {
        var token = root.FindToken(position);
        if (token.Parent is VariableDeclaratorSyntax { Initializer: { } initializer, Parent: VariableDeclarationSyntax { Variables.Count: 1, Parent: LocalDeclarationStatementSyntax { Parent: BlockSyntax declarationScope, Modifiers.Count: 0, UsingKeyword.RawKind: 0 } } } declarator
            && SymbolEqualityComparer.Default.Equals(model.GetDeclaredSymbol(declarator, cancellationToken), local))
        {
            return (initializer.Value, declarationScope, true);
        }

        if (token.Parent is IdentifierNameSyntax name
            && name.Parent is AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.SimpleAssignmentExpression, Parent: ExpressionStatementSyntax } assignment
            && assignment.Left == name
            && local.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken).Ancestors().OfType<BlockSyntax>().FirstOrDefault() is { } scope)
        {
            return (assignment.Right, scope, false);
        }

        return null;
    }

    static bool IsPlainAssignmentTarget(IdentifierNameSyntax use)
        => use.Parent is AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.SimpleAssignmentExpression, Parent: ExpressionStatementSyntax } assignment && assignment.Left == use;

    static bool IsEffectFree(SemanticModel model, ExpressionSyntax value, CancellationToken cancellationToken)
        => IsReadWithoutEffect(model, value, cancellationToken) && IsConvertedWithoutEffect(model, value, cancellationToken);

    /// <summary>The elements of a tuple literal are converted one by one, so each is checked by itself.</summary>
    static bool IsConvertedWithoutEffect(SemanticModel model, ExpressionSyntax value, CancellationToken cancellationToken)
    {
        var conversion = model.GetConversion(value, cancellationToken);
        return conversion.IsTupleLiteralConversion || ImplicitConversions.HasNoEffect(conversion, model.GetTypeInfo(value, cancellationToken).ConvertedType);
    }

    static bool IsReadWithoutEffect(SemanticModel model, ExpressionSyntax value, CancellationToken cancellationToken)
        => value switch
        {
            LiteralExpressionSyntax or ThisExpressionSyntax or TypeOfExpressionSyntax or DefaultExpressionSyntax => true,
            PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.UnaryMinusExpression or (int)SyntaxKind.UnaryPlusExpression, Operand: LiteralExpressionSyntax } => true,
            ParenthesizedExpressionSyntax parenthesized => IsEffectFree(model, parenthesized.Expression, cancellationToken),
            TupleExpressionSyntax tuple => tuple.Arguments.All(argument => IsEffectFree(model, argument.Expression, cancellationToken)),
            IdentifierNameSyntax or MemberAccessExpressionSyntax => model.GetSymbolInfo(value, cancellationToken).Symbol is IFieldSymbol { IsConst: true } or ILocalSymbol { IsRef: false } or IParameterSymbol { RefKind: RefKind.None },
            _ => false,
        };
}

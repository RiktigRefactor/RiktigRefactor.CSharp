using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Re-binds the document after extraction and checks that every name binds as before:
/// variables from outside bind to the function's parameters or locals, type parameters that the function declares again to those, and everything else to the same declaration.
/// For an expression, also checks that its type, conversion, and every enclosing expression's type and symbol are unchanged.
/// </summary>
public class ExtractedNameVerifier
{
    static readonly SymbolDisplayFormat SignatureFormat = SymbolDisplayFormat.FullyQualifiedFormat
        .WithMemberOptions(SymbolDisplayMemberOptions.IncludeContainingType | SymbolDisplayMemberOptions.IncludeParameters | SymbolDisplayMemberOptions.IncludeType | SymbolDisplayMemberOptions.IncludeRef)
        .WithParameterOptions(SymbolDisplayParameterOptions.IncludeType | SymbolDisplayParameterOptions.IncludeParamsRefOut);

    readonly Solution _oldSolution;
    readonly Solution _newSolution;
    readonly SemanticModel _oldModel;
    readonly SemanticModel _newModel;
    readonly ExtractionPlan _plan;
    readonly ExtractedText _text;
    readonly HashSet<ISymbol> _variablesFromOutside;
    readonly HashSet<ISymbol> _variablesDeclaredInSelectionAndUsedAfter;

    ExtractedNameVerifier(Solution oldSolution, Solution newSolution, SemanticModel oldModel, SemanticModel newModel, ExtractionPlan plan, ExtractedText text)
    {
        this._oldSolution = oldSolution;
        this._newSolution = newSolution;
        this._oldModel = oldModel;
        this._newModel = newModel;
        this._plan = plan;
        this._text = text;
        this._variablesFromOutside = plan.VariablesFromOutside.ToHashSet(SymbolEqualityComparer.Default);
        this._variablesDeclaredInSelectionAndUsedAfter = plan.VariablesDeclaredInSelectionAndReturned.ToHashSet(SymbolEqualityComparer.Default);
    }

    public static async Task<string?> FindProblemAsync(
        Document oldDocument,
        Document newDocument,
        ExtractionPlan plan,
        ExtractedText text,
        CancellationToken cancellationToken)
    {
        var oldModel = await oldDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var newModel = await newDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        var verifier = new ExtractedNameVerifier(oldDocument.Project.Solution, newDocument.Project.Solution, oldModel!, newModel!, plan, text);
        return verifier.FindNameProblem(cancellationToken) ?? verifier.FindExpressionProblem(cancellationToken);
    }

    string? FindNameProblem(CancellationToken cancellationToken)
    {
        var oldRoot = this._oldModel.SyntaxTree.GetRoot(cancellationToken);
        var newRoot = this._newModel.SyntaxTree.GetRoot(cancellationToken);
        foreach (var oldName in oldRoot.DescendantNodes(descendIntoTrivia: true).OfType<SimpleNameSyntax>())
        {
            var newToken = newRoot.FindToken(this._text.MapOffset(oldName.Identifier.SpanStart), findInsideTrivia: true);
            if (newToken.Parent is not SimpleNameSyntax newName || newName.Identifier.ValueText != oldName.Identifier.ValueText)
            {
                return $"`{oldName}` at {oldName.SpanStart} could not be found after the change.";
            }

            var oldSymbols = BoundSymbols(this._oldModel, oldName, cancellationToken);
            var newSymbols = BoundSymbols(this._newModel, newName, cancellationToken);
            var isInsideSelection = this._plan.Selection.Span.Contains(oldName.Span);
            var matches = oldSymbols.Count == newSymbols.Count && oldSymbols.Zip(newSymbols).All(pair => Matches(pair.First, pair.Second, isInsideSelection));
            if (!matches)
            {
                return $"`{oldName}` at {oldName.SpanStart} would bind to a different declaration.";
            }
        }

        return null;
    }

    bool Matches(ISymbol oldSymbol, ISymbol newSymbol, bool isInsideSelection)
    {
        if (isInsideSelection && this._variablesFromOutside.Contains(oldSymbol))
        {
            return IsVariableDeclaredIn(newSymbol, oldSymbol.Name, this._text.DeclarationsSpan);
        }

        if (isInsideSelection && IsRepeatedInFunction(oldSymbol))
        {
            return newSymbol.Kind == oldSymbol.Kind
                && newSymbol.Name == oldSymbol.Name
                && newSymbol.Locations.Any(location => location.SourceTree == this._newModel.SyntaxTree && this._text.DeclarationsSpan.Contains(location.SourceSpan));
        }

        if (!isInsideSelection && this._variablesDeclaredInSelectionAndUsedAfter.Contains(oldSymbol))
        {
            return IsVariableDeclaredIn(newSymbol, oldSymbol.Name, this._text.CallSiteDeclarationsSpan);
        }

        if (oldSymbol.ToDisplayString(SignatureFormat) != newSymbol.ToDisplayString(SignatureFormat) || oldSymbol.Kind != newSymbol.Kind)
        {
            return false;
        }

        // A tuple type and its elements are declared wherever the tuple is written, as a literal or as a type, so their types and names, compared above, are all they are.
        if (oldSymbol is IFieldSymbol { ContainingType.IsTupleType: true } or INamedTypeSymbol { IsTupleType: true })
        {
            return true;
        }

        var oldLocation = oldSymbol.Locations.FirstOrDefault(location => location.SourceTree == this._oldModel.SyntaxTree);
        if (oldLocation is not null)
        {
            var expected = this._text.MapOffset(oldLocation.SourceSpan.Start);
            return newSymbol.Locations.Any(location => location.SourceTree == this._newModel.SyntaxTree && location.SourceSpan.Start == expected);
        }

        return SymbolIdentity.Describe(this._oldSolution, oldSymbol) == SymbolIdentity.Describe(this._newSolution, newSymbol);
    }

    bool IsRepeatedInFunction(ISymbol oldSymbol)
        => oldSymbol.Locations.Any(location => location.SourceTree == this._oldModel.SyntaxTree && this._text.DeclarationsRepeatedInFunction.ContainsKey(location.SourceSpan.Start));

    bool IsVariableDeclaredIn(ISymbol symbol, string name, Microsoft.CodeAnalysis.Text.TextSpan span)
        => symbol is IParameterSymbol or ILocalSymbol
            && symbol.Name == name
            && symbol.Locations.Any(location => location.SourceTree == this._newModel.SyntaxTree && span.Contains(location.SourceSpan));

    string? FindExpressionProblem(CancellationToken cancellationToken)
    {
        if (this._plan.Selection.Expression is not { } oldExpression)
        {
            return null;
        }

        var newRoot = this._newModel.SyntaxTree.GetRoot(cancellationToken);
        var newSpan = this._text.CallSpan;
        var newExpression = newRoot.FindNode(newSpan, getInnermostNodeForTie: true)
            .AncestorsAndSelf()
            .OfType<InvocationExpressionSyntax>()
            .FirstOrDefault(node => node.Span == newSpan);
        if (newExpression is null)
        {
            return "The call could not be found after the change.";
        }

        SyntaxNode oldNode = oldExpression;
        SyntaxNode newNode = newExpression;
        var isSelectedNode = true;
        while (true)
        {
            var includeSymbol = !isSelectedNode && !MirrorsItsOperand(oldNode);
            if (Describe(this._oldModel, oldNode, includeSymbol, cancellationToken) != Describe(this._newModel, newNode, includeSymbol, cancellationToken))
            {
                return $"`{oldNode}` would have a different type, conversion, or symbol.";
            }

            if (oldNode.Parent is null || newNode.Parent is null || oldNode is StatementSyntax or MemberDeclarationSyntax)
            {
                return null;
            }

            oldNode = oldNode.Parent;
            newNode = newNode.Parent;
            isSelectedNode = false;
            if (oldNode.RawKind != newNode.RawKind)
            {
                return $"`{oldNode}` would have a different shape.";
            }
        }
    }

    /// <summary>Roslyn reports the symbol of the expression inside parentheses or <c>checked(...)</c> as theirs, and that expression is the selection, now a call.</summary>
    static bool MirrorsItsOperand(SyntaxNode node) => node is ParenthesizedExpressionSyntax or CheckedExpressionSyntax;

    /// <param name="includeSymbol">False for the selected expression itself, which becomes a call.</param>
    static string Describe(SemanticModel model, SyntaxNode node, bool includeSymbol, CancellationToken cancellationToken)
    {
        var typeInfo = model.GetTypeInfo(node, cancellationToken);
        var symbol = model.GetSymbolInfo(node, cancellationToken).Symbol;
        var conversion = node is ExpressionSyntax expression ? model.GetConversion(expression, cancellationToken) : default;
        var conversionText = $"{conversion.Exists}/{conversion.IsIdentity}/{conversion.IsImplicit}/{conversion.IsNumeric}/{conversion.IsReference}/{conversion.IsBoxing}/{conversion.IsNullable}/{conversion.IsUserDefined}/{conversion.MethodSymbol?.ToDisplayString(SignatureFormat)}";
        var symbolText = includeSymbol ? symbol?.ToDisplayString(SignatureFormat) : null;
        return $"{typeInfo.Type?.ToDisplayString(SignatureFormat)}|{typeInfo.ConvertedType?.ToDisplayString(SignatureFormat)}|{conversionText}|{symbolText}";
    }

    static List<ISymbol> BoundSymbols(SemanticModel model, SimpleNameSyntax name, CancellationToken cancellationToken)
    {
        if (name is IdentifierNameSyntax identifier && model.GetAliasInfo(identifier, cancellationToken) is { } alias)
        {
            return [alias];
        }

        var info = model.GetSymbolInfo(name, cancellationToken);
        if (info.Symbol is { } symbol)
        {
            return [symbol];
        }

        return [.. info.CandidateSymbols];
    }
}

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReturnFromEachBranch;

/// <summary>
/// Return from Each Branch: when every branch of an <c>if</c>/<c>else if</c>/<c>else</c> chain ends by assigning one local variable, and the statement right after the chain is <c>return variable;</c>,
/// each assignment becomes <c>return value;</c> and the <c>return variable;</c> is deleted.
/// </summary>
public static class ReturnFromEachBranchRefactoring
{
    public static Task<RefactoringResult> ReturnAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => EveryProject.RefactorAsync(
            solution,
            documentId,
            (oneProject, copy) => ReturnInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
            cancellationToken);

    static async Task<RefactoringResult> ReturnInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));

        RefactoringResult Refuse(string code, string message) => RefactoringResult.Refuse(code, message, location);
        var shape = FindShape(root, position);
        if (shape is null)
        {
            return Refuse(RefusalCodes.NoSymbol, "The cursor is not on the variable of a `return` right after an `if`, or on the target of an assignment ending one of its branches.");
        }

        var (ifChain, returned, variable) = (shape.IfChain, shape.Return, (IdentifierNameSyntax)shape.Return.Expression!);
        var symbol = model.GetSymbolInfo(variable, cancellationToken).Symbol;
        if (symbol is not (ILocalSymbol { IsRef: false } or IParameterSymbol { RefKind: RefKind.None }))
        {
            return Refuse(RefusalCodes.NotLocalVariable, "The returned name is not a local variable or an ordinary parameter.");
        }

        var assignments = FindBranchAssignments(ifChain, model, symbol, cancellationToken);
        if (assignments is null)
        {
            return Refuse(RefusalCodes.BranchesDoNotAssign, "Every branch, and an `else` branch, must end with a plain assignment of the variable, and the `else` must not hold another `if`.");
        }

        var function = ifChain.Ancestors().FirstOrDefault(node => node is BaseMethodDeclarationSyntax or LocalFunctionStatementSyntax or AccessorDeclarationSyntax or AnonymousFunctionExpressionSyntax);
        if (FindObservableProblem(model, ifChain, function, symbol, cancellationToken) is { } problem)
        {
            return Refuse(problem.Code, problem.Message);
        }

        if (TriviaInside.LeftOutCodeMentions(function!, symbol.Name))
        {
            return Refuse(RefusalCodes.PreprocessorRegion, $"Code of the function that this configuration leaves out mentions `{symbol.Name}`, and could observe it after the return in another.");
        }

        if (OtherConfigurations.FindDifference(root, [ifChain, .. assignments.Select(assignment => assignment.Statement)], DescribeEnd, cancellationToken) is { } difference)
        {
            return RefactoringResult.Refuse(difference);
        }

        if (HasComment(returned.GetLeadingTrivia()) || HasComment(returned.GetTrailingTrivia()))
        {
            return Refuse(RefusalCodes.CommentWouldBeLost, "The `return` statement has a comment that would be deleted.");
        }

        var line = text.Lines.GetLineFromPosition(returned.SpanStart);
        if (text.ToString(TextSpan.FromBounds(line.Start, returned.SpanStart)).Trim().Length > 0 || (returned.Span.End < line.End && text.ToString(TextSpan.FromBounds(returned.Span.End, line.End)).Trim().Length > 0))
        {
            return Refuse(RefusalCodes.InvalidSelection, "The `return` statement shares its line with other code.");
        }

        var edits = new List<SourceEdit> { SourceEdit.Delete(documentId, TextSpan.FromBounds(line.Start, line.EndIncludingLineBreak)) };
        edits.AddRange(assignments.Select(assignment => SourceEdit.Replace(documentId, TextSpan.FromBounds(assignment.Statement.SpanStart, assignment.Value.SpanStart), new LiteralPiece("return "))));
        var disappearing = assignments.Select(assignment => assignment.Target.Identifier.Span).Append(variable.Identifier.Span).ToHashSet();
        return await RewriteAndVerify.RunAsync(solution, edits, (name, _) => disappearing.Contains(name.Identifier.Span), new Dictionary<string, string>(), allowCallerInfoChanges, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The branches of an `if`, and what comes after the statement.</summary>
    static string DescribeEnd(StatementSyntax statement)
    {
        var branches = statement is IfStatementSyntax ifStatement ? IfChain.StartingAt(ifStatement).Branches.Select(branch => branch.SpanStart) : [];
        return $"{string.Join(' ', branches)} then {(statement.Parent as BlockSyntax)?.Statements.SkipWhile(other => other != statement).ElementAtOrDefault(1)?.SpanStart}";
    }

    static bool HasComment(SyntaxTriviaList trivia)
        => trivia.Any(item => item.IsKind(SyntaxKind.SingleLineCommentTrivia) || item.IsKind(SyntaxKind.MultiLineCommentTrivia) || item.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) || item.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia) || item.IsDirective);

    static Shape? FindShape(SyntaxNode root, int position)
    {
        var token = root.FindToken(position);
        if (token.Parent is not IdentifierNameSyntax name)
        {
            return null;
        }

        var returned = name.Parent as ReturnStatementSyntax;
        if (returned is null && name.Parent is AssignmentExpressionSyntax { Parent: ExpressionStatementSyntax statement } assignment && assignment.Left == name)
        {
            returned = AfterIfChainEndedBy(statement);
        }

        if (returned is not { Expression: IdentifierNameSyntax } || returned.Parent is not BlockSyntax block)
        {
            return null;
        }

        var index = block.Statements.IndexOf(returned);
        return index > 0 && block.Statements[index - 1] is IfStatementSyntax ifChain ? new Shape(ifChain, returned) : null;
    }

    static ReturnStatementSyntax? AfterIfChainEndedBy(StatementSyntax statement)
    {
        SyntaxNode current = statement;
        while (current.Parent is BlockSyntax { Parent: IfStatementSyntax or ElseClauseSyntax } or IfStatementSyntax or ElseClauseSyntax)
        {
            current = current.Parent;
        }

        if (current is not IfStatementSyntax top || top.Parent is not BlockSyntax block)
        {
            return null;
        }

        var index = block.Statements.IndexOf(top);
        return index + 1 < block.Statements.Count ? block.Statements[index + 1] as ReturnStatementSyntax : null;
    }

    static List<BranchAssignment>? FindBranchAssignments(IfStatementSyntax ifChain, SemanticModel model, ISymbol variable, CancellationToken cancellationToken)
    {
        var assignments = new List<BranchAssignment>();
        var current = ifChain;
        while (true)
        {
            if (LastAssignment(current.Statement, model, variable, cancellationToken) is not { } thenAssignment)
            {
                return null;
            }

            assignments.Add(thenAssignment);
            switch (current.Else?.Statement)
            {
                case null:
                    return null;
                case IfStatementSyntax elseIf:
                    current = elseIf;
                    continue;
                case var other:
                    if (LastAssignment(other, model, variable, cancellationToken) is not { } elseAssignment)
                    {
                        return null;
                    }

                    assignments.Add(elseAssignment);
                    return assignments;
            }
        }
    }

    static BranchAssignment? LastAssignment(StatementSyntax branch, SemanticModel model, ISymbol variable, CancellationToken cancellationToken)
    {
        var last = branch is BlockSyntax block ? block.Statements.LastOrDefault() : branch;
        if (last is not ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.SimpleAssignmentExpression, Left: IdentifierNameSyntax target } assignment } statement
            || !SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(target, cancellationToken).Symbol, variable))
        {
            return null;
        }

        var value = assignment.Right;
        if (HasComment(target.GetTrailingTrivia()) || HasComment(assignment.OperatorToken.LeadingTrivia) || HasComment(assignment.OperatorToken.TrailingTrivia) || HasComment(value.GetLeadingTrivia()))
        {
            return null;
        }

        var converted = model.GetTypeInfo(value, cancellationToken).ConvertedType;
        return SymbolEqualityComparer.Default.Equals(converted, TypeOf(variable)) ? new BranchAssignment(statement, target, value) : null;
    }

    static ITypeSymbol TypeOf(ISymbol variable) => variable is ILocalSymbol local ? local.Type : ((IParameterSymbol)variable).Type;

    static ITypeSymbol? ReturnTypeUnlessAsyncOrByRef(IMethodSymbol? method)
        => method is null or { IsAsync: true } or { ReturnsByRef: true } or { ReturnsByRefReadonly: true } ? null : method.ReturnType;

    static (string Code, string Message)? FindObservableProblem(SemanticModel model, IfStatementSyntax ifChain, SyntaxNode? function, ISymbol variable, CancellationToken cancellationToken)
    {
        if (function is null or AnonymousFunctionExpressionSyntax)
        {
            return (RefusalCodes.NotLocalVariable, "The `if` is not in a method, constructor, accessor or local function.");
        }

        var returnType = function switch
        {
            MethodDeclarationSyntax method => ReturnTypeUnlessAsyncOrByRef(model.GetDeclaredSymbol(method, cancellationToken)),
            LocalFunctionStatementSyntax local => ReturnTypeUnlessAsyncOrByRef(model.GetDeclaredSymbol(local, cancellationToken)),
            _ => null,
        };
        if (returnType is null || !SymbolEqualityComparer.Default.Equals(returnType, TypeOf(variable)))
        {
            return (RefusalCodes.ReturnConversionDiffers, "The function's return type is not the variable's type, or it is async or returns by reference, so `return value` could convert differently.");
        }

        var variableDeclaredIn = variable.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken);
        if (variableDeclaredIn is not null && !variableDeclaredIn.Ancestors().Contains(function))
        {
            return (RefusalCodes.NotLocalVariable, "The variable belongs to an enclosing function.");
        }

        foreach (var node in function.DescendantNodes())
        {
            if (node is IdentifierNameSyntax identifier && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(identifier, cancellationToken).Symbol, variable) && IsCapturedOrAliased(identifier, function))
            {
                return (RefusalCodes.CapturedVariable, "A lambda or local function uses the variable, or it is passed by reference, so something could observe it after the return.");
            }
        }

        if (ifChain.Ancestors().TakeWhile(ancestor => ancestor != function).Any(ancestor => ancestor is UsingStatementSyntax or FixedStatementSyntax or TryStatementSyntax { Finally: not null }))
        {
            return (RefusalCodes.ObservableAfterReturn, "The `if` is inside a `try` with a `finally`, a `using` statement or a `fixed` statement, which run after the value is computed.");
        }

        if (ifChain.Ancestors().TakeWhile(ancestor => ancestor != function).OfType<BlockSyntax>().Any(block => UsingDeclarations.FindDirectlyIn(block) is not null))
        {
            return (RefusalCodes.ObservableAfterReturn, "A `using` declaration disposes after the value is computed.");
        }

        return null;
    }

    static bool IsCapturedOrAliased(IdentifierNameSyntax identifier, SyntaxNode function)
        => NestedFunctions.IsInsideOne(identifier, function)
            || ReferencesPassed.WithParenthesesAround(identifier).Parent is ArgumentSyntax { RefKindKeyword.RawKind: not (int)SyntaxKind.None }
            || ReferencesPassed.IsReferenceTaken(identifier);

    record Shape(IfStatementSyntax IfChain, ReturnStatementSyntax Return);

    record BranchAssignment(ExpressionStatementSyntax Statement, IdentifierNameSyntax Target, ExpressionSyntax Value);
}

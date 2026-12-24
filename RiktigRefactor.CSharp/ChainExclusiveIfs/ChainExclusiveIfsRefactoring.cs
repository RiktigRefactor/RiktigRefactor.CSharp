using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.ChainExclusiveIfs;

/// <summary>
/// Chain Exclusive Ifs: turns an <c>if</c> and the <c>if</c> right after it into one <c>if</c>/<c>else if</c> chain,
/// when both compare the same variable with different constants, and nothing can change the variable in between.
/// </summary>
public static class ChainExclusiveIfsRefactoring
{
    /// <param name="allowCallerInfoChanges">Allows nothing, because no call in the code changes its text or its place; every cursor command takes it.</param>
    public static Task<RefactoringResult> ChainAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Chain Exclusive Ifs", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => ChainInOneProjectAsync(oneProject, copy, position, allowCallerInfoChanges, cancellationToken),
                cancellationToken);

    static async Task<RefactoringResult> ChainInOneProjectAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var context = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        if (context.FindIf() is not { } first || IfChain.IsElseIf(first))
        {
            return RefactoringResult.Refuse(context.RefuseAtCursor(RefusalCodes.NoSymbol, "The cursor is not on the first `if` of a statement."));
        }

        if (StatementList.Around(first) is not { } list || list.Next(first) is not IfStatementSyntax second)
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(first, RefusalCodes.UnsupportedIf, "The next statement of the same block is not an `if`."));
        }

        var problem = await context.FindUnsupportedWorkspaceAsync(cancellationToken).ConfigureAwait(false)
            ?? FindShapeProblem(context, IfChain.StartingAt(first), IfChain.StartingAt(second), cancellationToken)
            ?? await FindConditionProblemAsync(context, first, second, cancellationToken).ConfigureAwait(false);
        return problem is null
            ? await Plan(context, list, first, second).ApplyAsync(context, allowCallerInfoChanges, cancellationToken).ConfigureAwait(false)
            : RefactoringResult.Refuse(problem);
    }

    static RefusalReason? FindShapeProblem(CursorContext context, IfChain first, IfChain second, CancellationToken cancellationToken)
    {
        if ((first.Last.Else ?? second.Last.Else) is { } otherwise)
        {
            return CursorContext.RefuseAt(otherwise.ElseKeyword.GetLocation(), RefusalCodes.UnsupportedIf, "One of the statements has an `else`, which would run in other cases in the chain.");
        }

        if (first.Last.Statement is not BlockSyntax)
        {
            return CursorContext.RefuseAt(first.Last.Statement, RefusalCodes.UnsupportedIf, "The last body of the first `if` has no braces, so the new `else` could belong to an `if` inside it.");
        }

        return TriviaInside.FindDirective(context.Root, TextSpan.FromBounds(first.First.Span.End, second.First.SpanStart))
            ?? TriviaInside.FindConditionalDirective(first.First)
            ?? TriviaInside.FindConditionalDirective(second.First)
            ?? OtherConfigurations.FindDifference(context.Root, [first.First, second.First], cancellationToken);
    }

    static async Task<RefusalReason?> FindConditionProblemAsync(CursorContext context, IfStatementSyntax first, IfStatementSyntax second, CancellationToken cancellationToken)
    {
        var firstTests = IfChain.StartingAt(first).Ifs.Select(clause => ConstantTest.Read(context.Model, clause.Condition, cancellationToken)).ToList();
        var secondTests = IfChain.StartingAt(second).Ifs.Select(clause => ConstantTest.Read(context.Model, clause.Condition, cancellationToken)).ToList();
        List<ConstantTest> tests = [.. firstTests, .. secondTests];
        var problem = tests.Select(test => test.Problem).FirstOrDefault(found => found is not null)
            ?? FindComparisonProblem(tests)
            ?? FindOverlap(firstTests, secondTests)
            ?? UnchangedVariable.FindProblem(context.Model, tests[0].Variable!, first, cancellationToken);
        if (problem is not null || !tests.Any(test => test.IsEnumerationMemberInSource))
        {
            return problem;
        }

        return await ConfigurationDependentCode.FindRefusalAsync(context.Document.Project, "two members of the enumeration might have the same value there", cancellationToken).ConfigureAwait(false);
    }

    static RefusalReason? FindComparisonProblem(List<ConstantTest> tests)
    {
        if (tests.FirstOrDefault(test => !SymbolEqualityComparer.Default.Equals(test.Variable, tests[0].Variable)) is { } otherVariable)
        {
            return CursorContext.RefuseAt(otherVariable.Condition, RefusalCodes.UnsupportedCondition, $"The conditions compare different variables: `{tests[0].Variable!.Name}` and `{otherVariable.Variable!.Name}`.");
        }

        var typed = tests.Where(test => test.ComparedType is not null).ToList();
        var otherType = typed.FirstOrDefault(test => !SymbolEqualityComparer.Default.Equals(test.ComparedType, typed[0].ComparedType));
        return otherType is null
            ? null
            : CursorContext.RefuseAt(otherType.Condition, RefusalCodes.UnsupportedCondition, $"`{otherType.Condition}` compares values of type `{otherType.ComparedType}`, and another condition values of type `{typed[0].ComparedType}`.");
    }

    static RefusalReason? FindOverlap(List<ConstantTest> firstTests, List<ConstantTest> secondTests)
        => secondTests.Where(second => firstTests.Any(first => Equals(first.Value, second.Value)))
            .Select(second => CursorContext.RefuseAt(second.Condition, RefusalCodes.NotExclusive, $"The first `if` also tests the value of `{second.Condition}`, so both bodies can run now."))
            .FirstOrDefault();

    static Restructuring Plan(CursorContext context, StatementList list, IfStatementSyntax first, IfStatementSyntax second)
    {
        var last = IfChain.StartingAt(first).Last;
        var chain = first.ReplaceNode(last, last.WithElse(SyntaxFactory.ElseClause(second)));
        var statements = list.Statements.Where(statement => statement != second).Select(statement => statement == first ? chain : statement);
        return new Restructuring(
            [SourceEdit.Insert(context.Document.Id, second.SpanStart, new LiteralPiece("else "))],
            context.Root.ReplaceNode(list.Container, list.With(statements)),
            first.SpanStart);
    }
}

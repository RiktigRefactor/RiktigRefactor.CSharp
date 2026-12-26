using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// The delegates of lambdas and local functions that use <c>this</c> and no variable, whose <c>Target</c> depends on the other functions of the member.
/// The compiler keeps the parameters and outermost locals of a member that any function captures in one object, together with <c>this</c>, and that object is then their <c>Target</c>.
/// Each run of the member makes a new one, so delegates of two runs differ.
/// Where no such variable is captured, the <c>Target</c> is <c>this</c>, and the delegates of all runs are equal.
/// </summary>
public class DelegatesOfThis
{
    readonly SemanticModel _model;
    readonly TextSpan _moved;
    readonly CancellationToken _cancellationToken;
    readonly IReadOnlyList<SyntaxNode> _functionsOfThis;
    readonly IReadOnlyList<Capture> _captures;

    /// <param name="moved">The code that leaves <paramref name="member"/>.</param>
    public DelegatesOfThis(SemanticModel model, MemberDeclarationSyntax member, TextSpan moved, CancellationToken cancellationToken)
    {
        this._model = model;
        this._moved = moved;
        this._cancellationToken = cancellationToken;
        this._functionsOfThis = LostCaptures.FindDelegatesCapturingOnlyThis(model, member, cancellationToken);
        this._captures = this._functionsOfThis.Count == 0 ? [] : [.. member.DescendantNodes().OfType<IdentifierNameSyntax>().Select(CaptureIn).OfType<Capture>()];
    }

    /// <summary>Finds a function that stays, and whose delegates get <c>this</c> as their <c>Target</c>, because the code that captures a variable of the member leaves.</summary>
    public SyntaxNode? FindLeftBehind()
        => this._captures.Any(capture => capture.IsMoved && capture.MayBeOfMember) && !this._captures.Any(capture => !capture.IsMoved && capture.IsOfMember)
            ? this._functionsOfThis.FirstOrDefault(function => !IsMoved(function))
            : null;

    /// <summary>
    /// Finds a function that moves into a new method, where the variables from outside and those that the moved code declares outermost are the variables of the member.
    /// It keeps its <c>Target</c> when there are none before and after, or when all that share the object move.
    /// </summary>
    public SyntaxNode? FindMoved()
    {
        var movedFunction = this._functionsOfThis.FirstOrDefault(IsMoved);
        var isThisBefore = !this._captures.Any(capture => capture.MayBeOfMember);
        var isThisAfter = !this._captures.Any(capture => capture.MayBeOfNewMethod);
        var movesWithAllThatShareTheObject = this._captures.Any(capture => capture.IsMoved && capture.IsOfMember)
            && !this._captures.Any(capture => !capture.IsMoved && capture.MayBeOfMember)
            && this._functionsOfThis.All(IsMoved);
        return (isThisBefore && isThisAfter) || movesWithAllThatShareTheObject ? null : movedFunction;
    }

    bool IsMoved(SyntaxNode node) => this._moved.Contains(node.Span);

    /// <summary>The use of a variable in a function that does not declare it.</summary>
    Capture? CaptureIn(IdentifierNameSyntax name)
    {
        var function = name.Ancestors().FirstOrDefault(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax || IsClauseThatBecomesLambda(ancestor, name));
        var symbol = function is null || IsInNameof(name) ? null : this._model.GetSymbolInfo(name, this._cancellationToken).Symbol;
        if (symbol is not (ILocalSymbol { IsConst: false } or IParameterSymbol))
        {
            return null;
        }

        // An accessor has parameters that it does not declare, such as `value`.
        var declaration = symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(this._cancellationToken);
        if (declaration is null)
        {
            return new Capture(IsMoved(function!), IsOfMember: true, MayBeOfMember: true, MayBeOfNewMethod: IsMoved(function!));
        }

        if (OutermostFunction(name, declaration) is not { } capturing)
        {
            return null;
        }

        var scope = declaration.Ancestors().First(IsScope);
        var isOfMember = scope.Parent is MemberDeclarationSyntax or AccessorDeclarationSyntax || scope is MemberDeclarationSyntax;
        var isDeclaredOutermost = declaration is ParameterSyntax || declaration.Parent?.Parent is LocalDeclarationStatementSyntax;
        return new Capture(IsMoved(capturing), isOfMember && isDeclaredOutermost, isOfMember, IsMoved(function!) && (!IsMoved(declaration) || scope.Span.Contains(this._moved)));
    }

    /// <summary>The outermost function around <paramref name="use"/> that does not declare the variable, or null.</summary>
    static SyntaxNode? OutermostFunction(IdentifierNameSyntax use, SyntaxNode declaration)
        => use.Ancestors()
            .TakeWhile(ancestor => !ancestor.Contains(declaration))
            .LastOrDefault(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax || IsClauseThatBecomesLambda(ancestor, use));

    static bool IsScope(SyntaxNode node)
        => node is BlockSyntax or ArrowExpressionClauseSyntax or SwitchStatementSyntax or ForStatementSyntax or CommonForEachStatementSyntax or AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or MemberDeclarationSyntax;

    /// <summary>The compiler makes lambdas of the expressions in a query, except the sequences that it starts from and joins.</summary>
    static bool IsClauseThatBecomesLambda(SyntaxNode node, SyntaxNode use) => node switch
    {
        FromClauseSyntax from => from.Parent is QueryBodySyntax,
        JoinClauseSyntax join => !join.InExpression.Contains(use),
        QueryClauseSyntax or SelectOrGroupClauseSyntax => true,
        _ => false,
    };

    static bool IsInNameof(SyntaxNode node)
        => node.Ancestors().TakeWhile(ancestor => ancestor is not StatementSyntax).Any(ancestor => ancestor is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } });

    /// <param name="IsMoved">Whether the function that captures the variable moves.</param>
    /// <param name="IsOfMember">Whether the variable is certainly a parameter or an outermost local of the member.</param>
    /// <param name="MayBeOfMember">Whether it may be one.</param>
    /// <param name="MayBeOfNewMethod">Whether code that moves captures it, and it may be a parameter or an outermost local of the new method.</param>
    record Capture(bool IsMoved, bool IsOfMember, bool MayBeOfMember, bool MayBeOfNewMethod);
}

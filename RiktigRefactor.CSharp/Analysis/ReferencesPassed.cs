using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>Tells where code takes a reference to a variable, and whether a call can keep a reference that it is passed.</summary>
public static class ReferencesPassed
{
    /// <summary>
    /// A reference can outlive the call only in what the call returns or in a <c>ref struct</c> that it can write to,
    /// so false needs a call that returns neither a reference nor a <c>ref struct</c>, and that has no argument or receiver that is a <c>ref struct</c>.
    /// </summary>
    public static bool MayOutliveCall(IArgumentOperation argument) => argument.Parent switch
    {
        IInvocationOperation call => call.TargetMethod.ReturnsByRef
            || call.TargetMethod.ReturnsByRefReadonly
            || IsRefStruct(call.TargetMethod.ReturnType)
            || IsRefStruct(call.Instance?.Type)
            || call.Arguments.Any(HasRefStruct),
        IObjectCreationOperation creation => IsRefStruct(creation.Type) || creation.Arguments.Any(HasRefStruct),
        _ => true,
    };

    /// <summary>
    /// True for a variable that a positional pattern declares, such as <c>x</c> in <c>is (var x, var y)</c>, when the <c>Deconstruct</c> that gets it as an <c>out</c> argument can keep the reference, by the rule of <see cref="MayOutliveCall"/>.
    /// </summary>
    public static bool MayOutliveDeconstruct(SemanticModel model, SingleVariableDesignationSyntax variable, CancellationToken cancellationToken)
    {
        var symbol = model.GetDeclaredSymbol(variable, cancellationToken);
        var pattern = variable.Ancestors()
            .TakeWhile(ancestor => ancestor is not (DeclarationExpressionSyntax or StatementSyntax))
            .SelectMany(ancestor => model.GetOperation(ancestor, cancellationToken)?.DescendantsAndSelf() ?? [])
            .FirstOrDefault(operation => SymbolEqualityComparer.Default.Equals(DeclaredBy(operation), symbol));
        for (var around = pattern?.Parent; around is IPatternOperation or IPropertySubpatternOperation; around = around.Parent)
        {
            if (around is IRecursivePatternOperation { DeconstructSymbol: var member })
            {
                return member is IMethodSymbol deconstruct && (IsRefStruct(deconstruct.ContainingType) || deconstruct.Parameters.Any(parameter => IsRefStruct(parameter.Type)));
            }
        }

        return false;
    }

    static ISymbol? DeclaredBy(IOperation pattern) => pattern switch
    {
        IDeclarationPatternOperation declaration => declaration.DeclaredSymbol,
        IRecursivePatternOperation recursive => recursive.DeclaredSymbol,
        IListPatternOperation list => list.DeclaredSymbol,
        _ => null,
    };

    /// <summary>True for the operand of <c>ref</c> or <c>&amp;</c>, also in parentheses.</summary>
    public static bool IsReferenceTaken(ExpressionSyntax expression)
        => WithParenthesesAround(expression).Parent is RefExpressionSyntax or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.AddressOfExpression };

    /// <summary>
    /// True for what is written to, also in parentheses or as a part of the target of a deconstruction, and for the operand of `ref`, `out`, `in`, `&amp;`, `++` or `--`.
    /// The code names the variable there, and not its value.
    /// </summary>
    public static bool IsWrittenOrReferenced(ExpressionSyntax expression)
    {
        var written = WithParenthesesAround(expression);
        return written.Parent switch
        {
            AssignmentExpressionSyntax assignment => assignment.Left == written,
            ForEachVariableStatementSyntax loop => loop.Variable == written,
            ArgumentSyntax { Parent: TupleExpressionSyntax tuple } => IsWrittenOrReferenced(tuple),
            ArgumentSyntax argument => !argument.RefKindKeyword.IsKind(SyntaxKind.None),
            RefExpressionSyntax or MakeRefExpressionSyntax => true,
            PrefixUnaryExpressionSyntax unary => unary.RawKind is (int)SyntaxKind.AddressOfExpression or (int)SyntaxKind.PreIncrementExpression or (int)SyntaxKind.PreDecrementExpression,
            PostfixUnaryExpressionSyntax unary => unary.RawKind is (int)SyntaxKind.PostIncrementExpression or (int)SyntaxKind.PostDecrementExpression,
            _ => false,
        };
    }

    /// <summary>The expression, with all the parentheses directly around it.</summary>
    public static ExpressionSyntax WithParenthesesAround(ExpressionSyntax expression)
    {
        while (expression.Parent is ParenthesizedExpressionSyntax parenthesized)
        {
            expression = parenthesized;
        }

        return expression;
    }

    static bool HasRefStruct(IArgumentOperation argument) => IsRefStruct(argument.Parameter?.Type) || IsRefStruct(argument.Value.Type);

    static bool IsRefStruct(ITypeSymbol? type) => type is { IsRefLikeType: true } or ITypeParameterSymbol { AllowsRefLikeType: true };
}

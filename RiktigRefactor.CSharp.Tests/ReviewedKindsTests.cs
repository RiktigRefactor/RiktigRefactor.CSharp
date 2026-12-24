using System.Diagnostics.CodeAnalysis;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Tests;

/// <summary>
/// A new version of Roslyn can add kinds of operations and expressions. The library refuses what it does not know,
/// and these fail, so that somebody decides what each new kind does and puts it in a list, with the reason.
/// </summary>
public class ReviewedKindsTests
{
    [Fact]
    public void EveryKindOfOperationIsInAList()
    {
        IReadOnlyDictionary<OperationKind, string>[] lists =
        [
            ReviewedOperations.OrderingOperands,
            ReviewedOperations.WithoutHiddenEffect,
            ReviewedOperations.RunningAnything,
            ReviewedOperations.ReadingVariables,
            ReviewedOperations.NeverAccepted,
        ];

        // Roslyn keeps names of kinds that it no longer makes.
        var unknown = typeof(OperationKind).GetFields()
            .Where(field => field.IsLiteral && !field.IsDefined(typeof(ObsoleteAttribute), inherit: false))
            .Select(field => (OperationKind)field.GetRawConstantValue()!)
            .Distinct()
            .Where(kind => !lists.Any(list => list.ContainsKey(kind)));

        Assert.Empty(unknown);
    }

    [Fact]
    public void NoKindOfOperationIsBothWithoutEffectAndRunningAnything()
        => Assert.Empty(ReviewedOperations.WithoutHiddenEffect.Keys.Intersect(ReviewedOperations.RunningAnything.Keys));

    [Fact]
    public void EveryKindOfExpressionIsInAList()
    {
        // What is still an experiment of the compiler is refused, like everything that is in no list.
        var unknown = typeof(SyntaxKind).GetFields()
            .Where(field => field.IsLiteral && !field.IsDefined(typeof(ExperimentalAttribute), inherit: false))
            .Select(field => (SyntaxKind)field.GetRawConstantValue()!)
            .Where(kind => kind.ToString().EndsWith("Expression", StringComparison.Ordinal))
            .Where(kind => !ReviewedExpressions.EvaluatingOperandsOnce.ContainsKey(kind) && !ReviewedExpressions.NotAccepted.ContainsKey(kind));

        Assert.Empty(unknown);
    }
}

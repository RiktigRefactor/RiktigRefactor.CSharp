using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Where the compiler keeps the delegates it makes once and reuses, so that moving code into another function can make two delegates the same one that were not, or the reverse.
/// It keeps the delegate of a lambda that captures nothing, and of a static method group, in a static field, except in code that initializes a type.
/// The field of a method group is shared by every place in the type that converts the same method to the same delegate type, or, when that depends on a type parameter of a method, every place in that method.
/// </summary>
public static class DelegateCaches
{
    public static RefusalReason? FindProblem(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
        => FindDelegateWhereTheTypeInitializes(model, plan, form, cancellationToken)
            ?? FindClosureSharedWithCodeOutside(plan, form)
            ?? FindDelegateOfThisLeftBehind(model, plan, form, cancellationToken);

    /// <summary>
    /// The delegates of a static method group that depends on a type parameter of a method are kept for that method alone,
    /// so a conversion in a new method no longer shares its delegate with the same conversion left in &lt;paramref name="member"/&gt;.
    /// </summary>
    public static RefusalReason? FindMethodGroupSharedWithTheMember(SemanticModel model, ExtractionPlan plan, MemberDeclarationSyntax member, CancellationToken cancellationToken)
    {
        var selected = ExtractionPlanner.Operations(model, plan.Selection, cancellationToken)
            .OfType<IMethodReferenceOperation>()
            .Where(reference => IsCachedMethodGroup(reference) && DependsOnTypeParameterOfMethod(reference))
            .ToList();
        if (selected.Count == 0)
        {
            return null;
        }

        var outside = member.DescendantNodes()
            .Where(node => !plan.Selection.Span.Contains(node.Span))
            .Select(node => model.GetOperation(node, cancellationToken))
            .OfType<IMethodReferenceOperation>()
            .Where(IsCachedMethodGroup)
            .ToList();
        var shared = selected.FirstOrDefault(reference => outside.Any(other => SymbolEqualityComparer.Default.Equals(other.Method.OriginalDefinition, reference.Method.OriginalDefinition)));
        return shared is null
            ? null
            : Refuse(
                $"`{CutKeepingLineBreaks(shared.Syntax)}` shares its delegate with the same conversion elsewhere in the member, which the compiler keeps for each method alone when it depends on a type parameter of the method.",
                shared.Syntax);
    }

    /// <summary>
    /// The compiler keeps the delegates of the lambdas that capture nothing in a generic method in an object for that method alone, their <c>Target</c>,
    /// so a lambda in the new method would no longer share it with the lambdas left in &lt;paramref name="member"/&gt;.
    /// </summary>
    /// <param name="isGeneric">True when the new method declares type parameters of the methods around the selection again.</param>
    public static RefusalReason? FindLambdaSharedWithTheMember(SemanticModel model, ExtractionPlan plan, MemberDeclarationSyntax member, bool isGeneric, CancellationToken cancellationToken)
    {
        if (!isGeneric)
        {
            return null;
        }

        var selected = ExtractionPlanner.Operations(model, plan.Selection, cancellationToken).FirstOrDefault(operation => operation is IAnonymousFunctionOperation);
        var isAnotherOutside = member.DescendantNodes().Any(node => node is AnonymousFunctionExpressionSyntax or QueryExpressionSyntax or LocalFunctionStatementSyntax && !plan.Selection.Span.Contains(node.Span) && !node.Span.Contains(plan.Selection.Span));
        return selected is not null && isAnotherOutside
            ? Refuse(
                $"`{CutKeepingLineBreaks(selected.Syntax)}` is in a generic method, where the compiler keeps the delegates of lambdas in an object for that method alone, which the lambdas outside the selection would no longer share.",
                selected.Syntax)
            : null;
    }

    /// <summary>
    /// The compiler gives the method it makes for a lambda the type parameters of the local functions around the lambda, and does not keep the delegate of a lambda whose method is generic,
    /// so a lambda in a generic local function, or in a function nested in one, makes a new delegate each time it runs.
    /// The new method is not a local function, and there the compiler keeps the delegate of a lambda that captures nothing, so delegates that were different would be the same one.
    /// A lambda in a generic local function that the selection declares makes a new delegate in both places.
    /// </summary>
    /// <param name="functionsAroundTheSelection">The lambdas and local functions around the selection.</param>
    public static RefusalReason? FindLambdaInGenericLocalFunction(SemanticModel model, ExtractionPlan plan, IReadOnlyList<SyntaxNode> functionsAroundTheSelection, CancellationToken cancellationToken)
    {
        if (!functionsAroundTheSelection.Any(IsGenericLocalFunction))
        {
            return null;
        }

        var lambda = ExtractionPlanner.Operations(model, plan.Selection, cancellationToken)
            .OfType<IAnonymousFunctionOperation>()
            .FirstOrDefault(lambda => !lambda.Syntax.Ancestors().TakeWhile(ancestor => plan.Selection.Span.Contains(ancestor.Span)).Any(IsGenericLocalFunction));
        return lambda is null
            ? null
            : Refuse(
                $"`{CutKeepingLineBreaks(lambda.Syntax)}` is in a generic local function, where the compiler makes a new delegate each time a lambda runs; in the new method it may make one and keep it, so delegates that were different would be the same one.",
                lambda.Syntax);
    }

    static bool IsGenericLocalFunction(SyntaxNode node) => node is LocalFunctionStatementSyntax { TypeParameterList: not null };

    /// <summary>
    /// Code that initializes a type, which runs once, makes a new delegate each time it converts a lambda or method group.
    /// In a new function the compiler may make it once and reuse it.
    /// </summary>
    static RefusalReason? FindDelegateWhereTheTypeInitializes(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
    {
        if (!RunsWhenTheTypeInitializes(plan.Selection.TopLevelNodes.First()))
        {
            return null;
        }

        var creation = ExtractionPlanner.Operations(model, plan.Selection, cancellationToken)
            .OfType<IDelegateCreationOperation>()
            .FirstOrDefault(creation => !DelegateIdentity.IsPassedToEnumerable(creation));
        return creation is null
            ? null
            : Refuse(
                $"`{CutKeepingLineBreaks(creation.Syntax)}` makes a new delegate each time it runs where the type initializes, but the compiler may make it once in a {form.Noun}, so delegates that were different would be the same one.",
                creation.Syntax);
    }

    /// <summary>A static constructor, or the initializer of a static field or property, which the compiler makes part of the static constructor.</summary>
    static bool RunsWhenTheTypeInitializes(SyntaxNode node) => node.Ancestors().OfType<MemberDeclarationSyntax>().FirstOrDefault() switch
    {
        ConstructorDeclarationSyntax constructor => constructor.Modifiers.Any(SyntaxKind.StaticKeyword),
        BaseFieldDeclarationSyntax field => field.Modifiers.Any(SyntaxKind.StaticKeyword) || field.Modifiers.Any(SyntaxKind.ConstKeyword),
        PropertyDeclarationSyntax property => property.Modifiers.Any(SyntaxKind.StaticKeyword) && property.Initializer is { } initializer && initializer.Span.Contains(node.Span),
        _ => false,
    };

    /// <summary>
    /// The variables that lambdas capture from one scope live in one object, the &lt;c&gt;Target&lt;/c&gt; of their delegates.
    /// A variable that the selection declares and captures would be in an object of its own, apart from those that code outside the selection captures, which it may declare too.
    /// </summary>
    static RefusalReason? FindClosureSharedWithCodeOutside(ExtractionPlan plan, ExtractionForm form)
    {
        var declaredInside = plan.DataFlow.VariablesDeclared.ToHashSet(SymbolEqualityComparer.Default);
        var capturedAndDeclaredInside = plan.DataFlow.CapturedInside.FirstOrDefault(declaredInside.Contains);
        var capturedOutside = plan.DataFlow.CapturedOutside.Where(variable => variable is not IParameterSymbol { IsThis: true });
        return capturedAndDeclaredInside is not null && capturedOutside.Any()
            ? Refuse(
                $"A lambda or local function captures `{capturedAndDeclaredInside.Name}`, which the compiler may keep in one object with the variables captured outside the selection; in the {form.Noun} it would be in an object of its own.",
                plan.Selection.TopLevelNodes.First())
            : null;
    }

    static RefusalReason? FindDelegateOfThisLeftBehind(SemanticModel model, ExtractionPlan plan, ExtractionForm form, CancellationToken cancellationToken)
    {
        var member = plan.Selection.TopLevelNodes.First().Ancestors().OfType<MemberDeclarationSyntax>().First();
        return new DelegatesOfThis(model, member, plan.Selection.Span, cancellationToken).FindLeftBehind() is { } function
            ? Refuse(
                $"`{CutKeepingLineBreaks(function)}` uses `this` and no variable. Its delegates are methods of the object that holds the variables that lambdas in the selection capture; with those in a {form.Noun}, they would be methods of `this`, which code can tell by comparing the delegates or their `Target`.",
                function)
            : null;
    }

    static bool IsCachedMethodGroup(IMethodReferenceOperation reference)
        => reference.Parent is IDelegateCreationOperation creation && reference.Method.IsStatic && !DelegateIdentity.IsPassedToEnumerable(creation);

    static bool DependsOnTypeParameterOfMethod(IMethodReferenceOperation reference)
        => MentionsTypeParameterOfMethod(reference.Parent!.Type)
            || reference.Method.TypeArguments.Any(MentionsTypeParameterOfMethod)
            || MentionsTypeParameterOfMethod(reference.Method.ContainingType);

    static bool MentionsTypeParameterOfMethod(ITypeSymbol? type) => type switch
    {
        ITypeParameterSymbol parameter => parameter.TypeParameterKind == TypeParameterKind.Method,
        IArrayTypeSymbol array => MentionsTypeParameterOfMethod(array.ElementType),
        IPointerTypeSymbol pointer => MentionsTypeParameterOfMethod(pointer.PointedAtType),
        IFunctionPointerTypeSymbol pointer => MentionsTypeParameterOfMethod(pointer.Signature.ReturnType) || pointer.Signature.Parameters.Any(parameter => MentionsTypeParameterOfMethod(parameter.Type)),
        INamedTypeSymbol named => named.TypeArguments.Any(MentionsTypeParameterOfMethod) || MentionsTypeParameterOfMethod(named.ContainingType),
        _ => false,
    };

    static string CutKeepingLineBreaks(SyntaxNode node)
    {
        var text = node.ToString().Trim();
        return text.Length <= 60 ? text : text[..60] + "...";
    }

    static RefusalReason Refuse(string message, SyntaxNode at)
        => new(RefusalCodes.MethodIdentityObservable, message, Ranges.FromSpan(at.SyntaxTree, at.Span), null);
}

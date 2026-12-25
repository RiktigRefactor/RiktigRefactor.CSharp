using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ExtractMethod;

/// <summary>
/// What a method declared next to the enclosing member adds to the conditions of <see cref="ExtractionPreconditions"/>:
/// the selected code must find the same declarations, context and <c>this</c> there, and calling the method must start nothing that the selection did not.
/// </summary>
public static class MethodPreconditions
{
    /// <summary>
    /// Modifiers that say how a function is reached or awaited, not how the code in its body is compiled.
    /// <c>unsafe</c> and <c>readonly</c> do change the body, and the new method repeats them.
    /// </summary>
    static readonly SyntaxKind[] KnownModifiers =
    [
        SyntaxKind.PublicKeyword, SyntaxKind.PrivateKeyword, SyntaxKind.ProtectedKeyword, SyntaxKind.InternalKeyword, SyntaxKind.StaticKeyword,
        SyntaxKind.VirtualKeyword, SyntaxKind.OverrideKeyword, SyntaxKind.SealedKeyword, SyntaxKind.AbstractKeyword, SyntaxKind.NewKeyword,
        SyntaxKind.PartialKeyword, SyntaxKind.AsyncKeyword, SyntaxKind.ExternKeyword, SyntaxKind.RequiredKeyword,
        SyntaxKind.UnsafeKeyword, SyntaxKind.ReadOnlyKeyword,
    ];

    /// <summary>
    /// Attributes of .NET that act around a function's body, on its callers, or only on tools that read them, so code that moves out of the body into a method called from it runs as before.
    /// An attribute that suppresses an error in the body, such as <c>[Obsolete]</c>, is here too: without it the result does not compile, and is refused.
    /// </summary>
    static readonly string[] KnownAttributes =
    [
        "System.ObsoleteAttribute", "System.STAThreadAttribute", "System.MTAThreadAttribute", "System.CLSCompliantAttribute",
        "System.Runtime.CompilerServices.MethodImplAttribute", "System.Runtime.CompilerServices.CompilerGeneratedAttribute",
        "System.Runtime.CompilerServices.AsyncStateMachineAttribute", "System.Runtime.CompilerServices.IteratorStateMachineAttribute",
        "System.Runtime.CompilerServices.AsyncIteratorStateMachineAttribute", "System.Runtime.CompilerServices.AsyncMethodBuilderAttribute",
        "System.Runtime.CompilerServices.ModuleInitializerAttribute", "System.Runtime.CompilerServices.OverloadResolutionPriorityAttribute",
        "System.Runtime.CompilerServices.IndexerNameAttribute", "System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute",
    ];

    static readonly string[] NamespacesOfKnownAttributes =
    [
        "System.Diagnostics", "System.Diagnostics.CodeAnalysis", "System.ComponentModel", "System.ComponentModel.DataAnnotations",
        "System.Runtime.Serialization", "System.Text.Json.Serialization", "System.Xml.Serialization",
    ];

    const string SkipLocalsInit = "System.Runtime.CompilerServices.SkipLocalsInitAttribute";

    public static RefusalReason? FindProblem(SemanticModel model, ExtractionPlan plan, MethodHome home, CancellationToken cancellationToken)
        => FindKeywordBeforeCall(plan)
            ?? FindThisProblem(plan, home)
            ?? FindInitializationProblem(plan, home)
            ?? FindContextProblem(plan, home)
            ?? FindMarkerProblem(model, plan, home, cancellationToken)
            ?? FindLocalDeclarationProblem(model, plan, cancellationToken)
            ?? FindReadonlyWrite(model, plan, cancellationToken)
            ?? FindTypeParameterProblem(plan, home)
            ?? FindDelegateSharingThis(model, plan, home, cancellationToken)
            ?? DelegateCaches.FindMethodGroupSharedWithTheMember(model, plan, home.Member, cancellationToken)
            ?? DelegateCaches.FindLambdaSharedWithTheMember(model, plan, home.Member, home.TypeParameters.Count > 0, cancellationToken)
            ?? DelegateCaches.FindLambdaInGenericLocalFunction(model, plan, home.NestedFunctions, cancellationToken);

    static RefusalReason? FindDelegateSharingThis(SemanticModel model, ExtractionPlan plan, MethodHome home, CancellationToken cancellationToken)
        => LostCaptures.FindDelegateSharingThis(model, home.Member, plan.Selection.Span, cancellationToken) is { } function
            ? Refuse(
                RefusalCodes.MethodIdentityObservable,
                $"`{function}` uses `this`, and is a method of the object that holds the variables of another lambda or local function that also does. In different methods they would have different objects, which code can compare as the `Target` of their delegates.",
                function,
                null)
            : null;

    /// <param name="home">Null when no member of a type holds the selection.</param>
    public static RefusalReason? FindPlaceProblem(ExtractionPlan plan, MethodHome? home)
    {
        var isTypeThatCanHoldTheMethod = home?.Member.Parent!.Kind() is SyntaxKind.ClassDeclaration or SyntaxKind.StructDeclaration or SyntaxKind.RecordDeclaration or SyntaxKind.RecordStructDeclaration;
        return home is { IsInBody: true } && isTypeThatCanHoldTheMethod
            ? null
            : Refuse(
                RefusalCodes.UnsupportedPlace,
                "The selection is not in the body of a method, constructor, accessor, operator or local function of a class, struct or record, or in a lambda in one.",
                First(plan),
                "Select code in a method body.");
    }

    /// <summary>`return-x` and `else(a, b) = (b, a);` need no space, but the call that takes the place of the selection starts with a name.</summary>
    static RefusalReason? FindKeywordBeforeCall(ExtractionPlan plan)
    {
        var first = First(plan).GetFirstToken();
        var before = first.GetPreviousToken();
        return before.Span.End == first.SpanStart && !before.Span.IsEmpty && SyntaxFacts.IsIdentifierPartCharacter(before.Text[^1])
            ? Refuse(RefusalCodes.UnsupportedLayout, $"There is no space between `{before.Text}` and the selection, so the name of the new method would become part of it.", First(plan), "Add a space before the selection.")
            : null;
    }

    static RefusalReason? FindThisProblem(ExtractionPlan plan, MethodHome home)
    {
        if (!home.IsStructInstanceMethod)
        {
            return null;
        }

        if (home.EnclosingMethod.MethodKind == MethodKind.Constructor)
        {
            return Refuse(RefusalCodes.StructThis, "The selection is in a constructor of a struct, where `this` is not yet assigned, so an instance method can't be called.", First(plan), null);
        }

        if (home.NestedFunctions.Count > 0)
        {
            return Refuse(RefusalCodes.StructThis, "The selection is in a lambda or local function of a struct's instance member, which can't use `this` to call an instance method.", First(plan), null);
        }

        // Every method of a readonly struct is readonly, and a readonly method copies `this` before it calls a member that is not.
        return home.Type.IsReadOnly && !home.EnclosingMethod.IsReadOnly
            ? Refuse(RefusalCodes.StructThis, "The selection is in a member that can change `this`, and a method of a readonly struct can't.", First(plan), null)
            : null;
    }

    /// <summary>
    /// Calling a static method waits for the type's static constructor.
    /// Code in a static member runs after that started, on the same thread or after it finished.
    /// A lambda, a local function, and the rest of an async method or iterator, which runs in a type of its own, can run on another thread while it still runs, so a call from them could wait forever.
    /// An instance member can too, but there the new method is an instance method, whose call does not wait.
    /// </summary>
    static RefusalReason? FindInitializationProblem(ExtractionPlan plan, MethodHome home)
    {
        var hasStaticConstructor = home.Type.StaticConstructors.Any(constructor => !constructor.IsImplicitlyDeclared);
        var canRunWhileTheTypeInitializes = !home.EnclosingMethod.IsStatic || home.NestedFunctions.Count > 0 || home.EnclosingMethod.IsAsync || home.EnclosingMethod.IsIterator;
        return home.IsStatic && hasStaticConstructor && canRunWhileTheTypeInitializes
            ? Refuse(
                RefusalCodes.InitializationOrder,
                $"`{home.Type.Name}` has a static constructor, and the selection can run while it does; a call of a static method would wait for it.",
                First(plan),
                null)
            : null;
    }

    static RefusalReason? FindContextProblem(ExtractionPlan plan, MethodHome home)
    {
        var first = First(plan);
        var arithmeticContext = first.Ancestors().TakeWhile(ancestor => ancestor != home.Member).FirstOrDefault(ancestor => ancestor is CheckedStatementSyntax or CheckedExpressionSyntax);
        if (arithmeticContext is not null)
        {
            return Refuse(
                RefusalCodes.ArithmeticContext,
                "The selection is inside `checked` or `unchecked`, which would not cover the new method.",
                arithmeticContext,
                "Select the whole `checked` or `unchecked` statement or expression.");
        }

        var betweenSelectionAndMethod = Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(plan.Selection.Span.Start, home.InsertionPosition);
        var directive = first.SyntaxTree.GetRoot().DescendantTrivia(betweenSelectionAndMethod)
            .FirstOrDefault(trivia => trivia.IsDirective && betweenSelectionAndMethod.Contains(trivia.SpanStart) && !trivia.IsKind(SyntaxKind.RegionDirectiveTrivia) && !trivia.IsKind(SyntaxKind.EndRegionDirectiveTrivia));
        return directive == default
            ? null
            : new RefusalReason(
                RefusalCodes.PreprocessorRegion,
                "A directive between the selection and the end of the member may make the compiler treat the new method differently than the selection.",
                Ranges.FromSpan(first.SyntaxTree, directive.Span),
                null);
    }

    /// <summary>The warnings for the attributes around the selection that a library or the workspace declares, whose rules the tool does not know.</summary>
    public static IEnumerable<Warning> FindAttributeWarnings(SemanticModel model, ExtractionPlan plan, MethodHome home, CancellationToken cancellationToken)
        => AttributesAround(model, plan, home, cancellationToken)
            .Where(attribute => attribute.AttributeClass is { } type && !IsOfDotNet(type))
            .Select(attribute => FrameworkUse.WarnAboutCodeUnderAttribute(attribute.AttributeClass!.Name, attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation() ?? Location.None));

    /// <summary>Refuses a modifier or an attribute of .NET of a function around the selection that is not known to leave the code in its body alone.</summary>
    static RefusalReason? FindMarkerProblem(SemanticModel model, ExtractionPlan plan, MethodHome home, CancellationToken cancellationToken)
    {
        var first = First(plan);
        var accessor = first.Ancestors().TakeWhile(ancestor => ancestor != home.Member).OfType<AccessorDeclarationSyntax>().LastOrDefault();
        var modifiers = home.NestedFunctions.SelectMany(function => ModifiersOf(function)).Concat(accessor?.Modifiers ?? []).Concat(home.Member.Modifiers);
        var unknownModifier = modifiers.FirstOrDefault(modifier => !KnownModifiers.Contains(modifier.Kind()));
        if (unknownModifier != default)
        {
            return new RefusalReason(
                RefusalCodes.UnsupportedAttributeOrModifier,
                $"The modifier `{unknownModifier.Text}` around the selection is not known to leave the code in the body alone.",
                Ranges.FromSpan(first.SyntaxTree, unknownModifier.Span),
                null);
        }

        var unknownAttribute = AttributesAround(model, plan, home, cancellationToken).FirstOrDefault(attribute => MayChangeBody(attribute.AttributeClass));
        if (unknownAttribute is not null)
        {
            return Refuse(
                RefusalCodes.UnsupportedAttributeOrModifier,
                $"The attribute `{unknownAttribute.AttributeClass?.Name}` around the selection is not known to leave the code in the body alone.",
                unknownAttribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) ?? first,
                null);
        }

        var containers = ContainingTypesAndSelf(home.Type).Cast<ISymbol>().Append(model.Compilation.SourceModule);
        return containers.SelectMany(container => container.GetAttributes()).Any(attribute => attribute.AttributeClass?.ToDisplayString() == SkipLocalsInit)
            ? Refuse(RefusalCodes.UnsupportedAttributeOrModifier, "The code around the selection has `[SkipLocalsInit]`, under which a method's locals start with whatever the stack holds.", first, null)
            : null;
    }

    /// <summary>A function that is itself selected takes its attributes along.</summary>
    static IEnumerable<AttributeData> AttributesAround(SemanticModel model, ExtractionPlan plan, MethodHome home, CancellationToken cancellationToken)
        => home.NestedFunctions
            .Where(function => !plan.Selection.TopLevelNodes.Contains(function))
            .Select(function => function is LocalFunctionStatementSyntax ? model.GetDeclaredSymbol(function, cancellationToken) : model.GetSymbolInfo(function, cancellationToken).Symbol)
            .Append(home.EnclosingMethod)
            .Append(home.EnclosingMethod.AssociatedSymbol)
            .OfType<ISymbol>()
            .SelectMany(function => function.GetAttributes());

    static SyntaxTokenList ModifiersOf(SyntaxNode function) => function switch
    {
        LocalFunctionStatementSyntax localFunction => localFunction.Modifiers,
        AnonymousFunctionExpressionSyntax anonymousFunction => anonymousFunction.Modifiers,
        _ => default,
    };

    /// <summary>
    /// Whether the compiler or the runtime may act on the body because of the attribute, or of one of .NET that it derives from.
    /// What a library makes of its own attributes is its own rule, which is no reason to refuse.
    /// </summary>
    static bool MayChangeBody(INamedTypeSymbol? attribute)
    {
        for (var type = attribute; type is not null; type = type.BaseType)
        {
            if (type.ToDisplayString() == "System.Attribute")
            {
                return false;
            }

            if (IsOfDotNet(type) && !IsKnown(type))
            {
                return true;
            }
        }

        return true;
    }

    /// <summary>The compiler and the runtime know their attributes by their full names, also when the workspace declares them.</summary>
    static bool IsOfDotNet(INamedTypeSymbol attribute) => RecognizedNames.MayBeRecognized(attribute.ToDisplayString());

    /// <summary>An attribute such as `[RequiresUnreferencedCode]` or `[Experimental]` lets the body use what other code may not, so it is not known to leave the body alone.</summary>
    static bool IsKnown(INamedTypeSymbol attribute)
        => !attribute.Name.StartsWith("Requires", StringComparison.Ordinal)
            && !attribute.Name.StartsWith("Experimental", StringComparison.Ordinal)
            && (KnownAttributes.Contains(attribute.ToDisplayString(), StringComparer.Ordinal)
                || NamespacesOfKnownAttributes.Contains(attribute.ContainingNamespace?.ToDisplayString(), StringComparer.Ordinal));

    static IEnumerable<INamedTypeSymbol> ContainingTypesAndSelf(INamedTypeSymbol type)
    {
        for (var current = type; current is not null; current = current.ContainingType)
        {
            yield return current;
        }
    }

    /// <summary>A local function, a local constant and the `field` of a property exist only in the function that declares them, and a variable that is only named, as in `nameof`, is not passed.</summary>
    static RefusalReason? FindLocalDeclarationProblem(SemanticModel model, ExtractionPlan plan, CancellationToken cancellationToken)
    {
        var selection = plan.Selection;
        var backingField = selection.TopLevelNodes.SelectMany(node => node.DescendantNodesAndSelf()).FirstOrDefault(node => node.IsKind(SyntaxKind.FieldExpression));
        if (backingField is not null)
        {
            return Refuse(RefusalCodes.UsesLocalDeclaration, "The selection uses `field`, which means the property's backing field only in its accessors.", backingField, null);
        }

        var passed = plan.VariablesFromOutside.ToHashSet(SymbolEqualityComparer.Default);
        bool IsDeclaredOutside(ISymbol symbol) => symbol.DeclaringSyntaxReferences.All(reference => !selection.Span.Contains(reference.Span));
        foreach (var operation in ExtractionPlanner.Operations(model, selection, cancellationToken))
        {
            ISymbol? local = operation switch
            {
                IInvocationOperation { TargetMethod.MethodKind: MethodKind.LocalFunction } invocation => invocation.TargetMethod.OriginalDefinition,
                IMethodReferenceOperation { Method.MethodKind: MethodKind.LocalFunction } reference => reference.Method.OriginalDefinition,
                ILocalReferenceOperation reference when !passed.Contains(reference.Local) => reference.Local,
                IParameterReferenceOperation reference when !passed.Contains(reference.Parameter) => reference.Parameter,
                _ => null,
            };
            if (local is not null && IsDeclaredOutside(local))
            {
                return Refuse(
                    RefusalCodes.UsesLocalDeclaration,
                    $"The selection uses `{local.Name}`, which is declared in the function around it and can't be passed to a method.",
                    operation.Syntax,
                    "Shrink the selection to exclude it.");
            }
        }

        return null;
    }

    /// <summary>Only a constructor or an `init` accessor may assign a readonly field or a property without a setter.</summary>
    static RefusalReason? FindReadonlyWrite(SemanticModel model, ExtractionPlan plan, CancellationToken cancellationToken)
    {
        foreach (var reference in ExtractionPlanner.Operations(model, plan.Selection, cancellationToken).OfType<IMemberReferenceOperation>())
        {
            var isReadonly = reference.Member switch
            {
                IFieldSymbol field => field.IsReadOnly,
                IPropertySymbol property => property.SetMethod is null or { IsInitOnly: true },
                _ => false,
            };
            var isOfThisOrStatic = reference.Instance is null or IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance };
            if (isReadonly && isOfThisOrStatic && IsWritten(reference.Syntax))
            {
                return Refuse(
                    RefusalCodes.AssignsReadonlyMember,
                    $"The selection assigns `{reference.Member.Name}`, which only a constructor or an `init` accessor may do.",
                    reference.Syntax,
                    "Shrink the selection to exclude the assignment.");
            }
        }

        return null;
    }

    static bool IsWritten(SyntaxNode expression) => expression.Parent switch
    {
        AssignmentExpressionSyntax assignment => assignment.Left == expression,
        PrefixUnaryExpressionSyntax prefix => prefix.IsKind(SyntaxKind.PreIncrementExpression) || prefix.IsKind(SyntaxKind.PreDecrementExpression),
        PostfixUnaryExpressionSyntax postfix => postfix.IsKind(SyntaxKind.PostIncrementExpression) || postfix.IsKind(SyntaxKind.PostDecrementExpression),
        ArgumentSyntax argument => argument.RefKindKeyword != default || (argument.Parent is TupleExpressionSyntax tuple && IsWritten(tuple)),
        RefExpressionSyntax or ParenthesizedExpressionSyntax => true,
        MemberAccessExpressionSyntax access => access.Name == expression && IsWritten(access),
        _ => false,
    };

    static RefusalReason? FindTypeParameterProblem(ExtractionPlan plan, MethodHome home)
    {
        var tree = First(plan).SyntaxTree;
        var isRepeatable = home.TypeParameters.All(parameter => !parameter.AllowsRefLikeType && parameter.Locations is [{ } location] && location.SourceTree == tree);
        var haveDifferentNames = home.TypeParameters.Select(parameter => parameter.Name).Distinct(StringComparer.Ordinal).Count() == home.TypeParameters.Count;
        return isRepeatable && haveDifferentNames
            ? null
            : Refuse(RefusalCodes.UnsupportedConstruct, "The selection uses type parameters that the new method can't declare again.", First(plan), null);
    }

    static SyntaxNode First(ExtractionPlan plan) => plan.Selection.TopLevelNodes.First();

    static RefusalReason Refuse(string code, string message, SyntaxNode at, string? suggestion)
        => new(code, message, Ranges.FromSpan(at.SyntaxTree, at.Span), suggestion);
}

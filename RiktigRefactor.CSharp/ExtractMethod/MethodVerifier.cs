using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ExtractMethod;

/// <summary>
/// Re-binds the changed document and checks what the shared verifiers do not: that the new method is the method that was planned,
/// that the call that replaced the selection is the only thing that reaches it, and that it fills no interface slot and overrides nothing.
/// </summary>
public static class MethodVerifier
{
    static readonly SymbolDisplayFormat TypeFormat = SymbolDisplayFormat.FullyQualifiedFormat
        .AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static async Task<RefusalReason?> FindProblemAsync(Document oldDocument, Document newDocument, ExtractionPlan plan, MethodHome home, ExtractedText text, CancellationToken cancellationToken)
    {
        var newModel = (await newDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var newRoot = await newModel.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
        var declaration = newRoot.FindNode(text.InsertedFunctionSpan!.Value).DescendantNodesAndSelf().OfType<MethodDeclarationSyntax>().FirstOrDefault(node => text.InsertedFunctionSpan.Value.Contains(node.Span));
        var call = ExtractedOperationVerifier.FindFunction(newRoot, text)?.Call;
        if (declaration is null || call is null || newModel.GetDeclaredSymbol(declaration, cancellationToken) is not IMethodSymbol method)
        {
            return Failed("The new method could not be found after the change.");
        }

        var problem = FindDeclarationProblem(plan, home, method)
            ?? FindCallProblem(newModel, home, text, method, call, cancellationToken)
            ?? await FindOtherReferenceAsync(newDocument.Project.Solution, method, call, cancellationToken).ConfigureAwait(false);
        if (problem is not null)
        {
            return Failed(problem);
        }

        (DocumentId Document, int Start)? Map(DocumentId document, int start) => (document, document == oldDocument.Id ? text.MapOffset(start) : start);
        return await DispatchVerifier.FindChangeAsync(oldDocument.Project.Solution, newDocument.Project.Solution, Map, cancellationToken).ConfigureAwait(false);
    }

    static string? FindDeclarationProblem(ExtractionPlan plan, MethodHome home, IMethodSymbol method)
    {
        var isPlainPrivateMethod = method is { DeclaredAccessibility: Accessibility.Private, MethodKind: MethodKind.Ordinary, IsVirtual: false, IsOverride: false, IsAbstract: false, IsExtern: false, IsExtensionMethod: false, IsPartialDefinition: false, PartialDefinitionPart: null, PartialImplementationPart: null }
            && method.ExplicitInterfaceImplementations.IsEmpty
            && method.GetAttributes().IsEmpty
            && method.GetReturnTypeAttributes().IsEmpty
            && method.ContainingType.ToDisplayString(TypeFormat) == home.Type.ToDisplayString(TypeFormat);
        if (!isPlainPrivateMethod || method.IsStatic != home.IsStatic || method.IsAsync != (plan.Awaits is not null))
        {
            return "The new method would not be the private method that was planned.";
        }

        if (home.IsStructInstanceMethod && method.IsReadOnly != home.EnclosingMethod.IsReadOnly)
        {
            return "The new method would not treat `this` as the enclosing member does.";
        }

        var expectedParameters = plan.VariablesPassedIn.Select(variable => $"{(plan.ParameterTypes.GetValueOrDefault(variable) ?? ExtractionPlan.TypeOf(variable)).ToDisplayString(TypeFormat)} {variable.Name}");
        var parameters = method.Parameters.Select(parameter => $"{parameter.Type.ToDisplayString(TypeFormat)} {parameter.Name}");
        var arePlainParameters = method.Parameters.All(parameter => parameter is { RefKind: RefKind.None, IsParams: false, HasExplicitDefaultValue: false, IsThis: false, ScopedKind: ScopedKind.None } && parameter.GetAttributes().IsEmpty);
        if (!arePlainParameters || !expectedParameters.SequenceEqual(parameters, StringComparer.Ordinal))
        {
            return "The new method would not take the variables that the selection uses.";
        }

        var expectedConstraints = home.TypeParameters.Select(parameter => MethodTypeParameters.Constraints(parameter, type => type.ToDisplayString(TypeFormat)).Text);
        var constraints = method.TypeParameters.Select(parameter => MethodTypeParameters.Constraints(parameter, type => type.ToDisplayString(TypeFormat)).Text);
        var haveSameVariance = method.TypeParameters.All(parameter => !parameter.AllowsRefLikeType && parameter.GetAttributes().IsEmpty);
        return haveSameVariance && expectedConstraints.SequenceEqual(constraints, StringComparer.Ordinal)
            ? null
            : "The new method's type parameters would not have the constraints of those around the selection.";
    }

    static string? FindCallProblem(SemanticModel newModel, MethodHome home, ExtractedText text, IMethodSymbol method, InvocationExpressionSyntax call, CancellationToken cancellationToken)
    {
        if (newModel.GetOperation(call, cancellationToken) is not IInvocationOperation invocation
            || !SymbolEqualityComparer.Default.Equals(invocation.TargetMethod.OriginalDefinition, method)
            || invocation.IsVirtual)
        {
            return "The call would not reach the new method.";
        }

        var isCalledOnThis = invocation.Instance is IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance, IsImplicit: true };
        if (home.IsStatic ? invocation.Instance is not null : !isCalledOnThis)
        {
            return "The call would not run the new method on the same `this`.";
        }

        var expectedTypeArguments = home.TypeParameters.Select(parameter => (int?)text.MapOffset(parameter.Locations[0].SourceSpan.Start));
        var typeArguments = invocation.TargetMethod.TypeArguments.Select(argument => argument is ITypeParameterSymbol { Locations: [{ IsInSource: true } location] } && location.SourceTree == newModel.SyntaxTree ? (int?)location.SourceSpan.Start : null);
        return expectedTypeArguments.SequenceEqual(typeArguments) ? null : "The call would not pass the type parameters around the selection.";
    }

    /// <summary>Nothing but the call may refer to the new method: a reference from anywhere else is an existing name that now means the new method.</summary>
    static async Task<string?> FindOtherReferenceAsync(Solution newSolution, IMethodSymbol method, InvocationExpressionSyntax call, CancellationToken cancellationToken)
    {
        var references = await SymbolFinder.FindReferencesAsync(method, newSolution, cancellationToken).ConfigureAwait(false);
        var locations = references.SelectMany(reference => reference.Locations).ToList();
        var isOnlyTheCall = locations is [{ IsImplicit: false } only] && only.Location.SourceTree == call.SyntaxTree && call.Expression.Span.Contains(only.Location.SourceSpan);
        return isOnlyTheCall ? null : "Something other than the new call would refer to the new method.";
    }

    static RefusalReason Failed(string message) => new(RefusalCodes.InternalVerificationFailed, message, null, "Please report this as a bug.");
}

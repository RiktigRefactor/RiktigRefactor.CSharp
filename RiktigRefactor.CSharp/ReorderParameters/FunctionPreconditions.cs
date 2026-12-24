using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.ReplaceDuplicateMethod;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ReorderParameters;

/// <summary>Refuses a function whose parameter order something other than its written calls depends on.</summary>
public class FunctionPreconditions(Solution solution, IMethodSymbol function, CancellationToken cancellationToken)
{
    /// <summary>Methods that the compiler calls in a compiled <c>async</c> method, and that <see cref="MethodTargets.PatternNames"/> does not have.</summary>
    static readonly string[] AsyncBuilderMethods = ["AwaitOnCompleted", "AwaitUnsafeOnCompleted"];

    /// <summary>
    /// Attributes that say nothing about the position of a parameter.
    /// Those that name a parameter do so by its name.
    /// </summary>
    static readonly HashSet<string> AllowedAttributes = new(StringComparer.Ordinal)
    {
        "System.ObsoleteAttribute",
        "System.Diagnostics.DebuggerHiddenAttribute",
        "System.Diagnostics.DebuggerNonUserCodeAttribute",
        "System.Diagnostics.DebuggerStepThroughAttribute",
        "System.Diagnostics.CodeAnalysis.AllowNullAttribute",
        "System.Diagnostics.CodeAnalysis.DisallowNullAttribute",
        "System.Diagnostics.CodeAnalysis.DoesNotReturnAttribute",
        "System.Diagnostics.CodeAnalysis.DoesNotReturnIfAttribute",
        "System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverageAttribute",
        "System.Diagnostics.CodeAnalysis.MaybeNullAttribute",
        "System.Diagnostics.CodeAnalysis.MaybeNullWhenAttribute",
        "System.Diagnostics.CodeAnalysis.NotNullAttribute",
        "System.Diagnostics.CodeAnalysis.NotNullIfNotNullAttribute",
        "System.Diagnostics.CodeAnalysis.NotNullWhenAttribute",
        "System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute",
        "System.Diagnostics.Contracts.PureAttribute",
        "System.Runtime.CompilerServices.CallerArgumentExpressionAttribute",
        "System.Runtime.CompilerServices.CallerFilePathAttribute",
        "System.Runtime.CompilerServices.CallerLineNumberAttribute",
        "System.Runtime.CompilerServices.CallerMemberNameAttribute",
        "System.Runtime.CompilerServices.MethodImplAttribute",
    };

    /// <summary>Attributes whose strings are text for people, so a function's name in one is a word, and nothing looks the function up by it.</summary>
    static readonly HashSet<string> AttributesWithText = new(StringComparer.Ordinal)
    {
        "System.ObsoleteAttribute",
        "System.ComponentModel.CategoryAttribute",
        "System.ComponentModel.DescriptionAttribute",
        "System.ComponentModel.DisplayNameAttribute",
        "System.Reflection.AssemblyDescriptionAttribute",
        "System.Reflection.AssemblyProductAttribute",
        "System.Reflection.AssemblyTitleAttribute",
    };

    /// <summary>The parameters as they are declared, or null when the function is not one that this refactoring handles.</summary>
    public static BaseParameterListSyntax? ParameterListOf(IMethodSymbol function, CancellationToken cancellationToken)
        => function.DeclaringSyntaxReferences is [var reference]
            ? reference.GetSyntax(cancellationToken) switch
            {
                MethodDeclarationSyntax method => method.ParameterList,
                LocalFunctionStatementSyntax local => local.ParameterList,
                ConstructorDeclarationSyntax constructor => constructor.ParameterList,
                _ => null,
            }
            : null;

    public async Task<RefusalReason?> FindProblemAsync()
        => FindUnsupportedFunction()
            ?? await FindDispatchAsync().ConfigureAwait(false)
            ?? FindImplicitUse()
            ?? FindUnknownAttribute()
            ?? await FindInputErrorsAsync().ConfigureAwait(false)
            ?? await InterceptorLocations.FindAsync(solution, cancellationToken).ConfigureAwait(false)
            ?? await DynamicAccess.FindAsync(solution, [function.Name], cancellationToken).ConfigureAwait(false)
            ?? await FindAttributeNamingFunctionAsync().ConfigureAwait(false)
            ?? (function.MethodKind == MethodKind.Ordinary ? await ReflectionLookups.FindAsync(solution, function.Name, function.ContainingType, cancellationToken).ConfigureAwait(false) : null)
            ?? await FindConditionalCodeAsync().ConfigureAwait(false);

    RefusalReason? FindUnsupportedFunction()
    {
        var isSupported = function.MethodKind is MethodKind.Ordinary or MethodKind.ExplicitInterfaceImplementation or MethodKind.Constructor or MethodKind.LocalFunction
            && function is { PartialDefinitionPart: null, PartialImplementationPart: null, IsPartialDefinition: false, IsExtern: false, IsVararg: false }
            && function.ContainingType is not { IsExtension: true }
            && ParameterListOf(function, cancellationToken) is { } parameters
            && SymbolIdentity.RegularDocumentId(solution, parameters.SyntaxTree) is not null;
        return isSupported
            ? null
            : Refuse(RefusalCodes.UnsupportedFunction, "The function is not a method, constructor or local function that is declared once in the workspace: it is partial, extern, an operator, a primary constructor, in an `extension` block, or not in the source.");
    }

    async Task<RefusalReason?> FindDispatchAsync()
        => function.IsVirtual || function.IsAbstract || function.IsOverride || function.ExplicitInterfaceImplementations.Length > 0
            || (function.MethodKind == MethodKind.Ordinary && await MethodTargets.ImplementsInterfaceMemberAsync(solution, function, cancellationToken).ConfigureAwait(false))
            ? Refuse(RefusalCodes.DynamicDispatch, "The method is virtual, abstract, an override, or implements an interface member, and changing all of a hierarchy together is not supported.")
            : null;

    /// <summary>
    /// A static method is called only by its name, or by code that the operations of the compiler show, so it can have a name that means something for an instance.
    /// </summary>
    RefusalReason? FindImplicitUse()
    {
        var isCalledOnlyByName = function.MethodKind == MethodKind.LocalFunction || function is { MethodKind: MethodKind.Ordinary, IsStatic: true, IsExtensionMethod: false };
        var isHandler = function.MethodKind == MethodKind.Constructor && function.ContainingType.GetAttributes().Any(attribute => attribute.AttributeClass?.Name == "InterpolatedStringHandlerAttribute");
        return isHandler
            || function.Name == "Main"
            || RecognizedNames.MayBeRecognized(function, function.Name)
            || (function.ContainingType is { } container && RecognizedNames.MayBeRecognized(container.ToDisplayString()))
            || AsyncBuilderMethods.Contains(function.Name)
            || (!isCalledOnlyByName && MethodTargets.PatternNames.Contains(function.Name))
            ? Refuse(RefusalCodes.ImplicitReference, "The compiler or the runtime may call the function without a call in the code, because of its name or its type.")
            : null;
    }

    RefusalReason? FindUnknownAttribute()
    {
        var attributes = function.GetAttributes().Concat(function.GetReturnTypeAttributes()).Concat(function.Parameters.SelectMany(parameter => parameter.GetAttributes()));
        var unknown = attributes.FirstOrDefault(attribute => attribute.AttributeClass is not { } type || !type.DeclaringSyntaxReferences.IsEmpty || !AllowedAttributes.Contains(type.ToDisplayString()));
        return unknown is null
            ? null
            : new RefusalReason(
                RefusalCodes.UnsupportedAttributeOrModifier,
                $"`[{unknown.AttributeClass?.Name}]` on the function or a parameter is not known to be independent of the order of the parameters.",
                unknown.ApplicationSyntaxReference is { } syntax ? Ranges.FromSpan(syntax.SyntaxTree, syntax.Span) : null,
                null);
    }

    /// <summary>A call in code that does not compile may bind to nothing, so it would be missed.</summary>
    async Task<RefusalReason?> FindInputErrorsAsync()
    {
        var declaring = solution.GetDocument(function.DeclaringSyntaxReferences[0].SyntaxTree)!.Project.Id;
        foreach (var project in solution.GetProjectDependencyGraph().GetProjectsThatTransitivelyDependOnThisProject(declaring).Prepend(declaring))
        {
            if (solution.GetProject(project)!.Documents.FirstOrDefault() is { } document
                && await CompileErrors.FindInInputAsync(document, cancellationToken).ConfigureAwait(false) is { } refusal)
            {
                return refusal;
            }
        }

        return null;
    }

    /// <summary>
    /// An attribute that names a function can make something else call it, with arguments by position: <c>[UnsafeAccessor]</c>, <c>[CollectionBuilder]</c>, or one of a test framework.
    /// An accessor for a constructor has no name to compare.
    /// </summary>
    async Task<RefusalReason?> FindAttributeNamingFunctionAsync()
    {
        if (await UnsafeAccessors.FindAsync(solution, function.Name, function.Name, cancellationToken).ConfigureAwait(false) is { } accessor)
        {
            return accessor;
        }

        foreach (var project in solution.Projects)
        {
            foreach (var document in project.Documents.Concat(await project.GetSourceGeneratedDocumentsAsync(cancellationToken).ConfigureAwait(false)))
            {
                var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
                var root = await model.SyntaxTree.GetRootAsync(cancellationToken).ConfigureAwait(false);
                if (root.DescendantNodes().OfType<AttributeSyntax>().FirstOrDefault(attribute => MayNameFunction(model, attribute)) is { } found)
                {
                    return new RefusalReason(
                        RefusalCodes.StringNamesSymbol,
                        $"`[{found}]` may make the runtime or a library call the function, with its arguments by position.",
                        Ranges.FromSpan(found.SyntaxTree, found.Span),
                        null);
                }
            }
        }

        return null;
    }

    bool MayNameFunction(SemanticModel model, AttributeSyntax attribute)
        => function.MethodKind == MethodKind.Constructor
            ? model.GetSymbolInfo(attribute, cancellationToken).Symbol?.ContainingType.Name == "UnsafeAccessorAttribute"
            : !AttributesWithText.Contains(model.GetSymbolInfo(attribute, cancellationToken).Symbol?.ContainingType.ToDisplayString() ?? string.Empty)
                && attribute.ArgumentList?.DescendantNodes().OfType<ExpressionSyntax>().Any(expression => model.GetConstantValue(expression, cancellationToken).Value is string text && IdentifierText.Mentions(text, function.Name)) == true;

    /// <summary>
    /// Another configuration compiles other code, whose calls would not be found, or where a call that is found here means another function.
    /// </summary>
    async Task<RefusalReason?> FindConditionalCodeAsync()
    {
        var name = SymbolIdentity.DeclaringTokenText(function);
        foreach (var document in solution.Projects.SelectMany(project => project.Documents))
        {
            var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
            if (!root.ContainsDirectives)
            {
                continue;
            }

            var disabled = root.DescendantTrivia(descendIntoTrivia: true).FirstOrDefault(trivia => trivia.IsKind(SyntaxKind.DisabledTextTrivia) && MayCall(trivia.ToString(), name));
            var mention = disabled != default
                ? disabled.GetLocation()
                : root.DescendantTokens().FirstOrDefault(token => token.IsKind(SyntaxKind.IdentifierToken) && token.ValueText == name && ConditionalRegions.Contains(token.Parent!)) is var token && token != default ? token.GetLocation() : null;
            if (mention is not null)
            {
                return RefuseConditional(mention);
            }
        }

        var parameters = ParameterListOf(function, cancellationToken)!;
        return parameters.ContainsDirectives || ConditionalRegions.Contains(parameters) ? RefuseConditional(parameters.GetLocation()) : null;
    }

    static RefusalReason RefuseConditional(Location location)
        => new(RefusalCodes.PreprocessorRegion, "Conditional code (`#if`) declares or may use the function, and only one configuration can be checked.", Ranges.FromLocation(location), null);

    /// <summary>A constructor can be called without its name.</summary>
    bool MayCall(string disabledText, string name)
        => IdentifierText.Mentions(disabledText, name)
            || (function.MethodKind == MethodKind.Constructor
                && SyntaxFactory.ParseTokens(disabledText).Zip(SyntaxFactory.ParseTokens(disabledText).Skip(1))
                    .Any(pair => pair.First.Kind() is SyntaxKind.NewKeyword or SyntaxKind.ThisKeyword or SyntaxKind.BaseKeyword && pair.Second.IsKind(SyntaxKind.OpenParenToken)));

    RefusalReason Refuse(string code, string message)
        => new(code, message, function.Locations.FirstOrDefault(location => location.IsInSource) is { } location ? Ranges.FromLocation(location) : null, null);
}

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.InlineFunction;

/// <summary>
/// Inline Function: replaces a call of a static method with the method's body.
/// Each argument is first assigned to a new local named after its parameter, in a statement just before the call's statement, so every argument is still evaluated once, in the same order.
/// The statements of the body follow, and the returned expression takes the place of the call.
/// </summary>
public static class InlineFunctionRefactoring
{
    static readonly Dictionary<string, string> RefusalCodesForErrors = new(StringComparer.Ordinal)
    {
        ["CS0128"] = RefusalCodes.NameCollision,
        ["CS0136"] = RefusalCodes.NameCollision,
        ["CS0841"] = RefusalCodes.NameCollision,
        ["CS0122"] = RefusalCodes.Inaccessible,
    };

    public static Task<RefactoringResult> InlineAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
        => InlineAsync(solution, documentId, position, inlineAll: false, new Dictionary<string, string>(), experimental, allowCallerInfoChanges, cancellationToken);

    /// <param name="inlineAll">Inlines every call of the method and deletes the method; the position may then be on the method's declaration.</param>
    /// <param name="newLocalNames">The names in the caller of parameters and locals of the method, by their names in the method.</param>
    public static async Task<RefactoringResult> InlineAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool inlineAll,
        IReadOnlyDictionary<string, string> newLocalNames,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (ExperimentalRefactorings.FindRefusal("Inline Function", experimental) is { } notAllowed)
        {
            return notAllowed;
        }

        if (newLocalNames.Values.FirstOrDefault(name => !NewNameLookups.IsPlainIdentifier(name)) is { } invalid)
        {
            return RefactoringResult.Refuse(RefusalCodes.InvalidIdentifier, $"`{invalid}` is not an identifier without another meaning in C#.");
        }

        if (await InputErrors.FindRefusalAsync(solution, [documentId], cancellationToken).ConfigureAwait(false) is { } inputRefusal)
        {
            return inputRefusal;
        }

        return await EveryCopy.RefactorAsync(
            solution,
            [documentId],
            (separated, copies) => inlineAll
                ? InlineAllCalls.InlineAsync(separated, copies[0], position, newLocalNames, allowCallerInfoChanges, cancellationToken)
                : InlineCallAsync(separated, copies[0], position, newLocalNames, allowCallerInfoChanges, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Inlines the call whose method name is at the position.</summary>
    internal static async Task<RefactoringResult> InlineCallAsync(Solution solution, DocumentId documentId, int position, IReadOnlyDictionary<string, string> newLocalNames, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var caller = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        var (document, root, model, text) = (caller.Document, caller.Root, caller.Model, caller.Text);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));
        RefactoringResult Refuse(string code, string message, string? suggestion = null) => RefactoringResult.Refuse(code, message, location, suggestion);

        var call = FindCall(root, position);
        if (call is null || model.GetSymbolInfo(call, cancellationToken).Symbol is not IMethodSymbol symbol)
        {
            return Refuse(RefusalCodes.NoSymbol, "The cursor is not on the name of a call of a method.");
        }

        var (method, methodProblem) = await InlinedMethod.FindAsync(solution, symbol, location, cancellationToken).ConfigureAwait(false);
        if (method is null)
        {
            return RefactoringResult.Refuse(methodProblem!);
        }

        if (FindProblemWithCall(model, call, method, cancellationToken) is { } callProblem)
        {
            return Refuse(callProblem.Code, callProblem.Message);
        }

        var arguments = BindArguments(model, call, symbol, cancellationToken);
        if (arguments is null)
        {
            return Refuse(RefusalCodes.CallDoesNotBind, "The call does not pass every parameter as an ordinary argument, or can't be bound exactly.");
        }

        if (PlacementChecks.Find(model, new OperationEffects(model, document.Project.Solution, cancellationToken), call, call, location) is { } placementProblem)
        {
            return RefactoringResult.Refuse(placementProblem);
        }

        var variables = method.Variables(cancellationToken);
        var declared = variables.Where(variable => variable is ILocalSymbol || SymbolEqualityComparer.Default.Equals(variable.ContainingSymbol, symbol)).Select(variable => variable.Name).ToHashSet(StringComparer.Ordinal);
        if (newLocalNames.Keys.FirstOrDefault(name => !declared.Contains(name)) is { } unknown)
        {
            return Refuse(RefusalCodes.NoSuchParameter, $"`{method.Symbol.Name}` has no parameter or local variable `{unknown}` to give another name.");
        }

        if (method.Statements.Concat<SyntaxNode>([method.Returned]).SelectMany(part => part.DescendantNodesAndSelf()).OfType<IdentifierNameSyntax>().FirstOrDefault(name => newLocalNames.ContainsKey(name.Identifier.ValueText) && IsInNameOf(method.Model, name, cancellationToken)) is { } spelled)
        {
            return Refuse(RefusalCodes.NameSpelledByCode, $"The method uses the name `{spelled}` as text with `nameof`, which another name would change.");
        }

        var names = new InlinedNames(variables, newLocalNames, FindArgumentsUsedAsTheyAre(model, call, method, arguments, newLocalNames, cancellationToken));
        var statement = PlacementChecks.FindPlacement(model, call, location).Statement!;
        var calleeContext = await CursorContext.ReadAsync(solution, solution.GetDocumentId(method.Declaration.SyntaxTree)!, 0, cancellationToken).ConfigureAwait(false);
        var edits = new InlinedCode(caller, calleeContext, call, statement, arguments, method, names).WriteEdits(cancellationToken);
        if (edits is null)
        {
            return Refuse(RefusalCodes.UnsupportedConstruct, "The method has a construct that can't be copied and checked, such as `nameof` in what it returns or a directive, or the call's statement does not start its line.");
        }

        var tree = root.SyntaxTree;

        // The names of the arguments go with the call: the new variables have the names of the parameters.
        TextSpan[] removed = [call.Expression.Span, .. call.ArgumentList.Arguments.Select(argument => argument.NameColon).OfType<NameColonSyntax>().Select(name => name.Span), .. arguments.Where(argument => names.UsedAsTheyAre.ContainsKey(argument.Parameter)).Select(argument => argument.Argument.Span)];
        var configurationProblem = ConfigurationDependentCode.FindInMember(call, document.Project.Solution)
            ?? ConfigurationDependentCode.FindInMember(method.Declaration, document.Project.Solution)
            ?? await ConfigurationDependentCode.FindRefusalAsync(document.Project, "the inlined body might convert differently there", cancellationToken).ConfigureAwait(false);
        if (configurationProblem is not null)
        {
            return RefactoringResult.Refuse(configurationProblem);
        }

        var result = await RewriteAndVerify.RunAsync(solution, edits, (name, _) => name.SyntaxTree == tree && removed.Any(span => span.Contains(name.Identifier.Span)), RefusalCodesForErrors, allowCallerInfoChanges, new InlinedCallVerifier(model, call, statement, method, names).Checks, cancellationToken).ConfigureAwait(false);
        return SuggestNewLocalNameForConflicts(result);
    }

    private static RefactoringResult SuggestNewLocalNameForConflicts(RefactoringResult result) => result with
        {
            Reasons = [.. result.Reasons.Select(reason => reason.Code is RefusalCodes.NameCollision or RefusalCodes.BindingWouldChange && reason.Suggestion is null ? reason with { Suggestion = "If a new variable has a name that the caller uses, give it another one (`--new-local-name`)." } : reason)],
        };

    internal static InvocationExpressionSyntax? FindCall(SyntaxNode root, int position)
    {
        if (root.FindToken(position).Parent is not SimpleNameSyntax name)
        {
            return null;
        }

        ExpressionSyntax callee = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
        return callee.Parent is InvocationExpressionSyntax invocation && invocation.Expression == callee ? invocation : null;
    }

    static (string Code, string Message)? FindProblemWithCall(SemanticModel model, InvocationExpressionSyntax call, InlinedMethod method, CancellationToken cancellationToken)
    {
        if (method.Declaration.SyntaxTree == call.SyntaxTree && method.Declaration.Span.Contains(call.Span))
        {
            return (RefusalCodes.UnsupportedConstruct, "The method calls itself here, and its body would have to hold a copy of itself.");
        }

        if (ExpressionTrees.IsInsideExpressionTreeOrQuery(model, call, cancellationToken))
        {
            return (RefusalCodes.ExpressionTreeOrQuery, "The call is inside an expression tree or a query expression.");
        }

        if (call.Ancestors().Any(ancestor => ancestor is CheckedExpressionSyntax or CheckedStatementSyntax))
        {
            return (RefusalCodes.ArithmeticContext, "The call is inside `checked` or `unchecked`, which does not cover the method's body now, and would cover it after the change.");
        }

        if (UnwrittenReferences.IsVariable(method.Model.GetOperation(method.Returned, cancellationToken)) && FindUseOfVariable(model, call, cancellationToken) is { } use)
        {
            return (RefusalCodes.StructMutationPossible, $"`{use}` works on a copy that the method returns, and would work on the variable that the method reads instead.");
        }

        if (method.Model.GetConstantValue(method.Returned, cancellationToken).HasValue && RunTimeBinding.SeesWhetherConstant(model, call, cancellationToken))
        {
            return (RefusalCodes.BindingWouldChange, "The method returns a constant, and the call is in a dynamic operation, which converts a constant in more ways than another value at run time.");
        }

        if (model.Compilation != method.Model.Compilation)
        {
            return (RefusalCodes.UnsupportedConstruct, "The method is in another project, whose compiler options may differ.");
        }

        if (HasConditionalCallOfAnotherFile(call, method, cancellationToken))
        {
            return (RefusalCodes.ConditionalCall, "The method calls a `[Conditional]` method, and one of the two files defines symbols of its own, so the call might be compiled in only one of them.");
        }

        if (method.HasLambda() && FunctionAround(call).DescendantNodes().Any(node => node is GotoStatementSyntax))
        {
            return (RefusalCodes.CapturedVariable, "The method has a lambda, and the function around the call has a `goto`, which could run the inlined code again without making new variables for the lambda.");
        }

        var callerType = call.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault() is { } typeSyntax ? model.GetDeclaredSymbol(typeSyntax, cancellationToken) : null;
        return !SymbolEqualityComparer.Default.Equals(callerType, method.Symbol.ContainingType) && StaticInitialization.FindStaticConstructor(method.Symbol.ContainingType) is not null
            ? (RefusalCodes.InitializationOrder, "The method's type has a static constructor, and the call is what starts it.")
            : null;
    }

    static SyntaxNode FunctionAround(SyntaxNode node)
        => node.Ancestors().First(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or CompilationUnitSyntax);

    /// <summary>A `#define` counts in its own file only.</summary>
    static bool HasConditionalCallOfAnotherFile(InvocationExpressionSyntax call, InlinedMethod method, CancellationToken cancellationToken)
    {
        var trees = new[] { call.SyntaxTree, method.Declaration.SyntaxTree };
        return trees[0] != trees[1]
            && trees.Any(tree => tree.GetRoot(cancellationToken).DescendantTrivia().Any(trivia => trivia.GetStructure() is DefineDirectiveTriviaSyntax or UndefDirectiveTriviaSyntax))
            && method.Statements.SelectMany(statement => method.Model.GetOperation(statement, cancellationToken)!.DescendantsAndSelf()).OfType<IInvocationOperation>().Any(invocation => ConditionalMethods.IsConditional(invocation.TargetMethod));
    }

    /// <summary>What uses the returned value in place, and so would use the variable itself if the call were one.</summary>
    static SyntaxNode? FindUseOfVariable(SemanticModel model, InvocationExpressionSyntax call, CancellationToken cancellationToken)
        => model.GetOperation(call, cancellationToken) is { } value && (UnwrittenReferences.PassesVariable(value) || !StructCopies.OnlyReads(value)) ? value.Parent?.Syntax ?? call : null;

    static bool IsInNameOf(SemanticModel model, SyntaxNode name, CancellationToken cancellationToken)
        => name.Ancestors().OfType<InvocationExpressionSyntax>().Any(invocation => model.GetOperation(invocation, cancellationToken) is INameOfOperation);

    /// <summary>The arguments in written order, each with its parameter, or null if the call does not pass every parameter explicitly.</summary>
    static List<BoundArgument>? BindArguments(SemanticModel model, InvocationExpressionSyntax call, IMethodSymbol method, CancellationToken cancellationToken)
    {
        if (model.GetOperation(call, cancellationToken) is not IInvocationOperation operation || operation.Arguments.Length != method.Parameters.Length || call.ArgumentList.Arguments.Count != method.Parameters.Length)
        {
            return null;
        }

        var bound = new List<BoundArgument>();
        foreach (var argument in call.ArgumentList.Arguments)
        {
            var operationArgument = operation.Arguments.FirstOrDefault(candidate => argument.Span.Contains(candidate.Syntax.Span));
            if (operationArgument is not { ArgumentKind: ArgumentKind.Explicit, Parameter: { } parameter } || argument.RefKindKeyword.RawKind != 0)
            {
                return null;
            }

            bound.Add(new BoundArgument(argument, parameter));
        }

        return bound;
    }

    /// <summary>
    /// A variable of the caller that is passed for a parameter of the same name and type is used as it is, when nothing can change it while the method runs:
    /// the method does not assign the parameter, no other argument assigns the variable, and nothing else can reach it.
    /// </summary>
    static Dictionary<ISymbol, ISymbol> FindArgumentsUsedAsTheyAre(SemanticModel model, InvocationExpressionSyntax call, InlinedMethod method, List<BoundArgument> arguments, IReadOnlyDictionary<string, string> newLocalNames, CancellationToken cancellationToken)
    {
        var used = new Dictionary<ISymbol, ISymbol>(SymbolEqualityComparer.Default);
        var body = call.Ancestors().OfType<BlockSyntax>().Last();
        var isInFunction = body.Parent is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax;
        if (!isInFunction || model.AnalyzeDataFlow(body) is not { Succeeded: true } flow)
        {
            return used;
        }

        var reachable = flow.Captured.Concat(new LastingReferences(model, cancellationToken).FindVariables(body)).ToHashSet(SymbolEqualityComparer.Default);
        foreach (var (argument, parameter) in arguments)
        {
            if (argument.Expression is not IdentifierNameSyntax name
                || model.GetSymbolInfo(name, cancellationToken).Symbol is not { } variable
                || variable.Name != parameter.Name
                || newLocalNames.ContainsKey(parameter.Name)
                || !SymbolEqualityComparer.Default.Equals(TypeOfOrdinaryVariable(variable), parameter.Type)
                || reachable.Contains(variable)
                || IsPrimaryConstructorParameter(variable)
                || arguments.Any(other => other.Argument != argument && MayAssign(model, other.Argument.Expression, variable))
                || !method.OnlyReads(parameter, cancellationToken))
            {
                continue;
            }

            used[parameter] = variable;
        }

        return used;
    }

    static ITypeSymbol? TypeOfOrdinaryVariable(ISymbol variable) => variable switch
    {
        ILocalSymbol { RefKind: RefKind.None, IsConst: false } local => local.Type,
        IParameterSymbol { RefKind: RefKind.None } parameter => parameter.Type,
        _ => null,
    };

    static bool MayAssign(SemanticModel model, ExpressionSyntax expression, ISymbol variable)
        => model.AnalyzeDataFlow(expression) is not { Succeeded: true } flow || flow.WrittenInside.Contains(variable, SymbolEqualityComparer.Default) || expression.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(name => name.Identifier.ValueText == variable.Name && model.GetOperation(name) is { } use && StructCopies.MayWrite(use));

    static bool IsPrimaryConstructorParameter(ISymbol variable)
        => variable is IParameterSymbol && variable.DeclaringSyntaxReferences.Any(reference => reference.GetSyntax().Parent?.Parent is TypeDeclarationSyntax);
}

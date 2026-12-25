using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.InlineFunction;

/// <summary>
/// Inline Function: replaces one call of a static method with the method's returned expression.
/// Each argument is first assigned to a new local named after its parameter, in a statement just before the call's statement, so every argument is still evaluated once, in the same order.
/// The method must be static and non-generic, and its body must be only <c>return expression;</c> (or an expression body).
/// </summary>
public static class InlineFunctionRefactoring
{
    static readonly HashSet<string> NamesThatObserveTheCurrentMethod = new(StringComparer.Ordinal) { "GetCurrentMethod", "GetCallingAssembly", "GetExecutingAssembly", "StackTrace", "StackFrame" };

    static readonly Dictionary<string, string> RefusalCodesForErrors = new(StringComparer.Ordinal)
    {
        ["CS0128"] = RefusalCodes.NameCollision,
        ["CS0136"] = RefusalCodes.NameCollision,
        ["CS0841"] = RefusalCodes.NameCollision,
        ["CS0122"] = RefusalCodes.Inaccessible,
    };

    public static async Task<RefactoringResult> InlineAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (ExperimentalRefactorings.FindRefusal("Inline Function", experimental) is { } notAllowed)
        {
            return notAllowed;
        }

        if (await InputErrors.FindRefusalAsync(solution, [documentId], cancellationToken).ConfigureAwait(false) is { } inputRefusal)
        {
            return inputRefusal;
        }

        return await EveryCopy.RefactorAsync(
            solution,
            [documentId],
            (separated, copies) => InlineInOneCopyAsync(separated, copies[0], position, allowCallerInfoChanges, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    static async Task<RefactoringResult> InlineInOneCopyAsync(Solution solution, DocumentId documentId, int position, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var root = (await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false))!;
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));
        RefactoringResult Refuse(string code, string message) => RefactoringResult.Refuse(code, message, location);

        var call = FindCall(root, position);
        if (call is null || model.GetSymbolInfo(call, cancellationToken).Symbol is not IMethodSymbol method)
        {
            return Refuse(RefusalCodes.NoSymbol, "The cursor is not on the name of a call of a method.");
        }

        var callee = await FindCalleeAsync(solution, method, cancellationToken).ConfigureAwait(false);
        if (callee.Problem is { } calleeProblem)
        {
            return Refuse(calleeProblem.Code, calleeProblem.Message);
        }

        var (declaration, returned, calleeModel) = (callee.Declaration!, callee.Returned!, callee.Model!);
        if (FindProblemWithCall(model, call, method, returned, calleeModel, cancellationToken) is { } callProblem)
        {
            return Refuse(callProblem.Code, callProblem.Message);
        }

        var arguments = BindArguments(model, call, method, cancellationToken);
        if (arguments is null)
        {
            return Refuse(RefusalCodes.CallDoesNotBind, "The call does not pass every parameter as an ordinary argument, or can't be bound exactly.");
        }

        if (PlacementChecks.Find(model, new OperationEffects(model, document.Project.Solution, cancellationToken), call, call, location) is { } placementProblem)
        {
            return RefactoringResult.Refuse(placementProblem);
        }

        var statement = PlacementChecks.FindPlacement(model, call, location).Statement!;
        var edits = WriteEdits(text, documentId, call, statement, arguments, declaration, returned, calleeModel, cancellationToken);
        if (edits is null)
        {
            return Refuse(RefusalCodes.UnsupportedConstruct, "The method's expression has a construct that can't be copied and checked, such as `nameof`.");
        }

        var tree = root.SyntaxTree;

        // The names of the arguments go with the call: the new variables have the names of the parameters.
        TextSpan[] removed = [call.Expression.Span, .. call.ArgumentList.Arguments.Select(argument => argument.NameColon).OfType<NameColonSyntax>().Select(name => name.Span)];
        var configurationProblem = ConfigurationDependentCode.FindInMember(call, document.Project.Solution)
            ?? ConfigurationDependentCode.FindInMember(declaration, document.Project.Solution)
            ?? await ConfigurationDependentCode.FindRefusalAsync(document.Project, "the inlined body might convert differently there", cancellationToken).ConfigureAwait(false);
        if (configurationProblem is not null)
        {
            return RefactoringResult.Refuse(configurationProblem);
        }

        return await RewriteAndVerify.RunAsync(solution, edits, (name, _) => name.SyntaxTree == tree && removed.Any(span => span.Contains(name.Identifier.Span)), RefusalCodesForErrors, allowCallerInfoChanges, new InlinedCallVerifier(model, call, method, calleeModel, returned).Checks, cancellationToken).ConfigureAwait(false);
    }

    static InvocationExpressionSyntax? FindCall(SyntaxNode root, int position)
    {
        if (root.FindToken(position).Parent is not SimpleNameSyntax name)
        {
            return null;
        }

        ExpressionSyntax callee = name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : name;
        return callee.Parent is InvocationExpressionSyntax invocation && invocation.Expression == callee ? invocation : null;
    }

    static async Task<Callee> FindCalleeAsync(Solution solution, IMethodSymbol method, CancellationToken cancellationToken)
    {
        static Callee Refused(string code, string message) => new(new Problem(code, message), null, null, null);
        if (!method.IsStatic || method.MethodKind != MethodKind.Ordinary || method.IsGenericMethod || method.IsAsync || method.ReturnsVoid || method.ReturnsByRef || method.ReturnsByRefReadonly || method.IsExtensionMethod || method.IsExtern)
        {
            return Refused(RefusalCodes.NotStaticMethod, "The method is not an ordinary static, non-generic, non-async method that returns a value.");
        }

        if (method.DeclaringSyntaxReferences.Length != 1 || method.PartialImplementationPart is not null || method.PartialDefinitionPart is not null || method.GetAttributes().Length > 0)
        {
            return Refused(RefusalCodes.NotStaticMethod, "The method is partial, declared in more than one place, or has attributes, which could change what a call does.");
        }

        if (method.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken) is not MethodDeclarationSyntax { Modifiers: var modifiers } declaration || modifiers.Any(SyntaxKind.UnsafeKeyword))
        {
            return Refused(RefusalCodes.NotStaticMethod, "The method is not declared by an ordinary method declaration, or is unsafe.");
        }

        var returned = declaration.ExpressionBody?.Expression ?? (declaration.Body is { Statements: [ReturnStatementSyntax { Expression: { } expression }] } ? expression : null);
        if (returned is null)
        {
            return Refused(RefusalCodes.UnsupportedBody, "The method's body is not just `return expression;` or an expression body.");
        }

        var calleeDocument = solution.GetDocument(declaration.SyntaxTree);
        return calleeDocument is null
            ? Refused(RefusalCodes.NotStaticMethod, "The method is not declared in a document of the workspace.")
            : new Callee(null, declaration, returned, (await calleeDocument.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!);
    }

    static Problem? FindProblemWithCall(SemanticModel model, InvocationExpressionSyntax call, IMethodSymbol method, ExpressionSyntax returned, SemanticModel calleeModel, CancellationToken cancellationToken)
    {
        if (method.Parameters.Any(parameter => parameter.RefKind != RefKind.None || parameter.IsParams || parameter.HasExplicitDefaultValue || parameter.ScopedKind != ScopedKind.None || parameter.GetAttributes().Length > 0))
        {
            return new Problem(RefusalCodes.NotOrdinaryParameter, "A parameter is `ref`, `out`, `in`, `params`, `scoped`, optional or has attributes.");
        }

        if (returned.DescendantNodesAndSelf().Any(node => node is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or QueryExpressionSyntax or CheckedExpressionSyntax))
        {
            return new Problem(RefusalCodes.UnsupportedConstruct, "The expression has a lambda, local function, query or `checked` expression.");
        }

        if (returned.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(name => NamesThatObserveTheCurrentMethod.Contains(name.Identifier.ValueText)))
        {
            return new Problem(RefusalCodes.MethodIdentityObservable, "The expression looks at the current method or the call stack.");
        }

        var info = calleeModel.GetTypeInfo(returned, cancellationToken);
        if (info.Type is null || !SymbolEqualityComparer.Default.Equals(info.Type, info.ConvertedType) || !SymbolEqualityComparer.Default.Equals(info.Type, method.ReturnType))
        {
            return new Problem(RefusalCodes.TargetTypedExpression, "The expression is converted to the method's return type, so it would mean something else where the call is.");
        }

        if (ExpressionTrees.IsInsideExpressionTreeOrQuery(model, call, cancellationToken))
        {
            return new Problem(RefusalCodes.ExpressionTreeOrQuery, "The call is inside an expression tree or a query expression.");
        }

        if (call.Ancestors().Any(ancestor => ancestor is CheckedExpressionSyntax or CheckedStatementSyntax))
        {
            return new Problem(RefusalCodes.ArithmeticContext, "The call is inside `checked` or `unchecked`, which does not cover the method's body now, and would cover it after the change.");
        }

        if (UnwrittenReferences.IsVariable(calleeModel.GetOperation(returned, cancellationToken)) && FindUseOfVariable(model, call, cancellationToken) is { } use)
        {
            return new Problem(RefusalCodes.StructMutationPossible, $"`{use}` works on a copy that the method returns, and would work on the variable that the method reads instead.");
        }

        if (calleeModel.GetConstantValue(returned, cancellationToken).HasValue && RunTimeBinding.SeesWhetherConstant(model, call, cancellationToken))
        {
            return new Problem(RefusalCodes.BindingWouldChange, "The method returns a constant, and the call is in a dynamic operation, which converts a constant in more ways than another value at run time.");
        }

        var callerProject = model.Compilation;
        var calleeProject = calleeModel.Compilation;
        if (callerProject != calleeProject)
        {
            return new Problem(RefusalCodes.UnsupportedConstruct, "The method is in another project, whose compiler options may differ.");
        }

        var callerType = call.Ancestors().OfType<TypeDeclarationSyntax>().FirstOrDefault() is { } typeSyntax ? model.GetDeclaredSymbol(typeSyntax, cancellationToken) : null;
        if (!SymbolEqualityComparer.Default.Equals(callerType, method.ContainingType) && StaticInitialization.FindStaticConstructor(method.ContainingType) is not null)
        {
            return new Problem(RefusalCodes.InitializationOrder, "The method's type has a static constructor, and the call is what starts it.");
        }

        return null;
    }

    /// <summary>What uses the returned value in place, and so would use the variable itself if the call were one.</summary>
    static SyntaxNode? FindUseOfVariable(SemanticModel model, InvocationExpressionSyntax call, CancellationToken cancellationToken)
        => model.GetOperation(call, cancellationToken) is { } value && (UnwrittenReferences.PassesVariable(value) || !StructCopies.OnlyReads(value)) ? value.Parent?.Syntax ?? call : null;

    /// <summary>The arguments in written order, each with its parameter, or null if the call does not pass every parameter explicitly.</summary>
    static List<(ArgumentSyntax Argument, IParameterSymbol Parameter)>? BindArguments(SemanticModel model, InvocationExpressionSyntax call, IMethodSymbol method, CancellationToken cancellationToken)
    {
        if (model.GetOperation(call, cancellationToken) is not IInvocationOperation operation || operation.Arguments.Length != method.Parameters.Length || call.ArgumentList.Arguments.Count != method.Parameters.Length)
        {
            return null;
        }

        var bound = new List<(ArgumentSyntax, IParameterSymbol)>();
        foreach (var argument in call.ArgumentList.Arguments)
        {
            var operationArgument = operation.Arguments.FirstOrDefault(candidate => candidate.Syntax == argument);
            if (operationArgument is not { ArgumentKind: ArgumentKind.Explicit, Parameter: { } parameter } || argument.RefKindKeyword.RawKind != 0)
            {
                return null;
            }

            bound.Add((argument, parameter));
        }

        return bound;
    }

    static List<SourceEdit>? WriteEdits(SourceText text, DocumentId documentId, InvocationExpressionSyntax call, StatementSyntax statement, List<(ArgumentSyntax Argument, IParameterSymbol Parameter)> arguments, MethodDeclarationSyntax declaration, ExpressionSyntax returned, SemanticModel calleeModel, CancellationToken cancellationToken)
    {
        var line = text.Lines.GetLineFromPosition(statement.SpanStart);
        var indentation = text.ToString(TextSpan.FromBounds(line.Start, statement.SpanStart));
        if (indentation.Trim().Length > 0)
        {
            return null;
        }

        var lineBreak = line.EndIncludingLineBreak == line.End ? "\n" : text.ToString(TextSpan.FromBounds(line.End, line.EndIncludingLineBreak));
        var locals = new List<SourcePiece>();
        foreach (var (argument, parameter) in arguments)
        {
            var parameterSyntax = declaration.ParameterList.Parameters.Single(candidate => candidate.Identifier.ValueText == parameter.Name);
            var typePieces = RepeatedCode.Pieces([.. parameterSyntax.Type!.DescendantTokens()], calleeModel, declaration, AnchorFor, 0, new RepeatedCode.CopyOptions(false, true, true), cancellationToken);
            if (typePieces is null)
            {
                return null;
            }

            locals.AddRange(typePieces);
            locals.Add(new LiteralPiece(" "));
            locals.Add(new DeclarationPiece(parameterSyntax.Identifier.Text, AnchorFor(parameter)));
            locals.Add(new LiteralPiece(" = "));
            locals.Add(new CopyPiece(documentId, argument.Expression.Span));
            locals.Add(new LiteralPiece(";" + lineBreak + indentation));
        }

        var expression = RepeatedCode.Pieces([.. returned.DescendantTokens()], calleeModel, declaration, AnchorFor, 0, new RepeatedCode.CopyOptions(false, true, true), cancellationToken);
        if (expression is null)
        {
            return null;
        }

        var needsParentheses = NeedsParentheses(returned, call);
        var replacement = new List<SourcePiece>();
        if (call.SpanStart == statement.SpanStart)
        {
            replacement.AddRange(locals);
        }

        replacement.AddRange(needsParentheses ? [new LiteralPiece("("), .. expression, new LiteralPiece(")")] : expression);
        var edits = new List<SourceEdit> { SourceEdit.Replace(documentId, call.Span, [.. replacement]) };
        if (call.SpanStart != statement.SpanStart)
        {
            edits.Add(SourceEdit.Insert(documentId, statement.SpanStart, [.. locals]));
        }

        return edits;
    }

    internal static string AnchorFor(ISymbol symbol) => "inline-function-" + symbol.Name;

    static bool NeedsParentheses(ExpressionSyntax returned, InvocationExpressionSyntax call)
    {
        if (returned is LiteralExpressionSyntax or IdentifierNameSyntax or MemberAccessExpressionSyntax or InvocationExpressionSyntax or ParenthesizedExpressionSyntax or ElementAccessExpressionSyntax or TypeOfExpressionSyntax or DefaultExpressionSyntax)
        {
            return false;
        }

        return call.Parent is not (ArgumentSyntax or EqualsValueClauseSyntax or ReturnStatementSyntax or ArrowExpressionClauseSyntax or ExpressionStatementSyntax or ParenthesizedExpressionSyntax);
    }

    record Problem(string Code, string Message);

    record Callee(Problem? Problem, MethodDeclarationSyntax? Declaration, ExpressionSyntax? Returned, SemanticModel? Model);
}

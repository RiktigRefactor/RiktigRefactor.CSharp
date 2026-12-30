using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Text;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.ExtractObjectFromArguments;

/// <summary>
/// Extract Object from Arguments (Introduce Parameter Object): groups some contiguous parameters of a method into a new public record declared after the method's type,
/// replaces them with one parameter of that type, reads them in the body as members of it, and builds the record from the same argument expressions at every call.
/// </summary>
public static class ExtractObjectFromArgumentsRefactoring
{
    const string TypeAnchor = "extract-object-type";

    static readonly Dictionary<string, string> RefusalCodesForErrors = new(StringComparer.Ordinal)
    {
        ["CS0101"] = RefusalCodes.NameCollision,
        ["CS0102"] = RefusalCodes.NameCollision,
        ["CS0111"] = RefusalCodes.NameCollision,
        ["CS0128"] = RefusalCodes.NameCollision,
        ["CS0136"] = RefusalCodes.NameCollision,
    };

    public static async Task<RefactoringResult> ExtractAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        IReadOnlyList<string> parameterNames,
        string typeName,
        string? parameterName = null,
        bool experimental = false,
        bool allowCallerInfoChanges = false,
        CancellationToken cancellationToken = default)
    {
        if (ExperimentalRefactorings.FindRefusal("Extract Object from Arguments", experimental) is { } notAllowed)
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
            (separated, copies) => ExtractInOneCopyAsync(separated, copies[0], position, parameterNames, typeName, parameterName, allowCallerInfoChanges, cancellationToken),
            cancellationToken).ConfigureAwait(false);
    }

    static async Task<RefactoringResult> ExtractInOneCopyAsync(Solution solution, DocumentId documentId, int position, IReadOnlyList<string> parameterNames, string typeName, string? parameterName, bool allowCallerInfoChanges, CancellationToken cancellationToken)
    {
        var document = solution.GetDocument(documentId) ?? throw new ArgumentException("Document not in solution.", nameof(documentId));
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var location = Ranges.FromSpan(document.FilePath ?? document.Name, text, new TextSpan(position, 0));
        RefactoringResult Refuse(string code, string message) => RefactoringResult.Refuse(code, message, location);

        var newParameterName = parameterName ?? MethodTargets.LocalNameFor(typeName);
        if (!NewNameLookups.IsPlainIdentifier(typeName) || !NewNameLookups.IsPlainIdentifier(newParameterName))
        {
            return Refuse(RefusalCodes.InvalidIdentifier, "The type name or the parameter name is not a valid identifier, or is a keyword.");
        }

        var symbol = await SymbolFinder.FindSymbolAtPositionAsync(document, position, cancellationToken).ConfigureAwait(false);
        if (symbol is not IMethodSymbol { MethodKind: MethodKind.Ordinary } method || SymbolIdentity.Normalize(method) is not IMethodSymbol definition)
        {
            return Refuse(RefusalCodes.NoSymbol, "The cursor is not on a method or a call of one.");
        }

        if ((await MemberLookups.FindAsync(solution, definition, cancellationToken).ConfigureAwait(false) ?? await NewNameLookups.FindAsync(solution, typeName, cancellationToken).ConfigureAwait(false)) is { } lookup)
        {
            return RefactoringResult.Refuse(lookup);
        }

        var plan = await PlanAsync(solution, definition, parameterNames, cancellationToken).ConfigureAwait(false);
        if (plan.Problem is { } problem)
        {
            return Refuse(problem.Code, problem.Message);
        }

        var edits = await WriteEditsAsync(solution, plan, typeName, newParameterName, cancellationToken).ConfigureAwait(false);
        if (edits.Problem is { } editsProblem)
        {
            return Refuse(editsProblem.Code, editsProblem.Message);
        }

        var removedNames = edits.RemovedNames;
        var result = await RewriteAndVerify.RunAsync(solution, edits.Edits!, [], (name, _) => removedNames.Any(removed => removed.Tree == name.SyntaxTree && removed.Span.Contains(name.Identifier.Span)), RefusalCodesForErrors, allowCallerInfoChanges, [], cancellationToken).ConfigureAwait(false);
        return WithUnseenCallerWarnings(result, definition);
    }

    private static RefactoringResult WithUnseenCallerWarnings(RefactoringResult result, IMethodSymbol definition)
    {
        return result
            .WithWarnings(FrameworkUse.FindWarnings(definition))
            .WithWarnings(OutsideVisibility.FindWarnings([definition], "where its calls are not updated, and would no longer compile or, in a compiled assembly, find it"));
    }

    static string MemberNameFor(string parameterName)
    {
        var trimmed = parameterName.TrimStart('_');
        return trimmed.Length == 0 ? string.Empty : char.ToUpperInvariant(trimmed[0]) + trimmed[1..];
    }

    static async Task<Plan> PlanAsync(Solution solution, IMethodSymbol method, IReadOnlyList<string> parameterNames, CancellationToken cancellationToken)
    {
        static Plan Refused(string code, string message) => new(new CallSites.Problem(code, message), null!, [], [], null!);
        if (await FindMethodProblemAsync(solution, method, cancellationToken).ConfigureAwait(false) is { } methodProblem)
        {
            return Refused(methodProblem.Code, methodProblem.Message);
        }

        var declaration = (MethodDeclarationSyntax)method.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken);
        var containingType = (TypeDeclarationSyntax)declaration.Parent!;
        var grouped = new List<IParameterSymbol>();
        foreach (var name in parameterNames)
        {
            if (method.Parameters.FirstOrDefault(parameter => parameter.Name == name) is not { } parameter)
            {
                return Refused(RefusalCodes.NoSuchParameter, $"The method has no parameter named `{name}`.");
            }

            grouped.Add(parameter);
        }

        if (grouped.Count == 0 || grouped.Distinct(SymbolEqualityComparer.Default).Count() != grouped.Count)
        {
            return Refused(RefusalCodes.NoSuchParameter, "Name at least one parameter, each once.");
        }

        if (grouped.Any(parameter => parameter.RefKind != RefKind.None || parameter.IsParams || parameter.HasExplicitDefaultValue || parameter.ScopedKind != ScopedKind.None || parameter.Type.IsRefLikeType || parameter.GetAttributes().Length > 0 || !NewNameLookups.IsPlainIdentifier(parameter.Name) || MemberNameFor(parameter.Name).Length == 0))
        {
            return Refused(RefusalCodes.NotOrdinaryParameter, "A parameter is `ref`, `out`, `in`, `params`, `scoped`, optional, a `ref struct`, has attributes, or has a name that can't become a member name.");
        }

        var indexes = grouped.Select(parameter => method.Parameters.IndexOf(parameter)).Order().ToList();
        if (indexes.Zip(indexes.Skip(1), (first, second) => second - first).Any(gap => gap != 1))
        {
            return Refused(RefusalCodes.NonContiguousParameters, "The parameters are not next to each other, so arguments written between them would be reordered.");
        }

        var ordered = indexes.Select(index => method.Parameters[index]).ToList();
        var (calls, callProblem) = await CallSites.FindAsync(solution, method, cancellationToken).ConfigureAwait(false);
        return callProblem is not null
            ? new Plan(callProblem, null!, [], [], null!)
            : new Plan(null, declaration, ordered, calls!, containingType);
    }

    static async Task<Problem?> FindMethodProblemAsync(Solution solution, IMethodSymbol method, CancellationToken cancellationToken)
    {
        if (method.DeclaringSyntaxReferences.Length != 1 || method.PartialImplementationPart is not null || method.PartialDefinitionPart is not null || method.IsExtern || method.IsExtensionMethod)
        {
            return new Problem(RefusalCodes.NotInstanceMethod, "The method is partial, extern, an extension method, or declared in more than one place.");
        }

        if (method.IsVirtual || method.IsAbstract || method.IsOverride || method.ExplicitInterfaceImplementations.Length > 0 || await MethodTargets.ImplementsInterfaceMemberAsync(solution, method, cancellationToken).ConfigureAwait(false))
        {
            return new Problem(RefusalCodes.DynamicDispatch, "The method is virtual, abstract, an override, or implements an interface member, so the hierarchy would have to change together.");
        }

        if (MethodRoles.FindRole(method) is { } role)
        {
            return new Problem(role.Code, role.Message);
        }

        if (method.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken) is not MethodDeclarationSyntax { Parent: TypeDeclarationSyntax and not InterfaceDeclarationSyntax })
        {
            return new Problem(RefusalCodes.NotInstanceMethod, "The method is not declared in a class, struct or record.");
        }

        return null;
    }

    static async Task<Written> WriteEditsAsync(Solution solution, Plan plan, string typeName, string parameterName, CancellationToken cancellationToken)
    {
        var declaration = plan.Declaration;
        var documentId = solution.GetDocumentId(declaration.SyntaxTree)!;
        var document = solution.GetDocument(documentId)!;
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
        var parameterSyntaxes = plan.Grouped.Select(parameter => declaration.ParameterList.Parameters.Single(candidate => candidate.Identifier.ValueText == parameter.Name)).ToList();
        var first = parameterSyntaxes[0];
        var last = parameterSyntaxes[^1];
        var parameterAnchor = "extract-object-parameter";
        string MemberAnchor(IParameterSymbol parameter) => "extract-object-member-" + parameter.Name;
        var edits = new List<SourceEdit>();
        var removed = new List<(SyntaxTree Tree, TextSpan Span)>();
        Written Failed(string code, string message) => new(new Problem(code, message), null, removed);

        var signatureSpan = TextSpan.FromBounds(first.SpanStart, last.Span.End);
        edits.Add(SourceEdit.Replace(documentId, signatureSpan, new NamePiece(typeName, new BindsToDeclaration(TypeAnchor)), new LiteralPiece(" "), new DeclarationPiece(parameterName, parameterAnchor)));

        var bodyProblem = ReplaceBodyUses(model, declaration, plan.Grouped, parameterName, parameterAnchor, MemberAnchor, documentId, edits, removed, cancellationToken);
        if (bodyProblem is not null)
        {
            return Failed(bodyProblem.Value.Code, bodyProblem.Value.Message);
        }

        foreach (var call in plan.Calls)
        {
            var callDocumentId = solution.GetDocumentId(call.Invocation.SyntaxTree)!;
            var arguments = plan.Grouped.Select(parameter => CallSites.ExplicitArgumentFor(call, parameter)).ToList();
            if (arguments.Any(argument => argument is null))
            {
                return Failed(RefusalCodes.CallDoesNotBind, "A call does not pass every grouped parameter as an ordinary argument.");
            }

            var list = call.Invocation.ArgumentList.Arguments;
            var positions = arguments.Select(argument => list.IndexOf(argument!)).Order().ToList();
            if (positions.Zip(positions.Skip(1), (a, b) => b - a).Any(gap => gap != 1))
            {
                return Failed(RefusalCodes.NonContiguousParameters, "A call writes arguments between the grouped ones, so they would be reordered.");
            }

            var range = TextSpan.FromBounds(list[positions[0]].SpanStart, list[positions[^1]].Span.End);
            edits.Add(SourceEdit.Replace(callDocumentId, range, new LiteralPiece("new "), new NamePiece(typeName, new BindsToDeclaration(TypeAnchor)), new LiteralPiece("("), new CopyPiece(callDocumentId, range), new LiteralPiece(")")));
            foreach (var (argument, parameter) in arguments.Zip(plan.Grouped))
            {
                if (argument!.NameColon is { } nameColon)
                {
                    edits.Add(SourceEdit.Replace(callDocumentId, nameColon.Name.Span, new NamePiece(MemberNameFor(parameter.Name), new BindsToDeclaration(MemberAnchor(parameter)))));
                    removed.Add((nameColon.SyntaxTree, nameColon.Name.Span));
                }
            }
        }

        edits.Add(InsertRecord(text, documentId, plan, typeName, parameterSyntaxes, MemberAnchor));
        return new Written(null, edits, removed);
    }

    static (string Code, string Message)? ReplaceBodyUses(SemanticModel model, MethodDeclarationSyntax declaration, List<IParameterSymbol> grouped, string parameterName, string parameterAnchor, Func<IParameterSymbol, string> memberAnchor, DocumentId documentId, List<SourceEdit> edits, List<(SyntaxTree Tree, TextSpan Span)> removed, CancellationToken cancellationToken)
    {
        var body = declaration.Body ?? (SyntaxNode?)declaration.ExpressionBody;
        var mayKeepReferences = new Lazy<bool>(() => new UnsafeCodeReach(model.Compilation, cancellationToken).MayUseUnsafeCode(model.Compilation.Assembly));
        foreach (var name in body?.DescendantNodes().OfType<IdentifierNameSyntax>() ?? [])
        {
            var parameter = grouped.FirstOrDefault(candidate => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, candidate));
            if (parameter is null)
            {
                continue;
            }

            var isWrite = IsWritten(name);
            if (isWrite)
            {
                return (RefusalCodes.ParameterAssigned, "The body assigns, passes by reference, or takes the address of a grouped parameter.");
            }

            if (model.GetOperation(name, cancellationToken) is { } use && StructCopies.MayWrite(use))
            {
                return (RefusalCodes.StructMutationPossible, $"`{name.Parent}` may change the struct in a grouped parameter, and would change a copy of the record's property instead.");
            }

            if (mayKeepReferences.Value && model.GetOperation(name, cancellationToken) is { } passed && UnwrittenReferences.PassesVariable(passed))
            {
                return (RefusalCodes.StructMutationPossible, $"`{name.Parent}` gets a reference to a grouped parameter, and unsafe code could change the parameter through it, but not the record's property.");
            }

            if (name.Ancestors().OfType<InvocationExpressionSyntax>().Any(invocation => invocation.Expression is IdentifierNameSyntax { Identifier.ValueText: "nameof" })
                || name.Parent is AnonymousObjectMemberDeclaratorSyntax { NameEquals: null }
                || (name.Parent is ArgumentSyntax { NameColon: null, Parent: TupleExpressionSyntax }))
            {
                return (RefusalCodes.NameSpelledByCode, "A grouped parameter is named by `nameof`, or its name is inferred as a member or tuple element name.");
            }

            edits.Add(SourceEdit.Replace(documentId, name.Span, new NamePiece(parameterName, new BindsToDeclaration(parameterAnchor)), new LiteralPiece("."), new NamePiece(MemberNameFor(parameter.Name), new BindsToDeclaration(memberAnchor(parameter)))));
            removed.Add((name.SyntaxTree, name.Span));
        }

        return null;
    }

    static bool IsWritten(IdentifierNameSyntax name) => name.Ancestors().OfType<AssignmentExpressionSyntax>().Any(assignment => assignment.Left.Span.Contains(name.Span))
                || name.Parent is PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.PreIncrementExpression or (int)SyntaxKind.PreDecrementExpression or (int)SyntaxKind.AddressOfExpression }
                    or PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.PostIncrementExpression or (int)SyntaxKind.PostDecrementExpression }
                    or ArgumentSyntax { RefKindKeyword.RawKind: not (int)SyntaxKind.None }
                    or RefExpressionSyntax;

    static SourceEdit InsertRecord(SourceText text, DocumentId documentId, Plan plan, string typeName, List<ParameterSyntax> parameterSyntaxes, Func<IParameterSymbol, string> memberAnchor)
    {
        var typeLine = text.Lines.GetLineFromPosition(plan.ContainingType.SpanStart);
        var lineBreak = typeLine.EndIncludingLineBreak == typeLine.End ? "\n" : text.ToString(TextSpan.FromBounds(typeLine.End, typeLine.EndIncludingLineBreak));
        var lineText = text.ToString(typeLine.Span);
        var indentation = lineText[..(lineText.Length - lineText.TrimStart().Length)];
        var pieces = new List<SourcePiece> { new LiteralPiece(lineBreak + lineBreak + indentation + "public record "), new DeclarationPiece(typeName, TypeAnchor), new LiteralPiece("(") };
        for (var index = 0; index < parameterSyntaxes.Count; index++)
        {
            if (index > 0)
            {
                pieces.Add(new LiteralPiece(", "));
            }

            pieces.Add(new CopyPiece(documentId, parameterSyntaxes[index].Type!.Span));
            pieces.Add(new LiteralPiece(" "));
            pieces.Add(new DeclarationPiece(MemberNameFor(plan.Grouped[index].Name), memberAnchor(plan.Grouped[index])));
        }

        pieces.Add(new LiteralPiece(");"));
        return SourceEdit.Insert(documentId, plan.ContainingType.Span.End, [.. pieces]);
    }

    record Problem(string Code, string Message);

    record Plan(CallSites.Problem? Problem, MethodDeclarationSyntax Declaration, List<IParameterSymbol> Grouped, List<CallSites.Call> Calls, TypeDeclarationSyntax ContainingType);

    record Written(Problem? Problem, List<SourceEdit>? Edits, List<(SyntaxTree Tree, TextSpan Span)> RemovedNames);
}

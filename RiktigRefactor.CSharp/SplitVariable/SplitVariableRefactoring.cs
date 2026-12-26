using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Extraction;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;
using RiktigRefactor.CSharp.Rewriting;

namespace RiktigRefactor.CSharp.SplitVariable;

/// <summary>Split Variable: gives one assignment of a local variable, and the reads that only that assignment reaches, a new variable.</summary>
public static class SplitVariableRefactoring
{
    const string Anchor = "variable";

    public static Task<RefactoringResult> SplitAsync(
        Solution solution,
        DocumentId documentId,
        int position,
        string newName,
        bool experimental = false,
        CancellationToken cancellationToken = default)
        => ExperimentalRefactorings.FindRefusal("Split Variable", experimental) is { } refusal
            ? Task.FromResult(refusal)
            : EveryProject.RefactorAsync(
                solution,
                documentId,
                (oneProject, copy) => SplitInOneProjectAsync(oneProject, copy, position, newName, cancellationToken),
                cancellationToken);

    /// <summary>True for the target of `name = value`, which gives the variable another value without reading it.</summary>
    public static bool IsWhollyAssigned(IdentifierNameSyntax name) => name.Parent is AssignmentExpressionSyntax { RawKind: (int)SyntaxKind.SimpleAssignmentExpression } assignment && assignment.Left == name;

    static async Task<RefactoringResult> SplitInOneProjectAsync(Solution solution, DocumentId documentId, int position, string newName, CancellationToken cancellationToken)
    {
        var context = await CursorContext.ReadAsync(solution, documentId, position, cancellationToken).ConfigureAwait(false);
        if (!NewNameLookups.IsPlainIdentifier(newName))
        {
            return RefactoringResult.Refuse(context.RefuseAtCursor(RefusalCodes.InvalidIdentifier, $"`{newName}` is not a valid identifier, or is a word with a meaning."));
        }

        if (context.Root.FindToken(position).Parent is not IdentifierNameSyntax target || !IsWhollyAssigned(target) || target.Parent!.Parent is not ExpressionStatementSyntax statement)
        {
            return RefactoringResult.Refuse(context.RefuseAtCursor(RefusalCodes.NoSymbol, "The cursor is not on the variable of an assignment statement `name = value;`."));
        }

        var problem = FindProblemWithPlace(context, target, statement, cancellationToken) ?? await context.FindUnsupportedWorkspaceAsync(cancellationToken).ConfigureAwait(false);
        if (problem is not null)
        {
            return RefactoringResult.Refuse(problem);
        }

        var variable = context.Model.GetSymbolInfo(target, cancellationToken).Symbol!;
        var function = FunctionAround(target);
        var uses = function.DescendantNodes().OfType<IdentifierNameSyntax>()
            .Where(name => name.Identifier.ValueText == variable.Name && SymbolEqualityComparer.Default.Equals(context.Model.GetSymbolInfo(name, cancellationToken).Symbol, variable))
            .ToList();
        if (FindProblemWithUses(context, uses, function, cancellationToken) is { } useProblem)
        {
            return RefactoringResult.Refuse(useProblem);
        }

        if (AssignmentReach.Find(context.Model, variable, (AssignmentExpressionSyntax)statement.Expression, cancellationToken) is not { } reach)
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(statement, RefusalCodes.UnsupportedConstruct, "The compiler can't tell which code runs after this assignment."));
        }

        var reads = uses.Where(use => reach.GetValueOrDefault(use).HasFlag(AssignmentReach.Values.OfAssignment)).ToList();
        if (reads.Select(read => FindProblemWithRead(context.Model, statement, read, reach[read], cancellationToken)).FirstOrDefault(found => found is not null) is { } readProblem)
        {
            return RefactoringResult.Refuse(readProblem);
        }

        if (WriteType(context.Model, variable, statement, cancellationToken) is not { } type)
        {
            return RefactoringResult.Refuse(CursorContext.RefuseAt(target, RefusalCodes.TypeNotNameable, $"The type of `{variable.Name}` can't be written, and `var` would mean another type here."));
        }

        var edits = new List<SourceEdit> { SourceEdit.Replace(documentId, target.Span, [.. type, new LiteralPiece(" "), new DeclarationPiece(newName, Anchor)]) };
        edits.AddRange(reads.Select(read => SourceEdit.Replace(documentId, read.Span, new NamePiece(newName, new BindsToDeclaration(Anchor)))));
        var renamed = reads.Append(target).Select(name => name.Span).ToHashSet();
        var verifier = new SplitVerifier(context, variable, statement);
        var result = await RewriteAndVerify.RunAsync(
            solution,
            edits,
            (name, _) => name.SyntaxTree == context.Root.SyntaxTree && renamed.Contains(name.Span),
            allowCallerInfoChanges: false,
            RewriteAndVerify.NoFurtherChecks with { FindProblemAsync = verifier.FindProblemAsync },
            cancellationToken).ConfigureAwait(false);

        // The specification has no option to change what a call sees of the variable's name.
        return result with { Reasons = [.. result.Reasons.Select(reason => reason.Code == RefusalCodes.CallerInfo ? reason with { Code = RefusalCodes.NameSpelledByCode, Suggestion = "Write the text that the call gets as an argument first." } : reason)] };
    }

    static SyntaxNode FunctionAround(SyntaxNode node)
        => node.Ancestors().First(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or CompilationUnitSyntax);

    static RefusalReason? FindProblemWithPlace(CursorContext context, IdentifierNameSyntax target, ExpressionStatementSyntax statement, CancellationToken cancellationToken)
    {
        var function = FunctionAround(target);
        var isOfFunction = context.Model.GetSymbolInfo(target, cancellationToken).Symbol switch
        {
            ILocalSymbol { IsRef: false } local => local.DeclaringSyntaxReferences is [var declaration] && declaration.GetSyntax(cancellationToken) is VariableDeclaratorSyntax declarator && FunctionAround(declarator) == function,
            IParameterSymbol { RefKind: RefKind.None } parameter => parameter.DeclaringSyntaxReferences is [var declaration] && declaration.GetSyntax(cancellationToken) is var syntax && syntax.Parent?.Parent is not TypeDeclarationSyntax && FunctionOf(syntax) == function,
            _ => false,
        };
        if (!isOfFunction)
        {
            return CursorContext.RefuseAt(target, RefusalCodes.NotLocalVariable, $"`{target}` is not a variable that this function declares in a statement, or one of its ordinary parameters.");
        }

        if (statement.Parent is not (BlockSyntax or SwitchSectionSyntax or GlobalStatementSyntax))
        {
            return CursorContext.RefuseAt(statement, RefusalCodes.UnsupportedPlace, "A variable can't be declared here: the assignment is the body of another statement, or has a label.");
        }

        return ConfigurationDependentCode.FindInMember(target, context.Document.Project.Solution)
            ?? OtherConfigurations.FindDifference(context.Root, [statement], cancellationToken);
    }

    static SyntaxNode? FunctionOf(SyntaxNode parameter)
        => parameter.Ancestors().FirstOrDefault(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or BaseMethodDeclarationSyntax);

    /// <summary>Refuses what could read or write the variable at another time than where the function names it, and what reads its name.</summary>
    static RefusalReason? FindProblemWithUses(CursorContext context, IReadOnlyList<IdentifierNameSyntax> uses, SyntaxNode function, CancellationToken cancellationToken)
    {
        foreach (var use in uses)
        {
            if (NestedFunctions.IsInsideOne(use, function))
            {
                return CursorContext.RefuseAt(use, RefusalCodes.CapturedVariable, $"A lambda, local function or query uses `{use}`, and can run at any time.");
            }

            if (use.Parent is ArgumentSyntax { Parent.Parent: InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } } call } && context.Model.GetConstantValue(call, cancellationToken).HasValue)
            {
                return CursorContext.RefuseAt(use, RefusalCodes.NameSpelledByCode, $"`nameof` makes a string of the name `{use}`.");
            }

            if (!IsWhollyAssigned(use) && VariableUses.Classify(context.Model, use, cancellationToken) == VariableUses.Use.MayMakeReference)
            {
                return CursorContext.RefuseAt(use, RefusalCodes.RefOrPointerAcrossBoundary, $"This may make a reference or a pointer to `{use}`, through which other code reads or writes it.");
            }
        }

        return null;
    }

    /// <summary>Refuses a use that the new variable can't take the place of.</summary>
    static RefusalReason? FindProblemWithRead(SemanticModel model, ExpressionStatementSyntax statement, IdentifierNameSyntax read, AssignmentReach.Values values, CancellationToken cancellationToken)
    {
        if (VariableUses.Classify(model, read, cancellationToken) != VariableUses.Use.Reads)
        {
            return CursorContext.RefuseAt(read, RefusalCodes.VariableMayChange, $"`{read}` may change here, before its next assignment, so it would not only have the value of the assignment.");
        }

        if (values != AssignmentReach.Values.OfAssignment)
        {
            return CursorContext.RefuseAt(read, RefusalCodes.ValueMayReachOtherUses, $"`{read}` may have the value of the assignment here, or another one.");
        }

        if (IsReceiverAssignedInCall(model, read, cancellationToken))
        {
            return CursorContext.RefuseAt(read, RefusalCodes.ValueMayReachOtherUses, $"The call gets a reference to `{read}`, and sees the value that the same expression assigns to it.");
        }

        if (GivesNameToMember(model, read, cancellationToken))
        {
            return CursorContext.RefuseAt(read, RefusalCodes.NameSpelledByCode, $"A member of an anonymous type or a tuple gets the name `{read}` from the variable.") with { Suggestion = $"Write the name first, as in `new {{ {read} = {read} }}` or `({read}: {read}, ...)`." };
        }

        var scope = statement.Parent is GlobalStatementSyntax global ? global.Parent! : statement.Parent!;
        return read.SpanStart < statement.Span.End || !scope.Span.Contains(read.Span)
            ? CursorContext.RefuseAt(read, RefusalCodes.ValueMayReachOtherUses, $"`{read}` has the value of the assignment here, where the new variable would not be in scope.")
            : null;
    }

    /// <summary>The declared type of the variable, and not that of the value, which could give another overload or conversion.</summary>
    static IReadOnlyList<SourcePiece>? WriteType(SemanticModel model, ISymbol variable, ExpressionStatementSyntax statement, CancellationToken cancellationToken)
    {
        var type = variable is ILocalSymbol local ? local.Type : ((IParameterSymbol)variable).Type;
        var written = variable.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken) switch
        {
            VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax declaration } => declaration.Type,
            ParameterSyntax parameter => parameter.Type,
            _ => null,
        };
        if (written is ScopedTypeSyntax scoped)
        {
            return [new LiteralPiece($"{scoped.ScopedKeyword} "), new TypePiece(scoped.Type.ToString(), model.GetTypeInfo(scoped.Type, cancellationToken).Type!)];
        }

        if (written is { IsVar: false })
        {
            return [new TypePiece(written.ToString(), model.GetTypeInfo(written, cancellationToken).Type!)];
        }

        var value = ((AssignmentExpressionSyntax)statement.Expression).Right;
        if (written is not null && SymbolEqualityComparer.Default.Equals(model.GetSpeculativeTypeInfo(value.SpanStart, value, SpeculativeBindingOption.BindAsExpression).Type, type))
        {
            var isAnnotated = type.IsReferenceType && model.GetNullableContext(statement.SpanStart).AnnotationsEnabled();
            return [new TypePiece("var", isAnnotated ? type.WithNullableAnnotation(NullableAnnotation.Annotated) : type)];
        }

        var name = type.ToMinimalDisplayString(model, statement.SpanStart, ExtractedCodeText.TypeFormat);
        var meant = model.GetSpeculativeTypeInfo(statement.SpanStart, SyntaxFactory.ParseTypeName(name), SpeculativeBindingOption.BindAsTypeOrNamespace).Type;
        return SymbolEqualityComparer.Default.Equals(meant, type) ? [new TypePiece(name, meant!)] : null;
    }

    /// <summary>
    /// A member of a struct gets a reference to the variable, and reads it after the arguments have run, as in `x.CompareTo(x = 5)`.
    /// </summary>
    static bool IsReceiverAssignedInCall(SemanticModel model, IdentifierNameSyntax read, CancellationToken cancellationToken)
    {
        if (model.GetTypeInfo(read, cancellationToken).Type is { IsReferenceType: true })
        {
            return false;
        }

        ExpressionSyntax used = read;
        while (used.Parent is ParenthesizedExpressionSyntax or PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.SuppressNullableWarningExpression })
        {
            used = (ExpressionSyntax)used.Parent;
        }

        var isReceiver = used.Parent is MemberAccessExpressionSyntax or ElementAccessExpressionSyntax or ConditionalAccessExpressionSyntax;
        return isReceiver && read.Ancestors().TakeWhile(ancestor => ancestor is not (StatementSyntax or AnonymousFunctionExpressionSyntax)).Last()
            .DescendantNodes().OfType<IdentifierNameSyntax>()
            .Any(other => other != read && other.Identifier.ValueText == read.Identifier.ValueText && ReferencesPassed.IsWrittenOrReferenced(other));
    }

    /// <summary>True if a member of an anonymous type or of a tuple gets its name from the variable.</summary>
    static bool GivesNameToMember(SemanticModel model, IdentifierNameSyntax read, CancellationToken cancellationToken)
        => read.Parent is AnonymousObjectMemberDeclaratorSyntax { NameEquals: null }
            || (read.Parent is ArgumentSyntax { NameColon: null, Parent: TupleExpressionSyntax tuple } element && KeepsName(model, tuple, tuple.Arguments.IndexOf(element), read.Identifier.ValueText, cancellationToken));

    static bool KeepsName(SemanticModel model, TupleExpressionSyntax tuple, int index, string name, CancellationToken cancellationToken)
    {
        var info = model.GetTypeInfo(tuple, cancellationToken);
        return info.Type is INamedTypeSymbol { IsTupleType: true } type
            && type.TupleElements[index].Name == name
            && (info.ConvertedType is not INamedTypeSymbol { IsTupleType: true } converted || converted.TupleElements[index].Name == name);
    }
}

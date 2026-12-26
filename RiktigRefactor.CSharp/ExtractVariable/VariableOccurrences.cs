using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.ExtractVariable;

/// <summary>
/// Decides whether one evaluation of an expression, before the statement of the first occurrence, can stand for the evaluation at each of the others.
/// Each must be where the variable is assigned, and nothing in between may change the value, or be unknown to leave it alone.
/// </summary>
public class VariableOccurrences(SemanticModel model, Solution solution, OccurrenceOptions options, Func<SyntaxNode, FileRange> where, CancellationToken cancellationToken)
{
    readonly OperationEffects _effects = new(model, solution, cancellationToken);

    /// <summary>The occurrences that `allOccurrences` asks for: all in the innermost function around the selection that has a body with statements.</summary>
    public static IReadOnlyList<ExpressionSyntax> FindAll(ExpressionSyntax selection, SemanticModel model, CancellationToken cancellationToken)
        => ScopeOf(selection) is { } scope ? new SameExpressions(model, cancellationToken).In(scope, selection) : [];

    /// <summary>A warning for each expression that stays, though a reader could take it for an occurrence.</summary>
    public IEnumerable<Warning> WarnAboutResembling(ExpressionSyntax selection)
        => new SameExpressions(model, cancellationToken).Resembling(ScopeOf(selection)!, selection)
            .Select(expression => new Warning(WarningCodes.SimilarExpressionLeft, $"`{ShortText.Of(expression)}` looks like the expression, but stays: a name in it means something else, or its operands are the other way around.", where(expression)));

    /// <summary>The body of the innermost function around the selection that has one with statements.</summary>
    public static SyntaxNode? ScopeOf(ExpressionSyntax selection)
        => selection.Ancestors().FirstOrDefault(node => node is BlockSyntax { Parent: BaseMethodDeclarationSyntax or AccessorDeclarationSyntax or LocalFunctionStatementSyntax or AnonymousFunctionExpressionSyntax });

    /// <summary>Every reason why the variable can't replace the occurrences, of which <paramref name="first"/> is the one that it is assigned at.</summary>
    /// <param name="first">The occurrence whose evaluation is moved to the new variable.</param>
    /// <param name="statement">The statement of <paramref name="first"/>, directly in a block.</param>
    /// <param name="others">The other occurrences.</param>
    public Answer Check(ExpressionSyntax first, StatementSyntax statement, IReadOnlyList<ExpressionSyntax> others)
    {
        List<RefusalReason> misplaced = [.. others.Select(other => FindProblemWithPlace(first, statement, other) is { } problem ? NotSupported(problem, other) : null).OfType<RefusalReason>()];
        if (misplaced.Count > 0)
        {
            return new Answer(misplaced, false);
        }

        var block = (BlockSyntax)statement.Parent!;
        var inPlace = others.Where(other => !NestedFunctions.IsInsideOne(other, block)).Append(first).ToList();
        var elsewhere = others.Except(inPlace).ToList();
        var middle = new CodeInTheMiddle(statement, inPlace);
        var value = ValueOf(first, block);
        var reasons = FindVariableChanges(first, statement, middle, elsewhere.Count > 0).ToList();
        if (!value.IsProven && !options.AllowFewerEvaluations)
        {
            reasons.Add(new RefusalReason(RefusalCodes.ValueNotStable, "Evaluating the expression once may not give what evaluating it at each occurrence does: it can run code, or make another object each time.", where(first), null));
        }

        if (value.CanChange || value.IsFixedOnlyMeanwhile)
        {
            reasons.AddRange(elsewhere.Select(other => NotSupported("This occurrence is in a function that can run at another time, when the expression may have another value.", other)));
        }

        // Another thread writes what is volatile, at any time.
        if (options.All && FindReadOfOtherThreads(first) is { } read)
        {
            reasons.Add(Changes($"`{ShortText.Of(read)}` is read in the way that is for values which another thread changes, so it can change between the first occurrence and the last.", read));
        }

        // Where the caller chose the occurrences, the option also accepts what may change an object in between.
        var harmful = value.CanChange ? middle.OperationsOf(model, cancellationToken).Where(operation => !HarmlessOperations.Contain(operation, this._effects)).Select(operation => operation.Syntax).Distinct().ToList() : [];
        var isChangeAllowed = options is { AllowFewerEvaluations: true, All: false };
        if (!isChangeAllowed)
        {
            reasons.AddRange(WithoutNested(harmful).Select(change => Changes($"`{ShortText.Of(change)}` runs between the first occurrence and the last, and is not known to leave the value as it is.", change)));
        }

        return new Answer([.. reasons.OrderBy(reason => (reason.Location!.Start.Line, reason.Location.Start.Column))], !value.IsProven || (isChangeAllowed && harmful.Count > 0));
    }

    static IEnumerable<SyntaxNode> WithoutNested(IReadOnlyList<SyntaxNode> nodes)
        => nodes.Where(node => !nodes.Any(other => other != node && other.Span.Contains(node.Span) && (other.Span != node.Span || other.Contains(node))));

    /// <summary>Whether the expression gives the same value and object each time, and whether something besides the variables in it can change that.</summary>
    Value ValueOf(ExpressionSyntax expression, BlockSyntax block)
    {
        if (WrittenOperations.Of(model, SameExpressions.WithoutParentheses(expression), cancellationToken) is not { } operation)
        {
            return new Value(false, true, false);
        }

        // While the function waits, a constructor can go on and write a readonly field.
        var meanwhile = block.DescendantNodes().Any(node => node is AwaitExpressionSyntax) ? block : (SyntaxNode)expression;
        var isWaiting = meanwhile == block || block.DescendantNodes().Any(node => node is YieldStatementSyntax);
        var fixedFields = isWaiting ? [] : operation.DescendantsAndSelf().Where(IsFixedStaticField).ToHashSet();
        var effects = operation.DescendantsAndSelf().Where(part => !fixedFields.Contains(part)).Aggregate(Effects.None, (all, part) => all | this._effects.WithoutOperands(part, meanwhile));
        var makesObject = operation.DescendantsAndSelf().Any(MakesObject) && operation.Type is not { IsValueType: true, SpecialType: not SpecialType.None };
        var declares = expression.DescendantNodesAndSelf().Any(node => node is VariableDesignationSyntax);
        var isProven = !effects.HasFlag(Effects.RunsCode) && !effects.HasFlag(Effects.Unknown) && !makesObject && !declares;

        // The variables in it are looked at apart.
        var readsMemory = operation.DescendantsAndSelf().Any(read => read is not (ILocalReferenceOperation or IParameterReferenceOperation) && this._effects.WithoutOperands(read, meanwhile).HasFlag(Effects.ReadsMemory));
        return new Value(isProven, !isProven || readsMemory, fixedFields.Count > 0);
    }

    /// <summary>
    /// True for a `static readonly` field of a type whose values can't change. The first read can initialize the class, and the others find that done.
    /// Only the static constructor and the initializers of the class write the field, and while they call a function, they wait for it.
    /// </summary>
    bool IsFixedStaticField(IOperation operation)
        => operation is IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true, IsVolatile: false } field }
            && HarmlessOperations.IsOfLanguage(field.Type)
            && !operation.Syntax.Ancestors().Any(ancestor => ancestor is ConstructorDeclarationSyntax constructor && constructor.Modifiers.Any(SyntaxKind.StaticKeyword))
            && field.ContainingType.DeclaringSyntaxReferences.All(part => IsNeverLent(field, part.GetSyntax(cancellationToken)));

    /// <summary>A static constructor can lend a reference to the field to a call, which can keep it.</summary>
    bool IsNeverLent(IFieldSymbol field, SyntaxNode type)
        => model.Compilation.ContainsSyntaxTree(type.SyntaxTree)
            && !ConfigurationDependentCode.IsIn(type.SyntaxTree, solution, cancellationToken)
            && type.DescendantNodes().OfType<IdentifierNameSyntax>()
                .Where(name => name.Identifier.ValueText == field.Name)
                .Select(name => name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : (ExpressionSyntax)name)
                .All(use => !ReferencesPassed.IsWrittenOrReferenced(use) || use.Parent is AssignmentExpressionSyntax);

    ExpressionSyntax? FindReadOfOtherThreads(ExpressionSyntax expression)
        => expression.DescendantNodesAndSelf().OfType<ExpressionSyntax>().FirstOrDefault(part => model.GetSymbolInfo(part, cancellationToken).Symbol switch
        {
            IFieldSymbol field => field.IsVolatile,
            IMethodSymbol method => method.ContainingType?.ToDisplayString() is "System.Threading.Volatile" or "System.Threading.Interlocked" || method.Name == "VolatileRead",
            _ => false,
        });

    static bool MakesObject(IOperation operation)
        => operation is IArrayCreationOperation or IDelegateCreationOperation or IAnonymousFunctionOperation
            || (operation is IBinaryOperation { ConstantValue.HasValue: false } binary && OperationEffects.IsStringConcatenation(binary))
            || operation is IInterpolatedStringOperation { ConstantValue.HasValue: false }
            || (operation is IConversionOperation conversion && conversion.GetConversion().IsBoxing);

    static RefusalReason NotSupported(string message, FileRange place) => new(RefusalCodes.OccurrenceNotSupported, message, place, null);

    RefusalReason NotSupported(string message, SyntaxNode place) => NotSupported(message, where(place));

    RefusalReason Changes(string message, SyntaxNode place) => new(RefusalCodes.VariableMayChange, message, where(place), null);

    IEnumerable<RefusalReason> FindVariableChanges(ExpressionSyntax first, StatementSyntax statement, CodeInTheMiddle middle, bool isInFunction)
    {
        var variables = first.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>()
            .Select(name => model.GetSymbolInfo(name, cancellationToken).Symbol)
            .Where(symbol => symbol is ILocalSymbol { IsConst: false } or IParameterSymbol or IRangeVariableSymbol && !IsDeclaredIn(symbol, first) && !IsNameOfArgument(symbol, first))
            .Distinct(SymbolEqualityComparer.Default);
        foreach (var variable in variables)
        {
            var changes = this._effects.UsesOf(variable!).ChangesAfter(statement, middle.HasWrite, isInFunction);
            if (changes is null)
            {
                yield return Changes($"`{variable!.Name}` can be changed in a way that the tool does not follow, such as through a reference to it.", first);
            }

            foreach (var change in changes ?? [])
            {
                yield return Changes($"`{variable!.Name}`, which the expression reads, may be changed here.", change);
            }
        }
    }

    static bool IsDeclaredIn(ISymbol symbol, SyntaxNode expression)
        => symbol.DeclaringSyntaxReferences is [var reference] && reference.SyntaxTree == expression.SyntaxTree && expression.Span.Contains(reference.Span);

    /// <summary>The name in `f(size: 1)` is that of a parameter of what is called, which has no value here.</summary>
    bool IsNameOfArgument(ISymbol symbol, SyntaxNode expression)
        => symbol is IParameterSymbol && expression.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>()
            .Where(name => SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, symbol))
            .All(name => name.Parent is NameColonSyntax);

    /// <summary>Finds why the variable can't stand for one occurrence, whatever its value is.</summary>
    string? FindProblemWithPlace(ExpressionSyntax first, StatementSyntax statement, ExpressionSyntax other)
    {
        if (other.SpanStart < statement.SpanStart || !other.Ancestors().Contains(statement.Parent))
        {
            return "The variable does not reach this occurrence: it is before the statement that assigns the variable, or outside its block, such as in another branch.";
        }

        if (ExpressionTrees.IsInsideExpressionTreeOrQuery(model, other, cancellationToken))
        {
            return "This occurrence is inside an expression tree or a query expression.";
        }

        if (FindPlaceForNoVariable(other) is { } place)
        {
            return $"This occurrence is {place}, where a variable can't stand.";
        }

        if ((ExtractVariableRefactoring.FindProblemWithValue(model, other, where(other)) ?? ExtractVariableRefactoring.FindProblemWithUse(model, other, where(other))) is { } problem)
        {
            return problem.Message;
        }

        if (!SymbolEqualityComparer.IncludeNullability.Equals(TypeOf(first), TypeOf(other)) || CheckingAround(first) != CheckingAround(other))
        {
            return "This occurrence has another type, or its arithmetic is checked differently.";
        }

        // The variable is one, where each evaluation gave a new copy, so nothing may change it.
        return MayChangeCopy(first) || MayChangeCopy(other)
            ? "The value is a struct, and one of its uses may change the copy that it gets, which the other uses would then see."
            : null;
    }

    ITypeSymbol? TypeOf(ExpressionSyntax expression) => model.GetTypeInfo(expression, cancellationToken).Type?.WithNullableAnnotation(NullableAnnotation.None);

    bool MayChangeCopy(ExpressionSyntax use)
        => TypeOf(use) is not { IsReferenceType: true } and var type
            && !HarmlessOperations.IsOfLanguage(type)
            && VariableUses.Classify(model, SameExpressions.WithoutParentheses(use), cancellationToken) != VariableUses.Use.Reads;

    static SyntaxKind? CheckingAround(SyntaxNode node)
        => node.Ancestors().FirstOrDefault(ancestor => ancestor is CheckedStatementSyntax or CheckedExpressionSyntax)?.Kind() switch
        {
            SyntaxKind.CheckedStatement or SyntaxKind.CheckedExpression => SyntaxKind.CheckedKeyword,
            SyntaxKind.UncheckedStatement or SyntaxKind.UncheckedExpression => SyntaxKind.UncheckedKeyword,
            _ => null,
        };

    static string? FindPlaceForNoVariable(ExpressionSyntax occurrence)
    {
        var outer = ReferencesPassed.WithParenthesesAround(occurrence);
        var direct = outer.Parent switch
        {
            AssignmentExpressionSyntax assignment when assignment.Left == outer => "the target of a compound assignment",
            PostfixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.PostIncrementExpression or (int)SyntaxKind.PostDecrementExpression }
                or PrefixUnaryExpressionSyntax { RawKind: (int)SyntaxKind.PreIncrementExpression or (int)SyntaxKind.PreDecrementExpression } => "the target of an increment or decrement",
            ExpressionStatementSyntax => "a whole statement",
            BinaryExpressionSyntax { RawKind: (int)SyntaxKind.IsExpression } test when test.Right == outer => "in a pattern",
            _ => null,
        };
        return direct ?? outer.Ancestors().TakeWhile(ancestor => ancestor is not BlockSyntax).Select(ancestor => ancestor switch
        {
            InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "nameof" }, ArgumentList: var arguments } when arguments.Span.Contains(outer.Span) => "in `nameof`",
            PatternSyntax => "in a pattern",
            CaseSwitchLabelSyntax or GotoStatementSyntax => "in the label of a `case`",
            AttributeSyntax => "in an attribute",
            ParameterSyntax => "the default value of a parameter",
            LocalDeclarationStatementSyntax { IsConst: true } => "in the value of a constant",
            _ => null,
        }).FirstOrDefault(place => place is not null);
    }

    /// <param name="IsProven">Whether each evaluation gives the same as long as nothing that the expression reads is changed.</param>
    /// <param name="CanChange">Whether code that assigns none of the variables in the expression can change the value.</param>
    /// <param name="IsFixedOnlyMeanwhile">Whether the value can be another one when the function has returned, since the class was not initialized when it ran.</param>
    record Value(bool IsProven, bool CanChange, bool IsFixedOnlyMeanwhile);

    /// <param name="Reasons">Why the occurrences can't be replaced; none if they can.</param>
    /// <param name="IsAssumed">Whether that relies on the caller, who allowed it.</param>
    public record Answer(IReadOnlyList<RefusalReason> Reasons, bool IsAssumed);
}

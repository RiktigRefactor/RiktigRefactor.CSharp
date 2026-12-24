using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.IfStatements;
using RiktigRefactor.CSharp.Protocol;

namespace RiktigRefactor.CSharp.ChainExclusiveIfs;

/// <summary>
/// Proves that a variable keeps its value while a statement runs, by allowing only uses of it that can't change it then:
/// reads of its value, and, in the function itself and outside the statement, assignments and <c>out</c> arguments whose reference can't outlive the call.
/// </summary>
public static class UnchangedVariable
{
    public static RefusalReason? FindProblem(SemanticModel model, ISymbol variable, StatementSyntax statement, CancellationToken cancellationToken)
    {
        var function = model.GetEnclosingSymbol(statement.SpanStart, cancellationToken);
        if (!SymbolEqualityComparer.Default.Equals(variable.ContainingSymbol, function) || variable is ILocalSymbol { IsRef: true } or IParameterSymbol { RefKind: not RefKind.None })
        {
            return CursorContext.RefuseAt(statement, RefusalCodes.NotLocalVariable, $"`{variable.Name}` is a reference, or a variable of another function or of a primary constructor, so other code could change it.");
        }

        var body = function!.DeclaringSyntaxReferences[0].GetSyntax(cancellationToken);
        if (TriviaInside.LeftOutCodeMentions(body, variable.Name))
        {
            return CursorContext.RefuseAt(statement, RefusalCodes.PreprocessorRegion, $"Code of the function that this configuration leaves out mentions `{variable.Name}`, and could change it in another.");
        }

        return FindDeclarationProblem(model, variable, cancellationToken)
            ?? body.DescendantNodes().OfType<IdentifierNameSyntax>()
                .Where(name => name.Identifier.ValueText == variable.Name && SymbolEqualityComparer.Default.Equals(model.GetSymbolInfo(name, cancellationToken).Symbol, variable))
                .Where(name => !IsAllowed(model, name, body, statement, cancellationToken))
                .Select(name => CursorContext.RefuseAt(name, RefusalCodes.VariableMayChange, $"`{variable.Name}` could change between the conditions, because of how it is used here."))
                .FirstOrDefault();
    }

    /// <summary>An <c>out var</c> argument, and a positional pattern, declare the variable and pass a reference to it at once.</summary>
    static RefusalReason? FindDeclarationProblem(SemanticModel model, ISymbol variable, CancellationToken cancellationToken)
        => variable.DeclaringSyntaxReferences.Select(reference => reference.GetSyntax(cancellationToken))
            .Where(declaration => MayKeepReference(model, declaration, cancellationToken))
            .Select(declaration => CursorContext.RefuseAt(declaration, RefusalCodes.VariableMayChange, $"The call that declares `{variable.Name}` could keep a reference to it."))
            .FirstOrDefault();

    static bool MayKeepReference(SemanticModel model, SyntaxNode declaration, CancellationToken cancellationToken)
        => declaration.Parent is DeclarationExpressionSyntax { Parent: ArgumentSyntax argument }
            ? !IsCallThatForgetsReference(model.GetOperation(argument, cancellationToken))
            : declaration is SingleVariableDesignationSyntax variable && ReferencesPassed.MayOutliveDeconstruct(model, variable, cancellationToken);

    static bool IsAllowed(SemanticModel model, IdentifierNameSyntax name, SyntaxNode function, StatementSyntax statement, CancellationToken cancellationToken)
    {
        if (model.GetOperation(name, cancellationToken) is not { } use || ReferencesPassed.IsReferenceTaken(name) || UnwrittenReferences.MayPassReference(model, use) || IsInExpressionTree(use))
        {
            return false;
        }

        return IsRead(use) || (IsAssignment(use) && !statement.Span.Contains(name.Span) && !NestedFunctions.IsInsideOne(name, function));
    }

    /// <summary>An expression tree has the variable itself in it, which code can take out to build an assignment from.</summary>
    static bool IsInExpressionTree(IOperation use)
    {
        for (var operation = use.Parent; operation is not null; operation = operation.Parent)
        {
            if (operation is IAnonymousFunctionOperation { Parent: not IDelegateCreationOperation })
            {
                return true;
            }
        }

        return false;
    }

    static bool IsRead(IOperation use) => use.Parent switch
    {
        IArgumentOperation argument => argument.Parameter?.RefKind == RefKind.None,
        ISimpleAssignmentOperation assignment => assignment.Value == use && !assignment.IsRef,
        ICompoundAssignmentOperation assignment => assignment.Value == use,
        ICoalesceAssignmentOperation assignment => assignment.Value == use,
        IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => !declarator.Symbol.IsRef,
        IInvocationOperation call => call.Instance == use && IsOwnMember(call.TargetMethod, use) && !call.TargetMethod.ReturnsByRef && !call.TargetMethod.ReturnsByRefReadonly,
        IPropertyReferenceOperation property => property.Instance == use && IsOwnMember(property.Property, use),
        IConditionalOperation conditional => !conditional.IsRef,
        ITupleOperation tuple => !IsDeconstructionTarget(tuple),
        IConversionOperation or IBinaryOperation or IUnaryOperation or ICoalesceOperation or IConditionalAccessOperation => true,
        IReturnOperation or IInterpolationOperation or INameOfOperation or IIsPatternOperation or IIsTypeOperation => true,
        ISwitchOperation or ISwitchExpressionOperation or ISwitchExpressionArmOperation => true,
        IArrayElementReferenceOperation or IArrayCreationOperation or IArrayInitializerOperation or IForEachLoopOperation => true,
        _ => false,
    };

    /// <summary>A member of a built-in type only reads its receiver; a member that an extension block or an extension method adds gets it as an argument.</summary>
    static bool IsOwnMember(ISymbol member, IOperation receiver)
    {
        var declaring = member.ContainingType.OriginalDefinition;
        return SymbolEqualityComparer.Default.Equals(declaring, receiver.Type!.OriginalDefinition)
            || declaring.SpecialType is SpecialType.System_Object or SpecialType.System_ValueType or SpecialType.System_Enum;
    }

    static bool IsAssignment(IOperation use) => use.Parent switch
    {
        ISimpleAssignmentOperation assignment => assignment.Target == use && !assignment.IsRef,
        ICompoundAssignmentOperation assignment => assignment.Target == use,
        ICoalesceAssignmentOperation assignment => assignment.Target == use,
        IIncrementOrDecrementOperation => true,
        ITupleOperation tuple => IsDeconstructionTarget(tuple),
        IDeconstructionAssignmentOperation => true,
        IArgumentOperation argument => IsCallThatForgetsReference(argument),
        _ => false,
    };

    static bool IsCallThatForgetsReference(IOperation? operation)
        => operation is IArgumentOperation { Parameter.RefKind: RefKind.Out } argument && !ReferencesPassed.MayOutliveCall(argument);

    static bool IsDeconstructionTarget(ITupleOperation tuple) => tuple.Parent switch
    {
        ITupleOperation outer => IsDeconstructionTarget(outer),
        IDeconstructionAssignmentOperation assignment => assignment.Target == tuple,
        IForEachLoopOperation loop => loop.LoopControlVariable == tuple,
        _ => false,
    };
}

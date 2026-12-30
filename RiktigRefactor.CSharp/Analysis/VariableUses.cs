using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Decides whether a local or parameter can change only where the code assigns it by name.
/// It can also change through a reference to it, so every use must be one that is known not to make a reference that lasts; any other use counts as making one.
/// The operations that can use one are those of <see cref="ReviewedOperations.ReadingVariables"/>.
/// </summary>
public class VariableUses
{
    readonly SemanticModel _model;
    readonly ISymbol _variable;
    readonly CancellationToken _cancellationToken;
    readonly List<SyntaxNode> _writes = [];
    readonly bool _isPlain;
    SyntaxNode? _declaration;

    public VariableUses(SemanticModel model, ISymbol variable, CancellationToken cancellationToken)
    {
        this._model = model;
        this._variable = variable;
        this._cancellationToken = cancellationToken;
        this._isPlain = FindUses();
    }

    /// <summary>What a use does with the variable.</summary>
    public enum Use
    {
        /// <summary>It reads the value, and nothing else.</summary>
        Reads,

        /// <summary>It can change the variable while it runs, but not later.</summary>
        Writes,

        /// <summary>It gives a call a reference to the variable, which the call can't keep, but can write through at any time while it runs, also in what it calls.</summary>
        Lends,

        /// <summary>It can make a reference that other code changes the variable through, or is not known.</summary>
        MayMakeReference,
    }

    bool HasGoto { get; set; }

    /// <summary>
    /// Gets a value indicating whether the variable has only the value that it is declared with.
    /// A `goto` can run the declaration again without a new variable for what captures it.
    /// </summary>
    bool IsNeverWritten => this._writes.Count == 0 && !HasGoto && this._declaration is ParameterSyntax or VariableDeclaratorSyntax or ForEachStatementSyntax;

    /// <summary>
    /// True if running <paramref name="code"/> can't change the variable for the code next to it.
    /// The function that has <paramref name="code"/> waits while it runs, so only what is in <paramref name="code"/>, or in a function that it can call, can write the variable then.
    /// Where that function captures the variable, the variable's own function can go on meanwhile, so then nothing may write it at all.
    /// </summary>
    public bool IsUnchangedBy(SyntaxNode code)
        => this._isPlain
            && !code.Span.Contains(this._declaration!.Span)
            && !this._writes.Any(write => code.Span.Contains(write.Span))
            && (FunctionAround(code.Parent) == FunctionAround(this._declaration) ? !this._writes.Any(IsInOtherFunction) : IsNeverWritten);

    /// <summary>
    /// True if the variable keeps the value it has at <paramref name="declaration"/> for the uses of the variable declared there, which are all in <paramref name="scope"/>.
    /// </summary>
    /// <param name="isUsedInOtherFunction">Whether a use is in a function that can run after <paramref name="scope"/>.</param>
    public bool KeepsValueIn(SyntaxNode scope, SyntaxNode declaration, bool isUsedInOtherFunction)
        => this._isPlain
            && (isUsedInOtherFunction || IsInOtherFunction(declaration)
                ? IsNeverWritten
                : !this._writes.Any(write => IsInOtherFunction(write) || scope.Span.Contains(write.Span)));

    /// <summary>What may change the variable after its value was taken and before the last use of that value.</summary>
    /// <param name="use">Where the value is taken.</param>
    /// <param name="isInMiddle">Whether code next to it can run in between.</param>
    /// <param name="isUsedInOtherFunction">Whether a use of the value is in a function that can run at another time.</param>
    /// <returns>The changes, or null if a reference to the variable can change it anywhere.</returns>
    public IReadOnlyList<SyntaxNode>? ChangesAfter(SyntaxNode use, Func<SyntaxNode, bool> isInMiddle, bool isUsedInOtherFunction)
    {
        if (!this._isPlain)
        {
            return null;
        }

        if (!isUsedInOtherFunction && !IsInOtherFunction(use))
        {
            return [.. this._writes.Where(write => IsInOtherFunction(write) || isInMiddle(write))];
        }

        return IsNeverWritten || this._writes.Count > 0 ? this._writes : null;
    }

    bool IsInOtherFunction(SyntaxNode node) => FunctionAround(node) != FunctionAround(this._declaration);

    bool FindUses()
    {
        if (this._variable.DeclaringSyntaxReferences is not [var reference] || reference.SyntaxTree != this._model.SyntaxTree)
        {
            return false;
        }

        var declaration = reference.GetSyntax(this._cancellationToken);
        this._declaration = declaration;
        if (!IsPlainDeclaration(declaration))
        {
            return false;
        }

        var scope = (SyntaxNode?)declaration.Ancestors().OfType<MemberDeclarationSyntax>().FirstOrDefault(member => member is not GlobalStatementSyntax)
            ?? declaration.SyntaxTree.GetRoot(this._cancellationToken);
        HasGoto = scope.DescendantNodes().Any(node => node is GotoStatementSyntax);
        foreach (var name in scope.DescendantNodes().OfType<IdentifierNameSyntax>().Where(IsVariable))
        {
            switch (Classify(this._model, name, this._cancellationToken))
            {
                case Use.MayMakeReference:
                    return false;
                case Use.Writes or Use.Lends:
                    this._writes.Add(name);
                    break;
            }
        }

        return true;
    }

    bool IsPlainDeclaration(SyntaxNode declaration) => declaration switch
    {
        ParameterSyntax => this._variable is IParameterSymbol { RefKind: RefKind.None, ContainingSymbol: IMethodSymbol } && declaration.Parent?.Parent is not TypeDeclarationSyntax,
        VariableDeclaratorSyntax { Parent.Parent: LocalDeclarationStatementSyntax or ForStatementSyntax or UsingStatementSyntax }
            => this._variable is ILocalSymbol { IsRef: false } local && (!local.IsUsing || local.Type.IsReferenceType),
        ForEachStatementSyntax => this._variable is ILocalSymbol { IsRef: false },
        CatchDeclarationSyntax => true,
        SingleVariableDesignationSyntax variable when IsInPattern(variable) => !ReferencesPassed.MayOutliveDeconstruct(this._model, variable, this._cancellationToken),
        SingleVariableDesignationSyntax { Parent: DeclarationExpressionSyntax { Parent: ArgumentSyntax argument } }
            => argument.Parent is TupleExpressionSyntax
                || (this._model.GetOperation(argument, this._cancellationToken) is IArgumentOperation { Parent: { } call } passed && !References.MayKeep(this._model.Compilation, call, passed.Parameter)),

        // The `Deconstruct` that `var (a, b) = value` calls gets other variables, whose values are then assigned to these.
        SingleVariableDesignationSyntax { Parent: ParenthesizedVariableDesignationSyntax } => true,
        _ => false,
    };

    static bool IsInPattern(SingleVariableDesignationSyntax variable)
        => variable.Ancestors().First(ancestor => ancestor is not VariableDesignationSyntax) is PatternSyntax;

    bool IsVariable(IdentifierNameSyntax name)
        => name.Identifier.ValueText == this._variable.Name
            && SymbolEqualityComparer.Default.Equals(this._model.GetSymbolInfo(name, this._cancellationToken).Symbol, this._variable);

    /// <summary>A query's clauses are lambdas, though they don't look like it.</summary>
    static SyntaxNode? FunctionAround(SyntaxNode? node)
        => node?.AncestorsAndSelf().FirstOrDefault(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or QueryExpressionSyntax);

    /// <param name="name">A use of a local, a parameter or a field.</param>
    public static Use Classify(SemanticModel model, ExpressionSyntax name, CancellationToken cancellationToken)
        => model.GetOperation(name, cancellationToken) is { } operation ? Classify(operation, model.Compilation) : Use.MayMakeReference;

    static Use Classify(IOperation variable, Compilation compilation)
    {
        var syntax = variable.Syntax is ExpressionSyntax expression ? ReferencesPassed.WithParenthesesAround(expression) : variable.Syntax;
        if (syntax.Parent is RefExpressionSyntax || variable.Parent is not { } parent || !ReviewedOperations.ReadingVariables.ContainsKey(parent.Kind))
        {
            return Use.MayMakeReference;
        }

        return parent switch
        {
            // Only a part of a struct is used, and what happens to it happens to the variable.
            IFieldReferenceOperation field when variable.Type is { IsReferenceType: false } => Classify(field, compilation),
            IConversionOperation conversion when conversion.GetConversion().IsIdentity => Classify(conversion, compilation),
            ITupleOperation tuple when IsTargetOfDeconstruction(tuple) => Use.Writes,
            IArgumentOperation { Parent: { } call } argument => ClassifyArgument(argument, call, compilation),
            IInvocationOperation invocation when invocation.Instance == variable => ClassifyReceiver(variable, invocation, invocation.TargetMethod.IsReadOnly, compilation),
            IPropertyReferenceOperation property when property.Instance == variable
                => ClassifyReceiver(variable, property, (property.Property.GetMethod?.IsReadOnly ?? true) && (property.Property.SetMethod?.IsReadOnly ?? true), compilation),
            _ when IsWrittenBy(parent, variable) => Use.Writes,
            _ when IsReadBy(parent, variable) => Use.Reads,
            _ => Use.MayMakeReference,
        };
    }

    static bool IsTargetOfDeconstruction(ITupleOperation tuple) => tuple.Parent switch
    {
        IDeconstructionAssignmentOperation assignment => assignment.Target == tuple,
        ITupleOperation around => IsTargetOfDeconstruction(around),
        _ => false,
    };

    static Use ClassifyArgument(IArgumentOperation argument, IOperation call, Compilation compilation)
    {
        if (argument.Parameter is not { } parameter)
        {
            return Use.MayMakeReference;
        }

        if (parameter.RefKind == RefKind.None)
        {
            return Use.Reads;
        }

        return References.MayKeep(compilation, call, parameter) ? Use.MayMakeReference : Use.Lends;
    }

    /// <summary>A member of a struct gets a reference to it, and so does a member that an <c>extension(ref T)</c> block adds to any value.</summary>
    static Use ClassifyReceiver(IOperation variable, IOperation call, bool isReadOnlyMember, Compilation compilation)
    {
        var extended = References.MemberOf(call)?.ContainingType?.ExtensionParameter;
        if (extended is null ? variable.Type is { IsReferenceType: true } || IsPrimitive(variable.Type) : extended.RefKind == RefKind.None)
        {
            return Use.Reads;
        }

        if (References.MayKeep(compilation, call, extended))
        {
            return Use.MayMakeReference;
        }

        var isUnchanged = extended is null && (isReadOnlyMember || variable.Type is { IsReadOnly: true });
        return isUnchanged ? Use.Reads : Use.Lends;
    }

    /// <summary>Older versions of .NET do not declare these as <c>readonly</c>, though none of their members changes them. A nullable value is not one: it calls the members of the value in it.</summary>
    static bool IsPrimitive(ITypeSymbol? type)
        => type is { TypeKind: TypeKind.Enum } || type?.SpecialType is (>= SpecialType.System_Boolean and <= SpecialType.System_Double) or SpecialType.System_DateTime;

    static bool IsWrittenBy(IOperation parent, IOperation variable) => parent switch
    {
        ISimpleAssignmentOperation assignment => assignment.Target == variable && !assignment.IsRef,
        ICompoundAssignmentOperation assignment => assignment.Target == variable && TakesValues(assignment.OperatorMethod) && TakesValues(assignment.InConversion.MethodSymbol),
        ICoalesceAssignmentOperation assignment => assignment.Target == variable,
        IIncrementOrDecrementOperation increment => TakesValues(increment.OperatorMethod),
        _ => false,
    };

    static bool IsReadBy(IOperation parent, IOperation variable) => parent switch
    {
        ISimpleAssignmentOperation assignment => !assignment.IsRef,
        ICompoundAssignmentOperation assignment => assignment.Value == variable && TakesValues(assignment.OperatorMethod),
        IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => !declarator.Symbol.IsRef,
        IConversionOperation conversion => IsConversionOfValue(conversion),
        IBinaryOperation binary => TakesValues(binary.OperatorMethod),
        IUnaryOperation unary => TakesValues(unary.OperatorMethod),
        IInvocationOperation or IPropertyReferenceOperation => false,
        IMemberReferenceOperation => variable.Type is { IsReferenceType: true },
        ICoalesceOperation coalesce => TakesValues(coalesce.ValueConversion.MethodSymbol),
        IDeconstructionAssignmentOperation => variable.Type is { IsTupleType: true } || (variable.Type is { IsReferenceType: true } && !UnwrittenReferences.MayPassReference(variable)),
        IConditionalOperation conditional => !conditional.IsRef,
        IAwaitOperation or IConditionalAccessOperation or IForEachLoopOperation or ILockOperation or IUsingOperation or ICollectionExpressionOperation or ISpreadOperation or IImplicitIndexerReferenceOperation
            or IIsPatternOperation or ISwitchOperation or ISwitchExpressionOperation
            => IsOnlyLookedAt(variable) && !UnwrittenReferences.MayPassReference(variable),
        _ => true,
    };

    /// <summary>These call members that the code does not name, which can't change a variable that holds an object or a primitive value.</summary>
    static bool IsOnlyLookedAt(IOperation variable)
        => variable.Type is { IsReferenceType: true }
            || ((IsPrimitive(variable.Type) || IsPrimitive(NullableTypes.ValueTypeIn(variable.Type))) && variable.Parent is not IAwaitOperation);

    static bool TakesValues(IMethodSymbol? operatorMethod)
        => operatorMethod is null || (operatorMethod.IsStatic && operatorMethod.Parameters.All(parameter => parameter.RefKind == RefKind.None));

    static bool IsConversionOfValue(IConversionOperation operation)
    {
        var conversion = operation.GetConversion();
        return conversion.IsUserDefined
            ? TakesValues(conversion.MethodSymbol)
            : conversion.IsNumeric || conversion.IsReference || conversion.IsBoxing || conversion.IsUnboxing || conversion.IsNullable || conversion.IsEnumeration;
    }

    internal static ITypeSymbol TypeOf(ISymbol variable) => variable is ILocalSymbol local ? local.Type : ((IParameterSymbol)variable).Type;

    internal static ISymbol? ReferencedVariable(IOperation operation) => operation switch
    {
        ILocalReferenceOperation local => local.Local,
        IParameterReferenceOperation parameter => parameter.Parameter,
        _ => null,
    };

    /// <summary>`nameof` makes a string of the name, and uses nothing that has it.</summary>
    internal static bool IsOnlyNamed(SyntaxNode node)
        => node.Ancestors().TakeWhile(ancestor => ancestor is not StatementSyntax).Any(ancestor => ancestor is InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.ValueText: "nameof" } });
}

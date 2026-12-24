using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>
/// Decides whether a local or parameter can change only where the code assigns it by name.
/// It can also change through a reference to it, so every use must be one that is known not to make a reference; any other use counts as making one.
/// </summary>
public class VariableUses
{
    readonly SemanticModel _model;
    readonly ISymbol _variable;
    readonly CancellationToken _cancellationToken;
    readonly List<SyntaxNode> _writes = [];
    readonly bool _isPlain;

    public VariableUses(SemanticModel model, ISymbol variable, CancellationToken cancellationToken)
    {
        this._model = model;
        this._variable = variable;
        this._cancellationToken = cancellationToken;
        this._isPlain = FindUses();
    }

    enum Use
    {
        Reads,
        Writes,
        MayMakeReference,
    }

    ITypeSymbol Type => this._variable is ILocalSymbol local ? local.Type : ((IParameterSymbol)this._variable).Type;

    /// <summary>True if running <paramref name="code"/>, which does not declare the variable, can't change it.</summary>
    public bool IsUnchangedBy(SyntaxNode code) => this._isPlain && !this._writes.Any(write => code.Span.Contains(write.Span));

    bool FindUses()
    {
        if (this._variable.DeclaringSyntaxReferences is not [var reference] || reference.SyntaxTree != this._model.SyntaxTree)
        {
            return false;
        }

        var declaration = reference.GetSyntax(this._cancellationToken);
        if (!IsPlainDeclaration(declaration))
        {
            return false;
        }

        var scope = (SyntaxNode?)declaration.Ancestors().OfType<MemberDeclarationSyntax>().FirstOrDefault(member => member is not GlobalStatementSyntax)
            ?? declaration.SyntaxTree.GetRoot(this._cancellationToken);
        var isCaptured = false;
        foreach (var name in scope.DescendantNodes().OfType<IdentifierNameSyntax>().Where(IsVariable))
        {
            switch (Classify(name))
            {
                case Use.MayMakeReference:
                    return false;
                case Use.Writes:
                    this._writes.Add(name);
                    break;
            }

            isCaptured |= FunctionAround(name) != FunctionAround(declaration);
        }

        // A function that captures the variable can run, or can let the variable's own function go on, while any other code runs.
        return !isCaptured || (this._writes.Count == 0 && declaration is ParameterSyntax or VariableDeclaratorSyntax or ForEachStatementSyntax);
    }

    /// <summary>A variable declared by <c>out</c> is one that a reference was made to.</summary>
    bool IsPlainDeclaration(SyntaxNode declaration) => declaration switch
    {
        ParameterSyntax => this._variable is IParameterSymbol { RefKind: RefKind.None, ContainingSymbol: IMethodSymbol } && declaration.Parent?.Parent is not TypeDeclarationSyntax,
        VariableDeclaratorSyntax { Parent.Parent: LocalDeclarationStatementSyntax or ForStatementSyntax } => this._variable is ILocalSymbol { IsRef: false },
        ForEachStatementSyntax => this._variable is ILocalSymbol { IsRef: false },
        SingleVariableDesignationSyntax { Parent: DeclarationPatternSyntax } => true,
        _ => false,
    };

    bool IsVariable(IdentifierNameSyntax name)
        => name.Identifier.ValueText == this._variable.Name
            && SymbolEqualityComparer.Default.Equals(this._model.GetSymbolInfo(name, this._cancellationToken).Symbol, this._variable);

    /// <summary>A query's clauses are lambdas, though they don't look like it.</summary>
    static SyntaxNode? FunctionAround(SyntaxNode node)
        => node.AncestorsAndSelf().FirstOrDefault(ancestor => ancestor is AnonymousFunctionExpressionSyntax or LocalFunctionStatementSyntax or QueryExpressionSyntax);

    Use Classify(IdentifierNameSyntax name)
    {
        SyntaxNode outermost = name;
        while (outermost.Parent is ParenthesizedExpressionSyntax)
        {
            outermost = outermost.Parent;
        }

        if (outermost.Parent is RefExpressionSyntax || this._model.GetOperation(name, this._cancellationToken) is not { Parent: { } parent } operation)
        {
            return Use.MayMakeReference;
        }

        if (IsWrittenBy(parent, operation))
        {
            return Use.Writes;
        }

        return IsReadBy(parent, operation) ? Use.Reads : Use.MayMakeReference;
    }

    static bool IsWrittenBy(IOperation parent, IOperation variable) => parent switch
    {
        ISimpleAssignmentOperation assignment => assignment.Target == variable && !assignment.IsRef,
        ICompoundAssignmentOperation assignment => assignment.Target == variable && TakesValues(assignment.OperatorMethod),
        IIncrementOrDecrementOperation increment => TakesValues(increment.OperatorMethod),
        _ => false,
    };

    bool IsReadBy(IOperation parent, IOperation variable) => parent switch
    {
        IArgumentOperation argument => argument.Parameter is { RefKind: RefKind.None },
        ISimpleAssignmentOperation assignment => !assignment.IsRef,
        ICompoundAssignmentOperation assignment => TakesValues(assignment.OperatorMethod),
        IVariableInitializerOperation { Parent: IVariableDeclaratorOperation declarator } => !declarator.Symbol.IsRef,
        IConversionOperation conversion => IsConversionOfValue(conversion),
        IBinaryOperation binary => TakesValues(binary.OperatorMethod),
        IUnaryOperation unary => TakesValues(unary.OperatorMethod),
        IInvocationOperation invocation => invocation.Instance == variable && CanCallWithoutReference(invocation.TargetMethod),
        IMemberReferenceOperation member => member.Instance == variable && CanCallWithoutReference(member.Member),
        IConditionalAccessOperation => CanCallWithoutReference(),
        IIsPatternOperation pattern => CanCallWithoutReference() && (Type.IsReferenceType || !pattern.Pattern.DescendantsAndSelf().Any(part => part is IRecursivePatternOperation or IListPatternOperation)),
        IArrayElementReferenceOperation or IArrayInitializerOperation or IArrayCreationOperation => true,
        IConditionalOperation or ICoalesceOperation or IIsTypeOperation or IInterpolationOperation => true,
        IReturnOperation or IExpressionStatementOperation or INameOfOperation => true,
        _ => false,
    };

    /// <summary>A member of a struct gets a reference to it, which one from outside the runtime could keep.</summary>
    bool CanCallWithoutReference()
        => Type.IsReferenceType || Type.TypeKind == TypeKind.Enum || Type.SpecialType is (>= SpecialType.System_Boolean and <= SpecialType.System_Double) or SpecialType.System_DateTime;

    /// <summary>An <c>extension</c> block can declare its receiver as <c>ref</c>, so its members can change a variable of any value type.</summary>
    bool CanCallWithoutReference(ISymbol member)
        => CanCallWithoutReference() && (Type.IsReferenceType || member.ContainingType is not { IsExtension: true });

    static bool TakesValues(IMethodSymbol? operatorMethod)
        => operatorMethod is null || (operatorMethod.IsStatic && operatorMethod.Parameters.All(parameter => parameter.RefKind == RefKind.None));

    static bool IsConversionOfValue(IConversionOperation operation)
    {
        var conversion = operation.GetConversion();
        return conversion.IsUserDefined
            ? TakesValues(conversion.MethodSymbol)
            : conversion.IsIdentity || conversion.IsNumeric || conversion.IsReference || conversion.IsBoxing || conversion.IsUnboxing || conversion.IsNullable || conversion.IsEnumeration;
    }
}

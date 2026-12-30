using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Finds the variables that code may use through a pointer or a reference, which data flow analysis doesn't count as a use:
/// the operands of <c>&amp;</c>, <c>ref</c> and <c>__makeref</c>, the variables passed by reference to something that can keep the reference after the call, also as the operand of a conversion or the receiver of an indexer,
/// the variables a <c>fixed</c> statement pins, and the variables whose fixed-size buffers are read as pointers.
/// </summary>
public class LastingReferences(SemanticModel model, UnsafeCodeReach unsafeCodeReach, CancellationToken cancellationToken)
{
    readonly StructsWithoutCode _structsWithoutCode = new(unsafeCodeReach, cancellationToken);

    public LastingReferences(SemanticModel model, CancellationToken cancellationToken)
        : this(model, new UnsafeCodeReach(model.Compilation, cancellationToken), cancellationToken)
    {
    }

    public HashSet<ISymbol> FindVariables(SyntaxNode code)
        => code.DescendantNodes()
            .SelectMany(FindReferencedExpressions)
            .Select(FindVariable)
            .Concat(code.DescendantNodes().OfType<SingleVariableDesignationSyntax>().Select(FindVariableThatItsAssignerMayKeep))
            .OfType<ISymbol>()
            .ToHashSet(SymbolEqualityComparer.Default);

    IEnumerable<ExpressionSyntax> FindReferencedExpressions(SyntaxNode node) => node switch
    {
        PrefixUnaryExpressionSyntax prefix when prefix.IsKind(SyntaxKind.AddressOfExpression) => [prefix.Operand],
        RefExpressionSyntax reference => [reference.Expression],
        MakeRefExpressionSyntax typedReference => [typedReference.Expression],
        ArgumentSyntax argument when IsKeptByCall(argument) => [argument.Expression],
        MemberAccessExpressionSyntax access when IsReceiverKept(access) || IsFixedSizeBuffer(access) => [access.Expression],
        FixedStatementSyntax statement => statement.Declaration.Variables.Select(variable => variable.Initializer?.Value).OfType<ExpressionSyntax>(),
        CastExpressionSyntax cast when IsConversionThatCanKeepReferences(model.GetSymbolInfo(cast, cancellationToken).Symbol as IMethodSymbol) => [cast.Expression],
        ElementAccessExpressionSyntax access when IsElementReceiverKept(access) => [access.Expression],
        IdentifierNameSyntax name when HasTypeWhoseMembersCanKeepReferences(name) => [name],
        ExpressionSyntax expression when IsOperandOfOperatorThatCanKeepReferences(expression) => [expression],
        ExpressionSyntax expression when IsConversionThatCanKeepReferences(model.GetConversion(expression, cancellationToken).MethodSymbol) => [expression],
        ExpressionSyntax expression when IsInlineArrayUsedAsSpan(expression) => [expression],
        ExpressionSyntax expression when IsKeptByMemberThatIsNotNamed(expression) => [expression],
        _ => [],
    };

    /// <summary>The variable that holds the value <paramref name="expression"/> denotes, if that is a local or a parameter, or a part of one.</summary>
    ISymbol? FindVariable(ExpressionSyntax? expression) => expression switch
    {
        ParenthesizedExpressionSyntax parenthesized => FindVariable(parenthesized.Expression),
        MemberAccessExpressionSyntax access when IsValueType(access.Expression) => FindVariable(access.Expression),
        ElementAccessExpressionSyntax access when IsValueType(access.Expression) => FindVariable(access.Expression),
        IdentifierNameSyntax name => model.GetSymbolInfo(name, cancellationToken).Symbol is ISymbol symbol and (ILocalSymbol or IParameterSymbol) ? symbol : null,
        _ => null,
    };

    bool IsValueType(ExpressionSyntax expression) => model.GetTypeInfo(expression, cancellationToken).Type is { IsReferenceType: false };

    bool IsKeptByCall(ArgumentSyntax argument)
        => model.GetOperation(argument, cancellationToken) is IArgumentOperation { Parameter: { RefKind: not RefKind.None, ContainingSymbol: var member } }
            && member switch
            {
                IMethodSymbol method => CanKeepReference(method) || MayRunUnsafeCode(method),
                IPropertySymbol indexer => AccessorsCanKeepReferences(indexer),
                _ => false,
            };

    bool AccessorsCanKeepReferences(IPropertySymbol property)
        => new[] { property.GetMethod, property.SetMethod }.Any(accessor => accessor is not null && (CanKeepReference(accessor) || MayRunUnsafeCode(accessor)));

    /// <summary>A user-defined conversion can take its operand by <c>in</c>, with no syntax at all when it is implicit.</summary>
    bool IsConversionThatCanKeepReferences(IMethodSymbol? conversion)
        => conversion is { MethodKind: MethodKind.Conversion, Parameters: [{ RefKind: not RefKind.None }] }
            && (CanKeepReference(conversion) || MayRunUnsafeCode(conversion));

    /// <summary>An indexer, or the <c>Slice</c> that a range calls, gets a reference to the struct it is called on.</summary>
    bool IsElementReceiverKept(ElementAccessExpressionSyntax access)
    {
        var member = model.GetOperation(access, cancellationToken) is IImplicitIndexerReferenceOperation implicitAccess
            ? implicitAccess.IndexerSymbol
            : model.GetSymbolInfo(access, cancellationToken).Symbol;
        return IsReceiverKeptByExtension(member) || IsReceiverKept(member, access.Expression);
    }

    /// <summary>Safe code can keep a reference only in a <c>ref struct</c>, or return it.</summary>
    /// <param name="method">A method, or the signature of a function pointer, which is in no type.</param>
    static bool CanKeepReference(IMethodSymbol method)
        => method.RefKind != RefKind.None
            || method.ReturnType.IsRefLikeType
            || method.ContainingType is { IsRefLikeType: true }
            || method.Parameters.Any(parameter => parameter.Type.IsRefLikeType);

    /// <summary>
    /// Whether the code that runs for a call to <paramref name="method"/> may turn a reference it is given into a pointer, which outlives the call:
    /// when it, or the code that calls it, may use pointers, native code, or the methods of <c>Unsafe</c> and <c>MemoryMarshal</c>.
    /// An implementation chosen at run time, such as an override or the target of a delegate, is taken to be in the code that calls it or in the assemblies that code references.
    /// </summary>
    bool MayRunUnsafeCode(IMethodSymbol method)
        => !this._structsWithoutCode.Contains(method.ContainingType)
            && (method.ContainingType?.ToDisplayString() is "System.Runtime.CompilerServices.Unsafe" or "System.Runtime.InteropServices.MemoryMarshal"
                || unsafeCodeReach.MayUseUnsafeCode(method.ContainingAssembly)
                || (HasImplementationChosenAtRunTime(method) && unsafeCodeReach.MayUseUnsafeCode(model.Compilation.Assembly)));

    static bool HasImplementationChosenAtRunTime(IMethodSymbol method)
        => method.MethodKind is MethodKind.DelegateInvoke or MethodKind.FunctionPointerSignature
            || method.ContainingType is null
            || method.ContainingType.TypeKind == TypeKind.Interface
            || method.IsAbstract
            || ((method.IsVirtual || method.IsOverride) && !method.IsSealed && !method.ContainingType.IsSealed);

    bool IsReceiverKept(MemberAccessExpressionSyntax access) => IsReceiverKept(model.GetSymbolInfo(access, cancellationToken).Symbol, access.Expression);

    bool IsReceiverKept(ISymbol? accessed, ExpressionSyntax receiver) => accessed switch
    {
        IMethodSymbol { ReducedFrom: { } extension } => extension.Parameters[0].RefKind != RefKind.None && (CanKeepReference(extension) || MayRunUnsafeCode(extension)),
        { ContainingType.ExtensionParameter: not null } member => IsReceiverKeptByExtension(member),
        IMethodSymbol method => IsUnscoped(method) || (IsValueType(receiver) && MayRunUnsafeCode(method)),
        IPropertySymbol property => IsUnscoped(property) || (property.GetMethod is { } getter && IsUnscoped(getter)) || (IsValueType(receiver) && AccessorsMayRunUnsafeCode(property)),
        IEventSymbol @event => IsValueType(receiver) && new[] { @event.AddMethod, @event.RemoveMethod }.Any(accessor => accessor is not null && MayRunUnsafeCode(accessor)),
        _ => false,
    };

    /// <summary>The members of an `extension(in int number)` block get a reference to the variable they are called on.</summary>
    bool IsReceiverKeptByExtension(ISymbol? member)
        => member is { ContainingType.ExtensionParameter.RefKind: not RefKind.None }
            && member switch
            {
                IMethodSymbol method => CanKeepReference(method) || MayRunUnsafeCode(method),
                IPropertySymbol property => AccessorsCanKeepReferences(property),
                _ => false,
            };

    bool AccessorsMayRunUnsafeCode(IPropertySymbol property)
        => new[] { property.GetMethod, property.SetMethod }.Any(accessor => accessor is not null && MayRunUnsafeCode(accessor));

    static bool IsUnscoped(ISymbol member)
        => member.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Diagnostics.CodeAnalysis.UnscopedRefAttribute");

    /// <summary>A fixed-size buffer read without an index is a pointer into the variable that holds it.</summary>
    bool IsFixedSizeBuffer(MemberAccessExpressionSyntax access)
        => model.GetSymbolInfo(access, cancellationToken).Symbol is IFieldSymbol { IsFixedSizeBuffer: true };

    /// <summary>
    /// Members of a struct get a reference to the variable they are called on, often without any syntax at the call, as in <c>foreach</c>, <c>using</c> or deconstruction;
    /// a struct from code that may use pointers may keep it, unless none of its members was written by hand and this use of the variable passes it to nothing else.
    /// </summary>
    bool HasTypeWhoseMembersCanKeepReferences(IdentifierNameSyntax name)
        => TypeOfVariable(model.GetSymbolInfo(name, cancellationToken).Symbol) is { } type
            && IsFromCodeThatMayUsePointers(type)
            && (MembersMayRunUnsafeCode(type) || model.GetOperation(name, cancellationToken) is not { } use || !new CopiedValues(MayRunUnsafeCode).IsCopied(use));

    static ITypeSymbol? TypeOfVariable(ISymbol? symbol) => symbol switch
    {
        ILocalSymbol local => local.Type,
        IParameterSymbol parameter => parameter.Type,
        _ => null,
    };

    /// <summary>The variable of a struct type that an <c>out</c> argument or a positional pattern declares, when the method that assigns it may keep a reference to it.</summary>
    ISymbol? FindVariableThatItsAssignerMayKeep(SingleVariableDesignationSyntax designation)
        => model.GetDeclaredSymbol(designation, cancellationToken) is ILocalSymbol local && IsFromCodeThatMayUsePointers(local.Type) && IsAssignedThroughReference(designation) ? local : null;

    bool IsAssignedThroughReference(SingleVariableDesignationSyntax designation)
        => designation.Parent is DeclarationExpressionSyntax { Parent: ArgumentSyntax { Parent: BaseArgumentListSyntax } argument }
            ? model.GetOperation(argument, cancellationToken) is not IArgumentOperation || IsKeptByCall(argument)
            : designation.Ancestors().TakeWhile(ancestor => ancestor is PatternSyntax or SubpatternSyntax or PropertyPatternClauseSyntax or PositionalPatternClauseSyntax or VariableDesignationSyntax)
                .Any(ancestor => ancestor is PositionalPatternClauseSyntax or VarPatternSyntax { Designation: ParenthesizedVariableDesignationSyntax });

    bool MembersMayRunUnsafeCode(ITypeSymbol type) => IsOrHoldsStruct(type, named => unsafeCodeReach.MayUseUnsafeCode(named.ContainingAssembly) && !this._structsWithoutCode.Contains(named));

    bool IsFromCodeThatMayUsePointers(ITypeSymbol type) => IsOrHoldsStruct(type, named => unsafeCodeReach.MayUseUnsafeCode(named.ContainingAssembly));

    static bool IsOrHoldsStruct(ITypeSymbol type, Predicate<INamedTypeSymbol> condition)
        => type is INamedTypeSymbol { TypeKind: TypeKind.Struct } named && (condition(named) || named.TypeArguments.Any(argument => IsOrHoldsStruct(argument, condition)));

    /// <summary>A user-defined operator can take its operands by <c>in</c> or <c>ref</c>.</summary>
    bool IsOperandOfOperatorThatCanKeepReferences(ExpressionSyntax expression)
    {
        var parent = expression.Parent is { } node ? model.GetOperation(node, cancellationToken) : null;
        var method = parent switch
        {
            IBinaryOperation binary => binary.OperatorMethod,
            IUnaryOperation unary => unary.OperatorMethod,
            ICompoundAssignmentOperation compound => compound.OperatorMethod,
            IIncrementOrDecrementOperation increment => increment.OperatorMethod,
            _ => null,
        };
        return method is not null
            && method.Parameters.Any(parameter => parameter.RefKind != RefKind.None)
            && (CanKeepReference(method) || MayRunUnsafeCode(method));
    }

    /// <summary>
    /// A pattern or <c>foreach</c> can call an extension member that takes its receiver by reference, and a collection initializer passes its elements to a method, without an argument in the code.
    /// The compiler passes a copy of the value that is deconstructed, and of the source of a query.
    /// </summary>
    bool IsKeptByMemberThatIsNotNamed(ExpressionSyntax expression)
    {
        if (model.GetOperation(expression, cancellationToken) is not { Parent: not IDeconstructionAssignmentOperation } operation || expression.Parent is FromClauseSyntax)
        {
            return false;
        }

        var passedTo = operation.Parent is IArgumentOperation { Syntax: not ArgumentSyntax, Parameter: { RefKind: not RefKind.None, ContainingSymbol: { } method } } ? [method] : UnwrittenReferences.MembersThatGetReference(operation);
        return passedTo.Any(member => member switch
        {
            IMethodSymbol called => CanKeepReference(called) || MayRunUnsafeCode(called),
            IPropertySymbol property => AccessorsCanKeepReferences(property),
            _ => false,
        }) || IsSpreadByExtension(operation);
    }

    /// <summary>The compiler does not say which <c>GetEnumerator</c> a spread element calls, so any extension of a value type may take it by reference.</summary>
    bool IsSpreadByExtension(IOperation operation)
        => operation is { Parent: ISpreadOperation, Type: { IsReferenceType: false } type }
            && !type.GetMembers(WellKnownMemberNames.GetEnumeratorMethodName).Any()
            && unsafeCodeReach.MayUseUnsafeCode(model.Compilation.Assembly);

    bool IsInlineArrayUsedAsSpan(ExpressionSyntax expression)
    {
        var type = model.GetTypeInfo(expression, cancellationToken);
        var isInlineArray = type.Type is { IsValueType: true } valueType
            && valueType.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Runtime.CompilerServices.InlineArrayAttribute");
        return isInlineArray
            && (type.ConvertedType is { IsRefLikeType: true }
                || (expression.Parent is ElementAccessExpressionSyntax slice && model.GetTypeInfo(slice, cancellationToken).Type is { IsRefLikeType: true }));
    }
}

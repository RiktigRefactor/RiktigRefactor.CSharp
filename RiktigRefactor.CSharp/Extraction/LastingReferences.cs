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
    readonly StructsThatKeepNoReference _structsThatKeepNoReference = new(model.Compilation, unsafeCodeReach, cancellationToken);

    public LastingReferences(SemanticModel model, CancellationToken cancellationToken)
        : this(model, new UnsafeCodeReach(model.Compilation, cancellationToken), cancellationToken)
    {
    }

    public HashSet<ISymbol> FindVariables(SyntaxNode code)
        => code.DescendantNodes()
            .SelectMany(FindReferencedExpressions)
            .Concat(code.DescendantNodes().OfType<InvocationExpressionSyntax>().SelectMany(FindExpressionsPassedToInterceptor))
            .SelectMany(FindVariables)
            .Concat(code.DescendantNodes().OfType<PatternSyntax>().SelectMany(FindVariablesAssignedByDeconstruct))
            .ToHashSet(SymbolEqualityComparer.Default);

    /// <summary>The variables that may hold a struct that has kept a reference to them: one that a type parameter stands for, or one that is made in the variable.</summary>
    public HashSet<ISymbol> FindVariablesThatMayReferToThemselves(SyntaxNode code)
        => code.DescendantNodes().OfType<IdentifierNameSyntax>().Where(IsReferredToByTypeParameter)
            .Concat(code.DescendantNodes().OfType<AssignmentExpressionSyntax>().Where(assignment => MayReferToItself(assignment.Right)).Select(assignment => assignment.Left))
            .SelectMany(FindVariables)
            .Concat(code.DescendantNodes().SelectMany(FindVariablesDeclaredAsNewStructs))
            .Where(variable => TypeOfVariable(variable) is { IsReferenceType: false })
            .ToHashSet(SymbolEqualityComparer.Default);

    /// <summary>True if something may refer to the place that <paramref name="expression"/> gives its value to.</summary>
    public bool IsNewStructThatMayBeReferenced(ExpressionSyntax expression)
        => MayReferToItself(expression) && !(model.GetOperation(expression, cancellationToken) is { } value && NewStructs.IsReturnedAtOnce(value));

    bool MayReferToItself(ExpressionSyntax expression) => expression switch
    {
        ParenthesizedExpressionSyntax parenthesized => MayReferToItself(parenthesized.Expression),
        PostfixUnaryExpressionSyntax suppression when suppression.IsKind(SyntaxKind.SuppressNullableWarningExpression) => MayReferToItself(suppression.Operand),
        _ => model.GetOperation(expression, cancellationToken) is { } value
            && new NewStructs(type => MembersMayRunUnsafeCode(type) || StructTypes.IsOrHoldsTypeParameter(type), unsafeCodeReach.MayUseUnsafeCode(model.Compilation.Assembly), use => !IsCopied(use)).MayReferToItself(value),
    };

    IEnumerable<ISymbol> FindVariablesDeclaredAsNewStructs(SyntaxNode node) => node switch
    {
        VariableDeclaratorSyntax { Initializer.Value: { } value } declarator when MayReferToItself(value) => model.GetDeclaredSymbol(declarator, cancellationToken) is { } variable ? [variable] : [],
        IsPatternExpressionSyntax test when MayReferToItself(test.Expression) => FindVariablesDeclaredIn(test.Pattern),
        SwitchStatementSyntax choice when MayReferToItself(choice.Expression) => choice.Sections.SelectMany(section => section.Labels).SelectMany(FindVariablesDeclaredIn),
        SwitchExpressionSyntax choice when MayReferToItself(choice.GoverningExpression) => choice.Arms.Select(arm => arm.Pattern).SelectMany(FindVariablesDeclaredIn),
        _ => [],
    };

    /// <summary>The struct that a type parameter stands for is not known, so its members may keep a reference to the variable they are called on.</summary>
    bool IsReferredToByTypeParameter(IdentifierNameSyntax name)
        => StructTypes.IsOrHoldsTypeParameter(TypeOfVariable(model.GetSymbolInfo(name, cancellationToken).Symbol)) && !IsCopied(name);

    IEnumerable<ISymbol> FindVariablesDeclaredIn(SyntaxNode pattern) => pattern.DescendantNodes().Select(FindVariable).OfType<ISymbol>();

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

    /// <summary>A source generator can replace a call, also one of a method that is trusted, with one of its own method, which gets the same references.</summary>
    IEnumerable<ExpressionSyntax> FindExpressionsPassedToInterceptor(InvocationExpressionSyntax call)
    {
        if (model.GetInterceptorMethod(call, cancellationToken) is null || !unsafeCodeReach.MayUseUnsafeCode(model.Compilation.Assembly))
        {
            return [];
        }

        var arguments = call.ArgumentList.Arguments
            .Where(argument => model.GetOperation(argument, cancellationToken) is not IArgumentOperation { Parameter.RefKind: RefKind.None })
            .Select(argument => argument.Expression);
        return call.Expression is MemberAccessExpressionSyntax access && IsValueType(access.Expression) ? arguments.Append(access.Expression) : arguments;
    }

    /// <summary>The locals and parameters that <paramref name="expression"/> can denote, or denote a part of. Every one in a kind of expression that is not known counts.</summary>
    IEnumerable<ISymbol> FindVariables(ExpressionSyntax expression) => expression switch
    {
        ParenthesizedExpressionSyntax parenthesized => FindVariables(parenthesized.Expression),
        PostfixUnaryExpressionSyntax suppression when suppression.IsKind(SyntaxKind.SuppressNullableWarningExpression) => FindVariables(suppression.Operand),
        CheckedExpressionSyntax check => FindVariables(check.Expression),
        RefExpressionSyntax reference => FindVariables(reference.Expression),
        ConditionalExpressionSyntax choice => FindVariables(choice.WhenTrue).Concat(FindVariables(choice.WhenFalse)),
        MemberAccessExpressionSyntax access => IsValueType(access.Expression) ? FindVariables(access.Expression) : [],
        ElementAccessExpressionSyntax access => IsValueType(access.Expression) ? FindVariables(access.Expression) : [],
        _ when MakesValue(expression) => [],
        _ => expression.DescendantNodesAndSelf().Select(FindVariable).OfType<ISymbol>(),
    };

    ISymbol? FindVariable(SyntaxNode node) => node switch
    {
        IdentifierNameSyntax name => model.GetSymbolInfo(name, cancellationToken).Symbol is ISymbol symbol and (ILocalSymbol or IParameterSymbol) ? symbol : null,
        SingleVariableDesignationSyntax designation => model.GetDeclaredSymbol(designation, cancellationToken) as ILocalSymbol,
        _ => null,
    };

    /// <summary>
    /// The compiler passes a reference to a temporary variable that holds such a value.
    /// What a call or an object creation returns a reference to was passed to it by reference, and its arguments and receiver are looked at themselves.
    /// </summary>
    static bool MakesValue(ExpressionSyntax expression)
        => expression is LiteralExpressionSyntax or InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax or BinaryExpressionSyntax or PrefixUnaryExpressionSyntax or PostfixUnaryExpressionSyntax
            or InstanceExpressionSyntax or DefaultExpressionSyntax or TypeOfExpressionSyntax or SizeOfExpressionSyntax or InterpolatedStringExpressionSyntax or IsPatternExpressionSyntax
            or ArrayCreationExpressionSyntax or ImplicitArrayCreationExpressionSyntax or CollectionExpressionSyntax or AnonymousFunctionExpressionSyntax or TupleExpressionSyntax or AwaitExpressionSyntax or SwitchExpressionSyntax;

    bool IsValueType(ExpressionSyntax expression) => model.GetTypeInfo(expression, cancellationToken).Type is { IsReferenceType: false };

    /// <summary>Which method a `dynamic` call passes a reference to is only known at run time.</summary>
    bool IsKeptByCall(ArgumentSyntax argument)
        => (model.GetOperation(argument, cancellationToken) as IArgumentOperation)?.Parameter switch
        {
            null => argument.RefKindKeyword != default,
            { RefKind: RefKind.None } => false,
            { ContainingSymbol: IMethodSymbol method } => CanKeepReference(method) || MayRunUnsafeCode(method),
            { ContainingSymbol: IPropertySymbol indexer } => AccessorsCanKeepReferences(indexer),
            _ => true,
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
        => !KeepsNoReference(method)
            && (method.ContainingType?.ToDisplayString() is "System.Runtime.CompilerServices.Unsafe" or "System.Runtime.InteropServices.MemoryMarshal"
                || unsafeCodeReach.MayUseUnsafeCode(method.ContainingAssembly)
                || (method is { IsStatic: false, ContainingType: { TypeKind: TypeKind.Struct } type } && unsafeCodeReach.MayKeepReferenceToItself(type))
                || (HasImplementationChosenAtRunTime(method) && unsafeCodeReach.MayUseUnsafeCode(model.Compilation.Assembly)));

    bool KeepsNoReference(IMethodSymbol method)
        => !StructsThatKeepNoReference.GetsOtherReferences(method) && this._structsThatKeepNoReference.Contains(method.ContainingType);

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

    public static bool IsUnscoped(ISymbol member)
        => member.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Diagnostics.CodeAnalysis.UnscopedRefAttribute");

    /// <summary>A fixed-size buffer read without an index is a pointer into the variable that holds it.</summary>
    bool IsFixedSizeBuffer(MemberAccessExpressionSyntax access)
        => model.GetSymbolInfo(access, cancellationToken).Symbol is IFieldSymbol { IsFixedSizeBuffer: true };

    /// <summary>
    /// Members of a struct get a reference to the variable they are called on, often without any syntax at the call, as in <c>foreach</c>, <c>using</c> or deconstruction;
    /// a struct that is not one of .NET or of the compiler may keep it where code can use pointers, unless its members keep none (<see cref="StructsThatKeepNoReference"/>), and this use of the variable copies its value (<see cref="CopiedValues"/>).
    /// </summary>
    bool HasTypeWhoseMembersCanKeepReferences(IdentifierNameSyntax name)
        => TypeOfVariable(model.GetSymbolInfo(name, cancellationToken).Symbol) is { } type
            && IsOrHoldsStructThatMayKeepReferences(type)
            && (MembersMayRunUnsafeCode(type) || !IsCopied(name));

    bool IsCopied(IdentifierNameSyntax name) => model.GetOperation(name, cancellationToken) is { } use && IsCopied(use);

    bool IsCopied(IOperation use) => new CopiedValues(MayRunUnsafeCode).IsCopied(use);

    static ITypeSymbol? TypeOfVariable(ISymbol? symbol) => symbol switch
    {
        ILocalSymbol local => local.Type,
        IParameterSymbol parameter => parameter.Type,
        _ => null,
    };

    /// <summary>The variables that a positional pattern declares, when the <c>Deconstruct</c> that assigns them may keep a reference to them: the compiler can pass it the variables themselves.</summary>
    IEnumerable<ISymbol> FindVariablesAssignedByDeconstruct(PatternSyntax pattern)
        => MayKeepWhatItAssigns(pattern) ? FindVariablesDeclaredIn(pattern) : [];

    /// <summary>The compiler does not say which <c>Deconstruct</c> a `var (a, b)` pattern calls.</summary>
    bool MayKeepWhatItAssigns(PatternSyntax pattern) => pattern switch
    {
        VarPatternSyntax { Designation: ParenthesizedVariableDesignationSyntax } => unsafeCodeReach.MayUseUnsafeCode(model.Compilation.Assembly),
        RecursivePatternSyntax { PositionalPatternClause: not null } => model.GetOperation(pattern, cancellationToken) is not IRecursivePatternOperation positional
            || (positional.DeconstructSymbol is IMethodSymbol method && (CanKeepReference(method) || MayRunUnsafeCode(method))),
        _ => false,
    };

    bool MembersMayRunUnsafeCode(ITypeSymbol type) => IsOrHoldsStruct(type, named => unsafeCodeReach.MayKeepReferenceToItself(named) && !this._structsThatKeepNoReference.Contains(named));

    bool IsOrHoldsStructThatMayKeepReferences(ITypeSymbol type) => IsOrHoldsStruct(type, unsafeCodeReach.MayKeepReferenceToItself);

    static bool IsOrHoldsStruct(ITypeSymbol type, Predicate<INamedTypeSymbol> condition)
        => type is INamedTypeSymbol { TypeKind: TypeKind.Struct } named && (condition(named) || StructTypes.TypeArgumentsOf(named).Any(argument => IsOrHoldsStruct(argument, condition)));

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

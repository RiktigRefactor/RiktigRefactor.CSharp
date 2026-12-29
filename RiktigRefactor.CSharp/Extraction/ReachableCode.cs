using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.FindSymbols;
using Microsoft.CodeAnalysis.Operations;
using RiktigRefactor.CSharp.Analysis;
using Kind = Microsoft.CodeAnalysis.OperationKind;

namespace RiktigRefactor.CSharp.Extraction;

/// <summary>
/// Searches all code of the workspace that an operation can run, directly or not, also where the compiler makes the call: `Dispose` of a `using`, the enumerator of a `foreach`, `ToString` of a hole, `Deconstruct`, operators, and static initializers.
/// A library can call the members of an object that it gets, so those that implement or override members of the library are searched too.
/// An async function is not searched, since it puts back what flows with the execution.
/// </summary>
/// <param name="isMatch">What is searched for.</param>
public class ReachableCode(Solution solution, Func<IOperation, bool> isMatch, CancellationToken cancellationToken)
{
    /// <summary>Operations that call nothing themselves. One that is neither here nor followed can call anything.</summary>
    static readonly HashSet<Kind> CallingNothing =
    [
        Kind.Block, Kind.VariableDeclarationGroup, Kind.VariableDeclaration, Kind.VariableDeclarator, Kind.VariableInitializer, Kind.FieldInitializer, Kind.PropertyInitializer, Kind.ParameterInitializer,
        Kind.Switch, Kind.SwitchCase, Kind.CaseClause, Kind.Labeled, Kind.Branch, Kind.Empty, Kind.Return, Kind.YieldReturn, Kind.YieldBreak, Kind.Lock, Kind.Try, Kind.CatchClause, Kind.ExpressionStatement, Kind.Throw,
        Kind.LocalFunction, Kind.AnonymousFunction, Kind.DelegateCreation, Kind.Literal, Kind.Argument, Kind.LocalReference, Kind.ParameterReference, Kind.InstanceReference, Kind.ArrayElementReference, Kind.InlineArrayAccess,
        Kind.Conditional, Kind.Coalesce, Kind.CoalesceAssignment, Kind.SimpleAssignment, Kind.IsType, Kind.IsPattern, Kind.AnonymousObjectCreation, Kind.ObjectOrCollectionInitializer, Kind.MemberInitializer,
        Kind.ArrayCreation, Kind.ArrayInitializer, Kind.Tuple, Kind.NameOf, Kind.DefaultValue, Kind.TypeOf, Kind.SizeOf, Kind.AddressOf, Kind.ConditionalAccess, Kind.ConditionalAccessInstance, Kind.Parenthesized,
        Kind.InterpolatedString, Kind.InterpolatedStringText, Kind.DeclarationExpression, Kind.Discard, Kind.TranslatedQuery, Kind.Utf8String, Kind.StaticLocalInitializationSemaphore,
        Kind.ConstantPattern, Kind.DeclarationPattern, Kind.DiscardPattern, Kind.RelationalPattern, Kind.NegatedPattern, Kind.BinaryPattern, Kind.TypePattern, Kind.PropertySubpattern,
        Kind.SwitchExpression, Kind.SwitchExpressionArm, Kind.MethodBody, Kind.ConstructorBody, Kind.Attribute, Kind.InterpolatedStringAddition, Kind.InterpolatedStringHandlerArgumentPlaceholder, Kind.InterpolatedStringHandlerCreation,
        Kind.InterpolatedStringAppendLiteral, Kind.InterpolatedStringAppendFormatted,
    ];

    readonly HashSet<(string? File, int Start, string Name)> _seenFunctions = [];
    readonly HashSet<string> _seenTypes = [with(StringComparer.Ordinal)];
    readonly HashSet<string> _seenArguments = [with(StringComparer.Ordinal)];
    readonly Queue<ISymbol> _toSearch = new();
    ILookup<string, IMethodSymbol>? _calledByLibrary;

    public enum Found
    {
        Match,

        /// <summary>Code that can't be followed, such as that of a delegate, can run.</summary>
        AnyCode,
    }

    /// <summary>Searches the code that <paramref name="operation"/> itself runs, without its operands. Code that an earlier search went through is not searched again, since nothing was found there.</summary>
    public async Task<Found?> FindFromAsync(IOperation operation, SemanticModel model)
    {
        this._calledByLibrary ??= await FindCalledByLibraryAsync().ConfigureAwait(false);
        if (!await FollowAsync(operation, model).ConfigureAwait(false))
        {
            return Found.AnyCode;
        }

        while (this._toSearch.TryDequeue(out var next))
        {
            foreach (var (body, bodyModel) in await BodiesOfAsync(next).ConfigureAwait(false))
            {
                foreach (var inside in body.DescendantsAndSelf())
                {
                    if (isMatch(inside))
                    {
                        return Found.Match;
                    }

                    if (!await FollowAsync(inside, bodyModel).ConfigureAwait(false))
                    {
                        return Found.AnyCode;
                    }
                }
            }
        }

        return null;
    }

    async Task<List<(IOperation Body, SemanticModel Model)>> BodiesOfAsync(ISymbol symbol)
    {
        var bodies = new List<(IOperation, SemanticModel)>();
        foreach (var reference in symbol.DeclaringSyntaxReferences)
        {
            if (solution.GetDocument(reference.SyntaxTree) is not { } document)
            {
                continue;
            }

            var model = (await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false))!;
            var syntax = await reference.GetSyntaxAsync(cancellationToken).ConfigureAwait(false);
            var code = symbol is INamedTypeSymbol ? InitializersIn(syntax as TypeDeclarationSyntax) : [syntax];
            bodies.AddRange(code.Select(node => (model.GetOperation(node, cancellationToken), model)).Where(found => found.Item1 is not null)!);
        }

        return bodies;
    }

    /// <summary>What runs when the type is initialized or an object of it is made, besides the constructors.</summary>
    static IEnumerable<SyntaxNode> InitializersIn(TypeDeclarationSyntax? type)
        => type is null
            ? []
            : type.Members.SelectMany(member => member switch
            {
                FieldDeclarationSyntax field => field.Declaration.Variables.Select(variable => variable.Initializer).OfType<SyntaxNode>(),
                EventFieldDeclarationSyntax field => field.Declaration.Variables.Select(variable => variable.Initializer).OfType<SyntaxNode>(),
                PropertyDeclarationSyntax { Initializer: { } initializer } => [initializer],
                ConstructorDeclarationSyntax constructor when constructor.Modifiers.Any(SyntaxKind.StaticKeyword) => [constructor],
                _ => [],
            }).Concat(type.BaseList?.Types.OfType<PrimaryConstructorBaseTypeSyntax>() ?? []);

    /// <returns>False if the operation can run code that can't be followed.</returns>
    async Task<bool> FollowAsync(IOperation operation, SemanticModel model)
        => await FollowCallAsync(operation).ConfigureAwait(false)
            ?? await FollowOperatorAsync(operation).ConfigureAwait(false)
            ?? await FollowPatternAsync(operation).ConfigureAwait(false)
            ?? await FollowProtocolAsync(operation, model).ConfigureAwait(false)
            ?? CallingNothing.Contains(operation.Kind);

    /// <returns>Null if the operation is not one of these; otherwise what <see cref="FollowAsync"/> gives.</returns>
    async Task<bool?> FollowCallAsync(IOperation operation)
    {
        switch (operation)
        {
            case IInvocationOperation invocation:
                return invocation.TargetMethod.MethodKind != MethodKind.DelegateInvoke
                    && await CallAsync(invocation.TargetMethod).ConfigureAwait(false)
                    && GiveToLibrary(invocation.TargetMethod, invocation.Arguments.Select(argument => argument.Value).Prepend(invocation.Instance));
            case IObjectCreationOperation { Constructor: { } constructor } creation:
                return await CallAsync(constructor).ConfigureAwait(false) && GiveToLibrary(constructor, creation.Arguments.Select(argument => argument.Value));
            case IPropertyReferenceOperation property:
                return await CallMembersAsync(property.Property).ConfigureAwait(false) && GiveToLibrary(property.Property, property.Arguments.Select(argument => argument.Value).Prepend(property.Instance));
            case IEventAssignmentOperation { EventReference: IEventReferenceOperation { Event: var changed } }:
                return await CallAllAsync(changed.AddMethod, changed.RemoveMethod).ConfigureAwait(false);
            case IEventReferenceOperation or IFieldReferenceOperation:
                Initialize(((IMemberReferenceOperation)operation).Member);
                return true;
            case IMethodReferenceOperation method:
                return await CallAsync(method.Method).ConfigureAwait(false);
            case IImplicitIndexerReferenceOperation reference:
                return await CallMembersAsync(reference.LengthSymbol, reference.IndexerSymbol).ConfigureAwait(false);
            default:
                return null;
        }
    }

    async Task<bool?> FollowOperatorAsync(IOperation operation)
        => operation switch
        {
            // Joining strings makes the operands into text.
            IBinaryOperation binary => await CallAllAsync(binary.OperatorMethod, TruthOperatorOf(binary)).ConfigureAwait(false)
                && (binary.Type?.SpecialType != SpecialType.System_String || (Give(WithoutConversions(binary.LeftOperand).Type) && Give(WithoutConversions(binary.RightOperand).Type))),
            IUnaryOperation unary => await CallAllAsync(unary.OperatorMethod).ConfigureAwait(false),
            IIncrementOrDecrementOperation increment => await CallAllAsync(increment.OperatorMethod).ConfigureAwait(false),
            ICompoundAssignmentOperation assignment => await CallAllAsync(assignment.OperatorMethod, assignment.InConversion.MethodSymbol, assignment.OutConversion.MethodSymbol).ConfigureAwait(false)
                && (assignment.Type?.SpecialType != SpecialType.System_String || Give(WithoutConversions(assignment.Value).Type)),
            IConversionOperation conversion => conversion.Type is not IDynamicTypeSymbol && conversion.Operand.Type is not IDynamicTypeSymbol && await CallAllAsync(conversion.OperatorMethod, conversion.Conversion.MethodSymbol).ConfigureAwait(false),
            IInterpolationOperation interpolation => Give(WithoutConversions(interpolation.Expression).Type),
            ITupleBinaryOperation tuple => await CompareTuplesAsync(tuple.LeftOperand.Type).ConfigureAwait(false) && await CompareTuplesAsync(tuple.RightOperand.Type).ConfigureAwait(false),
            IRangeOperation range => await CallAllAsync(range.Method).ConfigureAwait(false),
            IWithOperation copy => await CallAllAsync(copy.CloneMethod).ConfigureAwait(false) && await CallNamedAsync(copy.Type, ".ctor").ConfigureAwait(false),
            _ => null,
        };

    async Task<bool> CompareTuplesAsync(ITypeSymbol? type)
    {
        foreach (var element in type is INamedTypeSymbol { IsTupleType: true } tuple ? tuple.TupleElements : [])
        {
            if (!await CallNamedAsync(element.Type, "op_Equality", "op_Inequality", "op_True", "op_False", "op_Implicit").ConfigureAwait(false) || !await CompareTuplesAsync(element.Type).ConfigureAwait(false))
            {
                return false;
            }
        }

        return true;
    }

    async Task<bool?> FollowPatternAsync(IOperation operation)
        => operation switch
        {
            IRecursivePatternOperation { DeconstructSymbol: { } deconstruct } pattern => deconstruct is IMethodSymbol method ? await CallAsync(method).ConfigureAwait(false) : Give(pattern.InputType),
            IRecursivePatternOperation => true,
            IListPatternOperation pattern => await CallMembersAsync(pattern.LengthSymbol, pattern.IndexerSymbol).ConfigureAwait(false),
            ISlicePatternOperation pattern => await CallMembersAsync(pattern.SliceSymbol).ConfigureAwait(false),
            _ => null,
        };

    /// <summary>Statements and expressions for which the compiler calls members that it finds by their names.</summary>
    async Task<bool?> FollowProtocolAsync(IOperation operation, SemanticModel model)
    {
        switch (operation)
        {
            case IUsingOperation use:
                return await DisposeAsync(use.Resources).ConfigureAwait(false);
            case IUsingDeclarationOperation use:
                return await DisposeAsync(use.DeclarationGroup).ConfigureAwait(false);
            case IForEachLoopOperation { Syntax: CommonForEachStatementSyntax loop } each:
                return await EnumerateAsync(model.GetForEachStatementInfo(loop), WithoutConversions(each.Collection).Type).ConfigureAwait(false)
                    && (loop is not ForEachVariableStatementSyntax variables || await DeconstructAsync(model.GetDeconstructionInfo(variables)).ConfigureAwait(false));
            case ILoopOperation:
                return true;
            case IAwaitOperation { Syntax: AwaitExpressionSyntax wait }:
                var awaiting = model.GetAwaitExpressionInfo(wait);
                return !awaiting.IsDynamic
                    && await CallAllAsync(awaiting.GetAwaiterMethod, awaiting.IsCompletedProperty?.GetMethod, awaiting.GetResultMethod).ConfigureAwait(false)
                    && await CallNamedAsync(awaiting.GetAwaiterMethod?.ReturnType, "OnCompleted", "UnsafeOnCompleted").ConfigureAwait(false);
            case IDeconstructionAssignmentOperation { Syntax: AssignmentExpressionSyntax deconstruction }:
                return await DeconstructAsync(model.GetDeconstructionInfo(deconstruction)).ConfigureAwait(false);
            case ICollectionExpressionOperation collection:
                return await CallAllAsync(collection.ConstructMethod).ConfigureAwait(false) && await CallNamedAsync(collection.Type, "Add", ".ctor").ConfigureAwait(false);
            case ISpreadOperation spread:
                return Give(WithoutConversions(spread.Operand).Type) && await CallNamedAsync(spread.Operand.Type, "GetEnumerator").ConfigureAwait(false);
            default:
                return null;
        }
    }

    /// <summary>The elements of an array that is made for the call, such as that of a `params` parameter, or else the value.</summary>
    static IEnumerable<IOperation> ValuesIn(IOperation value)
        => WithoutConversions(value) is var converted && converted is IArrayCreationOperation { Initializer.ElementValues: var elements } ? elements.SelectMany(ValuesIn) : [converted];

    static IOperation WithoutConversions(IOperation operation) => operation is IConversionOperation { OperatorMethod: null } conversion ? WithoutConversions(conversion.Operand) : operation;

    static IMethodSymbol? TruthOperatorOf(IBinaryOperation binary)
        => binary is { OperatorMethod: { } method, OperatorKind: BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr }
            ? method.ContainingType.GetMembers(binary.OperatorKind == BinaryOperatorKind.ConditionalAnd ? "op_False" : "op_True").OfType<IMethodSymbol>().FirstOrDefault()
            : null;

    async Task<bool> CallMembersAsync(params ISymbol?[] members)
        => await CallAllAsync([.. members.SelectMany(member => member is IPropertySymbol property ? [property.GetMethod, property.SetMethod] : new[] { member as IMethodSymbol })]).ConfigureAwait(false);

    async Task<bool> CallAllAsync(params IMethodSymbol?[] methods)
    {
        foreach (var method in methods.OfType<IMethodSymbol>())
        {
            if (!await CallAsync(method).ConfigureAwait(false))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Calls members that the compiler finds by their names.</summary>
    async Task<bool> CallNamedAsync(ITypeSymbol? type, params string[] names)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            foreach (var member in current.GetMembers().Where(member => names.Contains(member.Name)))
            {
                if (!await CallMembersAsync(member).ConfigureAwait(false))
                {
                    return false;
                }
            }
        }

        return true;
    }

    async Task<bool> DisposeAsync(IOperation resources)
    {
        foreach (var type in AmbientWrites.ResourcesOf(resources).Select(resource => WithoutConversions(resource).Type))
        {
            if (!Give(type) || !await CallNamedAsync(type, "Dispose", "DisposeAsync").ConfigureAwait(false))
            {
                return false;
            }
        }

        return true;
    }

    async Task<bool> EnumerateAsync(ForEachStatementInfo loop, ITypeSymbol? collection)
        => Give(collection)
            && await CallAllAsync(loop.GetEnumeratorMethod, loop.MoveNextMethod, loop.CurrentProperty?.GetMethod, loop.DisposeMethod, loop.ElementConversion.MethodSymbol, loop.CurrentConversion.MethodSymbol).ConfigureAwait(false)
            && await CallNamedAsync(loop.GetEnumeratorMethod?.ReturnType, "Dispose", "DisposeAsync").ConfigureAwait(false);

    async Task<bool> DeconstructAsync(DeconstructionInfo info)
    {
        if (!await CallAllAsync(info.Method, info.Conversion?.MethodSymbol).ConfigureAwait(false))
        {
            return false;
        }

        foreach (var nested in info.Nested)
        {
            if (!await DeconstructAsync(nested).ConfigureAwait(false))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>A static member, and a constructor, can be what initializes its type.</summary>
    void Initialize(ISymbol member)
    {
        for (var type = member.IsStatic || member is IMethodSymbol { MethodKind: MethodKind.Constructor } ? member.ContainingType : null; type is { DeclaringSyntaxReferences.IsEmpty: false }; type = type.BaseType)
        {
            if (this._seenTypes.Add(type.OriginalDefinition.ToDisplayString()))
            {
                this._toSearch.Enqueue(type.OriginalDefinition);
            }
        }
    }

    async Task<bool> CallAsync(IMethodSymbol called)
    {
        var method = (called.ReducedFrom ?? called).OriginalDefinition;
        method = method.PartialImplementationPart ?? method;
        Initialize(method);
        var declaration = method.DeclaringSyntaxReferences.FirstOrDefault();
        if (!this._seenFunctions.Add((declaration?.SyntaxTree.FilePath, declaration?.Span.Start ?? 0, method.ToDisplayString())))
        {
            return true;
        }

        IEnumerable<ISymbol> targets = [method];
        if (method.ContainingType?.TypeKind == TypeKind.Interface)
        {
            targets = targets.Concat(await SymbolFinder.FindImplementationsAsync(method, solution, cancellationToken: cancellationToken).ConfigureAwait(false));
        }
        else if (method.IsVirtual || method.IsAbstract || method.IsOverride)
        {
            targets = targets.Concat(await SymbolFinder.FindOverridesAsync(method, solution, cancellationToken: cancellationToken).ConfigureAwait(false));
        }

        foreach (var target in targets.OfType<IMethodSymbol>().Where(target => !target.IsAsync))
        {
            this._toSearch.Enqueue(target);
            if (target.MethodKind == MethodKind.Constructor && target.ContainingType.BaseType?.InstanceConstructors.FirstOrDefault(constructor => constructor.Parameters.All(parameter => parameter.IsOptional || parameter.IsParams)) is { } inherited && !await CallAsync(inherited).ConfigureAwait(false))
            {
                return false;
            }

            // What the compiler writes for a record calls the members of its fields.
            if (target.IsImplicitlyDeclared && target.ContainingType is { IsRecord: true } record && target.MethodKind != MethodKind.Constructor && !record.GetMembers().OfType<IFieldSymbol>().Where(field => !field.IsStatic).All(field => Give(field.Type)))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>The library can call what it gets, and code of the workspace is searched itself.</summary>
    bool GiveToLibrary(ISymbol called, IEnumerable<IOperation?> values)
        => !called.OriginalDefinition.DeclaringSyntaxReferences.IsEmpty || values.OfType<IOperation>().SelectMany(ValuesIn).All(value => value is IDelegateCreationOperation or IAnonymousFunctionOperation || Give(value.Type));

    /// <summary>Follows the members of the workspace that the library can call on a value of the type, or on one in it.</summary>
    /// <returns>False for a delegate, whose code is not known, and for a `dynamic` value.</returns>
    bool Give(ITypeSymbol? type)
    {
        if (type is null)
        {
            return true;
        }

        if (type.TypeKind == TypeKind.Delegate || type is IDynamicTypeSymbol or IFunctionPointerTypeSymbol)
        {
            return false;
        }

        if (type is IArrayTypeSymbol array)
        {
            return Give(array.ElementType);
        }

        var name = type is ITypeParameterSymbol ? "object" : NameOf(type);
        if (!this._seenArguments.Add(type.ToDisplayString()))
        {
            return true;
        }

        foreach (var method in this._calledByLibrary![name].Where(method => !method.IsAsync))
        {
            this._toSearch.Enqueue(method);
        }

        return type is not INamedTypeSymbol named
            || (named.IsAnonymousType ? named.GetMembers().OfType<IPropertySymbol>().Select(property => property.Type) : named.TypeArguments).All(Give);
    }

    static string NameOf(ITypeSymbol type) => type.OriginalDefinition.ToDisplayString();

    /// <summary>The members that override or implement members of a library, by the name of each type that a value with them can have.</summary>
    async Task<ILookup<string, IMethodSymbol>> FindCalledByLibraryAsync()
    {
        var found = new List<(string Type, IMethodSymbol Method)>();
        foreach (var project in solution.Projects)
        {
            var compilation = (await project.GetCompilationAsync(cancellationToken).ConfigureAwait(false))!;
            foreach (var type in MethodTargets.AllTypes(compilation.Assembly.GlobalNamespace))
            {
                var implemented = type.AllInterfaces.Where(contract => contract.DeclaringSyntaxReferences.IsEmpty)
                    .SelectMany(contract => contract.GetMembers()).Select(type.FindImplementationForInterfaceMember).OfType<IMethodSymbol>()
                    .Where(method => !method.DeclaringSyntaxReferences.IsEmpty);
                var overriding = type.GetMembers().OfType<IMethodSymbol>().Where(OverridesLibrary);
                var methods = implemented.Concat(overriding).ToList();
                List<ITypeSymbol> types = [.. BasesOf(type), .. type.AllInterfaces];
                found.AddRange(methods.SelectMany(method => types.Select(NameOf).Distinct().Select(name => (name, method))));
            }
        }

        return found.ToLookup(item => item.Type, item => item.Method, StringComparer.Ordinal);
    }

    static IEnumerable<ITypeSymbol> BasesOf(ITypeSymbol type)
    {
        for (var current = type; current is not null; current = current.BaseType)
        {
            yield return current;
        }
    }

    static bool OverridesLibrary(IMethodSymbol method)
    {
        for (var overridden = method.OverriddenMethod; overridden is not null; overridden = overridden.OverriddenMethod)
        {
            if (overridden.DeclaringSyntaxReferences.IsEmpty)
            {
                return true;
            }
        }

        return false;
    }
}

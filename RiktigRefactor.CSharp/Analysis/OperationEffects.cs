using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace RiktigRefactor.CSharp.Analysis;

/// <summary>What evaluating an expression does besides giving a value. None means that it gives the same value, whatever runs before or after it.</summary>
[Flags]
public enum Effects
{
    None = 0,

    /// <summary>The value depends on something that other code can change.</summary>
    ReadsMemory = 1,

    MayFail = 2,

    /// <summary>It can run code of the program, or write something.</summary>
    RunsCode = 4,

    /// <summary>It has an operation that nobody has looked at.</summary>
    Unknown = 8,
}

/// <summary>
/// Finds what evaluating an operation does, from the lists in <see cref="ReviewedOperations"/>: an operation that is in none is unknown.
/// Another thread is not considered, as the specification says.
/// </summary>
/// <param name="model">The code around the operations.</param>
/// <param name="solution">What the code is in.</param>
/// <param name="cancellationToken">Stops the search.</param>
public class OperationEffects(SemanticModel model, Solution solution, CancellationToken cancellationToken)
{
    readonly Dictionary<ISymbol, VariableUses> _uses = [with(SymbolEqualityComparer.Default)];
    readonly Dictionary<ISymbol, bool> _fixedMembers = [with(SymbolEqualityComparer.Default)];

    /// <summary>
    /// True if evaluating the two in either order gives the same: one of them does nothing and depends on nothing, or neither runs code, and at most one can fail.
    /// </summary>
    public static bool AreIndependent(Effects first, Effects second)
        => first == Effects.None
            || second == Effects.None
            || (((first | second) & (Effects.RunsCode | Effects.Unknown)) == 0 && (first & second & Effects.MayFail) == 0);

    /// <param name="meanwhile">The code that may run before the operation instead of after it, or after it instead of before it.</param>
    public Effects Of(IOperation operation, SyntaxNode meanwhile)
    {
        if (operation.ConstantValue.HasValue)
        {
            return Effects.None;
        }

        if (ReviewedOperations.RunningAnything.ContainsKey(operation.Kind))
        {
            return Effects.RunsCode;
        }

        if (!ReviewedOperations.WithoutHiddenEffect.ContainsKey(operation.Kind))
        {
            return Effects.Unknown;
        }

        // What `nameof` names is not evaluated, and neither is the body of a lambda.
        return operation is INameOfOperation or IDelegateCreationOperation { Target: IAnonymousFunctionOperation }
            ? Effects.None
            : operation.ChildOperations.Aggregate(OfItself(operation, meanwhile), (effects, child) => effects | Of(child, meanwhile));
    }

    /// <summary>
    /// What making the value into text does, in a concatenation of strings or an interpolated string: it calls `ToString`, which for a number, also a constant one, depends on the current culture.
    /// </summary>
    public static Effects OfFormatting(IOperation value)
    {
        while (value is IConversionOperation { OperatorMethod: null } conversion)
        {
            value = conversion.Operand;
        }

        return value.ConstantValue is { HasValue: true, Value: null } || value.Type is { SpecialType: SpecialType.System_String or SpecialType.System_Char or SpecialType.System_Boolean }
            ? Effects.None
            : Effects.RunsCode;
    }

    public static bool IsStringConcatenation(IBinaryOperation binary)
        => binary is { OperatorKind: BinaryOperatorKind.Add, Type.SpecialType: SpecialType.System_String } && IsOfLanguage(binary.OperatorMethod);

    /// <summary>What the operation does without what its operands do.</summary>
    /// <param name="meanwhile">As for <see cref="Of"/>.</param>
    public Effects WithoutOperands(IOperation operation, SyntaxNode meanwhile)
        => operation.ConstantValue.HasValue ? Effects.None
            : ReviewedOperations.RunningAnything.ContainsKey(operation.Kind) ? Effects.RunsCode
            : ReviewedOperations.WithoutHiddenEffect.ContainsKey(operation.Kind) ? OfItself(operation, meanwhile)
            : Effects.Unknown;

    public VariableUses UsesOf(ISymbol variable)
    {
        if (!this._uses.TryGetValue(variable, out var uses))
        {
            uses = new VariableUses(model, variable, cancellationToken);
            this._uses[variable] = uses;
        }

        return uses;
    }

    Effects OfItself(IOperation operation, SyntaxNode meanwhile) => operation switch
    {
        IInstanceReferenceOperation instance => OfInstance(instance),
        ILocalReferenceOperation local => local.IsDeclaration ? Effects.RunsCode : OfVariable(local.Local, local.Local.IsRef, meanwhile),
        IParameterReferenceOperation parameter => OfVariable(parameter.Parameter, parameter.Parameter.RefKind != RefKind.None, meanwhile),
        IFieldReferenceOperation field => OfField(field, meanwhile),
        IPropertyReferenceOperation property => OfProperty(property, meanwhile),
        IInvocationOperation invocation => IsKnownCall(invocation.TargetMethod) ? Effects.None : Effects.RunsCode,
        IArrayElementReferenceOperation => Effects.ReadsMemory | Effects.MayFail,
        IConversionOperation conversion => OfConversion(conversion),
        IUnaryOperation unary => OfUnary(unary),
        IBinaryOperation binary => OfBinary(binary),
        IConditionalOperation conditional => conditional.IsRef ? Effects.ReadsMemory : Effects.None,
        ICoalesceOperation coalesce => IsValueKept(coalesce.ValueConversion) ? Effects.None : Effects.RunsCode,
        IArrayCreationOperation creation => creation.DimensionSizes.All(size => size.ConstantValue.HasValue) ? Effects.None : Effects.MayFail,
        IDelegateCreationOperation creation => OfDelegate(creation),
        IInterpolationOperation interpolation => OfFormatting(interpolation.Expression),
        IInterpolatedStringOperation text => text.Type is { SpecialType: SpecialType.System_String } ? Effects.None : Effects.RunsCode,
        IIsTypeOperation test => IsUnion(test.ValueOperand.Type) ? Effects.RunsCode : Effects.None,
        IIsPatternOperation test => IsUnion(test.Value.Type) ? Effects.RunsCode : Effects.None,
        ISwitchExpressionOperation choice => IsUnion(choice.Value.Type) ? Effects.RunsCode : Effects.MayFail,
        IPatternOperation pattern => OfPattern(pattern),
        _ => Effects.None,
    };

    static Effects OfInstance(IInstanceReferenceOperation instance) => instance.ReferenceKind switch
    {
        // `base` in a struct has the type `ValueType`, though it is the struct.
        InstanceReferenceKind.ContainingTypeInstance => instance.Type is { IsReferenceType: true, SpecialType: not SpecialType.System_ValueType } ? Effects.None : Effects.ReadsMemory,

        // The value that a property pattern tests, which has been read.
        InstanceReferenceKind.PatternInput => Effects.None,
        _ => Effects.Unknown,
    };

    /// <summary>A reference, and a parameter of a primary constructor, can be changed under another name or by any member.</summary>
    Effects OfVariable(ISymbol variable, bool isReference, SyntaxNode meanwhile)
        => !isReference && UsesOf(variable).IsUnchangedBy(meanwhile) ? Effects.None : Effects.ReadsMemory;

    Effects OfField(IFieldReferenceOperation reference, SyntaxNode meanwhile)
    {
        var field = reference.Field;
        if (field.IsStatic)
        {
            return field is { Name: nameof(string.Empty), ContainingType.SpecialType: SpecialType.System_String } ? Effects.None : Effects.RunsCode;
        }

        if (field.IsVolatile || field.IsFixedSizeBuffer || field.RefKind != RefKind.None || reference.Instance is null)
        {
            return Effects.RunsCode;
        }

        // A part of a struct is as fixed as the struct.
        if (reference.Instance.Type is { IsReferenceType: false } && reference.Instance is not IInstanceReferenceOperation)
        {
            return Effects.None;
        }

        return OfMemberOfObject(reference.Instance, field is { IsReadOnly: true, DeclaredAccessibility: Accessibility.Private } && IsFixed(reference, field, meanwhile));
    }

    Effects OfProperty(IPropertyReferenceOperation reference, SyntaxNode meanwhile)
    {
        var property = reference.Property;
        if (IsKnownProperty(property))
        {
            return property.ContainingType.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T && property.Name == nameof(Nullable<>.HasValue) ? Effects.None : Effects.MayFail;
        }

        if (reference.Instance is null || !IsAutomatic(property))
        {
            return Effects.RunsCode;
        }

        return OfMemberOfObject(reference.Instance, property.SetMethod is null && IsFixed(reference, property, meanwhile));
    }

    static Effects OfMemberOfObject(IOperation instance, bool isFixed) => instance switch
    {
        IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance, Type.IsReferenceType: true } => isFixed ? Effects.None : Effects.ReadsMemory,
        IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.PatternInput } => Effects.ReadsMemory,
        _ => Effects.ReadsMemory | Effects.MayFail,
    };

    /// <summary>These read a value that can't change after the object is made, and can fail only for null, an index or a missing value.</summary>
    static bool IsKnownProperty(IPropertySymbol property)
        => (property.ContainingType.OriginalDefinition.SpecialType, property.MetadataName) is
            (SpecialType.System_String, "Length" or "Chars")
            or (SpecialType.System_Array, "Length" or "LongLength" or "Rank")
            or (SpecialType.System_Nullable_T, "HasValue" or "Value");

    static bool IsKnownCall(IMethodSymbol method)
        => (method.ContainingType.OriginalDefinition.SpecialType, method.Name) is
            (SpecialType.System_String, nameof(string.IsNullOrEmpty) or nameof(string.IsNullOrWhiteSpace))
            or (SpecialType.System_Object, nameof(ReferenceEquals))
            or (SpecialType.System_Nullable_T, nameof(Nullable<>.GetValueOrDefault));

    /// <summary>True for a property of a class whose getter is made by the compiler and can't be overridden, so that it only reads a field.</summary>
    bool IsAutomatic(IPropertySymbol property)
        => property is { IsStatic: false, IsIndexer: false, IsVirtual: false, IsAbstract: false, IsOverride: false, IsExtern: false, RefKind: RefKind.None, ContainingType.TypeKind: TypeKind.Class }
            && property.PartialDefinitionPart is null
            && property.PartialImplementationPart is null
            && property.OriginalDefinition.DeclaringSyntaxReferences is [var reference]
            && reference.GetSyntax(cancellationToken) switch
            {
                // The parameter of a record makes one.
                ParameterSyntax => true,
                PropertyDeclarationSyntax { ExpressionBody: null, AccessorList.Accessors: var accessors }
                    => accessors.FirstOrDefault(accessor => accessor.IsKind(SyntaxKind.GetAccessorDeclaration)) is { Body: null, ExpressionBody: null, AttributeLists.Count: 0 },
                _ => false,
            }
            && !ConfigurationDependentCode.IsIn(reference.SyntaxTree, solution, cancellationToken);

    /// <summary>
    /// True if a readonly field or property of <c>this</c> has the value that it keeps.
    /// Only a constructor writes one, by assigning it, and a constructor is over, or has called the method that reads it, directly or not, and can't go on while that method runs.
    /// It does go on while the rest of an asynchronous method waits after an `await`.
    /// What an `init` accessor can write is not fixed: an object initializer can itself wait, `new Order { Id = await next }`, and go on at any time, when the constructor may have made the object known to others.
    /// </summary>
    bool IsFixed(IOperation reference, ISymbol member, SyntaxNode meanwhile)
        => reference.Syntax.Ancestors().OfType<MemberDeclarationSyntax>().FirstOrDefault() is MethodDeclarationSyntax or PropertyDeclarationSyntax { Initializer: null } or IndexerDeclarationSyntax
            && !meanwhile.DescendantNodesAndSelf().Any(node => node is AwaitExpressionSyntax)
            && IsOnlyAssignedByConstructors(member.OriginalDefinition);

    /// <summary>
    /// True if only assignments in constructors write the member. A constructor can also lend a reference to a readonly field to a call, which can write it while it runs a method of the object.
    /// Other types can't use a private field.
    /// </summary>
    bool IsOnlyAssignedByConstructors(ISymbol member)
    {
        if (!this._fixedMembers.TryGetValue(member, out var isFixed))
        {
            isFixed = member is IPropertySymbol
                || (member.ContainingType.TypeKind == TypeKind.Class
                    && !member.ContainingType.GetAttributes().Any(attribute => attribute.AttributeClass?.Name == "StructLayoutAttribute")
                    && member.ContainingType.DeclaringSyntaxReferences.All(part => HasNoOtherWriteOf(member, part.GetSyntax(cancellationToken))));
            this._fixedMembers[member] = isFixed;
        }

        return isFixed;
    }

    bool HasNoOtherWriteOf(ISymbol field, SyntaxNode type)
    {
        if (!model.Compilation.ContainsSyntaxTree(type.SyntaxTree) || ConfigurationDependentCode.IsIn(type.SyntaxTree, solution, cancellationToken))
        {
            return false;
        }

        var typeModel = type.SyntaxTree == model.SyntaxTree ? model : model.Compilation.GetSemanticModel(type.SyntaxTree);
        return type.DescendantNodes().OfType<IdentifierNameSyntax>()
            .Where(name => name.Identifier.ValueText == field.Name && SymbolEqualityComparer.Default.Equals(typeModel.GetSymbolInfo(name, cancellationToken).Symbol?.OriginalDefinition, field))
            .Select(name => name.Parent is MemberAccessExpressionSyntax access && access.Name == name ? access : (ExpressionSyntax)name)
            .All(use => VariableUses.Classify(typeModel, use, cancellationToken) switch
            {
                VariableUses.Use.Reads => true,
                VariableUses.Use.Writes => !IsInInitAccessor(use),

                // Elsewhere, a call on a readonly field of a struct gets a copy.
                VariableUses.Use.Lends => !IsInInitAccessor(use) && !use.Ancestors().Any(ancestor => ancestor is ConstructorDeclarationSyntax),
                _ => false,
            });
    }

    static bool IsInInitAccessor(SyntaxNode node) => node.Ancestors().Any(ancestor => ancestor.IsKind(SyntaxKind.InitAccessorDeclaration));

    static Effects OfConversion(IConversionOperation operation)
    {
        var conversion = operation.GetConversion();
        if (conversion.IsUserDefined || operation.Type is null or IDynamicTypeSymbol || operation.Operand.Type is IDynamicTypeSymbol)
        {
            return conversion.IsIdentity ? Effects.None : Effects.RunsCode;
        }

        if (conversion.IsIdentity || conversion.IsBoxing || conversion.IsNullLiteral || conversion.IsDefaultLiteral || conversion.IsConstantExpression)
        {
            return Effects.None;
        }

        // A nullable conversion can hold a conversion of tuples, and that one of any elements.
        var isOfTuple = (NullableTypes.ValueTypeIn(operation.Type) ?? operation.Type).IsTupleType;
        if (conversion.IsReference || conversion.IsUnboxing || (conversion.IsNullable && !isOfTuple))
        {
            return conversion.IsImplicit && !operation.IsChecked ? Effects.None : Effects.MayFail;
        }

        var isExact = conversion.IsImplicit || !(operation.IsChecked || IsDecimal(operation.Type) || IsDecimal(operation.Operand.Type));
        return conversion switch
        {
            { IsNumeric: true } or { IsEnumeration: true } => isExact ? Effects.None : Effects.MayFail,
            _ => Effects.RunsCode,
        };
    }

    static bool IsValueKept(CommonConversion conversion)
        => conversion is { Exists: true, IsUserDefined: false, IsImplicit: true } && (conversion.IsIdentity || conversion.IsReference || conversion.IsNumeric || conversion.IsNullable);

    static Effects OfUnary(IUnaryOperation unary)
    {
        if (!IsOfLanguage(unary.OperatorMethod) || !IsOperandOfLanguage(unary.Operand.Type))
        {
            return Effects.RunsCode;
        }

        return unary.OperatorKind switch
        {
            UnaryOperatorKind.Not or UnaryOperatorKind.BitwiseNegation or UnaryOperatorKind.Plus => Effects.None,
            UnaryOperatorKind.Minus => unary.IsChecked ? Effects.MayFail : Effects.None,
            UnaryOperatorKind.Hat => Effects.MayFail,
            _ => Effects.RunsCode,
        };
    }

    static Effects OfBinary(IBinaryOperation binary)
    {
        if (IsStringConcatenation(binary))
        {
            return OfFormatting(binary.LeftOperand) | OfFormatting(binary.RightOperand);
        }

        if (!IsOfLanguage(binary.OperatorMethod) || !IsOperandOfLanguage(binary.LeftOperand.Type) || !IsOperandOfLanguage(binary.RightOperand.Type))
        {
            return Effects.RunsCode;
        }

        var isDecimal = IsDecimal(binary.LeftOperand.Type) || IsDecimal(binary.RightOperand.Type);
        return binary.OperatorKind switch
        {
            BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals
                or BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual
                or BinaryOperatorKind.And or BinaryOperatorKind.Or or BinaryOperatorKind.ExclusiveOr or BinaryOperatorKind.ConditionalAnd or BinaryOperatorKind.ConditionalOr
                or BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift or BinaryOperatorKind.UnsignedRightShift => Effects.None,
            BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply
                => binary.IsChecked || isDecimal || binary.Type is { IsReferenceType: true } ? Effects.MayFail : Effects.None,
            BinaryOperatorKind.Divide or BinaryOperatorKind.Remainder => Effects.MayFail,
            _ => Effects.RunsCode,
        };
    }

    /// <summary>Roslyn gives a method for some operators that the language defines, such as those of <c>decimal</c> and <c>string</c>.</summary>
    public static bool IsOfLanguage(IMethodSymbol? operatorMethod) => operatorMethod is null || operatorMethod.ContainingType.SpecialType != SpecialType.None;

    /// <summary>Not <c>dynamic</c>, a pointer, or a struct, such as a tuple or a union, that the compiler compares by calling its members.</summary>
    static bool IsOperandOfLanguage(ITypeSymbol? type)
    {
        var operand = NullableTypes.ValueTypeIn(type) ?? type;
        return operand switch
        {
            null => true,
            IDynamicTypeSymbol or IPointerTypeSymbol or IFunctionPointerTypeSymbol => false,
            { IsReferenceType: true } => !IsUnion(operand),
            { TypeKind: TypeKind.Enum } => true,
            _ => operand.SpecialType is (>= SpecialType.System_Boolean and <= SpecialType.System_Double) or SpecialType.System_IntPtr or SpecialType.System_UIntPtr,
        };
    }

    static bool IsDecimal(ITypeSymbol? type) => (NullableTypes.ValueTypeIn(type) ?? type) is { SpecialType: SpecialType.System_Decimal };

    /// <summary>Making a delegate from `value.Method` fails when the value is null, which `this` is not.</summary>
    static Effects OfDelegate(IDelegateCreationOperation creation) => creation.Target switch
    {
        IMethodReferenceOperation { Instance: null, Method: { IsStatic: true, IsExtensionMethod: false } method } => method.IsAbstract || method.IsVirtual ? Effects.RunsCode : Effects.None,
        IMethodReferenceOperation { Instance: IInstanceReferenceOperation } => Effects.None,
        IMethodReferenceOperation { Instance: not null } => Effects.MayFail,
        _ => Effects.RunsCode,
    };

    static Effects OfPattern(IPatternOperation pattern)
    {
        var isPlain = !IsUnion(pattern.InputType) && pattern switch
        {
            IRecursivePatternOperation recursive => recursive is { DeconstructSymbol: null, DeclaredSymbol: null, DeconstructionSubpatterns.IsEmpty: true },
            IConstantPatternOperation constant => constant.Value.ConstantValue.HasValue,
            IRelationalPatternOperation relational => relational.Value.ConstantValue.HasValue,
            _ => true,
        };
        return isPlain ? Effects.None : Effects.RunsCode;
    }

    /// <summary>A test of a union looks at the value in it, by calling members that the union may declare itself.</summary>
    public static bool IsUnion(ITypeSymbol? type)
        => (NullableTypes.ValueTypeIn(type) ?? type)?.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "System.Runtime.CompilerServices.UnionAttribute") == true;
}

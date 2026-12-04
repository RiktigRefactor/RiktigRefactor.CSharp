using System.Collections.Immutable;
using System.Globalization;
using System.Reflection.Metadata;

namespace RiktigRefactor.CSharp.CompiledCode;

/// <summary>Describes the types in the signatures of an assembly.</summary>
public class SignatureDescriber(CompiledProject project, CompilerMadeNames? made) : ISignatureTypeProvider<DescribedType, object?>
{
    public static string Describe(MethodSignature<DescribedType> signature)
        => string.Create(CultureInfo.InvariantCulture, $"{signature.Header} {signature.GenericParameterCount} {signature.ReturnType.Text}({string.Join(',', signature.ParameterTypes.Select(type => type.Text))})");

    public DescribedType GetPrimitiveType(PrimitiveTypeCode typeCode) => new(typeCode.ToString());

    public DescribedType GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind) => new(project.Describe(handle, made), (project, handle));

    public DescribedType GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
        => project.Resolve(handle) is { } resolved
            ? new DescribedType(resolved.Project.Describe(resolved.Type, made), resolved)
            : new DescribedType(project.FullName(handle));

    public DescribedType GetTypeFromSpecification(MetadataReader reader, object? genericContext, TypeSpecificationHandle handle, byte rawTypeKind)
        => reader.GetTypeSpecification(handle).DecodeSignature(this, genericContext);

    public DescribedType GetGenericInstantiation(DescribedType genericType, ImmutableArray<DescribedType> typeArguments)
        => new($"{genericType.Text}<{string.Join(',', typeArguments.Select(type => type.Text))}>", genericType.Definition);

    public DescribedType GetSZArrayType(DescribedType elementType) => new($"{elementType.Text}[]");

    public DescribedType GetArrayType(DescribedType elementType, ArrayShape shape) => new(string.Create(CultureInfo.InvariantCulture, $"{elementType.Text}[{shape.Rank}]"));

    public DescribedType GetByReferenceType(DescribedType elementType) => new($"{elementType.Text}&");

    public DescribedType GetPointerType(DescribedType elementType) => new($"{elementType.Text}*");

    public DescribedType GetPinnedType(DescribedType elementType) => new($"{elementType.Text} pinned");

    public DescribedType GetModifiedType(DescribedType modifier, DescribedType unmodifiedType, bool isRequired) => new($"{unmodifiedType.Text} {modifier.Text} {isRequired}");

    public DescribedType GetFunctionPointerType(MethodSignature<DescribedType> signature) => new($"function {Describe(signature)}");

    public DescribedType GetGenericTypeParameter(object? genericContext, int index) => new(string.Create(CultureInfo.InvariantCulture, $"type parameter {index}"));

    public DescribedType GetGenericMethodParameter(object? genericContext, int index) => new(string.Create(CultureInfo.InvariantCulture, $"method type parameter {index}"));
}

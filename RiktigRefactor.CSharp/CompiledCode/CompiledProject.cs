using System.Collections.Immutable;
using System.Globalization;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using RiktigRefactor.CSharp.Analysis;
using RiktigRefactor.CSharp.Verification;

namespace RiktigRefactor.CSharp.CompiledCode;

/// <summary>
/// An assembly of the workspace, whose types and members are identified by the place of their source declarations.
/// So a declaration has the same identity before and after it is renamed or moved.
/// </summary>
public partial class CompiledProject
{
    readonly Dictionary<TypeDefinitionHandle, string> _typeIds = [];
    readonly Dictionary<EntityHandle, string> _memberIds = [];
    readonly Dictionary<string, TypeDefinitionHandle> _typesByName = [with(StringComparer.Ordinal)];
    readonly Dictionary<string, CompiledProject> _references = [with(StringComparer.Ordinal)];
    readonly OperationDescriber _describer;

    public CompiledProject(ProjectId id, Compilation compilation, ImmutableArray<byte> image, IEnumerable<CompiledProject> references, OperationDescriber describer)
    {
        Id = id;
        Image = new PEReader(image);
        Reader = Image.GetMetadataReader();
        this._describer = describer;
        foreach (var reference in references)
        {
            this._references[reference.Name] = reference;
            foreach (var (name, indirect) in reference._references)
            {
                this._references.TryAdd(name, indirect);
            }
        }

        foreach (var handle in Reader.TypeDefinitions)
        {
            this._typesByName[FullName(handle)] = handle;
        }

        foreach (var type in MethodTargets.AllTypes(compilation.Assembly.GlobalNamespace))
        {
            if (this._typesByName.TryGetValue(FullName(type), out var handle))
            {
                this._typeIds[handle] = describer.Describe(type);
                IdentifyMembers(type, handle);
            }
        }
    }

    public ProjectId Id { get; }

    public PEReader Image { get; }

    public MetadataReader Reader { get; }

    string Name => Reader.GetString(Reader.GetAssemblyDefinition().Name);

    /// <summary>The methods that a source declaration leads to. The ones that the compiler makes for lambdas, iterators and the like are found through the code that uses them.</summary>
    public IEnumerable<MethodDefinitionHandle> DeclaredMethods()
        => this._typeIds.Keys.SelectMany(type => Reader.GetTypeDefinition(type).GetMethods())
            .Where(method => Reader.GetMethodDefinition(method).RelativeVirtualAddress != 0 && !IsCompilerMade(method));

    public string DisplayName(MethodDefinitionHandle method)
        => $"{FullName(Reader.GetMethodDefinition(method).GetDeclaringType())}.{Reader.GetString(Reader.GetMethodDefinition(method).Name)}";

    public bool IsStaticConstructor(MethodDefinitionHandle method) => Reader.StringComparer.Equals(Reader.GetMethodDefinition(method).Name, ".cctor");

    /// <param name="made">Names the types that the compiler makes; null to give them the names in the assembly.</param>
    public string Describe(TypeDefinitionHandle type, CompilerMadeNames? made)
    {
        if (this._typeIds.TryGetValue(type, out var id))
        {
            return id;
        }

        var name = FullName(type);
        return name.Contains('<', StringComparison.Ordinal) && !IsShared(name)
            ? made?.Describe(this, type) ?? name
            : AnonymousTypeNumber().Replace(name, "anonymous type");
    }

    public string Describe(MethodDefinitionHandle method, CompilerMadeNames? made)
        => this._memberIds.TryGetValue(method, out var id)
            ? id
            : (IsCompilerMade(method) ? made?.Describe(this, method) : null) ?? DescribeByName(method, Reader.GetMethodDefinition(method).GetDeclaringType(), Reader.GetMethodDefinition(method).Name, made) + Signature(method);

    public string Describe(FieldDefinitionHandle field, CompilerMadeNames? made)
        => this._memberIds.TryGetValue(field, out var id)
            ? id
            : (IsCompilerMade(Reader.GetFieldDefinition(field).GetDeclaringType(), Reader.GetFieldDefinition(field).Name) ? made?.Describe(this, field) : null)
                ?? DescribeByName(field, Reader.GetFieldDefinition(field).GetDeclaringType(), Reader.GetFieldDefinition(field).Name, made);

    /// <summary>True for a field that a source declaration leads to.</summary>
    public bool IsDeclared(FieldDefinitionHandle field) => this._memberIds.ContainsKey(field);

    /// <summary>The type of the workspace that a reference in this assembly means, if it is one.</summary>
    public (CompiledProject Project, TypeDefinitionHandle Type)? Resolve(TypeReferenceHandle reference)
    {
        var scope = Reader.GetTypeReference(reference).ResolutionScope;
        while (scope.Kind == HandleKind.TypeReference)
        {
            scope = Reader.GetTypeReference((TypeReferenceHandle)scope).ResolutionScope;
        }

        return scope.Kind == HandleKind.AssemblyReference
            && this._references.TryGetValue(Reader.GetString(Reader.GetAssemblyReference((AssemblyReferenceHandle)scope).Name), out var project)
            && project._typesByName.TryGetValue(FullName(reference), out var type)
                ? (project, type)
                : null;
    }

    /// <summary>The member of a type in this assembly that a reference elsewhere means.</summary>
    public EntityHandle? FindMember(TypeDefinitionHandle type, string name, string signature)
    {
        var definition = Reader.GetTypeDefinition(type);
        foreach (var method in definition.GetMethods().Where(method => Reader.StringComparer.Equals(Reader.GetMethodDefinition(method).Name, name) && Signature(method) == signature))
        {
            return method;
        }

        foreach (var field in definition.GetFields().Where(field => Reader.StringComparer.Equals(Reader.GetFieldDefinition(field).Name, name)))
        {
            return field;
        }

        return null;
    }

    public string FullName(TypeReferenceHandle handle)
    {
        var reference = Reader.GetTypeReference(handle);
        return reference.ResolutionScope.Kind == HandleKind.TypeReference
            ? $"{FullName((TypeReferenceHandle)reference.ResolutionScope)}+{Reader.GetString(reference.Name)}"
            : Qualified(Reader.GetString(reference.Namespace), Reader.GetString(reference.Name));
    }

    /// <summary>The helpers that the compiler shares in the whole assembly, whose names say what they do.</summary>
    static bool IsShared(string typeName)
        => typeName.StartsWith("<PrivateImplementationDetails>", StringComparison.Ordinal)
            || typeName.StartsWith("<>f__AnonymousType", StringComparison.Ordinal)
            || typeName.StartsWith("<>y__", StringComparison.Ordinal)
            || typeName.StartsWith("<>z__", StringComparison.Ordinal)
            || typeName.StartsWith("<>A", StringComparison.Ordinal)
            || typeName.StartsWith("<>F", StringComparison.Ordinal);

    static string FullName(INamedTypeSymbol type)
    {
        if (type.ContainingType is not null)
        {
            return $"{FullName(type.ContainingType)}+{type.MetadataName}";
        }

        var parts = new Stack<string>();
        for (var space = type.ContainingNamespace; space is { IsGlobalNamespace: false }; space = space.ContainingNamespace)
        {
            parts.Push(space.MetadataName);
        }

        return Qualified(string.Join('.', parts), type.MetadataName);
    }

    static string Qualified(string space, string name) => space.Length == 0 ? name : $"{space}.{name}";

    /// <summary>A struct's constructor without parameters that no source declares exists only for the compiler, and neither does a partial method without a body.</summary>
    static bool IsInAssembly(IMethodSymbol method)
        => method is not { MethodKind: MethodKind.Constructor, IsImplicitlyDeclared: true, Parameters.Length: 0, ContainingType.TypeKind: TypeKind.Struct or TypeKind.Enum }
            and not { IsPartialDefinition: true, PartialImplementationPart: null };

    [GeneratedRegex("<>f__AnonymousType[0-9]+", RegexOptions.CultureInvariant)]
    private static partial Regex AnonymousTypeNumber();

    string FullName(TypeDefinitionHandle handle)
    {
        var definition = Reader.GetTypeDefinition(handle);
        var name = Reader.GetString(definition.Name);
        return definition.GetDeclaringType() is { IsNil: false } container
            ? $"{FullName(container)}+{name}"
            : Qualified(Reader.GetString(definition.Namespace), name);
    }

    bool IsCompilerMade(MethodDefinitionHandle method)
        => !this._memberIds.ContainsKey(method) && IsCompilerMade(Reader.GetMethodDefinition(method).GetDeclaringType(), Reader.GetMethodDefinition(method).Name);

    bool IsCompilerMade(TypeDefinitionHandle type, StringHandle member)
    {
        var typeName = FullName(type);
        return !IsShared(typeName)
            && (Reader.GetString(member).StartsWith('<') || (!this._typeIds.ContainsKey(type) && typeName.Contains('<', StringComparison.Ordinal)));
    }

    string DescribeByName(EntityHandle member, TypeDefinitionHandle type, StringHandle name, CompilerMadeNames? made)
    {
        // A query variable can be a property of an anonymous type, and change its name.
        var methods = Reader.GetTypeDefinition(type).GetMethods();
        var memberName = FullName(type).StartsWith("<>f__AnonymousType", StringComparison.Ordinal) && member.Kind == HandleKind.MethodDefinition
            ? methods.TakeWhile(method => method != member).Count().ToString(CultureInfo.InvariantCulture)
            : Reader.GetString(name);
        return $"{Describe(type, made)}::{memberName} {member.Kind}";
    }

    string Signature(MethodDefinitionHandle method)
        => SignatureDescriber.Describe(Reader.GetMethodDefinition(method).DecodeSignature(new SignatureDescriber(this, null), null));

    /// <summary>The compiler writes the members of a type in the order in which it lists them, so members with the same name are told apart by their order.</summary>
    void IdentifyMembers(INamedTypeSymbol type, TypeDefinitionHandle handle)
    {
        var definition = Reader.GetTypeDefinition(handle);
        var declaredMethods = type.GetMembers().OfType<IMethodSymbol>().Where(IsInAssembly).ToLookup(method => method.MetadataName, StringComparer.Ordinal);
        foreach (var compiled in definition.GetMethods().GroupBy(method => Reader.GetString(Reader.GetMethodDefinition(method).Name), StringComparer.Ordinal))
        {
            var declared = declaredMethods[compiled.Key].ToList();
            if (declared.Count == compiled.Count())
            {
                foreach (var (method, symbol) in compiled.Zip(declared))
                {
                    this._memberIds[method] = Identify(symbol);
                }
            }
        }

        foreach (var field in definition.GetFields())
        {
            if (FindDeclaration(type, Reader.GetString(Reader.GetFieldDefinition(field).Name)) is { } symbol)
            {
                this._memberIds[field] = "field of " + this._describer.Describe(symbol);
            }
        }
    }

    static ISymbol? FindDeclaration(INamedTypeSymbol type, string fieldName)
    {
        const string backingFieldSuffix = ">k__BackingField";
        return fieldName.StartsWith('<') && fieldName.EndsWith(backingFieldSuffix, StringComparison.Ordinal)
            ? type.GetMembers().OfType<IPropertySymbol>().FirstOrDefault(property => property.MetadataName == fieldName[1..^backingFieldSuffix.Length])
            : type.GetMembers(fieldName).FirstOrDefault(member => member is IFieldSymbol or IEventSymbol);
    }

    string Identify(IMethodSymbol method)
    {
        var ofWhat = method.AssociatedSymbol is null ? this._describer.Describe(method) : this._describer.Describe(method.AssociatedSymbol);
        return string.Create(CultureInfo.InvariantCulture, $"{method.MethodKind} {ofWhat}");
    }
}

using System.Globalization;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;

namespace RiktigRefactor.CSharp.CompiledCode;

/// <summary>
/// Describes the compiled code of a method, and of everything the compiler made for it.
/// Strings and integers are left out: `OperationVerifier` compares the ones in the source, and the others are caller information, which `CallerInfoChanges` compares.
/// </summary>
public class MethodDescriber(CompiledProject project, MethodDefinitionHandle method, CompilerMadeNames made)
{
    const string ShortFormSuffix = ".s";

    readonly MethodBodyBlock _body = project.Image.GetMethodBody(project.Reader.GetMethodDefinition(method).RelativeVirtualAddress);
    readonly Dictionary<long, string> _locals = [];

    public static string Describe(CompiledProject project, MethodDefinitionHandle method)
    {
        var made = new CompilerMadeNames();
        var describer = new MethodDescriber(project, method, made);
        return WithMethodsMade(describer.DescribeBody(describer.ReadInstructions()), made);
    }

    /// <summary>
    /// The code of a static constructor, in the parts that each set one field, so that an initializer can be compared after the field moved to another type.
    /// Where that is not possible, the code as a whole.
    /// </summary>
    public static IEnumerable<(string Key, string Code)> DescribeStaticConstructor(CompiledProject project, MethodDefinitionHandle method)
    {
        var instructions = new MethodDescriber(project, method, new CompilerMadeNames()).ReadInstructions();
        var parts = new List<List<Instruction>> { new() };
        foreach (var instruction in instructions)
        {
            parts[^1].Add(instruction);
            if (SetField(project, instruction) is not null)
            {
                parts.Add([]);
            }
        }

        var typeKey = "static constructor of " + project.Describe(project.Reader.GetMethodDefinition(method).GetDeclaringType(), null);
        var hasRegions = !project.Image.GetMethodBody(project.Reader.GetMethodDefinition(method).RelativeVirtualAddress).ExceptionRegions.IsEmpty;
        if (hasRegions || !parts.TrueForAll(IsSelfContained))
        {
            return [(typeKey, Describe(project, method))];
        }

        return parts.Where(part => part.Exists(instruction => instruction.Operation != OpCodes.Nop && instruction.Operation != OpCodes.Ret))
            .Select(part =>
            {
                var made = new CompilerMadeNames();
                var code = WithMethodsMade(new MethodDescriber(project, method, made).DescribeBody(part), made);
                return (SetField(project, part[^1]) ?? typeKey, code);
            })
            .GroupBy(part => part.Item1, StringComparer.Ordinal)
            .Select(sameField => (sameField.Key, string.Join('\n', sameField.Select(part => part.code))));
    }

    static string? SetField(CompiledProject project, Instruction instruction)
        => instruction.Operation == OpCodes.Stsfld
            && MetadataTokens.EntityHandle((int)instruction.Operand) is { Kind: HandleKind.FieldDefinition } field
            && project.IsDeclared((FieldDefinitionHandle)field)
                ? project.Describe((FieldDefinitionHandle)field, null)
                : null;

    static bool IsSelfContained(List<Instruction> part)
        => part.SelectMany(Targets).All(target => target >= part[0].Offset && target <= part[^1].Offset);

    static IEnumerable<long> Targets(Instruction instruction)
        => instruction.Operation.OperandType is OperandType.InlineBrTarget or OperandType.ShortInlineBrTarget
            ? [instruction.Operand]
            : instruction.Targets.Select(target => (long)target);

    static string WithMethodsMade(string code, CompilerMadeNames made)
    {
        var all = new List<string> { code };
        while (made.Methods.TryDequeue(out var next))
        {
            var definition = next.Project.Reader.GetMethodDefinition(next.Method);
            if (definition.RelativeVirtualAddress != 0)
            {
                var describer = new MethodDescriber(next.Project, next.Method, made);
                all.Add(made.Describe(next.Project, next.Method) + ":\n" + describer.DescribeBody(describer.ReadInstructions()));
            }
        }

        return string.Join('\n', all);
    }

    List<Instruction> ReadInstructions() => Instruction.ReadAll(this._body.GetILReader());

    string DescribeBody(List<Instruction> instructions)
    {
        var positions = instructions.Select((instruction, index) => (instruction.Offset, index)).ToDictionary(pair => (long)pair.Offset, pair => pair.index);
        var lines = instructions.Select((instruction, index) => Describe(instruction, index, positions))
            .Concat(this._body.ExceptionRegions.Select(region => DescribeRegion(region, positions)));
        return $"zeroed {this._body.LocalVariablesInitialized}\n{string.Join('\n', lines)}";
    }

    string DescribeRegion(ExceptionRegion region, Dictionary<long, int> positions)
    {
        int Position(int offset) => positions.GetValueOrDefault(offset, positions.Count);
        var caught = region.CatchType.IsNil ? "any" : DescribeToken(region.CatchType);
        var filter = region.Kind == ExceptionRegionKind.Filter ? Position(region.FilterOffset) : -1;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{region.Kind} {Position(region.TryOffset)}-{Position(region.TryOffset + region.TryLength)} {Position(region.HandlerOffset)}-{Position(region.HandlerOffset + region.HandlerLength)} {caught} {filter}");
    }

    string Describe(Instruction instruction, int index, Dictionary<long, int> positions)
    {
        var operation = instruction.Operation;
        var name = operation.Name!.EndsWith(ShortFormSuffix, StringComparison.Ordinal) ? operation.Name[..^ShortFormSuffix.Length] : operation.Name;
        if (name.Contains("loc", StringComparison.Ordinal) && name != "localloc")
        {
            var parts = name.Split('.');
            return $"{parts[0]} {DescribeLocal(parts.Length == 2 ? long.Parse(parts[1], CultureInfo.InvariantCulture) : instruction.Operand)}";
        }

        if (name.StartsWith("ldc.i4", StringComparison.Ordinal))
        {
            return "ldc.i4";
        }

        return operation.OperandType switch
        {
            OperandType.InlineNone or OperandType.InlineString => name,
            OperandType.InlineMethod or OperandType.InlineField or OperandType.InlineType or OperandType.InlineTok or OperandType.InlineSig
                => $"{name} {DescribeToken(MetadataTokens.EntityHandle((int)instruction.Operand))}",
            OperandType.InlineBrTarget or OperandType.ShortInlineBrTarget or OperandType.InlineSwitch
                => $"{name} {string.Join(',', Targets(instruction).Select(target => (positions[target] - index).ToString(CultureInfo.InvariantCulture)))}",
            _ => string.Create(CultureInfo.InvariantCulture, $"{name} {instruction.Operand}"),
        };
    }

    string DescribeLocal(long number)
    {
        if (!this._locals.TryGetValue(number, out var described))
        {
            var types = project.Reader.GetStandaloneSignature(this._body.LocalSignature).DecodeLocalSignature(new SignatureDescriber(project, made), null);
            described = string.Create(CultureInfo.InvariantCulture, $"{this._locals.Count} {types[(int)number].Text}");
            this._locals[number] = described;
        }

        return described;
    }

    string DescribeToken(EntityHandle token)
    {
        switch (token.Kind)
        {
            case HandleKind.MethodDefinition:
                return project.Describe((MethodDefinitionHandle)token, made);
            case HandleKind.FieldDefinition:
                return project.Describe((FieldDefinitionHandle)token, made);
            case HandleKind.MemberReference:
                return DescribeReference(project.Reader.GetMemberReference((MemberReferenceHandle)token));
            case HandleKind.MethodSpecification:
                var specification = project.Reader.GetMethodSpecification((MethodSpecificationHandle)token);
                var arguments = specification.DecodeSignature(new SignatureDescriber(project, made), null);
                return $"{DescribeToken(specification.Method)}<{string.Join(',', arguments.Select(argument => argument.Text))}>";
            case HandleKind.StandaloneSignature:
                return SignatureDescriber.Describe(project.Reader.GetStandaloneSignature((StandaloneSignatureHandle)token).DecodeMethodSignature(new SignatureDescriber(project, made), null));
            default:
                return DescribeType(token).Text;
        }
    }

    DescribedType DescribeType(EntityHandle token)
    {
        var describer = new SignatureDescriber(project, made);
        return token.Kind switch
        {
            HandleKind.TypeDefinition => describer.GetTypeFromDefinition(project.Reader, (TypeDefinitionHandle)token, 0),
            HandleKind.TypeReference => describer.GetTypeFromReference(project.Reader, (TypeReferenceHandle)token, 0),
            HandleKind.TypeSpecification => describer.GetTypeFromSpecification(project.Reader, null, (TypeSpecificationHandle)token, 0),
            _ => new DescribedType(token.Kind.ToString()),
        };
    }

    string DescribeReference(MemberReference reference)
    {
        var container = DescribeType(reference.Parent);
        var name = project.Reader.GetString(reference.Name);
        if (container.Definition is var (owner, type) && owner.FindMember(type, name, DescribeSignature(reference, null)) is { } member)
        {
            var described = member.Kind == HandleKind.MethodDefinition ? owner.Describe((MethodDefinitionHandle)member, made) : owner.Describe((FieldDefinitionHandle)member, made);
            return reference.Parent.Kind == HandleKind.TypeSpecification ? $"{container.Text}::{described}" : described;
        }

        return $"{container.Text}::{name} {DescribeSignature(reference, made)}";
    }

    string DescribeSignature(MemberReference reference, CompilerMadeNames? names)
    {
        var describer = new SignatureDescriber(project, names);
        return reference.GetKind() == MemberReferenceKind.Method
            ? SignatureDescriber.Describe(reference.DecodeMethodSignature(describer, null))
            : reference.DecodeFieldSignature(describer, null).Text;
    }
}

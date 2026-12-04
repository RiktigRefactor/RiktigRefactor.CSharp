using System.Reflection.Emit;
using System.Reflection.Metadata;

namespace RiktigRefactor.CSharp.CompiledCode;

/// <param name="Operand">The number after the operation: a token, a constant, the number of a local, or the offset a branch goes to.</param>
/// <param name="Targets">The offsets that a `switch` goes to.</param>
public record Instruction(int Offset, OpCode Operation, long Operand, IReadOnlyList<int> Targets)
{
    static readonly Dictionary<int, OpCode> Operations = typeof(OpCodes).GetFields()
        .Select(field => field.GetValue(null))
        .OfType<OpCode>()
        .ToDictionary(operation => operation.Value & 0xFFFF);

    public static List<Instruction> ReadAll(BlobReader code)
    {
        var instructions = new List<Instruction>();
        while (code.RemainingBytes > 0)
        {
            instructions.Add(Read(ref code));
        }

        return instructions;
    }

    static Instruction Read(ref BlobReader code)
    {
        const int twoByteOperationPrefix = 0xFE;
        var offset = code.Offset;
        int value = code.ReadByte();
        if (value == twoByteOperationPrefix)
        {
            value = (value << 8) | code.ReadByte();
        }

        var operation = Operations[value];
        if (operation.OperandType == OperandType.InlineSwitch)
        {
            var distances = new int[code.ReadInt32()];
            for (var index = 0; index < distances.Length; index++)
            {
                distances[index] = code.ReadInt32();
            }

            var end = code.Offset;
            return new Instruction(offset, operation, 0, [.. distances.Select(distance => end + distance)]);
        }

        return new Instruction(offset, operation, ReadOperand(ref code, operation.OperandType), []);
    }

    static long ReadOperand(ref BlobReader code, OperandType type)
    {
        switch (type)
        {
            case OperandType.InlineNone:
                return 0;
            case OperandType.ShortInlineBrTarget:
                var shortDistance = code.ReadSByte();
                return code.Offset + shortDistance;
            case OperandType.InlineBrTarget:
                var distance = code.ReadInt32();
                return code.Offset + distance;
            case OperandType.ShortInlineI:
                return code.ReadSByte();
            case OperandType.ShortInlineVar:
                return code.ReadByte();
            case OperandType.InlineVar:
                return code.ReadUInt16();
            case OperandType.InlineI8:
            case OperandType.InlineR:
                return code.ReadInt64();
            default:
                return code.ReadInt32();
        }
    }
}

using System;
using System.Runtime.CompilerServices;

struct Meter
{
    public int Reading;

    public void Read([InterpolatedStringHandlerArgument("")] Text text)
    {
    }
}

[InterpolatedStringHandler]
struct Text
{
    public Text(int literalLength, int formattedCount, in Meter meter) => Kept.Keep(in meter.Reading);

    public void AppendLiteral(string text)
    {
    }
}

static unsafe class Kept
{
    static int* pointer;

    public static int Keep(in int number)
    {
        fixed (int* address = &number)
            pointer = address;
        return 0;
    }

    public static void SetThroughPointer() => *pointer = 99;
}

class Program
{
    static void Main()
    {
        Meter meter = new Meter { Reading = 1 };
        meter.Read($"text");
        /*[*/Kept.SetThroughPointer();
        int seen = meter.Reading;/*]*/
        Console.WriteLine(seen);
        if (seen != 99)
            throw new Exception("write through pointer not seen: " + seen);
    }
}

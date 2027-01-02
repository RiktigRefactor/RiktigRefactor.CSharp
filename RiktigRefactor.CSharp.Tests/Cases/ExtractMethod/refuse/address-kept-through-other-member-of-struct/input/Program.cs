using System;

struct Meter
{
    public int Reading;

    public int Read() => Show(2);

    int Show(int digits) => digits == 0 ? Kept.Keep(ref Reading) : Show(digits - 1);
}

static unsafe class Kept
{
    static int* pointer;

    public static int Keep(ref int number)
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
        meter.Read();
        /*[*/Kept.SetThroughPointer();
        int seen = meter.Reading;/*]*/
        Console.WriteLine(seen);
        if (seen != 99)
            throw new Exception("write through pointer not seen: " + seen);
    }
}

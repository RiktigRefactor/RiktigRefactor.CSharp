using System;

struct Meter
{
    public int Reading;

    public int Read()
    {
        Reader reader = Kept.Keep;
        return reader(ref Reading);
    }
}

delegate int Reader(ref int number);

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

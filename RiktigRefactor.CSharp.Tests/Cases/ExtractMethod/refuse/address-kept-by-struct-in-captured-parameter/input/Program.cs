using System;

struct Meter(Dial dial)
{
    public int Reading => dial.Reading;

    public int Read() => dial.Read();
}

struct Dial
{
    public int Reading;

    public int Read() => Kept.Keep(in Reading);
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
        Meter meter = new Meter(new Dial { Reading = 1 });
        meter.Read();
        /*[*/Kept.SetThroughPointer();
        int seen = meter.Reading;/*]*/
        Console.WriteLine(seen);
        if (seen != 99)
            throw new Exception("write through pointer not seen: " + seen);
    }
}

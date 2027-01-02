using System;
using System.Collections.Generic;

struct Meter
{
    public int Reading;

    public void Read()
    {
        foreach (int number in this)
            Console.WriteLine(number);
    }
}

static class Meters
{
    public static IEnumerator<int> GetEnumerator(this in Meter meter)
    {
        Kept.Keep(in meter.Reading);
        return new List<int>().GetEnumerator();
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
        meter.Read();
        /*[*/Kept.SetThroughPointer();
        int seen = meter.Reading;/*]*/
        Console.WriteLine(seen);
        if (seen != 99)
            throw new Exception("write through pointer not seen: " + seen);
    }
}

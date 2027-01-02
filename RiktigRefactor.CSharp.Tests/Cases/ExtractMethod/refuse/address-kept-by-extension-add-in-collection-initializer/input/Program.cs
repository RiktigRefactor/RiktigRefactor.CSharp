using System;
using System.Collections;

struct Numbers : IEnumerable
{
    public int Last;

    public IEnumerator GetEnumerator() => throw new NotSupportedException();
}

static class NumbersExtensions
{
    public static void Add(this ref Numbers numbers, int number)
    {
        numbers.Last = number;
        Kept.Keep(in numbers.Last);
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

    public static void SetThroughPointer()
    {
        if (*pointer == 1)
            *pointer = 99;
    }
}

class Program
{
    static int ReadAfterChange(in Numbers numbers)
    {
        Kept.SetThroughPointer();
        return numbers.Last;
    }

    static void Main()
    {
        int seen = ReadAfterChange(/*[*/new Numbers { 1 }/*]*/);
        Console.WriteLine(seen);
        if (seen != 99)
            throw new Exception("write through pointer not seen: " + seen);
    }
}

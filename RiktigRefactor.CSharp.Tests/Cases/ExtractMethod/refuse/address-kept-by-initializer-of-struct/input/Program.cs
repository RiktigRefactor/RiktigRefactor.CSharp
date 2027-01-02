using System;

struct Meter(ref int number) { public int First = Kept.Keep(ref number); }

static unsafe class Kept
{
    static int* pointer;

    public static int Keep(ref int number)
    {
        fixed (int* address = &number)
            pointer = address;
        return number;
    }

    public static int SetThroughPointer()
    {
        *pointer = 99;
        return 0;
    }
}

class Program
{
    static void Main()
    {
        int number = 1;
        var meter = new Meter(ref number);
        int sum = /*[*/Kept.SetThroughPointer() + number/*]*/;
        Console.WriteLine(sum);
        if (sum != 99)
            throw new Exception("write through pointer not seen: " + sum);
    }
}

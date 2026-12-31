using System;

class Line
{
    public void Deconstruct(out int start, out int length)
    {
        start = 1;
        length = 2;
        Kept.Keep(in start);
    }
}

static unsafe class Kept
{
    static int* pointer;

    public static void Keep(ref readonly int number)
    {
        fixed (int* address = &number)
            pointer = address;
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
        int sum = 0;
        if (new Line() is (var number, _))
            sum = /*[*/Kept.SetThroughPointer() + number/*]*/;
        Console.WriteLine(sum);
        if (sum != 99)
            throw new Exception("write through pointer not seen: " + sum);
    }
}

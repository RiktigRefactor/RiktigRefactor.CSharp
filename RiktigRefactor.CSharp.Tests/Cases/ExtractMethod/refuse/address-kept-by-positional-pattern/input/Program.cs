using System;

struct Point { public int X; }

class Line
{
    public void Deconstruct(out Point start, out int length)
    {
        start = new Point { X = 1 };
        length = 2;
        Kept.Keep(in start.X);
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
        if (new Line() is (var start, _))
            sum = /*[*/Kept.SetThroughPointer() + start.X/*]*/;
        Console.WriteLine(sum);
        if (sum != 99)
            throw new Exception("write through pointer not seen: " + sum);
    }
}

using System;

struct Point { public int X; }

class Reader
{
    public static void Read(out Point point)
    {
        point = new Point { X = 1 };
        Kept.Keep(in point.X);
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
        Reader.Read(out var point);
        int sum = /*[*/Kept.SetThroughPointer() + point.X/*]*/;
        Console.WriteLine(sum);
        if (sum != 99)
            throw new Exception("write through pointer not seen: " + sum);
    }
}

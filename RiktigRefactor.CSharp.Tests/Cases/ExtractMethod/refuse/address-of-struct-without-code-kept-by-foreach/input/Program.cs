using System;
using System.Collections.Generic;

struct Point { public int X; }

static class PointExtensions
{
    public static IEnumerator<int> GetEnumerator(this in Point point)
    {
        Kept.Keep(in point.X);
        return new List<int> { 1 }.GetEnumerator();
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
        Point point = new Point { X = 1 };
        foreach (int number in point)
            Console.WriteLine(number);
        int sum = /*[*/Kept.SetThroughPointer() + point.X/*]*/;
        Console.WriteLine(sum);
        if (sum != 99)
            throw new Exception("write through pointer not seen: " + sum);
    }
}

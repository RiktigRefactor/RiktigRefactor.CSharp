using System;
using System.Runtime.CompilerServices;

class Point
{
    /*|*/Point(int x, int y) => Text = $"{x},{y}";

    public string Text { get; }
}

class Program
{
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    static extern Point CreatePoint(int x, int y);

    static void Main()
    {
        Check(CreatePoint(1, 2).Text, "1,2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

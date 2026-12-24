using System;

record struct Meters(int Value)
{
    public static int Count { get; private set; }

    public static implicit operator Meters(int value)
    {
        Count++;
        return new Meters(value);
    }
}

class Program
{
    static string Pair(int right, Meters left) => $"{left.Value} {right}";

    static void Main()
    {
        var three = 3;
        Check(Pair(left: three, right: Meters.Count), "3 1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

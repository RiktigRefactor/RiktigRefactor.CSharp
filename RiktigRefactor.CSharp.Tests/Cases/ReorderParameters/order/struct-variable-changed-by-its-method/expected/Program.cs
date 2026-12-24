using System;

struct Counter
{
    public int Count;

    public int Bump() => ++Count;
}

class Program
{
    static string Pair(int right, Counter left) => $"{left.Count} {right}";

    static void Main()
    {
        var counter = new Counter { Count = 1 };
        Check(Pair(left: counter, right: counter.Bump()), "1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

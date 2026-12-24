using System;

struct Counter
{
    public int Count;

    public int Bump() => ++Count;
}

class Program
{
    static string /*|*/Pair(Counter left, int right) => $"{left.Count} {right}";

    static void Main()
    {
        var counter = new Counter { Count = 1 };
        Check(Pair(counter, counter.Bump()), "1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

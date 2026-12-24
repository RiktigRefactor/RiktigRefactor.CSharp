using System;

struct Counter
{
    public int Count;

    public string Show() => Pair(this, Bump());

    int Bump() => ++Count;

    static string /*|*/Pair(Counter left, int right) => $"{left.Count} {right}";
}

class Program
{
    static void Main()
    {
        Check(new Counter { Count = 1 }.Show(), "1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

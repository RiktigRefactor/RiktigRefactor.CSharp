using System;

class Counter(int count)
{
    public string Show() => Pair(left: count, right: Bump());

    int Bump() => ++count;

    static string Pair(int right, int left) => $"{left} {right}";
}

class Program
{
    static void Main()
    {
        Check(new Counter(1).Show(), "1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

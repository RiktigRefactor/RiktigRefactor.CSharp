using System;

class Program
{
    static string Pair(int right, int left) => $"{left} {right}";

    static void Main()
    {
        var count = 1;
        var span = new Span<int>(ref count);
        Check(Pair(left: count, right: span[0] = 5), "1 5");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

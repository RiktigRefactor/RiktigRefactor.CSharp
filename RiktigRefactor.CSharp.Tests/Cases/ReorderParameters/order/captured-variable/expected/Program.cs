using System;

class Program
{
    static string Pair(int right, int left) => $"{left} {right}";

    static void Main()
    {
        var count = 1;
        Func<int> bump = () => ++count;
        Check(Pair(left: count, right: bump()), "1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

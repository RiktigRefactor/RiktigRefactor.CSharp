using System;

class Program
{
    static string Pair(int right, int left) => $"{left} {right}";

    static void Main()
    {
        int one = 1, two = 2;
        ref var current = ref one;
        Check(Pair(left: current, right: current = ref two), "1 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

using System;

class Program
{
    static string /*|*/Pair(int left, int right) => $"{left} {right}";

    static void Main()
    {
        var count = 1;
        ref var alias = ref count;
        Check(Pair(count, alias = 5), "1 5");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

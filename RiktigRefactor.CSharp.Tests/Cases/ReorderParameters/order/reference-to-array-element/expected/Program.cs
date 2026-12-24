using System;

class Program
{
    static string Pair(int right, ref int left) => $"{left} {right}";

    static void Main()
    {
        int[] items = [1, 2];
        var i = 0;
        Check(Pair(left: ref items[i], right: ++i), "1 1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

using System;

class Program
{
    static string /*|*/Pair(ref int left, int right) => $"{left} {right}";

    static void Main()
    {
        int[] items = [1, 2];
        var i = 0;
        Check(Pair(ref items[i], ++i), "1 1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

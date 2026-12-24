using System;

class Program
{
    static string Pair(int right, int left) => $"{left} {right}";

    static void Main()
    {
        var i = 1;
        Check(Pair(left: i++, right: i), "1 2");
        Check(Pair(left: i, right: i = 9), "2 9");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

using System;
using System.Linq;

class Program
{
    static string Pair(int right, int left) => $"{left} {right}";

    static void Main()
    {
        var count = 1;
        var bumps = from step in new[] { 10 } select count += step;
        Check(Pair(left: count, right: bumps.First()), "1 11");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

using System;
using System.Linq;

class Program
{
    static string /*|*/Pair(int left, int right) => $"{left} {right}";

    static void Main()
    {
        var count = 1;
        var bumps = from step in new[] { 10 } select count += step;
        Check(Pair(count, bumps.First()), "1 11");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

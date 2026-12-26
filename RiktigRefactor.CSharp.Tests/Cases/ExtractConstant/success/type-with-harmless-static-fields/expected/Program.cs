using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    private static readonly string[] Names = new[] { "Love", "Fifteen" };
    static readonly object gate = new object();
    static readonly List<string> seen = new();
    static readonly int[] buffer = new int[4];

    static string Score(int points)
    {
        lock (gate)
        {
            seen.Add(Names[points]);
            return seen[buffer[0]];
        }
    }

    static void Main() => Check(Score(1), "Fifteen");

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

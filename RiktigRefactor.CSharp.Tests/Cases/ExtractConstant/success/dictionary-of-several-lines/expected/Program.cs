using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    private static readonly Dictionary<int, string> Names = new Dictionary<int, string>
    {
        // The words of tennis
        [0] = "Love",
        [1] = "Fifteen",
    };
    static string Score(int points)
    {
        if (points < 4)
        {
            return Names[points];
        }

        return "Deuce";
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

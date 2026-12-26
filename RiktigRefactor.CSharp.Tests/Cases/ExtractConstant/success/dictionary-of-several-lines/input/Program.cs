using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static string Score(int points)
    {
        if (points < 4)
        {
            return /*[*/new Dictionary<int, string>
            {
                // The words of tennis
                [0] = "Love",
                [1] = "Fifteen",
            }/*]*/[points];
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

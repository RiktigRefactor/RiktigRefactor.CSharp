using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static string Score(int points) => /*[*/new[] { "Love", "Fifteen", "Thirty", "Forty" }/*]*/[points];

    static void Main() => Check(Score(1) + Score(3), "FifteenForty");

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

using System;
using System.Runtime.CompilerServices;

class Program
{
    static string TextOf(int value, [CallerArgumentExpression(nameof(value))] string text = "") => text.Replace("\r\n", "\n").Replace("\n", "|").Replace(" ", ".");

    static string Run(int points)
    {
        /*|*/if (points > 3)
        {
            if (points < 9)
            {
                return TextOf(points
                    + 1);
            }
        }

        return "none";
    }

    static void Main()
    {
        Check(Run(5), "points|....................+.1");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

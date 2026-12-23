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
                    + 1) + TextOf(points + 2);
            }
        }

        return "none";
    }

    static void Main()
    {
        var text = Run(5);
        if (!text.StartsWith("points|", StringComparison.Ordinal) || !text.EndsWith("+.1points.+.2", StringComparison.Ordinal))
        {
            throw new Exception(text);
        }
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

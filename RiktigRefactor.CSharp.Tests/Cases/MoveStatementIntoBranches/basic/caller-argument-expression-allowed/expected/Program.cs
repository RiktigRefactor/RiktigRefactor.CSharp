using System;
using System.Runtime.CompilerServices;

class Program
{
    static string TextOf(int value, [CallerArgumentExpression(nameof(value))] string text = "") => text.Replace("\r\n", "\n").Replace("\n", "|").Replace(" ", ".");

    static string Run(bool isLong, int points)
    {
        var result = "";
        if (isLong)
        {
            result += "long";
            result += TextOf(points
                + 1);
        }
        else
        {
            result += "short";
            result += TextOf(points
                + 1);
        }
        return result;
    }

    static void Main()
    {
        Check(Run(true, 1).Replace(".", "") + Run(false, 1).Replace(".", ""), "longpoints|+1shortpoints|+1");
    }

    static void Check(string actual, string expected)
    {
        if (actual != expected)
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

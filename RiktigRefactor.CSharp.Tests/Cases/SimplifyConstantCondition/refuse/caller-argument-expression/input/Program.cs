using System;

class Program
{
    static string TextOf(int number, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(number))] string text = "")
        => text.Replace("\r", "").Replace("\n", "|");

    static void Main()
    {
        var text = "";
        /*|*/if (true)
        {
            text = TextOf(1 +
                2);
        }

        Check(text, "1 +|                2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

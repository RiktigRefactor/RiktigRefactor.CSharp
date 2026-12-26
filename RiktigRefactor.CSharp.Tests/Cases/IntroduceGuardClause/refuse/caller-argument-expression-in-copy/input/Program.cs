using System;

class Program
{
    static int Run(bool isOpen)
    {
        var points = 1;
        /*|*/if (isOpen)
        {
            points++;
        }

        return LengthOf(points +
            0);
    }

    static int LengthOf(int points, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(points))] string text = "")
        => text.Replace("\r", "").Length;

    static void Main()
    {
        Check(Run(true), 22);
        Check(Run(false), 22);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

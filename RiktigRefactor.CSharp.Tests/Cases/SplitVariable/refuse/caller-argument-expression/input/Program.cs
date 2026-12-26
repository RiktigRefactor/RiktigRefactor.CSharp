using System;

class Program
{
    static string TextOf(int value, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string text = "") => text;

    static void Main()
    {
        var number = 1;
        /*|*/number = 2;
        Check(TextOf(number), "number");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

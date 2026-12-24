using System;
using System.Runtime.CompilerServices;

class Program
{
    static int /*|*/Minus(int left, int right) => left - right;

    static string Show(int value, [CallerArgumentExpression(nameof(value))] string text = "") => $"{text} = {value}";

    static void Main()
    {
        Check(Show(Minus(5, 3)), "Minus(5, 3) = 2");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

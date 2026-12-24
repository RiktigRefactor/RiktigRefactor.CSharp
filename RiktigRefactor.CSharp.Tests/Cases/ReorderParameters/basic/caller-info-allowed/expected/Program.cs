using System;
using System.Runtime.CompilerServices;

class Program
{
    static int Minus(int right, int left) => left - right;

    static string Show(int value, [CallerArgumentExpression(nameof(value))] string text = "") => text.Length + " " + value;

    static void Main()
    {
        Check(Show(Minus(1, 30)), "12 29");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

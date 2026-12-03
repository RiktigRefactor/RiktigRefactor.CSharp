using System;
using System.Runtime.CompilerServices;

class Program
{
    static int Compute() => 7;

    static string Describe(int value, [CallerArgumentExpression(nameof(value))] string text = "")
    {
        return text;
    }

    static void Main()
    {
        string text;
        var value = Compute();
        text = Describe(value);
        if (text is not ("Compute()" or "value"))
        {
            throw new Exception($"Expected Compute() or value but got {text}.");
        }
    }
}

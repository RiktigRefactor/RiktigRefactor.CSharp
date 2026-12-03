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
        text = Describe(/*[*/Compute()/*]*/);
        if (text != "Compute()")
        {
            throw new Exception($"Expected Compute() but got {text}.");
        }
    }
}

using System;
using System.Runtime.CompilerServices;

class Program
{
    static string Describe(int value, [CallerArgumentExpression(nameof(value))] string text = "")
    {
        return text;
    }

    static void Main()
    {
        var number = 7;
        var /*|*/copy = number;
        var text = Describe(copy);
        if (text is not ("copy" or "number"))
        {
            throw new Exception("text " + text);
        }
    }
}

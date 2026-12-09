using System;
using System.Runtime.CompilerServices;

class Program
{
    static void Check(bool /*|*/condition, [CallerArgumentExpression(nameof(condition))] string text = "none") 
    {
        if (text != "number > 3")
            throw new Exception("Text was: " + text);
        Console.WriteLine(text + " is " + condition);
    }

    static void Main()
    {
        var number = 5;
        Check(number > 3);
    }
}

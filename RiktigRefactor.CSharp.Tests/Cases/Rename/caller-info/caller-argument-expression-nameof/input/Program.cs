using System;
using System.Runtime.CompilerServices;

class Program
{
    static void Check(bool /*|*/condition, [CallerArgumentExpression(nameof(condition))] string text = "none") => Console.WriteLine(text + " is " + condition);

    static void Main()
    {
        var number = 5;
        Check(number > 3);
    }
}

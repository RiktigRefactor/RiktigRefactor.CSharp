using System;
using System.Runtime.CompilerServices;

static class Names
{
    public const int /*|*/condition = 0;
}

class Program
{
    static void Check(bool condition, [CallerArgumentExpression(nameof(Names.condition))] string text = "none") => Console.WriteLine(text + " is " + condition);

    static void Main()
    {
        var number = 5;
        Check(number > 3);
    }
}

using System;
using System.Runtime.CompilerServices;

static class Names
{
    public const int /*|*/condition = 0;
}

class Program
{
    static string Check(bool condition, [CallerArgumentExpression(nameof(Names.condition))] string text = "none")
    {
        Console.WriteLine(text + " is " + condition);
        return text;
    }

    static void Main()
    {
        var number = 5;
        var text = Check(number > 3);
        if (text != "number > 3")
            throw new Exception("The caller argument expression must still be captured, got " + text);
    }
}

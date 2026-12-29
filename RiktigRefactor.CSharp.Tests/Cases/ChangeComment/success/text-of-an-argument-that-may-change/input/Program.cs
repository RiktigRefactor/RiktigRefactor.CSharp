using System;

class Program
{
    static void Main()
    {
        var text = Text(4 /* the size */ + 1);
        if (!text.StartsWith("4 ") || !text.EndsWith("+ 1")) throw new Exception();
    }

    static string Text(int count, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(count))] string text = "") => text;
}

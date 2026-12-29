using System;

class Program
{
    static void Main()
    {
        var text = Text(/* the size */ 4 + 1);
        if (text != "4 + 1") throw new Exception();
    }

    static string Text(int count, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(count))] string text = "") => text;
}

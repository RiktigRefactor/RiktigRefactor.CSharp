using System;

class Program
{
    static string text = "";

    static void Record(Action action, [System.Runtime.CompilerServices.CallerArgumentExpression("action")] string expression = "")
    {
        action();
        text = expression.Split("if").Length.ToString();
    }

    static string Run(bool isOpen, bool isLast)
    {
#if OTHER
        Record(() =>
        {
#endif
            /*|*/if (isOpen && isLast)
            {
                text += "A";
            }
#if OTHER
        });
#endif
        return text;
    }

    static void Main()
    {
#if OTHER
        const string Expected = "4";
#else
        const string Expected = "A";
#endif
        var actual = Run(true, true);
        if (actual != Expected)
        {
            throw new Exception($"Expected {Expected} but got {actual}.");
        }
    }
}

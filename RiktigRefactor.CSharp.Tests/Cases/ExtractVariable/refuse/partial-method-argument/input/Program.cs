using System;

partial class Program
{
    static string log = "";

    static T Trace<T>(string text, T value)
    {
        log += text;
        return value;
    }

    static partial void Report(int value);

    static void Main()
    {
        Report(/*[*/Trace("a", 1)/*]*/);
        if (log != "")
        {
            throw new Exception("Expected another order, but got " + log + ".");
        }
    }
}

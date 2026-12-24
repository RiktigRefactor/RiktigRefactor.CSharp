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
        var /*|*/value = Trace("a", 1);
        Report(value);
        if (log != "a")
        {
            throw new Exception("Expected another order, but got " + log + ".");
        }
    }
}

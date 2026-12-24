using System;

class Program
{
    static string log = "";

    static T Trace<T>(string text, T value)
    {
        log += text;
        return value;
    }

    static void Main()
    {
        string? name = "set";
        name ??= /*[*/Trace("a", "new")/*]*/;
        if (log != "" || name != "set")
        {
            throw new Exception("Expected another order, but got " + log + ".");
        }
    }
}

using System;

class Program
{
    static string log = "";

    static T Trace<T>(string text, T value)
    {
        log += text;
        return value;
    }

    static void Use(Func<string?> read, int count)
    {
    }

    static void Main()
    {
        object? nothing = null;
        try
        {
            Use(nothing!.ToString, /*[*/Trace("a", 1)/*]*/);
        }
        catch (Exception)
        {
            log += "e";
        }

        if (log != "e")
        {
            throw new Exception("Expected another order, but got " + log + ".");
        }
    }
}

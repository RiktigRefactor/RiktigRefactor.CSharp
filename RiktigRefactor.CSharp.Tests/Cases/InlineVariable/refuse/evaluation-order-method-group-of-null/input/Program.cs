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
            var /*|*/value = Trace("a", 1);
            Use(nothing!.ToString, value);
        }
        catch (Exception)
        {
            log += "e";
        }

        if (log != "ae")
        {
            throw new Exception("Expected another order, but got " + log + ".");
        }
    }
}

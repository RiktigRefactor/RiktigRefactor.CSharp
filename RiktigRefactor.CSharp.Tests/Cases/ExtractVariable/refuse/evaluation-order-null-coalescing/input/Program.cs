using System;

class Program
{
    static int Calls;

    static string Fallback()
    {
        Calls++;
        return "fallback";
    }

    static void Main()
    {
        string? name = "name";
        string result;
        result = name ?? /*[*/Fallback()/*]*/;
        if (result != "name" || Calls != 0)
        {
            throw new Exception("Expected Fallback not to run.");
        }
    }
}

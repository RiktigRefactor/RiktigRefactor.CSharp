using System;

class Program
{
    static void Log(string text)
    {
    #if NEVER_DEFINED
        Console.Write(text);
    #endif
    }

    static void Main()
    {
        var price = 20;
        var total = (price * 2) + 2;
        Log("doubled");
        if (total != 42)
        {
            throw new Exception("Expected 42.");
        }
    }
}

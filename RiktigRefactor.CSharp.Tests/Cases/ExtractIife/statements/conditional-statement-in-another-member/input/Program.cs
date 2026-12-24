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
        /*[*/var doubled = price * 2;/*]*/
        Log("doubled");
        if (doubled != 40)
        {
            throw new Exception("Expected 40.");
        }
    }
}

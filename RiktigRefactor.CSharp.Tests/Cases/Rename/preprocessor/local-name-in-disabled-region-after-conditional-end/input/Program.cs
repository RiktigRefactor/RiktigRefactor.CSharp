using System;

class Program
{
    static void Main()
    {
        var /*|*/result = 4;
        if (result != 4)
        {
            throw new Exception("Expected 4.");
        }
#if NEVER_DEFINED
        Console.Write("");
#else
    }
#endif
#if NEVER_DEFINED
        Console.Write(result);
    }
#endif
}

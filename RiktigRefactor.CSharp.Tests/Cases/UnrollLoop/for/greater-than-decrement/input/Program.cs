using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var log = "";
        /*|*/for (int i = 3; i > 0; i--)
        {
            log += i;
        }

        if (log != "321")
        {
            throw new Exception($"Expected \"321\".");
        }
    }
}

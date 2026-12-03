using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var log = "";
        /*|*/for (int i = 1; i <= 3; ++i)
        {
            log += i;
        }

        if (log != "123")
        {
            throw new Exception($"Expected \"123\".");
        }
    }
}

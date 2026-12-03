using System;
using System.Collections.Generic;

class Program
{
    static void Skip(ref int value) => value++;

    static void Main()
    {
        var log = "";
        /*|*/for (int i = 0; i < 4; i++)
        {
            log += i;
            Skip(ref i);
        }

        if (log != "02")
        {
            throw new Exception($"Expected \"02\".");
        }
    }
}

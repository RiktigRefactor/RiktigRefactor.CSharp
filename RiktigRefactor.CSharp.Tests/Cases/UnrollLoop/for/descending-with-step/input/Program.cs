using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var log = "";
        /*|*/for (var i = 10; i >= 0; i -= 5)
        {
            log += i + ",";
        }

        if (log != "10,5,0,")
        {
            throw new Exception($"Expected \"10,5,0,\".");
        }
    }
}

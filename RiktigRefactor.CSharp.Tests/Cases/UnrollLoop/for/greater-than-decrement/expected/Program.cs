using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var log = "";
        {
            int i = 3;
            {
                log += i;
            }
            i = 2;
            {
                log += i;
            }
            i = 1;
            {
                log += i;
            }
        }

        if (log != "321")
        {
            throw new Exception($"Expected \"321\".");
        }
    }
}

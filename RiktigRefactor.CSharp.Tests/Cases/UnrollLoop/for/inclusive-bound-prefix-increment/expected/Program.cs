using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var log = "";
        {
            int i = 1;
            {
                log += i;
            }
            i = 2;
            {
                log += i;
            }
            i = 3;
            {
                log += i;
            }
        }

        if (log != "123")
        {
            throw new Exception($"Expected \"123\".");
        }
    }
}

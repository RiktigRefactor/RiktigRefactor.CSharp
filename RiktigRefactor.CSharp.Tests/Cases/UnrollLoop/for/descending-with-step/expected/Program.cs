using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var log = "";
        {
            int i = 10;
            {
                log += i + ",";
            }
            i = 5;
            {
                log += i + ",";
            }
            i = 0;
            {
                log += i + ",";
            }
        }

        if (log != "10,5,0,")
        {
            throw new Exception($"Expected \"10,5,0,\".");
        }
    }
}

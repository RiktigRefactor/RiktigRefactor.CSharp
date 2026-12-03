using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var log = "";
        /*|*/for (int i = 0; i < 5; i++)
        {
            log += i;
            if (i == 1)
            {
                i++;
            }
        }

        if (log != "0134")
        {
            throw new Exception($"Expected \"0134\".");
        }
    }
}

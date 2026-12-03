using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        outer:
        /*|*/for (int i = 0; i < 3; i++)
        {
            total += i;
        }

        if (total == 100)
        {
            goto outer;
        }

        if (total != 3)
        {
            throw new Exception($"Expected 3.");
        }
    }
}

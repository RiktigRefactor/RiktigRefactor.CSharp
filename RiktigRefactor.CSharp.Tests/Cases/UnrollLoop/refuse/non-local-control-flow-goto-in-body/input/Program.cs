using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 0; i < 3; i++)
        {
            if (i == 1)
            {
                goto skip;
            }

            total += i;
        skip:
            total += 10;
        }

        if (total != 32)
        {
            throw new Exception($"Expected 32.");
        }
    }
}

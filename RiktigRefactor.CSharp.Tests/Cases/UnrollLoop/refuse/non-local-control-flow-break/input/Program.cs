using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 0; i < 5; i++)
        {
            if (i == 2)
            {
                break;
            }

            total += i;
        }

        if (total != 1)
        {
            throw new Exception($"Expected 1.");
        }
    }
}

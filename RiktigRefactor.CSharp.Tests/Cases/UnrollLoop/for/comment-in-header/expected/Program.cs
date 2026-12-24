using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        {
            int i = 0;
            {
                total += i;
            }
            i = 1;
            {
                total += i;
            }
            i = 2;
            {
                total += i;
            }
        }

        if (total != 3)
        {
            throw new Exception($"Expected 3.");
        }
    }
}

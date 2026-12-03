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
                total = total * 10 + i;
            }
            i = 1;
            {
                total = total * 10 + i;
            }
            i = 2;
            {
                total = total * 10 + i;
            }
        }

        if (total != 12)
        {
            throw new Exception($"Expected 12.");
        }
    }
}

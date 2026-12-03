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
                total += i + 1;
            }
            i = 1;
            {
                total += i + 1;
            }
            i = 2;
            {
                total += i + 1;
            }
        }

        if (total != 6)
        {
            throw new Exception($"Expected 6.");
        }
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        {
            int i = 1;
            {
                var square = i * i;
                total += square;
            }
            i = 2;
            {
                var square = i * i;
                total += square;
            }
            i = 3;
            {
                var square = i * i;
                total += square;
            }
        }

        if (total != 14)
        {
            throw new Exception($"Expected 14.");
        }
    }
}

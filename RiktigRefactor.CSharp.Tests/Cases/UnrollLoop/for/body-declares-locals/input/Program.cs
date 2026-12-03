using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 1; i < 4; i++)
        {
            var square = i * i;
            total += square;
        }

        if (total != 14)
        {
            throw new Exception($"Expected 14.");
        }
    }
}

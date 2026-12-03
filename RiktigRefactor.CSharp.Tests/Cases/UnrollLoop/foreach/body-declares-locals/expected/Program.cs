using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        {
            var number = 2;
            var square = number * number;
            total += square;
        }
        {
            var number = 3;
            var square = number * number;
            total += square;
        }

        if (total != 13)
        {
            throw new Exception($"Expected 13.");
        }
    }
}

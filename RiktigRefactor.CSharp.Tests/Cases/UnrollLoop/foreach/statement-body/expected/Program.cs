using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        {
            var number = 7;
            total += number;
        }
        {
            var number = 8;
            total += number;
        }

        if (total != 15)
        {
            throw new Exception($"Expected 15.");
        }
    }
}

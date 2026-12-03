using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        {
            int number = 4;
            total += number;
        }
        {
            int number = -5;
            total += number;
        }
        {
            int number = 6;
            total += number;
        }

        if (total != 5)
        {
            throw new Exception($"Expected 5.");
        }
    }
}

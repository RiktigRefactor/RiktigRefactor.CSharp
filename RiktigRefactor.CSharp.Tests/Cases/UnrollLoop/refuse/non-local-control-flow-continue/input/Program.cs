using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new[] { 1, 2, 3 })
        {
            if (number == 2)
            {
                continue;
            }

            total += number;
        }

        if (total != 4)
        {
            throw new Exception($"Expected 4.");
        }
    }
}

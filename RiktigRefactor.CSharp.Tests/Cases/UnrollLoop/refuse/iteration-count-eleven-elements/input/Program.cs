using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 })
        {
            total += number;
        }

        if (total != 66)
        {
            throw new Exception($"Expected 66.");
        }
    }
}

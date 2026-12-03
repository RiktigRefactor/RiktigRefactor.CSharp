using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new[] { 2, 3 })
        {
            var square = number * number;
            total += square;
        }

        if (total != 13)
        {
            throw new Exception($"Expected 13.");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new[] { 1, 2 })
        {
            var doubled = from n in new[] { number, number } select n * 2;
            foreach (var item in doubled)
            {
                total += item;
            }
        }

        if (total != 12)
        {
            throw new Exception($"Expected 12.");
        }
    }
}

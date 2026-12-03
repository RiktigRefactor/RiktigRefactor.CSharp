using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new[] { 1, 2 })
        {
            var pair = new { number, twice = number * 2 };
            total += pair.twice;
        }

        if (total != 6)
        {
            throw new Exception($"Expected 6.");
        }
    }
}

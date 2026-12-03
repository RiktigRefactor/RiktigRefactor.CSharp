using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        long total = 0;
        /*|*/foreach (long number in new[] { 1, 2 })
        {
            total += number * 3_000_000_000;
        }

        if (total != 9_000_000_000)
        {
            throw new Exception($"Expected 9_000_000_000.");
        }
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (int number in new int[] { 4, -5, 6 })
        {
            total += number;
        }

        if (total != 5)
        {
            throw new Exception($"Expected 5.");
        }
    }
}

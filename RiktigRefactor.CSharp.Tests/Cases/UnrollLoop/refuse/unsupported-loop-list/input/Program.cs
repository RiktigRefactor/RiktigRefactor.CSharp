using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new List<int> { 1, 2, 3 })
        {
            total += number;
        }

        if (total != 6)
        {
            throw new Exception($"Expected 6.");
        }
    }
}

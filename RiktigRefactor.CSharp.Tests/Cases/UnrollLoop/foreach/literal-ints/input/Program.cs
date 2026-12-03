using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new[] { 1, 2, 3 })
        {
            total = total * 10 + number;
        }

        if (total != 123)
        {
            throw new Exception($"Expected 123.");
        }
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new[] { 7, 8 }) total += number;

        if (total != 15)
        {
            throw new Exception($"Expected 15.");
        }
    }
}

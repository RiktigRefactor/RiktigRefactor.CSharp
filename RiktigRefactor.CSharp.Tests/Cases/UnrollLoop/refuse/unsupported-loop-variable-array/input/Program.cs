using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var numbers = new[] { 1, 2, 3 };
        var total = 0;
        /*|*/foreach (var number in numbers)
        {
            total += number;
        }

        if (total != 6)
        {
            throw new Exception($"Expected 6.");
        }
    }
}

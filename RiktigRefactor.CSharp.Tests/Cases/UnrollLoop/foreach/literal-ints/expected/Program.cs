using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        {
            var number = 1;
            total = total * 10 + number;
        }
        {
            var number = 2;
            total = total * 10 + number;
        }
        {
            var number = 3;
            total = total * 10 + number;
        }

        if (total != 123)
        {
            throw new Exception($"Expected 123.");
        }
    }
}

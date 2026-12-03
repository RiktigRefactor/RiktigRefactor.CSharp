using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new[] { 1, 2 })
        {
            while (true)
            {
                total += number;
                break;
            }

            switch (number)
            {
                case 1:
                    total += 100;
                    break;
            }
        }

        if (total != 103)
        {
            throw new Exception($"Expected 103.");
        }
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        {
            var number = 1;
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
        {
            var number = 2;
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

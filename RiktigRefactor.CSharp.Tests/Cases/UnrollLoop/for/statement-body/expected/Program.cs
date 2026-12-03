using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        {
            int i = 1;
            {
                total += i * 10;
            }
            i = 2;
            {
                total += i * 10;
            }
        }

        if (total != 30)
        {
            throw new Exception($"Expected 30.");
        }
    }
}

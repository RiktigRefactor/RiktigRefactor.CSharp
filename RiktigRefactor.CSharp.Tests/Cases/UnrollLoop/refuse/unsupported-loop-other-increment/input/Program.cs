using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 1; i < 10; i *= 2)
        {
            total += i;
        }

        if (total != 15)
        {
            throw new Exception($"Expected 15.");
        }
    }
}

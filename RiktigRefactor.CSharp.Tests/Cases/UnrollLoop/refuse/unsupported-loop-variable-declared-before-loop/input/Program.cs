using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int i;
        var total = 0;
        /*|*/for (i = 0; i < 3; i++)
        {
            total += i;
        }

        if (total + i != 6)
        {
            throw new Exception($"Expected 6.");
        }
    }
}

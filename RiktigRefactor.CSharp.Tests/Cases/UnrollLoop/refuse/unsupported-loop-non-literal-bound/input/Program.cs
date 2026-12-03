using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var count = 3;
        var total = 0;
        /*|*/for (int i = 0; i < count; i++)
        {
            total += i;
        }

        if (total != 3)
        {
            throw new Exception($"Expected 3.");
        }
    }
}

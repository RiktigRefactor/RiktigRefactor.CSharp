using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 0; i < 3; i++)
        {
            total = total * 10 + i;
        }

        if (total != 12)
        {
            throw new Exception($"Expected 12.");
        }
    }
}

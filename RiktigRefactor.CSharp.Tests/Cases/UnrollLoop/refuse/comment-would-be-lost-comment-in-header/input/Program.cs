using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 0; /* stop before three */ i < 3; i++)
        {
            total += i;
        }

        if (total != 3)
        {
            throw new Exception($"Expected 3.");
        }
    }
}

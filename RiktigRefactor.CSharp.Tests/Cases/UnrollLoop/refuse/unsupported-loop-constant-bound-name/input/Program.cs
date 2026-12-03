using System;
using System.Collections.Generic;

class Program
{
    const int Limit = 3;

    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 0; i < Limit; i++)
        {
            total += i;
        }

        if (total != 3)
        {
            throw new Exception($"Expected 3.");
        }
    }
}

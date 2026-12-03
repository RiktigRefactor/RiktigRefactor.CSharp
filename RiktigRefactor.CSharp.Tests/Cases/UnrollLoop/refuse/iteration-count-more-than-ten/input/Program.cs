using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 0; i < 11; i++)
        {
            total += i;
        }

        if (total != 55)
        {
            throw new Exception($"Expected 55.");
        }
    }
}

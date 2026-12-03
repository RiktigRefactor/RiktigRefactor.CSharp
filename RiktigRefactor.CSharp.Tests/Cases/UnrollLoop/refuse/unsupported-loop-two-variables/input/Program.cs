using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 0, j = 10; i < 3; i++)
        {
            total += i + j;
        }

        if (total != 33)
        {
            throw new Exception($"Expected 33.");
        }
    }
}

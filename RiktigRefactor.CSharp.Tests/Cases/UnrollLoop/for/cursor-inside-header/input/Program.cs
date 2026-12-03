using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        for (int i = 0; i /*|*/< 3; i++)
        {
            total += i + 1;
        }

        if (total != 6)
        {
            throw new Exception($"Expected 6.");
        }
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var count = 0;
        /*|*/while (count < 3)
        {
            count++;
        }

        if (count != 3)
        {
            throw new Exception($"Expected 3.");
        }
    }
}

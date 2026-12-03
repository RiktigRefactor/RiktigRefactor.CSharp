using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var count = 0;
        for (int i = 0; i < 3; i++)
        {
            /*|*/count++;
        }

        if (count != 3)
        {
            throw new Exception($"Expected 3.");
        }
    }
}

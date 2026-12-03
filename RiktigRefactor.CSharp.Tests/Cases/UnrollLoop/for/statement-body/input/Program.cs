using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 1; i < 3; i++) total += i * 10;

        if (total != 30)
        {
            throw new Exception($"Expected 30.");
        }
    }
}

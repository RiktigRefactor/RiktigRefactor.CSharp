using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var count = 0;
        /*|*/count++;

        if (count != 1)
        {
            throw new Exception($"Expected 1.");
        }
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new[] { 1, 2 })
        {
#if DEBUG
            total += 100;
#endif
            total += number;
        }

        if (total != 3)
        {
            throw new Exception($"Expected 3.");
        }
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/foreach (var number in new int[] { })
        {
            total += number;
        }

        if (total != 0)
        {
            throw new Exception($"Expected 0.");
        }
    }
}

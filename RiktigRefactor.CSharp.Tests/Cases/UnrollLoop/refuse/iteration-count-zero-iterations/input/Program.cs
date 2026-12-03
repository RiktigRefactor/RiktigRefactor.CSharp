using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        /*|*/for (int i = 5; i < 5; i++)
        {
            total++;
        }

        if (total != 0)
        {
            throw new Exception($"Expected 0.");
        }
    }
}

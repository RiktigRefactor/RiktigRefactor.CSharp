using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var readers = new List<Func<int>>();
        {
            int i = 0;
            {
                readers.Add(() => i);
            }
            i = 1;
            {
                readers.Add(() => i);
            }
            i = 2;
            {
                readers.Add(() => i);
            }
            i = 3;
        }

        var total = 0;
        foreach (var reader in readers)
        {
            total += reader();
        }

        if (total != 9)
        {
            throw new Exception($"Expected 9.");
        }
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var readers = new List<Func<int>>();
        /*|*/for (int i = 0; i < 3; i++)
        {
            readers.Add(() => i);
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

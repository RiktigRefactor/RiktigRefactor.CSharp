using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var readers = new List<Func<int>>();
        /*|*/foreach (var number in new[] { 1, 2, 3 })
        {
            readers.Add(() => number);
        }

        var total = 0;
        foreach (var reader in readers)
        {
            total = total * 10 + reader();
        }

        if (total != 123)
        {
            throw new Exception($"Expected 123.");
        }
    }
}

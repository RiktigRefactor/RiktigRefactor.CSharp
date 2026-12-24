using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var one = new[] { 1 };
        var readers = new List<IEnumerable<int>>();
        /*|*/for (int i = 0; i < 3; i++)
        {
            readers.Add(one.Select(number => number * i));
        }

        var total = 0;
        foreach (var reader in readers)
        {
            total += reader.Sum();
        }

        if (total != 9)
        {
            throw new Exception($"Expected 9.");
        }
    }
}

using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var count = 1;
        var steps = from number in new[] { 10 } select count = number;
        var /*|*/copy = count;
        var last = steps.Last();
        if (copy != 1 || last != 10)
        {
            throw new Exception($"Expected 1 but got {copy}.");
        }
    }
}

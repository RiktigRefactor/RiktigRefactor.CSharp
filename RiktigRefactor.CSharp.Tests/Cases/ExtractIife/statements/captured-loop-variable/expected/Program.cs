using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var total = 0;
        var reads = new List<Func<int>>();
        foreach (var number in new[] { 1, 2 })
        {
            total = ((Func<int, int, int>)(static (total, number) =>
            {
                total += 10 * number;
                return total;
            }))(total, number);
            reads.Add(() => number);
        }

        if (total != 30 || reads[0]() + reads[1]() != 3)
        {
            throw new Exception("Expected each lambda to keep its number.");
        }
    }
}

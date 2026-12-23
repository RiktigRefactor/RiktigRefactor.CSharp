using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var count = 1;
        var steps = from number in new[] { 10 } select count = number;
        int sum;
        sum = count + /*[*/steps.Count(step => step == 10)/*]*/;
        if (sum != 2)
        {
            throw new Exception($"Expected 2 but got {sum}.");
        }
    }
}

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var getters = new List<Func<int>>();
        var round = 0;
    again:
        round++;
        /*[*/var value = round * 10;
        getters.Add(() => value);/*]*/
        if (round < 2)
        {
            goto again;
        }

        if (getters[0]() != 20)
        {
            throw new Exception($"Jumping back stays in the scope of `value`, so both lambdas share it, and the first should see the 20 of the second run, but sees {getters[0]()}.");
        }
    }
}

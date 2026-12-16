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
        {
            /*[*/var value = round * 10;
            getters.Add(() => value);/*]*/
        }

        if (round < 2)
        {
            goto again;
        }

        if (getters[0]() != 10)
        {
            throw new Exception($"Jumping back enters the block again, which makes a new `value`, so the first lambda should still see 10, but sees {getters[0]()}.");
        }
    }
}

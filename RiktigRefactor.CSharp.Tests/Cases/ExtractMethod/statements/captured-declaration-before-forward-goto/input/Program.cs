using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var getters = new List<Func<int>>();
        var round = 1;
        /*[*/var value = round * 10;
        getters.Add(() => value);/*]*/
        if (round < 2)
        {
            goto done;
        }

        getters.Clear();
    done:
        if (getters[0]() != 10)
        {
            throw new Exception($"The lambda should see 10, but sees {getters[0]()}.");
        }
    }
}

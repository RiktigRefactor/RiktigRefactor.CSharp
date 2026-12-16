using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var getters = new List<Func<int>>();
        var round = 1;
        Extracted(round, getters);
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

    private static void Extracted(int round, List<Func<int>> getters)
    {
        var value = round * 10;
        getters.Add(() => value);
    }
}

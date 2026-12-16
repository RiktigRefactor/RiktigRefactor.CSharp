using System;
using System.Collections.Generic;

class Program
{
    const int First = 0;

    static void Main()
    {
        var getters = new List<Func<int>>();
        var round = 0;
        switch (round)
        {
            case First:
                round++;
                /*[*/var value = round * 10;
                getters.Add(() => value);/*]*/
                if (round < 2)
                {
                    goto case First;
                }

                break;
        }

        if (getters[0]() != 20)
        {
            throw new Exception($"`goto case` stays in the scope of `value`, so both lambdas share it, and the first should see the 20 of the second run, but sees {getters[0]()}.");
        }
    }
}

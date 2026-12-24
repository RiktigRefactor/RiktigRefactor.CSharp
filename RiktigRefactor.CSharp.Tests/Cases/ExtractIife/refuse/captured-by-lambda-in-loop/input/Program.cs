using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var limit = 3;
        var filters = new HashSet<Func<int, bool>>();
        for (var index = 0; index < 2; index++)
        {
            /*[*/filters.Add(number => number > limit);/*]*/
        }

        if (filters.Count != 1)
        {
            throw new Exception("Expected both runs to make equal delegates.");
        }
    }
}

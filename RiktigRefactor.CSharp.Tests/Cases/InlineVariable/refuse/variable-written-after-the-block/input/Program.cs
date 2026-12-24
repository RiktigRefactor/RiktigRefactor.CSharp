using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var limit = 1;
        IEnumerable<int> large;
        {
            var /*|*/least = limit;
            large = new[] { 1, 2, 3, 4 }.Where(number => number > least);
        }

        limit = 3;
        if (large.Count() != 3)
        {
            throw new Exception("The query must keep the limit it was made with, not " + limit);
        }
    }
}

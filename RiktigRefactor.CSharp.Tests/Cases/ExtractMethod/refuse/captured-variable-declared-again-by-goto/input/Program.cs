using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var round = 0;
        IEnumerable<int> large = [];
    again:
        var limit = round * 10;
        if (round == 0)
        {
            /*[*/large = new[] { 5, 15 }.Where(n => n > limit);/*]*/
            round++;
            goto again;
        }

        if (large.Count() != 1)
        {
            throw new Exception($"Jumping back assigns the same `limit` again, so the query should see 10 and find one number, but found {large.Count()}.");
        }
    }
}

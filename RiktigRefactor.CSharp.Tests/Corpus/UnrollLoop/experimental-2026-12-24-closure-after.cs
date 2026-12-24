// ATTACK a -
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
class P
{
    static void Main()
    {
        var l = new List<Func<int>>();
        /*@a*/for (var i = 0; i < 2; i++)
        {
            var j = i;
            l.Add(() => i * 10 + j);
        }
        Console.WriteLine(string.Join(",", l.Select(f => f())));
    }
}

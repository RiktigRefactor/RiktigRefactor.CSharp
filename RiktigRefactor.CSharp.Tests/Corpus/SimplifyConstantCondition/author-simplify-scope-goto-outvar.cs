// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        var all = new List<Func<int>>();
        int i = 0;
        again:
        /*@a*/if (true)
            all.Add(Make(out var y) ? () => y++ : null);
        if (++i < 3) goto again;
        foreach (var f in all) Console.WriteLine(f());
        static bool Make(out int z) { z = 7; return true; }
    }
}

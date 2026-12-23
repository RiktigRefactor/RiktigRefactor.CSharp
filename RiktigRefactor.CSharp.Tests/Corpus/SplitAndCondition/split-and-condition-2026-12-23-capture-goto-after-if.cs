// ATTACK a -
using System;
using System.Collections.Generic;
class P
{
    static bool F(int n, out int v) { v = n; return true; }
    static void Main()
    {
        var fs = new List<Func<int>>();
        int n = 0;
    top:
        n++;
        /*@a*/if (n < 4 && F(n, out var x))
            fs.Add(() => x);
        if (n < 4) goto top;
        foreach (var f in fs) Console.WriteLine(f());
    }
}

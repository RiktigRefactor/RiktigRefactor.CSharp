// ATTACK a -
using System;
using System.Collections.Generic;
class P
{
    static bool F(int n, out int v) { v = n; return true; }
    static void Main()
    {
        var fs = new List<Func<int>>();
        Action act = () =>
        {
            int n = 0;
        top:
            n++;
            /*@a*/if (n < 4 && F(n, out var x))
            {
                fs.Add(() => x + n);
                goto top;
            }
        };
        act();
        foreach (var f in fs) Console.WriteLine(f());
    }
}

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
        switch (n)
        {
            case 0:
                n++;
                /*@a*/if (n < 4 && F(n, out var x))
                    fs.Add(() => x);
                goto case 1;
            case 1:
                if (n < 4) goto case 0;
                break;
        }
        foreach (var f in fs) Console.WriteLine(f());
    }
}

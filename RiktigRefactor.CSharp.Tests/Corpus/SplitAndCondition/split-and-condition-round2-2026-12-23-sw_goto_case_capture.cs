// ATTACK a -
using System;
using System.Collections.Generic;
class P
{
    static object o = 5;
    static int n;
    static bool A() => true;
    static void Main()
    {
        var fs = new List<Func<int>>();
        switch (0)
        {
            case 0:
                /*@a*/if (A() && Next(out var t)) fs.Add(() => t);
                if (n < 3) goto case 0;
                break;
        }
        foreach (var f in fs) Console.WriteLine(f());
    }
    static bool Next(out int x) { x = ++n; return true; }
}

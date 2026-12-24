// ATTACK a -
using System;
using System.Collections.Generic;
partial class P
{
    static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    static void W(object? o) { Console.WriteLine(o); }

    static int t = 100, cnt = 0, n = 0; static bool x = true; static List<Func<int>> fs = new();

    static void Main()
    {
        bool p = true, q = false; object o = 3;
        {
            #if FOO
            L:
#endif
            W("gap");
            W("gap2");
            /*@a*/if (B(p, "p"))
            {
                if (o is int t) { W(t); int tt = t; fs.Add(() => tt); }
            }
            W("gap3");
#if FOO
            if (cnt++ < 2) goto L;
#endif
        }
    }
}

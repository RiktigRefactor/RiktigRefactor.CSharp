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
            {
            /*@a*/if (B(p, "p"))
            {
                if (o is int t) { W(t); }
            }
            W("gap1"); W("gap2");
            W("gap3");
#if !FOO
            }
#endif
            W("gap4");
            { t = 5; }
#if FOO
            }
#endif
            W(P.t);
        }
    }
}

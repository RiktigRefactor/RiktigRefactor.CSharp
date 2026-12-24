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
            /*@a*/if (B(p, "p"))
            {
                if (B(q, "q")) { W("s"); }
            }
#if B0
#if B1
#if B2
#if B3
#if B4
#if B5
#if B6
#if B7
#if B8
#if B9
#if B10
#if B11
#if B12
#if B13
            else { W("e"); }
#endif
#endif
#endif
#endif
#endif
#endif
#endif
#endif
#endif
#endif
#endif
#endif
#endif
#endif
        }
    }
}

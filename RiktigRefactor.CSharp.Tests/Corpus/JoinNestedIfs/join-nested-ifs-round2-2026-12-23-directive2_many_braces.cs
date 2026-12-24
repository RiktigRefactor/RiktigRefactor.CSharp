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
#if !(A0 && A1 && A2 && A3 && A4 && A5 && A6 && A7 && A8 && A9 && A10 && A11 && A12 && A13)
            }
#endif
            t = 5;
#if A0 && A1 && A2 && A3 && A4 && A5 && A6 && A7 && A8 && A9 && A10 && A11 && A12 && A13
            }
#endif
            W(P.t);
        }
    }
}

// ATTACK a -
using System;
class P
{
    static int x = 100;
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void Main()
    {
        int n = 0;
        L1: L2: /*@a*/if (T("a") && F(out var x))
            Console.WriteLine("body " + x);
        x = 3;
        Console.WriteLine(x);
        if (n++ < 1) goto L1;
        if (n++ < 3) goto L2;
        Console.WriteLine(P.x);
    }
}

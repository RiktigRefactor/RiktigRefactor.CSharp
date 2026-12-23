// ATTACK a -
using System;
using System.Linq;
using System.Collections.Generic;
class Q2 { public int x; }
class P
{
    static int x = 100;
    static bool T(string s) { Console.WriteLine(s); return true; }
    static bool F(out int v) { v = 7; return true; }
    static void G(out int v) { v = 55; }
    static void GR(ref int v) { v += 55; }

    static void Main()
    {
        
        /*@a*/if (T("a") && F(out var x))
        {
            Console.WriteLine("body " + x);
        }
        var q = new Q2(); q.x = 3; Console.WriteLine(q.x);
        Console.WriteLine(P.x);
    }
}

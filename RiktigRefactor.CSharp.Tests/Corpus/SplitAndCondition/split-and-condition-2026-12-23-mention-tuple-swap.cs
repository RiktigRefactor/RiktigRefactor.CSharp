// ATTACK a -
using System;
using System.Linq;
using System.Collections.Generic;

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
        var y = 9; G(out x); (x, y) = (y, x); Console.WriteLine(y);
        Console.WriteLine(P.x);
    }
}

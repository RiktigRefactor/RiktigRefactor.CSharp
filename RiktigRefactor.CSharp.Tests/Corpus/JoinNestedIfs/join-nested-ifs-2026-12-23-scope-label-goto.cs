// ATTACK a -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static bool T(string n, bool v) { Console.Write(n + "=" + v + " "); return v; }
    static int x = 100;
    static void Show() { Console.WriteLine("field=" + P.x); }
    static bool Yes() => Environment.TickCount64 != -5;
    static object O() => 7;
    static void Main()
    {
        L:
        /*@a*/if (Yes())
        {
            if (O() is int x)
            {
                Console.WriteLine("in " + x);
            }
        }
        x = P.x + 1; if (P.x < 103) goto L;
        Show();
    }
}

// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class L { public static int Run(int w, int v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); return v; } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        /*@a*/if (A() && B())
        {
            L.Run(v: 1 +
                2, w: 0);
        }
    }
}

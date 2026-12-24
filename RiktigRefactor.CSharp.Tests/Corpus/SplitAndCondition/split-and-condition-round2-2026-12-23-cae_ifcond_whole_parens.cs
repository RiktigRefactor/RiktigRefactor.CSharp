// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class L { public static bool Run(bool v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); return v; } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        Func<bool> f = () => L.Run(((Func<bool>)(() => { /*@a*/if ((A() && B())) return true; return false; }))());
        f();
    }
}

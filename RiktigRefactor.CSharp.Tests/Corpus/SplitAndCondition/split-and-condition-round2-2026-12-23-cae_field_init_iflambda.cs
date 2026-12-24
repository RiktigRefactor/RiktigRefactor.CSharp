// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class L { public L(Action v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); v(); } }
class Hd { public static L X = new L(() => { /*@a*/if (P.A2() && P.A2()) Console.WriteLine("x"); }); }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        var z = Hd.X;
    }
    public static bool A2() => true;
    static void Z() {
    }
}

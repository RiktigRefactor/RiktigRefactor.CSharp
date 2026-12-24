// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class Bs { public Bs(Action v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); v(); } }
class Dv : Bs { public Dv() : base(() => { /*@a*/if (P.A2() && P.A2()) Console.WriteLine("x"); }) { } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        new Dv();
    }
    public static bool A2() => true;
    static void Z() {
    }
}

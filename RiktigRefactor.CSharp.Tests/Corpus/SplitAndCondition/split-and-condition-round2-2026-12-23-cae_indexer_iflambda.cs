// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class L { public int this[Action v, [CallerArgumentExpression("v")] string e = ""] { get { Console.WriteLine("[" + e + "]"); v(); return 1; } } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        var q = new L()[() => { /*@a*/if (A() && B()) Console.WriteLine("x"); }];
    }
}

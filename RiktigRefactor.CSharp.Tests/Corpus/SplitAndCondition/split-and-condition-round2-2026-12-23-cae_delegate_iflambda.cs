// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
delegate void D(Action v, [CallerArgumentExpression("v")] string e = "");
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        D d = (v, e) => { Console.WriteLine("[" + e + "]"); v(); };
        d(() => { /*@a*/if (A() && B()) Console.WriteLine("x"); });
    }
}

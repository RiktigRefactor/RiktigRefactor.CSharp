// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        var run = (Action v, [CallerArgumentExpression("v")] string e = "") => { Console.WriteLine("[" + e + "]"); v(); };
        run(() => { /*@a*/if (A() && B()) Console.WriteLine("x"); });
    }
}

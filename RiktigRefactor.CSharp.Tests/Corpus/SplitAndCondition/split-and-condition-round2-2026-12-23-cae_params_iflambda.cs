// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class L { public static void Run([CallerArgumentExpression("v")] string e = "", params Action[] v) { Console.WriteLine("[" + e + "]"); } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        L.Run(v: new Action[] { () => { /*@a*/if (A() && B()) Console.WriteLine("x"); } });
    }
}

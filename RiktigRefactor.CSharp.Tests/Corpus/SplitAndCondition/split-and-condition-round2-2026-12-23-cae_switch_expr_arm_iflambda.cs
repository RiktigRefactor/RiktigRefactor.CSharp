// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class L { public static int Run(int v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); return v; } public static int F(Action a) { a(); return 1; } }
class P
{
    static bool A() => true;
    static bool B() => true;
    static void Show(string s) => Console.WriteLine("[" + s + "]");
    static void Main()
    {
        L.Run(1 switch { _ => L.F(() => { /*@a*/if (A() && B()) Console.WriteLine("x"); }) });
    }
}

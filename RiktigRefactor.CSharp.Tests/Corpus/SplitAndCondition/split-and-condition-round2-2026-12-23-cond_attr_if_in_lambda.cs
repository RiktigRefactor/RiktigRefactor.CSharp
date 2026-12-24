// ATTACK a -
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
class P
{
    static bool A() => true;
    static bool B() => true;
    [Conditional("X")] static void Log(int v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); }
    [Conditional("DEBUG")] static void Dbg(int v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); }
    static void Main()
    {
        Lg(() => { /*@a*/if (A() && B()) Console.WriteLine("x"); });
    }
    [Conditional("X")] static void Lg(Action v, [CallerArgumentExpression("v")] string e = "") { Console.WriteLine("[" + e + "]"); }
    static void Z()
    {
        Console.WriteLine("end");
    }
}

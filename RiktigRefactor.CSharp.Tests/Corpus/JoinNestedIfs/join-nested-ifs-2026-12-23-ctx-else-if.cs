// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
#pragma warning disable
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
static class X
{
    public static int i; public static object L = new object();
    public static bool Yes() => Environment.TickCount64 != -5;
    public static bool A() { Console.Write("A "); return (i & 1) != 0; }
    public static bool B() { Console.Write("B "); return (i & 2) != 0; }
    public static object O() { Console.Write("O "); return (i & 2) != 0 ? i : "s"; }
    public static bool Try(out int v) { Console.Write("Try "); v = i * 10; return (i & 2) != 0; }
    public static void S() { Console.Write("S "); }
    public static void W(object o) { Console.Write(o + " "); }
}
class P
{
    static void Go()
    {
        if (X.i == 0) X.W("zero");
        else /*@a*/if (X.A())
        {
            if (X.O() is int x)
            {
                X.W(x);
            }
        }
        if (X.i == 1) X.W("one");
        else /*@b*/if (X.A()) if (X.B()) X.S();
        if (X.i == 1) X.W("one");
        else /*@c*/if (X.A()) { if (X.B()) X.S(); }
        else X.W("last");
        if (X.i == 0) X.W("zero"); else if (X.i == 1) { /*@d*/if (X.A()) if (X.B()) X.S(); } else X.W("other");
    }
    static void Main()
    {
        for (X.i = 0; X.i < 4; X.i++)
        {
            Go();
            Console.WriteLine();
        }
    }
}

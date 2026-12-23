// ATTACK a -
// ATTACK b -
// ATTACK c -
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
        int y;
        /*@a*/if (X.A())
        {
            if (X.Try(out y))
            {
                X.W(y);
            }
        }
        int z;
        /*@b*/if (X.A() && X.Try(out z))
        {
            if (z > 0)
            {
                X.W(z);
            }
        }
        y = 0; X.W(y);
        /*@c*/if (!X.A())
        {
            if (!X.Try(out var w))
            {
                return;
            }
        }
        X.W("end");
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

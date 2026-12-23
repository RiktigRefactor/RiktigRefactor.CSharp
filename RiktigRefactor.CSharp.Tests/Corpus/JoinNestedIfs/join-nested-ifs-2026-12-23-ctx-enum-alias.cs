// ATTACK a -
// ATTACK b -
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
    enum E { A = 1, B = 1, C = 2 }
    static void Go(E e)
    {
        /*@a*/if (e == E.A)
        {
            if (e is E.B)
            {
                X.W(e);
            }
        }
        /*@b*/if (e != E.C)
            if (e.ToString() == nameof(E.A) || e.Equals(E.B))
                X.W(E.B);
    }
    static void Main()
    {
        Go(E.A); Go(E.B); Go(E.C); Go((E)3);
    }
}

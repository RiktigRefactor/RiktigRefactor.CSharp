// ATTACK a -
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
    static void G<T>(T t, object o) where T : struct
    {
        /*@a*/if (o is T x)
        {
            if (x.Equals(t) && o is IComparable c)
            {
                X.W(c.CompareTo(t));
            }
        }
    }
    static void Main()
    {
        G(1, 1); G(1, 2); G(1.0, 1); G(2L, 2L);
    }
}

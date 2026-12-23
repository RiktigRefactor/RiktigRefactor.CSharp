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
    static void Main()
    {
        var acts = new List<Func<int>>();
        int n = 0;
        again:
        X.i = n + 2;
        /*@a*/if (X.Try(out var x))
        {
            if (X.Try(out var z))
            {
                acts.Add(() => x++);
                X.W(z);
            }
        }
        if (++n < 3) goto again;
        foreach (var f in acts) X.W(f());
        foreach (var f in acts) X.W(f());
    }
}

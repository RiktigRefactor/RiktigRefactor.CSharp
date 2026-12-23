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
    static async Task<int> As()
    {
        int s = 0;
        for (X.i = 0; X.i < 4; X.i++)
        {
            /*@a*/if (await Task.FromResult(X.A()))
            {
                if (await Task.FromResult(X.B()) && X.O() is int x)
                {
                    await Task.Yield();
                    s += x;
                }
            }
            /*@b*/if (X.O() is int y)
            {
                if (await F(y) is var z && z > 0)
                {
                    s += z;
                }
            }
        }
        return s;
    }
    static async Task<int> F(int v) { await Task.Yield(); return v; }
    static void Main()
    {
        X.W(As().Result);
    }
}

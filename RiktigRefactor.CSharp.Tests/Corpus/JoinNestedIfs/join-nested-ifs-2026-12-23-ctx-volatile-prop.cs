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
    static volatile bool vf = true;
    static int cnt;
    static bool Pr { get { cnt++; vf = !vf; return cnt % 3 != 0; } }
    static void Go()
    {
        /*@a*/if (Pr)
        {
            if (vf)
            {
                X.W(cnt);
            }
        }
        /*@b*/if (vf)
            if (Pr)
                X.W(-cnt);
    }
    static void Main()
    {
        for (int k = 0; k < 9; k++) Go();
    }
}

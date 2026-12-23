// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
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
    static Func<int, bool> f1 = k => { /*@a*/if (k > 0) { if (X.Try(out var x)) { return x > 10; } } return false; };
    static void Go()
    {
        Func<bool> g = static () => { /*@b*/if (X.A()) if (X.B()) return true; return false; };
        X.W(f1(X.i)); X.W(g());
        var q = from k in new[] { 1, 2 } where ((Func<bool>)(() => { /*@c*/if (X.A()) { if (k > 1) { return true; } } return false; }))() select k;
        X.W(q.Count());
        X.W($"{((Func<int>)(() => { /*@d*/if (X.A()) { if (X.B()) return 1; } return 2; }))()}");
        X.W(X.i switch { 0 => 0, _ => ((Func<int>)(() => { /*@e*/if (X.A()) { if (X.B()) return 1; } return 2; }))() });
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

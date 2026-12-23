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
    record R(int V)
    {
        public int W { get; } = ((Func<int>)(() => { /*@a*/if (V > 0) { if (X.Try(out var x)) { return x; } } return V; }))();
        public bool Chk() { /*@b*/if (V > 0) { if (this is { W: > 5 } r) { return r.V > 1; } } return false; }
    }
    interface IDef { bool M(object o) { /*@c*/if (o is int x) { if (x > 1) return true; } return false; } }
    class Impl : IDef { }
    static void Main()
    {
        X.i = 2; var r = new R(3); X.W(r); X.W(r.Chk()); X.W(((IDef)new Impl()).M(2));
    }
}

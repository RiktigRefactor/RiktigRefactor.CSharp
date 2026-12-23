// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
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
        /*@a*/if (X.A())
        {
            if (X.Try(out int x))
                X.W(x);
        }
        /*@b*/if (X.A())
        {
            if (X.O() is { } y)
                X.W(y);
        }
        /*@c*/if (X.A())
        {
            if ((X.O(), X.i) is (int p, var q))
                X.W(p + q);
        }
        /*@d*/if (X.A())
        {
            if (new[] { X.i, 5 } is [var h, .. var rest])
                X.W(h + rest.Length);
        }
        /*@e*/if (X.A())
        {
            if ((X.O(), 1) is var (m, n2))
                X.W(m);
        }
        /*@f*/if (X.A())
        {
            if (X.O() is string { Length: var len } str)
                X.W(len + str);
        }
        /*@g*/if (X.A())
        {
            if (X.Try(out _) && X.O() is int _)
                X.S();
        }
        /*@h*/if (X.A())
        {
            if (X.O() switch { int k => k > 1, var k => k is string })
                X.S();
        }
        /*@i*/if (X.A())
        {
            if (new[] { 1, 2 }.Any(k => k is int j && j > X.i))
                X.S();
        }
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

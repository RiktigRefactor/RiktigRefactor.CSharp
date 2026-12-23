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
    #nullable enable
    static void Go(string? s, object? o)
    {
        /*@a*/if (s != null)
        {
            if (s.Length > 1)
            {
                X.W(s.Length);
            }
        }
        /*@b*/if (o is string t)
        {
            if (t.Length > 1 && s is { Length: var len })
            {
                X.W(len + t.Length);
            }
        }
        /*@c*/if (s is null)
            if (o?.ToString() is { } str)
                X.W(str.Length);
    }
    static void Main()
    {
        Go(null, null); Go("a", "bb"); Go("abc", 1); Go(null, 22);
    }
}

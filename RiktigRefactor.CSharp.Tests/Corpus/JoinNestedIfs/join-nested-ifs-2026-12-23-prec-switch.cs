// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
class P
{
    static bool T(string n, bool v) { Console.Write(n + "=" + v + " "); return v; }
    class Src { public bool Select(Func<int, int> f) { Console.Write("sel "); return f(1) == 2; } }
    static Src src = new Src();
    static bool Try(int n, out int u) { u = n * 2; Console.Write("try "); return n == 1; }
    static void Run(bool p, bool q, bool r, bool? np, object? o, int n)
    {
        bool f = false, g = true; bool? nb = null; int nb2 = 3, m = 0;
        try
        {
            /*@a*/if (n switch { 1 => T("a1", p), _ => T("b1", q) })
            {
                if (T("i", q))
                {
                    Console.Write("[A]");
                }
            }
            /*@b*/if (T("o", r))
            {
                if (n switch { 1 => T("a2", p), _ => T("b2", q) })
                {
                    Console.Write("[B]");
                }
            }
            /*@c*/if (n switch { 1 => T("a3", p), _ => T("b3", q) })
                if (n switch { 1 => T("a4", p), _ => T("b4", q) })
                    Console.Write("[C]");
        }
        catch (InvalidOperationException e) { Console.Write("EX " + e.Message); }
        Console.WriteLine(" " + f + g + nb + n);
    }
    static void Main()
    {
        object?[] os = { null, 1, 2L, "s", "", true, false };
        foreach (var p in new[] { false, true })
        foreach (var q in new[] { false, true })
        foreach (var r in new[] { false, true })
        foreach (var np in new bool?[] { null, false, true })
        foreach (var o in os)
        for (int n = 0; n < 3; n++)
            Run(p, q, r, np, o, n);
    }
}

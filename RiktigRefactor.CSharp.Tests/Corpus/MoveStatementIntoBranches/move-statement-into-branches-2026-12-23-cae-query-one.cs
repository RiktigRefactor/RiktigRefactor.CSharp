// ATTACK a -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

class P
{
    static void Log(object? o) => Console.WriteLine(o);
    static int f;

    static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Log("t");
        }
        else
        {
            return;
        }
        /*@a*/Log(string.Join(",", from x in new C(k
            + 1) select x
               + 1));
    }
    static void Main()
    {
        for (int k = 0; k < 4; k++)
        {
            try { Run(k); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
            Console.WriteLine("--");
        }
    }
}
class C { public C(int i) { } }
static class X { public static string[] Select(this C c, Func<int, int> f, [CallerArgumentExpression("c")] string? e = null, [CallerArgumentExpression("f")] string? g = null) => new[] { e ?? "null", g ?? "null" }; }

// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

static class X { public static void Check([CallerArgumentExpression("v")] string e = "", int w = 0, params int[] v) => Console.WriteLine("[" + e + "]"); public static void Check2(int w, [CallerArgumentExpression(nameof(w))] string e = "", [CallerArgumentExpression("e")] string e2 = "") => Console.WriteLine("[" + e + "|" + e2 + "]"); }
class P
{
    static void T(object s) => Console.WriteLine(s);
    static async Task Main()
    {
        int a = 1, b = 2;
        await Task.Yield();
        if (a > 0)
        {
            T("pos");
        }
        else
        {
            T("neg");
        }
        /*@a*/{ X.Check(v: new[] { a,
                b }); X.Check2(e: "x", w: a +
                b); X.Check(w: 1, v: [a,
                    b]); }
    }
}

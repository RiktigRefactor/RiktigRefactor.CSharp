// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

static class X { public static void Check(Func<int> v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine("[" + e + "]" + v()); }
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
            T("neg"); return;
        }
        /*@a*/X.Check(() =>
                a + b);
    }
}

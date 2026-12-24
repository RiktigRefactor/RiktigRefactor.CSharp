// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

static class X { extension(int n) { public void Check([CallerArgumentExpression(nameof(n))] string e = "") => Console.WriteLine("ext[" + e + "]"); } }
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
        /*@a*/(a +
                b).Check();
    }
}

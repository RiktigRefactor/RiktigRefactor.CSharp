// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

static class X { public static TaskAwaiter<int> GetAwaiter(this int v) { Console.WriteLine("await"); return Task.FromResult(v).GetAwaiter(); } }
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
        /*@a*/T(await (a +
                b));
    }
}

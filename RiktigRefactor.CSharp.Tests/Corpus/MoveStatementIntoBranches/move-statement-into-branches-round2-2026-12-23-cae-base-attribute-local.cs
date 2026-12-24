// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

class Guard { public Guard(bool ok, [CallerArgumentExpression("ok")] string e = "") => Console.WriteLine("guard[" + e + "]"); public static implicit operator bool(Guard g) => true; }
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
        /*@a*/T(new Guard(a
                < b) ? 1 : 0);
    }
}

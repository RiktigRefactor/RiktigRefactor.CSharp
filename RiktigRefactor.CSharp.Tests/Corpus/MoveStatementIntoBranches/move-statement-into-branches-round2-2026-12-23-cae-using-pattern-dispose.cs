// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

ref struct RS { public void Dispose([CallerMemberName] string m = "", [CallerLineNumber] int l = 0) => Console.WriteLine("dispose " + m); }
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
        /*@a*/using (new RS()) { T(a +
                b); }
    }
}

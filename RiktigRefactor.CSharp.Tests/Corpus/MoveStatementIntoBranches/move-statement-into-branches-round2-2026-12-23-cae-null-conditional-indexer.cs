// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

class G { public int this[int v, [CallerArgumentExpression("v")] string e = ""] { get { Console.WriteLine("idx[" + e + "]"); return v; } } public static G? I = new(); }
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
        /*@a*/T(G.I?[a +
                b]);
    }
}

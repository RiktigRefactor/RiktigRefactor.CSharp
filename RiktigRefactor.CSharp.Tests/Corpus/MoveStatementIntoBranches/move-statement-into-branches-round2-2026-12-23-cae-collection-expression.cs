// ATTACK a -
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

class L : IEnumerable<int> { public void Add(int v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine("[" + e + "]"); public IEnumerator<int> GetEnumerator() { yield break; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); public static L Keep = new(); }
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
        /*@a*/L.Keep = [a +
                b, 3];
    }
}

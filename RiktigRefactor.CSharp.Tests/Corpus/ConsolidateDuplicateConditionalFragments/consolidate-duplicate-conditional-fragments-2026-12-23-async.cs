// ATTACK a -
// ATTACK b -
// ATTACK d -
// ATTACK e -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
class P
{
    static void T(object? o) => Console.WriteLine(o);

    static async Task<int> F(int v) { await Task.Yield(); return v * 2; }
    static async IAsyncEnumerable<int> G(int v) { yield return v; await Task.Yield(); yield return v + 1; }
    static void Main()
    {
        T(Run(true).GetAwaiter().GetResult()); T(Run(false).GetAwaiter().GetResult());
    }
    static async Task<int> Run(bool c)
    {

        int x = 0;
        /*@a*/if (c)
        {
            x++;
            await Task.Delay(1);
        }
        else
        {
            x--;
            await Task.Delay(1);
        }
        /*@b*/if (c)
        {
            x++;
            T(await F(x));
        }
        else
        {
            x--;
            T(await F(x));
        }
        /*@d*/if (c)
        {
            x++;
            await foreach (var q in G(x)) T(q);
        }
        else
        {
            x--;
            await foreach (var q in G(x)) T(q);
        }
        /*@e*/if (await F(x) > 0)
        {
            x++;
            return x;
        }
        else
        {
            x--;
            return x;
        }
    }
}

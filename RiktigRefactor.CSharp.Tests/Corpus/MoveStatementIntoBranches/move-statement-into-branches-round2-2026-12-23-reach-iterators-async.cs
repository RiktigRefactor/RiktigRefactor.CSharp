// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
class P
{
    static void T(string s) => Console.WriteLine(s);
    static IEnumerable<int> A(bool c, int k)
    {
        if (c)
        {
            if (k == 1) yield break;
            yield return 1;
        }
        else
        {
            yield return 2;
            yield break;
        }
        /*@a*/yield return 3;
    }
    static IEnumerable<int> B(bool c, int k)
    {
        try
        {
            if (c)
            {
                yield return 1;
            }
            else
            {
                try { yield break; } finally { T("inner fin"); }
            }
            /*@b*/yield break;
        }
        finally { T("fin"); }
    }
    static async Task<int> C(bool c, int k)
    {
        if (c)
        {
            await Task.Yield();
        }
        else
        {
            await Task.Delay(1);
            if (k == 1) return 0;
        }
        /*@c*/return await Task.FromResult(k);
    }
    static async IAsyncEnumerable<int> D(bool c, int k)
    {
        if (c)
        {
            yield return 1;
        }
        else
        {
            await Task.Yield();
            if (k > 1) { yield break; } else { yield return 2; }
        }
        /*@d*/await foreach (var x in D(false, 5)) { yield return x; }
        yield return 9;
    }
    static async Task E(bool c, int k)
    {
        if (c)
        {
            throw new Exception("boom");
        }
        else
        {
            await Task.Yield();
        }
        /*@e*/await using (var d = new AD()) { T("body"); }
    }
    class AD : IAsyncDisposable { public ValueTask DisposeAsync() { T("ad"); return default; } }
    static async Task Main()
    {
        foreach (var c in new[] { true, false })
            foreach (var k in new[] { 1, 2 })
            {
                T(string.Join(",", A(c, k)));
                T(string.Join(",", B(c, k)));
                T((await C(c, k)).ToString());
                await foreach (var x in D(c, k)) T("d" + x);
                try { await E(c, k); } catch (Exception e) { T(e.Message); }
            }
    }
}

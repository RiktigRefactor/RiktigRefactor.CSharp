// ATTACK a5 Extracted
// ATTACK a6 Extracted
// ATTACK a9 Extracted
// ATTACK a10 Extracted
// ATTACK a11 Extracted
#nullable disable
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
class P
{
    static int bits, g, steps;
    static readonly List<Action> fs = [];
    static bool In(int i) => (bits & (1 << (i + g++ % 2))) != 0;
    static bool L2(int x) { L("w" + x); return g % 2 == 0; }
    static int G() { L("g"); return g++; }
    static void S() { if (++steps > 120) throw new OperationCanceledException(); }
    static void Add(Action a) { S(); fs.Add(a); }
    static void L(object o) { S(); Console.Write(o + " "); }
    static readonly AsyncLocal<int> amb = new AsyncLocal<int>();
    static void SetAmb(int v) { amb.Value = v + 100; }
    static async Task<int> V(int v) { L("v"); if (v % 2 == 0) await Task.Yield(); if (v == 7) throw new Exception("v7"); return v + 1; }
    static async IAsyncEnumerable<int> E(int v) { yield return 1; await Task.Yield(); if (v % 3 == 0) throw new Exception("e"); yield return 2; }
    class AD(int n) : IAsyncDisposable { public async ValueTask DisposeAsync() { await Task.Yield(); Console.Write("ad" + n + " "); } }
    class D(int n) : IDisposable { public void Dispose() => Console.Write("d" + n + " "); }
    static async System.Threading.Tasks.Task Run()
    {
        await System.Threading.Tasks.Task.Yield();
        int x = 0;
        int y = 3;
        if (x > 2)
        {
            if (!In(1))
            {
                await Task.Yield();
                if (x % 2 == 0)
                {
                    /*[a5*/int z4 = x + 1;
                    Add(() => z4++);
                    throw new Exception("t" + x);/*]a5*/
                }
                else
                {
                    L(G());
                    /*[a6*/L(x);
                    return;/*]a6*/
                }
                /*[a10*/if (In(3) && y > 2)
                {
                    L(x + 1);
                    /*[a9*/L(y * 2);
                    await foreach (var e8 in E(x + 1))
                    {
                        L(x);
                    }
                    return;/*]a9*/
                }
                return;/*]a10*/
            }
            /*[a11*/await Task.Yield();
            y = y * 2;/*]a11*/
        }
        await V(x).ConfigureAwait(false);
        using var d12 = new D(x);
        x += await V(y);
        await Task.Yield();
        L(x);
    }
    static void Main()
    {
        for (bits = 0; bits < 32; bits++)
        {
            g = 0; steps = 0; fs.Clear(); amb.Value = 0;
            try { Run().GetAwaiter().GetResult(); foreach (var f in fs) f(); } catch (Exception e) { Console.Write(e.GetType().Name + e.Message); }
            Console.WriteLine();
        }
    }
}

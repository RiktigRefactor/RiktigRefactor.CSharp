// ATTACK a3 Extracted
// ATTACK a5 Extracted
// ATTACK a12 Extracted
// ATTACK a19 Extracted
// ATTACK a20 Extracted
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
        if ((object)x is int p1)
        {
            L(y);
            /*[a5*/try
            {
                int z2 = G();
                /*[a3*/L(z2);/*]a3*/
            }
            finally
            {
                var d4 = new D(x);
            }
            L("m" + amb.Value);
            return;/*]a5*/
        }
        if (!In(1))
        {
            int z7 = G();
            Add(() => z7++);
        }
        else
        {
            try
            {
                await using var ad8 = new AD(x);
                while (true)
                {
                    S();
                    await Task.Yield();
                    y = await V(x);
                    L(y);
                }
                int z10 = G();
                L(z10);
            }
            catch (Exception)
            {
                await foreach (var e11 in E(x))
                {
                    L(x);
                }
                /*[a12*/await V(x).ConfigureAwait(false);
                await V(x).ConfigureAwait(false);
                return;/*]a12*/
            }
            L("m" + amb.Value);
            return;
        }
        for (int i13 = 0; i13 < 3; i13++)
        {
            S();
            int z14 = x + 1;
            Add(() => z14++);
            return;
        }
        /*[a20*/checked
        {
            x += await V(2);
            y += await V(5);
            return;
        }
        while (true)
        {
            S();
            int z17 = 1;
            L(z17);
            SetAmb(y);
            /*[a19*/if (x % 2 == 0)
            {
                y = await V(8);
                return;
            }/*]a19*/
        }
        L(x);/*]a20*/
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

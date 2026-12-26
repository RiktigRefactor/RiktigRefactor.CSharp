// ATTACK a4 Extracted
// ATTACK a8 Extracted
// ATTACK a10 Extracted
// ATTACK a12 Extracted
// ATTACK a13 Extracted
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
            if (!In(3))
            {
                y = 0;
            }
            if (x > 2)
            {
                /*[a4*/L(y);
                x = await V(y);
                y += await V(x);/*]a4*/
            }
            else
            {
                switch (x % 2)
                {
                    case 0:
                        x += await V(x + 1);
                        L(x + 1);
                        return;
                    default:
                        await Task.Yield();
                        L(0);
                        return;
                }
                int z5 = x;
                L(z5);
                return;
            }
            await V(x).ConfigureAwait(false);
            return;
        }
        await Task.Yield();
        x += await V(x + 1);
        while (true)
        {
            S();
            await Task.Yield();
            try
            {
                if (x < y)
                {
                    L(y);
                    /*[a8*/L(y * 2);
                    return;/*]a8*/
                }
                else
                {
                    int z9 = G();
                    /*[a10*/L(z9);
                    y = y * 2;
                    await V(x).ConfigureAwait(false);
                    return;/*]a10*/
                }
                return;
            }
            catch (Exception)
            {
                if ((object)x is int p11)
                {
                    /*[a12*/x = await V(x);/*]a12*/
                    return;
                }
                else
                {
                    L(x);
                    x = G();
                    /*[a13*/y = 5;
                    return;/*]a13*/
                }
                await V(x).ConfigureAwait(false);
                amb.Value = x;
            }
        }
        int z14 = x + 1;
        L(z14);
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

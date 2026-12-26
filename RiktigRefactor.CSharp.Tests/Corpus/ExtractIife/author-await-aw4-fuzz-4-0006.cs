// ATTACK a3 -
// ATTACK a7 -
// ATTACK a9 -
// ATTACK a10 -
// ATTACK a11 -
// ATTACK a14 -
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
    static async System.Threading.Tasks.Task<int> Run()
    {
        await System.Threading.Tasks.Task.Yield();
        int x = 0;
        int y = 3;
        try
        {
            foreach (var i1 in new[] { 1, 2 })
            {
                S();
                /*[a3*/await foreach (var e2 in E(y * 2))
                {
                    L(x);
                }/*]a3*/
            }
            await foreach (var e4 in E(y * 2))
            {
                L(x);
            }
            y = G();
        }
        catch (Exception)
        {
            /*[a11*/if (In(1) && y > 2)
            {
                try
                {
                    x = x;
                    int z6 = x;
                    /*[a7*/Add(() => z6++);
                    return 5;/*]a7*/
                }
                catch (Exception)
                {
                    L(x + 1);
                    await using var ad8 = new AD(x);
                    throw new Exception("t" + x);
                }
                y = y * 2;
                /*[a9*/y = 7;/*]a9*/
            }
            else
            {
                y = G();
                /*[a10*/return 5;/*]a10*/
            }/*]a11*/
        }
        x = x + 1;
        await foreach (var e12 in E(y * 2))
        {
            L(x);
        }
        y = x + 1;
        /*[a14*/int z13 = G();
        Add(() => z13++);
        return x * 10 + y;/*]a14*/
    }
    static void Main()
    {
        for (bits = 0; bits < 32; bits++)
        {
            g = 0; steps = 0; fs.Clear(); amb.Value = 0;
            try { L(Run().GetAwaiter().GetResult()); foreach (var f in fs) f(); } catch (Exception e) { Console.Write(e.GetType().Name + e.Message); }
            Console.WriteLine();
        }
    }
}

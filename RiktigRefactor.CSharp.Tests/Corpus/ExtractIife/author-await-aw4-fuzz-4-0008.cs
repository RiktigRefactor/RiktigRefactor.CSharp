// ATTACK a3 -
// ATTACK a7 -
// ATTACK a8 -
// ATTACK a10 -
// ATTACK a15 -
// ATTACK a19 -
// ATTACK a20 -
// ATTACK a21 -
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
    static readonly Func<System.Threading.Tasks.Task<int>> Run = async () =>
    {
        await System.Threading.Tasks.Task.Yield();
        int x = 0;
        int y = 3;
        for (int i1 = 0; i1 < 3; i1++)
        {
            S();
            /*[a10*/if (!In(1))
            {
                await Task.Yield();
                await Task.Yield();
                /*[a3*/continue;/*]a3*/
            }
            else if (x > 2)
            {
                int z5 = G();
                /*[a8*/L(z5);
                checked
                {
                    L(7);
                    L(x + 1);
                    /*[a7*/continue;/*]a7*/
                }
                y = x;
                return G();/*]a8*/
            }
            else
            {
                await using var ad9 = new AD(x);
                return x;
            }
            continue;/*]a10*/
        }
        lab11:
        L(x);
        if (G() < 9) goto lab11;
        y = await V(x);
        for (int i12 = 0; i12 < 3; i12++)
        {
            S();
            try
            {
                y = 4;
            }
            finally
            {
                x = 7;
                if (x < y)
                {
                    await foreach (var e14 in E(y * 2))
                    {
                        L(x);
                    }
                    y = y * 2;
                    throw new Exception("t" + x);
                }
                else
                {
                    /*[a15*/L("m" + amb.Value);/*]a15*/
                }
            }
            while (true)
            {
                S();
                if (x > 2)
                {
                    int z18 = 2;
                    L(z18);
                    y += await V(y);
                    return x + y;
                }
                try
                {
                    /*[a19*/L(7);/*]a19*/
                }
                catch (Exception)
                {
                    await Task.Yield();
                    L(y);
                    y = y;
                    /*[a20*/return 5;/*]a20*/
                }
                y = await V(y);
                /*[a21*/return x + y;/*]a21*/
            }
            return G();
        }
        y = await V(y);
        return x * 10 + y;
    };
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

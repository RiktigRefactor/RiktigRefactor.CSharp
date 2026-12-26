// ATTACK a3 Extracted
// ATTACK a5 Extracted
// ATTACK a7 Extracted
// ATTACK a12 Extracted
// ATTACK a13 Extracted
// ATTACK a14 Extracted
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
        if (In(3) && y > 2)
        {
            L("m" + amb.Value);
            /*[a7*/try
            {
                if (!In(2))
                {
                    /*[a3*/L(y);
                    return;/*]a3*/
                }
                y = y;
                try
                {
                    L(y);
                    return;
                }
                finally
                {
                    L(8);
                }
                return;
            }
            catch (Exception)
            {
                await using var ad4 = new AD(x);
                /*[a5*/x += await V(y);
                y += await V(8);/*]a5*/
            }
            await foreach (var e6 in E(y))
            {
                L(x);
            }/*]a7*/
        }
        SetAmb(x);
        switch (x % 2)
        {
            case 0:
                await foreach (var e8 in E(x + 1))
                {
                    L(x);
                }
                return;
            default:
                amb.Value = x;
                L(x);
                x += await V(x);
                break;
        }
        x = await V(y * 2);
        try
        {
            await foreach (var e9 in E(y * 2))
            {
                L(x);
            }
            /*[a13*/L("m" + amb.Value);
            if (In(2))
            {
                if (x < y)
                {
                    L(x);
                    /*[a12*/return;/*]a12*/
                }
                else
                {
                    y = await V(5);
                    L(G());
                    L(G());
                }
            }
            return;/*]a13*/
        }
        catch (Exception) when (L2(x))
        {
            x = 5;
            await V(x).ConfigureAwait(false);
            x = await V(y);
            /*[a14*/return;/*]a14*/
        }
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

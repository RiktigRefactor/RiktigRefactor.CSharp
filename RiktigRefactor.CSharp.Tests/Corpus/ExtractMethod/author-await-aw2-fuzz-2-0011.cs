// ATTACK a3 Extracted
// ATTACK a5 Extracted
// ATTACK a6 Extracted
// ATTACK a9 Extracted
// ATTACK a10 Extracted
// ATTACK a12 Extracted
// ATTACK a17 Extracted
// ATTACK a18 Extracted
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
        int z1 = y;
        Add(() => z1++);
        if (x % 2 == 0)
        {
            switch (x % 2)
            {
                case 0:
                    x = y;
                    /*[a3*/return 5;/*]a3*/
                default:
                    if (x % 2 == 0)
                    {
                        x = G();
                        /*[a5*/y = await V(y * 2);
                        await Task.Yield();
                        throw new Exception("t" + x);/*]a5*/
                    }
                    /*[a6*/x = await V(1);/*]a6*/
                    x += await V(y * 2);
                    return G();
            }
            /*[a10*/try
            {
                using var d7 = new D(x);
                amb.Value = x;
                await using var ad8 = new AD(x);
                /*[a9*/return x;/*]a9*/
            }
            finally
            {
                L(x);
            }/*]a10*/
        }
        if (In(2) && y > 2)
        {
            y = await V(x);
            await V(x).ConfigureAwait(false);
            return G();
        }
        switch (x % 2)
        {
            case 0:
                x = await V(y * 2);
                /*[a12*/break;/*]a12*/
            default:
                if (!In(0))
                {
                    if (In(1) && y > 2)
                    {
                        int z15 = x;
                        L(z15);
                        throw new Exception("t" + x);
                    }
                    int z16 = x;
                    /*[a17*/L(z16);
                    return x + y;/*]a17*/
                }
                /*[a18*/await Task.Yield();
                return x + y;/*]a18*/
        }
        x = G();
        return x * 10 + y;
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

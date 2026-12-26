// ATTACK a5 Extracted
// ATTACK a9 Extracted
// ATTACK a10 Extracted
// ATTACK a11 Extracted
// ATTACK a12 Extracted
// ATTACK a16 Extracted
// ATTACK a17 Extracted
// ATTACK a21 Extracted
// ATTACK a26 Extracted
// ATTACK a29 Extracted
// ATTACK a30 Extracted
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
        x = y;
        if ((object)x is int p1)
        {
            L(x);
            x = y;
            return x;
        }
        x = x;
        L(x);
        if (x > 2)
        {
            if (x > 2)
            {
                /*[a5*/y += await V(x + 1);
                x = await V(7);
                int z4 = y;
                L(z4);/*]a5*/
            }
            await V(x).ConfigureAwait(false);
            if (x % 2 == 0)
            {
                for (int i7 = 0; i7 < 3; i7++)
                {
                    S();
                    L(G());
                }
                using (new D(y))
                {
                    L(2);
                    /*[a9*/SetAmb(x);/*]a9*/
                }
                /*[a10*/amb.Value = y;
                return x;/*]a10*/
            }
            else
            {
                /*[a11*/y += await V(x + 1);/*]a11*/
            }
            /*[a12*/return 5;/*]a12*/
        }
        else if (In(3) && y > 2)
        {
            try
            {
                /*[a17*/if (true)
                {
                    /*[a16*/y = x;
                    using var d15 = new D(x);
                    return x;/*]a16*/
                }
                else
                {
                    L(x + 1);
                    L(y);
                    L(y);
                }
                return x + y;/*]a17*/
            }
            catch (Exception) when (L2(x))
            {
                /*[a21*/for (int i18 = 0; i18 < 3; i18++)
                {
                    S();
                    using var d19 = new D(x);
                    x = await V(x + 1);
                }
                using var d20 = new D(x);
                y = G();
                return 5;/*]a21*/
            }
            finally
            {
                x = await V(x);
            }
            if (!In(1))
            {
                if ((object)x is int p23)
                {
                    /*[a26*/int z24 = 5;
                    Add(() => z24++);
                    await Task.Yield();
                    int z25 = x;
                    L(z25);/*]a26*/
                }
                await foreach (var e27 in E(y * 2))
                {
                    L(x);
                }
                /*[a29*/if (!In(3))
                {
                    y = 2;
                    throw new Exception("t" + x);
                }
                return G();/*]a29*/
            }
            x += await V(y * 2);
        }
        else
        {
            y = y;
            /*[a30*/return G();/*]a30*/
        }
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

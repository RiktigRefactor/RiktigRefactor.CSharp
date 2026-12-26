// ATTACK a5 -
// ATTACK a10 -
// ATTACK a11 -
// ATTACK a12 -
// ATTACK a17 -
// ATTACK a19 -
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
        await using var ad1 = new AD(x);
        await Task.Yield();
        if (x % 2 == 0)
        {
            x = x + 1;
            lab3:
            L(x);
            if (G() < 9) goto lab3;
            if (x < y)
            {
                await Task.Yield();
            }
            /*[a5*/return G();/*]a5*/
        }
        int z6 = x + 1;
        L(z6);
        if (x % 2 == 0)
        {
            if (x < y)
            {
                using (new D(y))
                {
                    /*[a10*/L(x);
                    amb.Value = x;/*]a10*/
                }
                /*[a12*/SetAmb(x);
                switch (x % 2)
                {
                    case 0:
                        L(G());
                        L(4);
                        /*[a11*/return x;/*]a11*/
                    default:
                        L(G());
                        L(6);
                        L(x);
                        break;
                }
                return x + y;/*]a12*/
            }
            lab13:
            L(x);
            if (G() < 9) goto lab13;
        }
        else
        {
            try
            {
                await Task.Yield();
                if (In(0) && y > 2)
                {
                    using var d16 = new D(x);
                    /*[a17*/await V(x).ConfigureAwait(false);
                    return 5;/*]a17*/
                }
                else
                {
                    L(y);
                    y = y * 2;
                    return x + y;
                }
            }
            finally
            {
                amb.Value = y;
                x = y;
                checked
                {
                    /*[a19*/await Task.Yield();/*]a19*/
                }
            }
            await Task.Yield();
            return x + y;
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

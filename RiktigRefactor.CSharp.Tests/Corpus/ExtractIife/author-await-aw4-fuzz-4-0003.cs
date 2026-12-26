// ATTACK a4 -
// ATTACK a8 -
// ATTACK a11 -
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
        y = G();
        x = y * 2;
        SetAmb(x);
        amb.Value = y;
        if (x < y)
        {
            /*[a11*/if (In(2))
            {
                int z3 = y;
                L(z3);
                /*[a4*/throw new Exception("t" + x);/*]a4*/
            }
            if ((object)x is int p5)
            {
                using (new D(y))
                {
                    y = G();
                    L(G());
                    L(y);
                }
                if (x < y)
                {
                    await Task.Yield();
                    L(y);
                    L(y * 2);
                }
                else
                {
                    L(y * 2);
                    L(x);
                    /*[a8*/x = await V(x + 1);
                    return G();/*]a8*/
                }
                try
                {
                    using var d9 = new D(x);
                    return x + y;
                }
                finally
                {
                    await Task.Yield();
                    L(x + 1);
                }
            }
            using var d10 = new D(x);
            return G();/*]a11*/
        }
        else
        {
            L("m" + amb.Value);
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

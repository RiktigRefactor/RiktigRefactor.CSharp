// ATTACK a2 Extracted
// ATTACK a6 Extracted
// ATTACK a7 Extracted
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
        x = G();
        try
        {
            x = G();
            y = y;
            L("m" + amb.Value);
            return x + y;
        }
        catch (Exception)
        {
            L(x);
            /*[a7*/try
            {
                try
                {
                    L(y * 2);
                    throw new Exception("t" + x);
                }
                finally
                {
                    L(y);
                    L(G());
                }
                try
                {
                    x += await V(y * 2);
                    L(G());
                    y = await V(x + 1);
                    return x + y;
                }
                finally
                {
                    x = await V(x);
                    L(G());
                    L(x + 1);
                }
                switch (x % 2)
                {
                    case 0:
                        int z1 = y;
                        Add(() => z1++);
                        /*[a2*/break;/*]a2*/
                    default:
                        int z3 = x;
                        L(z3);
                        break;
                }
                return x;
            }
            catch (Exception)
            {
                /*[a6*/x = G();
                int z4 = y * 2;
                L(z4);
                await foreach (var e5 in E(y * 2))
                {
                    L(x);
                }/*]a6*/
            }/*]a7*/
        }
        amb.Value = y;
        int z8 = x + 1;
        Add(() => z8++);
        L(x);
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

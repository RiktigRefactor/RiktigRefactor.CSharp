// ATTACK a5 -
// ATTACK a6 -
// ATTACK a8 -
// ATTACK a11 -
// ATTACK a12 -
// ATTACK a17 -
// ATTACK a18 -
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
        amb.Value = x;
        int z1 = y * 2;
        /*[a21*/L(z1);
        if (In(0))
        {
            try
            {
                /*[a6*/if (In(2) && y > 2)
                {
                    await Task.Yield();
                    L(G());
                    SetAmb(x);
                    throw new Exception("t" + x);
                }
                if (!In(3))
                {
                    /*[a5*/SetAmb(x);/*]a5*/
                }
                L(y);
                return 5;/*]a6*/
            }
            catch (Exception)
            {
                SetAmb(x);
                return x + y;
            }
            y = 3;
            /*[a8*/using var d7 = new D(x);
            return 5;/*]a8*/
        }
        else
        {
            /*[a18*/if (x % 2 == 0)
            {
                x = 2;
                /*[a12*/await V(x).ConfigureAwait(false);
                using (new D(y))
                {
                    /*[a11*/L(y * 2);/*]a11*/
                }
                return x + y;/*]a12*/
            }
            else if (x % 2 == 0)
            {
                int z14 = y * 2;
                Add(() => z14++);
                await V(x).ConfigureAwait(false);
                await Task.Yield();
            }
            else
            {
                y = y * 2;
                for (int i15 = 0; i15 < 3; i15++)
                {
                    S();
                    await foreach (var e16 in E(y))
                    {
                        L(x);
                    }
                    x += await V(y);
                    x = y;
                    return 5;
                }
                /*[a17*/L("m" + amb.Value);/*]a17*/
            }/*]a18*/
        }
        await foreach (var e19 in E(x + 1))
        {
            L(x);
        }
        if (x % 2 == 0)
        {
            y = x + 1;
            y += await V(1);
            return 5;
        }
        else
        {
            y += await V(y * 2);
            return G();
        }
        return x * 10 + y;/*]a21*/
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

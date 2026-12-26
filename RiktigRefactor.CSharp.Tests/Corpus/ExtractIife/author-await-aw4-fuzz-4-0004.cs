// ATTACK a6 -
// ATTACK a8 -
// ATTACK a12 -
// ATTACK a13 -
// ATTACK a16 -
// ATTACK a18 -
// ATTACK a20 -
// ATTACK a24 -
// ATTACK a25 -
// ATTACK a26 -
// ATTACK a29 -
// ATTACK a30 -
// ATTACK a34 -
// ATTACK a35 -
// ATTACK a37 -
// ATTACK a38 -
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
        y = await V(x);
        if (In(1) && y > 2)
        {
            amb.Value = x;
        }
        else
        {
            for (int i2 = 0; i2 < 3; i2++)
            {
                S();
                await Task.Yield();
                lab3:
                L(x);
                if (G() < 9) goto lab3;
            }
            switch (x % 2)
            {
                case 0:
                    checked
                    {
                        L(x);
                        /*[a6*/L(x + 1);/*]a6*/
                        L(5);
                    }
                    y = 3;
                    await foreach (var e7 in E(x + 1))
                    {
                        L(x);
                    }
                    break;
                default:
                    /*[a8*/L("m" + amb.Value);
                    break;/*]a8*/
            }
            await V(x).ConfigureAwait(false);
            throw new Exception("t" + x);
        }
        try
        {
            if (!In(0))
            {
                foreach (var i10 in new[] { 1, 2 })
                {
                    S();
                    /*[a12*/int z11 = x + 1;
                    L(z11);
                    amb.Value = x;
                    continue;/*]a12*/
                }
                x = y;
                /*[a13*/await Task.Yield();
                return;/*]a13*/
            }
            else
            {
                await Task.Yield();
                if (x > 2)
                {
                    await foreach (var e15 in E(y))
                    {
                        L(x);
                    }
                    x = 8;
                    return;
                }
                else
                {
                    await Task.Yield();
                    /*[a16*/return;/*]a16*/
                }
                if (x < y)
                {
                    /*[a18*/y = y;/*]a18*/
                }
                else
                {
                    L(x);
                }
                throw new Exception("t" + x);
            }
            /*[a26*/switch (x % 2)
            {
                case 0:
                    await foreach (var e19 in E(G()))
                    {
                        L(x);
                    }
                    L(x);
                    /*[a20*/await Task.Yield();
                    break;/*]a20*/
                default:
                    int z21 = y * 2;
                    Add(() => z21++);
                    /*[a25*/x = 0;
                    if (x > 2)
                    {
                        await foreach (var e23 in E(x + 1))
                        {
                            L(x);
                        }
                        L(y * 2);
                        /*[a24*/return;/*]a24*/
                    }
                    return;/*]a25*/
            }/*]a26*/
            return;
        }
        catch (Exception)
        {
            y = await V(x + 1);
            x = x;
            x = y;
            return;
        }
        finally
        {
            var d27 = new D(x);
            switch (x % 2)
            {
                case 0:
                    x = x;
                    var d28 = new D(x);
                    /*[a29*/x = y;/*]a29*/
                    break;
                default:
                    await Task.Yield();
                    /*[a30*/break;/*]a30*/
            }
        }
        await Task.Yield();
        if (!In(0))
        {
            foreach (var i32 in new[] { 1, 2 })
            {
                S();
                /*[a38*/int z33 = 1;
                Add(() => z33++);
                switch (x % 2)
                {
                    case 0:
                        L(y);
                        L(6);
                        x = x + 1;
                        /*[a34*/break;/*]a34*/
                    default:
                        amb.Value = x;
                        L(x + 1);
                        L(y);
                        /*[a35*/break;/*]a35*/
                }
                foreach (var i36 in new[] { 1, 2 })
                {
                    S();
                    /*[a37*/L(G());
                    L(G());/*]a37*/
                }
                continue;/*]a38*/
            }
            await Task.Yield();
            return;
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

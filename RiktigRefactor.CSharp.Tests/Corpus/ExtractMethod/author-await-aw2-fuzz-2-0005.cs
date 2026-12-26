// ATTACK a1 Extracted
// ATTACK a4 Extracted
// ATTACK a7 Extracted
// ATTACK a8 Extracted
// ATTACK a9 Extracted
// ATTACK a11 Extracted
// ATTACK a12 Extracted
// ATTACK a13 Extracted
// ATTACK a15 Extracted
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
            await Task.Yield();
            /*[a1*/return 5;/*]a1*/
        }
        catch (Exception)
        {
            x = await V(y);
            x = await V(x + 1);
            return x + y;
        }
        for (int i2 = 0; i2 < 3; i2++)
        {
            S();
            x = x;
            /*[a9*/if (x < y)
            {
                /*[a4*/y = y * 2;/*]a4*/
                return x + y;
            }
            else
            {
                await Task.Yield();
                y = x;
                /*[a8*/if (!In(0))
                {
                    y += await V(y);
                    L(G());
                    return x + y;
                }
                else
                {
                    int z6 = y * 2;
                    /*[a7*/Add(() => z6++);
                    return G();/*]a7*/
                }/*]a8*/
            }
            x = await V(G());/*]a9*/
        }
        x = await V(x);
        try
        {
            /*[a13*/switch (x % 2)
            {
                case 0:
                    try
                    {
                        L(3);
                        return x;
                    }
                    catch (Exception)
                    {
                        L(8);
                        L(G());
                        return x;
                    }
                    x = await V(y * 2);
                    /*[a11*/return G();/*]a11*/
                default:
                    await V(x).ConfigureAwait(false);
                    /*[a12*/break;/*]a12*/
            }/*]a13*/
        }
        catch (Exception)
        {
            await Task.Yield();
            x += await V(x);
        }
        for (int i14 = 0; i14 < 3; i14++)
        {
            S();
            await Task.Yield();
            y = y;
            x += await V(y * 2);
            /*[a15*/return 5;/*]a15*/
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

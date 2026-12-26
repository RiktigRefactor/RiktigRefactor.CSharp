// ATTACK a3 -
// ATTACK a5 -
// ATTACK a7 -
// ATTACK a8 -
// ATTACK a9 -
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
        int z1 = y;
        L(z1);
        y = y;
        if (x < y)
        {
            /*[a8*/try
            {
                /*[a3*/amb.Value = y;/*]a3*/
            }
            catch (Exception) when (L2(x))
            {
                switch (x % 2)
                {
                    case 0:
                        y = await V(x + 1);
                        L(y);
                        int z4 = x;
                        L(z4);
                        /*[a5*/return;/*]a5*/
                    default:
                        /*[a7*/int z6 = x;
                        L(z6);
                        L(y);
                        y = y;
                        return;/*]a7*/
                }
                return;
            }
            finally
            {
                L("m" + amb.Value);
                await Task.Yield();
                y = x;
            }
            return;/*]a8*/
        }
        else
        {
            /*[a9*/await Task.Yield();/*]a9*/
        }
        y = x + 1;
        y = y * 2;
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

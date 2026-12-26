// ATTACK a3 -
// ATTACK a6 -
// ATTACK a9 -
// ATTACK a11 -
// ATTACK a14 -
// ATTACK a15 -
// ATTACK a16 -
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
    static void L(object o) { S(); Console.Write(o + (SynchronizationContext.Current is Pump ? "c " : " ")); }
    static readonly AsyncLocal<int> amb = new AsyncLocal<int>();
    class Pump : SynchronizationContext
    {
        readonly System.Collections.Concurrent.BlockingCollection<Action> work = new();
        public override void Post(SendOrPostCallback d, object s) => work.Add(() => d(s));
        public static T Go<T>(Func<Task<T>> run) { Task<T> t = null; Go((Func<Task>)(() => t = run())); return t.GetAwaiter().GetResult(); }
        public static void Go(Func<Task> run)
        {
            var p = new Pump(); SetSynchronizationContext(p);
            try
            {
                var t = run(); t.ContinueWith(_ => p.work.CompleteAdding(), TaskScheduler.Default);
                foreach (var a in p.work.GetConsumingEnumerable()) { SetSynchronizationContext(p); a(); }
                SetSynchronizationContext(null); t.GetAwaiter().GetResult();
            }
            finally { SetSynchronizationContext(null); }
        }
    }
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
        if (In(2))
        {
            /*[a3*/while (true)
            {
                S();
                await V(x).ConfigureAwait(false);
                return;
            }
            return;/*]a3*/
        }
        else
        {
            /*[a6*/if (In(2) && y > 2)
            {
                amb.Value = x;
                return;
            }
            await foreach (var e5 in E(G()))
            {
                L(x);
            }
            x = 1;/*]a6*/
        }
        y += await V(y * 2);
        while (true)
        {
            S();
            switch (x % 2)
            {
                case 0:
                    /*[a15*/if (In(2) && y > 2)
                    {
                        L(y * 2);
                        /*[a9*/x = x + 1;
                        y = await V(7);
                        return;/*]a9*/
                    }
                    else
                    {
                        /*[a11*/x = await V(y);
                        int z10 = y;
                        L(z10);
                        return;/*]a11*/
                    }
                    if ((object)x is int p13)
                    {
                        L(x);
                        /*[a14*/return;/*]a14*/
                    }
                    break;/*]a15*/
                default:
                    /*[a16*/x = G();
                    return;/*]a16*/
            }
            if (x < y)
            {
                await using var ad18 = new AD(x);
            }
            else if (x < y)
            {
                int z20 = x + 1;
                L(z20);
            }
            else
            {
                if (In(2))
                {
                    L(y * 2);
                    using var d22 = new D(x);
                    throw new Exception("t" + x);
                }
                await Task.Yield();
                return;
            }
            return;
        }
        for (int i23 = 0; i23 < 3; i23++)
        {
            S();
            try
            {
                x = G();
                y = await V(x + 1);
                lab24:
                L(x);
                if (G() < 9) goto lab24;
                return;
            }
            finally
            {
                x += await V(y);
            }
        }
        L(y);
        L(x);
    }
    static void Main()
    {
        for (bits = 0; bits < 32; bits++)
        {
            g = 0; steps = 0; fs.Clear(); amb.Value = 0;
            try { Pump.Go(Run); foreach (var f in fs) f(); } catch (Exception e) { Console.Write(e.GetType().Name + e.Message); }
            Console.WriteLine();
        }
    }
}

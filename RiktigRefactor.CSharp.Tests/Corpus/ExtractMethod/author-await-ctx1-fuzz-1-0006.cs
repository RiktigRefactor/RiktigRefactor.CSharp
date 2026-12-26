// ATTACK a2 Extracted
// ATTACK a4 Extracted
// ATTACK a6 Extracted
// ATTACK a9 Extracted
// ATTACK a15 Extracted
// ATTACK a17 Extracted
// ATTACK a21 Extracted
// ATTACK a22 Extracted
// ATTACK a25 Extracted
// ATTACK a26 Extracted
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
        if (!In(3))
        {
            x = y;
            L(x);
            /*[a2*/await V(x).ConfigureAwait(false);/*]a2*/
        }
        else
        {
            /*[a6*/if (x % 2 == 0)
            {
                /*[a4*/x = 7;/*]a4*/
            }
            using var d5 = new D(x);/*]a6*/
            y = G();
            throw new Exception("t" + x);
        }
        using var d7 = new D(x);
        try
        {
            await Task.Yield();
            using var d8 = new D(x);
            /*[a9*/x = x;/*]a9*/
        }
        catch (Exception) when (L2(x))
        {
            int z10 = y * 2;
            L(z10);
            if (In(1))
            {
                if (x > 2)
                {
                    L(4);
                    L(y);
                    x = G();
                }
                await V(x).ConfigureAwait(false);
            }
            else
            {
                L("m" + amb.Value);
                await foreach (var e13 in E(7))
                {
                    L(x);
                }
                if (x % 2 == 0)
                {
                    x += await V(x);
                    L(x + 1);
                    L(y);
                    return;
                }
                /*[a15*/return;/*]a15*/
            }
            if (!In(0))
            {
                /*[a17*/x = await V(y * 2);/*]a17*/
            }
        }
        while (true)
        {
            S();
            y = y * 2;
            /*[a26*/if (x % 2 == 0)
            {
                L("m" + amb.Value);
                await Task.Yield();
                if ((object)x is int p20)
                {
                    L(G());
                    amb.Value = y;
                    /*[a21*/x = await V(5);
                    return;/*]a21*/
                }
                else
                {
                    x += await V(y * 2);
                    /*[a22*/return;/*]a22*/
                }
                return;
            }
            else
            {
                using var d23 = new D(x);
                /*[a25*/x = x + 1;
                await using var ad24 = new AD(x);
                return;/*]a25*/
            }
            await V(x).ConfigureAwait(false);/*]a26*/
        }
        amb.Value = x;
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

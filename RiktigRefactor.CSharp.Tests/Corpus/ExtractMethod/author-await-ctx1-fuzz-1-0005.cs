// ATTACK a2 Extracted
// ATTACK a4 Extracted
// ATTACK a8 Extracted
// ATTACK a10 Extracted
// ATTACK a12 Extracted
// ATTACK a14 Extracted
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
        y = x;
        if (x < y)
        {
            x = await V(6);
            /*[a2*/return;/*]a2*/
        }
        else
        {
            /*[a4*/y = y;
            await foreach (var e3 in E(3))
            {
                L(x);
            }
            return;/*]a4*/
        }
        x = await V(y);
        if (In(2))
        {
            /*[a8*/await using var ad6 = new AD(x);
            int z7 = 5;
            Add(() => z7++);/*]a8*/
        }
        else if (In(1))
        {
            await Task.Yield();
            /*[a10*/return;/*]a10*/
        }
        else
        {
            using var d11 = new D(x);
            /*[a12*/await Task.Yield();/*]a12*/
            throw new Exception("t" + x);
        }
        /*[a14*/int z13 = y * 2;
        Add(() => z13++);
        L(x);/*]a14*/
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

// ATTACK a6 -
// ATTACK a7 -
// ATTACK a9 -
// ATTACK a10 -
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
    static async System.Threading.Tasks.Task<int> Run()
    {
        await System.Threading.Tasks.Task.Yield();
        int x = 0;
        int y = 3;
        int z1 = 3;
        L(z1);
        /*[a10*/await V(x).ConfigureAwait(true);
        x = G();/*]a10*/
        if (x < y)
        {
            x = y;
            /*[a6*/int z3 = 2;
            Add(() => z3++);
            if (!In(1))
            {
                x += await V(x + 1);
                L("m" + amb.Value);
                if (In(2) && y > 2)
                {
                    L("m" + amb.Value);
                    x = y * 2;
                    L(y * 2);
                }
                return G();
            }
            return x;/*]a6*/
        }
        else
        {
            /*[a7*/x += await V(y * 2);
            return G();/*]a7*/
        }
        switch (x % 2)
        {
            case 0:
                /*[a9*/L(1);
                return 5;/*]a9*/
            default:
                await Task.Yield();
                y = y;
                x += await V(y * 2);
                return 5;
        }
        return x * 10 + y;
    }
    static void Main()
    {
        for (bits = 0; bits < 32; bits++)
        {
            g = 0; steps = 0; fs.Clear(); amb.Value = 0;
            try { L(Pump.Go(Run)); foreach (var f in fs) f(); } catch (Exception e) { Console.Write(e.GetType().Name + e.Message); }
            Console.WriteLine();
        }
    }
}

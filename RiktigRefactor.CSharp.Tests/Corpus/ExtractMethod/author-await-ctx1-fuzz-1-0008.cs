// ATTACK a5 Extracted
// ATTACK a7 Extracted
// ATTACK a10 Extracted
// ATTACK a12 Extracted
// ATTACK a17 Extracted
// ATTACK a19 Extracted
// ATTACK a21 Extracted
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
        await foreach (var e1 in E(y * 2))
        {
            L(x);
        }
        if (In(0))
        {
            if (In(3) && y > 2)
            {
                await V(x).ConfigureAwait(false);
                return 5;
            }
            else
            {
                if (In(2))
                {
                    /*[a5*/L(y);/*]a5*/
                }
                if (In(3))
                {
                    L(y * 2);
                    y += await V(y);
                }
                else
                {
                    /*[a7*/y = y;/*]a7*/
                }
            }
            foreach (var i8 in new[] { 1, 2 })
            {
                S();
                using (new D(y))
                {
                    /*[a10*/L(G());
                    L(y);/*]a10*/
                }
                /*[a12*/int z11 = x;
                Add(() => z11++);
                return x + y;/*]a12*/
            }
            using var d13 = new D(x);
        }
        int z14 = y * 2;
        Add(() => z14++);
        if (In(0))
        {
            foreach (var i16 in new[] { 1, 2 })
            {
                S();
                /*[a17*/x = 2;
                return x;/*]a17*/
            }
            x += await V(x);
            if (x < y)
            {
                /*[a19*/x = await V(G());
                await Task.Yield();
                await V(x).ConfigureAwait(false);
                return G();/*]a19*/
            }
            else
            {
                y = await V(x + 1);
                x = await V(G());
                return x;
            }
            return G();
        }
        try
        {
            /*[a21*/int z20 = G();
            L(z20);/*]a21*/
        }
        finally
        {
            y += await V(8);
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

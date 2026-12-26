// ATTACK a7 Extracted
// ATTACK a8 Extracted
// ATTACK a12 Extracted
// ATTACK a16 Extracted
// ATTACK a19 Extracted
// ATTACK a20 Extracted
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
        await using var ad1 = new AD(x);
        L("m" + amb.Value);
        await Task.Yield();
        if ((object)x is int p2)
        {
            if ((object)x is int p3)
            {
                lab4:
                L(x);
                if (G() < 9) goto lab4;
                return;
            }
            using (var u6 = new D(y))
            {
                /*[a7*/x = await V(x);
                y = await V(x);
                await Task.Yield();/*]a7*/
            }
            return;
        }
        else
        {
            /*[a20*/try
            {
                /*[a8*/x = await V(x + 1);/*]a8*/
            }
            catch (Exception)
            {
                /*[a12*/if (In(2))
                {
                    await using var ad10 = new AD(x);
                    L(8);
                    return;
                }
                while (true)
                {
                    S();
                    await V(x).ConfigureAwait(false);
                    await Task.Yield();
                    L(x + 1);
                }/*]a12*/
                y = y * 2;
            }
            L(x);
            if (x < y)
            {
                int z14 = 3;
                Add(() => z14++);
                /*[a16*/await using var ad15 = new AD(x);
                y = x;/*]a16*/
            }
            else
            {
                int z17 = y * 2;
                L(z17);
                int z18 = y;
                L(z18);
                try
                {
                    await V(x).ConfigureAwait(true);
                    L(x + 1);
                    return;
                }
                catch (Exception) when (L2(x))
                {
                    L(y);
                    L(7);
                    L(y);
                    /*[a19*/throw new Exception("t" + x);/*]a19*/
                }
                return;
            }
            throw new Exception("t" + x);/*]a20*/
        }
        x = x + 1;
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

// ATTACK a3 Extracted
// ATTACK a6 Extracted
// ATTACK a8 Extracted
// ATTACK a9 Extracted
// ATTACK a11 Extracted
// ATTACK a15 Extracted
// ATTACK a18 Extracted
// ATTACK a19 Extracted
// ATTACK a22 Extracted
// ATTACK a25 Extracted
// ATTACK a26 Extracted
// ATTACK a29 Extracted
// ATTACK a30 Extracted
// ATTACK a31 Extracted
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
        x = await V(0);
        for (int i1 = 0; i1 < 3; i1++)
        {
            S();
            amb.Value = x;
            if ((object)x is int p2)
            {
                x = x + 1;
            }
            await Task.Yield();
            /*[a3*/return;/*]a3*/
        }
        if (In(0))
        {
            try
            {
                checked
                {
                    y = x + 1;
                    /*[a6*/L(x);
                    return;/*]a6*/
                }
                throw new Exception("t" + x);
            }
            catch (Exception) when (L2(x))
            {
                while (true)
                {
                    S();
                    L(3);
                    L(y * 2);
                    /*[a8*/return;/*]a8*/
                }
                /*[a11*/try
                {
                    /*[a9*/y = x + 1;
                    return;/*]a9*/
                }
                finally
                {
                    L(5);
                    int z10 = y * 2;
                    L(z10);
                    amb.Value = y;
                }/*]a11*/
            }
            return;
        }
        switch (x % 2)
        {
            case 0:
                using (new D(y))
                {
                    if ((object)x is int p13)
                    {
                        await V(x).ConfigureAwait(false);
                        x = await V(y);
                        L(x);
                        return;
                    }
                    else if (x > 2)
                    {
                        L(x);
                        L(G());
                        y = await V(x + 1);
                    }
                    else
                    {
                        L(x + 1);
                        /*[a15*/return;/*]a15*/
                    }
                    if (true)
                    {
                        /*[a18*/await foreach (var e17 in E(y * 2))
                        {
                            L(x);
                        }/*]a18*/
                    }
                    return;
                }
                /*[a19*/return;/*]a19*/
            default:
                checked
                {
                    /*[a26*/if (In(1) && y > 2)
                    {
                        await Task.Yield();
                        /*[a22*/throw new Exception("t" + x);/*]a22*/
                    }
                    x = await V(6);
                    if (x > 2)
                    {
                        using var d24 = new D(x);
                        x += await V(y);
                        return;
                    }
                    else
                    {
                        /*[a25*/L(y);
                        L(G());
                        return;/*]a25*/
                    }
                    return;/*]a26*/
                }
                x = G();
                for (int i27 = 0; i27 < 3; i27++)
                {
                    S();
                    if ((object)x is int p28)
                    {
                        L(1);
                    }
                    else
                    {
                        /*[a29*/L(x + 1);/*]a29*/
                    }
                    /*[a30*/break;/*]a30*/
                }
                /*[a31*/return;/*]a31*/
        }
        y += await V(y);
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

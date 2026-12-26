// ATTACK a3 -
// ATTACK a7 -
// ATTACK a10 -
// ATTACK a11 -
// ATTACK a13 -
// ATTACK a15 -
// ATTACK a20 -
// ATTACK a22 -
// ATTACK a24 -
// ATTACK a27 -
// ATTACK a29 -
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
        x = 4;
        if ((object)x is int p1)
        {
            /*[a7*/try
            {
                if (x < y)
                {
                    L(y);
                    /*[a3*/await Task.Yield();/*]a3*/
                }
                if (x < y)
                {
                    y = y;
                    L(y * 2);
                    return x + y;
                }
                else
                {
                    L(G());
                    L(x + 1);
                    int z5 = y * 2;
                    L(z5);
                }
                return 5;
            }
            catch (Exception)
            {
                x = await V(y * 2);
            }
            finally
            {
                if (!In(0))
                {
                    L(x + 1);
                }
                x = x;
            }
            x += await V(y);
            x += await V(y);
            throw new Exception("t" + x);/*]a7*/
        }
        else
        {
            foreach (var i8 in new[] { 1, 2 })
            {
                S();
                /*[a11*/x = x;
                x = y * 2;
                foreach (var i9 in new[] { 1, 2 })
                {
                    S();
                    /*[a10*/L(y);
                    L(G());
                    return x;/*]a10*/
                }/*]a11*/
            }
            lab12:
            L(x);
            if (G() < 9) goto lab12;
            await Task.Yield();
            /*[a13*/return x + y;/*]a13*/
        }
        /*[a29*/if (true)
        {
            /*[a15*/await V(x).ConfigureAwait(false);
            return G();/*]a15*/
        }
        else if (In(3) && y > 2)
        {
            /*[a22*/if (x % 2 == 0)
            {
                await Task.Yield();
                return G();
            }
            else if (x < y)
            {
                int z19 = x;
                /*[a20*/L(z19);
                x = x;/*]a20*/
            }
            else
            {
                await Task.Yield();
                await using var ad21 = new AD(x);
                y = y;
            }/*]a22*/
        }
        else
        {
            try
            {
                y = G();
                L("m" + amb.Value);
                y = x + 1;
            }
            finally
            {
                using (var u23 = new D(y))
                {
                    /*[a24*/await Task.Yield();
                    throw new Exception("t" + x);/*]a24*/
                }
                y = x;
            }
            checked
            {
                /*[a27*/using var d26 = new D(x);
                y = await V(y * 2);
                return 5;/*]a27*/
            }
            L(y);
            return G();
        }
        int z28 = x + 1;
        L(z28);
        x = y * 2;
        return x * 10 + y;/*]a29*/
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

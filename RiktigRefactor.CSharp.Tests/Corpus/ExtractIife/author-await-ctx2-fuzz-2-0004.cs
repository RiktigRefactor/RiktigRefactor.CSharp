// ATTACK a4 -
// ATTACK a5 -
// ATTACK a10 -
// ATTACK a11 -
// ATTACK a13 -
// ATTACK a14 -
// ATTACK a18 -
// ATTACK a23 -
// ATTACK a25 -
// ATTACK a28 -
// ATTACK a30 -
// ATTACK a32 -
// ATTACK a36 -
// ATTACK a40 -
// ATTACK a42 -
// ATTACK a43 -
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
        if (In(1) && y > 2)
        {
            await V(x).ConfigureAwait(false);
            /*[a14*/using (new D(y))
            {
                if ((object)x is int p3)
                {
                    L(G());
                    /*[a4*/L(G());
                    SetAmb(x);/*]a4*/
                }
                else
                {
                    /*[a5*/y += await V(x + 1);/*]a5*/
                }
                /*[a11*/if (x < y)
                {
                    int z7 = y;
                    Add(() => z7++);
                    return;
                }
                else if (true)
                {
                    await V(x).ConfigureAwait(true);
                }
                else
                {
                    /*[a10*/using var d9 = new D(x);/*]a10*/
                }/*]a11*/
            }
            if (x % 2 == 0)
            {
                L("m" + amb.Value);
                /*[a13*/return;/*]a13*/
            }
            return;/*]a14*/
        }
        else if (In(3))
        {
            using var d16 = new D(x);
            x = await V(x + 1);
        }
        else
        {
            /*[a18*/int z17 = y * 2;
            Add(() => z17++);
            await Task.Yield();
            x = await V(y);
            return;/*]a18*/
        }
        if (In(0) && y > 2)
        {
            x = y * 2;
            /*[a25*/if ((object)x is int p20)
            {
                /*[a23*/int z21 = 5;
                Add(() => z21++);
                await Task.Yield();
                int z22 = x;
                L(z22);/*]a23*/
            }
            await foreach (var e24 in E(y * 2))
            {
                L(x);
            }
            return;/*]a25*/
        }
        else if (x < y)
        {
            /*[a32*/switch (x % 2)
            {
                case 0:
                    /*[a28*/L(1);
                    break;/*]a28*/
                default:
                    await Task.Yield();
                    await V(x).ConfigureAwait(false);
                    if (x > 2)
                    {
                        /*[a30*/x = y * 2;/*]a30*/
                        L(y);
                        return;
                    }
                    else
                    {
                        using var d31 = new D(x);
                        L(x + 1);
                        L(G());
                    }
                    return;
            }
            throw new Exception("t" + x);/*]a32*/
        }
        else
        {
            int z33 = 7;
            L(z33);
            /*[a36*/if (In(1) && y > 2)
            {
                switch (x % 2)
                {
                    case 0:
                        x = x;
                        L(x + 1);
                        break;
                    default:
                        L(y * 2);
                        await foreach (var e35 in E(x + 1))
                        {
                            L(x);
                        }
                        return;
                }
                y += await V(G());
                return;
            }
            await Task.Yield();
            return;/*]a36*/
        }
        /*[a43*/int z37 = x;
        L(z37);
        if (In(1))
        {
            x = 0;
            using var d39 = new D(x);
        }
        else
        {
            /*[a40*/L(x);/*]a40*/
        }
        foreach (var i41 in new[] { 1, 2 })
        {
            S();
            /*[a42*/amb.Value = x;
            return;/*]a42*/
        }
        L(x);/*]a43*/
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

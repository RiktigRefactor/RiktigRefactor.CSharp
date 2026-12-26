// ATTACK a2 Extracted
// ATTACK a3 Extracted
// ATTACK a5 Extracted
// ATTACK a8 Extracted
// ATTACK a9 Extracted
// ATTACK a11 Extracted
// ATTACK a12 Extracted
// ATTACK a16 Extracted
// ATTACK a18 Extracted
// ATTACK a19 Extracted
// ATTACK a20 Extracted
// ATTACK a21 Extracted
// ATTACK a22 Extracted
// ATTACK a24 Extracted
// ATTACK a26 Extracted
// ATTACK a27 Extracted
// ATTACK a28 Extracted
// ATTACK a33 Extracted
// ATTACK a34 Extracted
// ATTACK a36 Extracted
// ATTACK a37 Extracted
// ATTACK a39 Extracted
// ATTACK a40 Extracted
// ATTACK a42 Extracted
// ATTACK a46 Extracted
// ATTACK a48 Extracted
// ATTACK a50 Extracted
// ATTACK a52 Extracted
// ATTACK a55 Extracted
// ATTACK a56 Extracted
// ATTACK a57 Extracted
// ATTACK a58 Extracted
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
        /*[a58*/if (In(2))
        {
            /*[a2*/await V(x).ConfigureAwait(false);
            y = y * 2;
            return;/*]a2*/
        }
        else
        {
            /*[a3*/L(y);
            return;/*]a3*/
        }
        if (x % 2 == 0)
        {
            x = x;
            /*[a5*/x = await V(x + 1);
            return;/*]a5*/
        }
        else
        {
            await Task.Yield();
            if (x % 2 == 0)
            {
                try
                {
                    await using var ad7 = new AD(x);
                    /*[a8*/L(y * 2);
                    return;/*]a8*/
                }
                catch (Exception)
                {
                    /*[a9*/L(3);/*]a9*/
                }
                return;
            }
            else
            {
                if ((object)x is int p10)
                {
                    L(2);
                    await Task.Yield();
                }
                x = G();
                /*[a11*/return;/*]a11*/
            }
            /*[a12*/return;/*]a12*/
        }
        await V(x).ConfigureAwait(false);
        if ((object)x is int p13)
        {
            if ((object)x is int p14)
            {
                if (x % 2 == 0)
                {
                    /*[a16*/L("m" + amb.Value);
                    y = y * 2;/*]a16*/
                }
                if (x % 2 == 0)
                {
                    /*[a18*/x = await V(8);/*]a18*/
                }
                /*[a19*/return;/*]a19*/
            }
            else
            {
                L("m" + amb.Value);
                x = x + 1;
                /*[a22*/try
                {
                    /*[a20*/await V(x).ConfigureAwait(false);/*]a20*/
                }
                catch (Exception)
                {
                    L(y);
                    /*[a21*/SetAmb(x);
                    L(y * 2);/*]a21*/
                }
                finally
                {
                    await Task.Yield();
                    L(x);
                    y = y * 2;
                }/*]a22*/
                return;
            }
            /*[a27*/L(x);
            try
            {
                y += await V(x + 1);
                y = G();
                if (x > 2)
                {
                    L(x);
                    /*[a24*/return;/*]a24*/
                }
                return;
            }
            catch (Exception)
            {
                if (In(1) && y > 2)
                {
                    await Task.Yield();
                    await Task.Yield();
                    y = 3;
                    /*[a26*/return;/*]a26*/
                }
                else
                {
                    L(y);
                    y = G();
                }
                await Task.Yield();
                return;
            }
            return;/*]a27*/
        }
        else
        {
            switch (x % 2)
            {
                case 0:
                    /*[a28*/x = await V(x + 1);
                    y += await V(x);
                    break;/*]a28*/
                default:
                    if (x % 2 == 0)
                    {
                        L(y);
                        return;
                    }
                    else if ((object)x is int p30)
                    {
                        await foreach (var e31 in E(0))
                        {
                            L(x);
                        }
                        await using var ad32 = new AD(x);
                        L(x + 1);
                        /*[a33*/return;/*]a33*/
                    }
                    else
                    {
                        /*[a34*/L(x + 1);
                        L(y);
                        return;/*]a34*/
                    }
                    /*[a40*/if (In(3))
                    {
                        y = y;
                        L(x + 1);
                        /*[a36*/L(y * 2);
                        return;/*]a36*/
                    }
                    else
                    {
                        x = y;
                        await V(x).ConfigureAwait(false);
                        y = x + 1;
                        /*[a37*/return;/*]a37*/
                    }
                    if ((object)x is int p38)
                    {
                        /*[a39*/y = x;
                        return;/*]a39*/
                    }
                    break;/*]a40*/
            }
            await Task.Yield();
            /*[a42*/int z41 = 0;
            Add(() => z41++);/*]a42*/
            return;
        }
        foreach (var i43 in new[] { 1, 2 })
        {
            S();
            /*[a57*/if (In(3) && y > 2)
            {
                if (In(3) && y > 2)
                {
                    /*[a46*/x += await V(1);/*]a46*/
                    L(y);
                    return;
                }
                else
                {
                    using var d47 = new D(x);
                    /*[a48*/x += await V(x);
                    L(G());/*]a48*/
                }
                if (x % 2 == 0)
                {
                    x = await V(y * 2);
                    /*[a50*/L(y);
                    y += await V(y * 2);
                    return;/*]a50*/
                }
                throw new Exception("t" + x);
            }
            else
            {
                if (true)
                {
                    L(6);
                    /*[a52*/L(y);
                    L("m" + amb.Value);/*]a52*/
                }
                else
                {
                    /*[a55*/await foreach (var e53 in E(x + 1))
                    {
                        L(x);
                    }
                    int z54 = y;
                    Add(() => z54++);
                    L(x + 1);/*]a55*/
                }
                /*[a56*/try
                {
                    await Task.Yield();
                    L(x);
                    y = y * 2;
                }
                finally
                {
                    L(x + 1);
                }
                return;/*]a56*/
            }
            y += await V(x);/*]a57*/
        }/*]a58*/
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

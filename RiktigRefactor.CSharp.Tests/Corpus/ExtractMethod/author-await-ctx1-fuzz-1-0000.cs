// ATTACK a4 Extracted
// ATTACK a9 Extracted
// ATTACK a13 Extracted
// ATTACK a15 Extracted
// ATTACK a18 Extracted
// ATTACK a21 Extracted
// ATTACK a22 Extracted
// ATTACK a24 Extracted
// ATTACK a26 Extracted
// ATTACK a28 Extracted
// ATTACK a31 Extracted
// ATTACK a33 Extracted
// ATTACK a34 Extracted
// ATTACK a36 Extracted
// ATTACK a37 Extracted
// ATTACK a39 Extracted
// ATTACK a45 Extracted
// ATTACK a48 Extracted
// ATTACK a49 Extracted
// ATTACK a51 Extracted
// ATTACK a53 Extracted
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
        if (x % 2 == 0)
        {
            if (x > 2)
            {
                await Task.Yield();
                L("m" + amb.Value);
                x += await V(x + 1);
                return x;
            }
            await foreach (var e3 in E(7))
            {
                L(x);
            }
        }
        else
        {
            /*[a4*/y = G();/*]a4*/
        }
        y += await V(x + 1);
        L(y);
        if ((object)x is int p5)
        {
            if (x % 2 == 0)
            {
                try
                {
                    x = y * 2;
                    L(y * 2);
                    int z7 = x + 1;
                    Add(() => z7++);
                    return x;
                }
                finally
                {
                    amb.Value = x;
                    SetAmb(x);
                    L(x + 1);
                }
                int z8 = x + 1;
                L(z8);
                try
                {
                    L(x);
                    return x;
                }
                catch (Exception)
                {
                    y = x;
                    /*[a9*/L("m" + amb.Value);
                    return x + y;/*]a9*/
                }
                finally
                {
                    y = 3;
                }
                return x;
            }
            return G();
        }
        else if (!In(1))
        {
            if ((object)x is int p11)
            {
                /*[a18*/if (In(0) && y > 2)
                {
                    /*[a13*/x = await V(x);
                    L("m" + amb.Value);
                    L(y);/*]a13*/
                }
                else
                {
                    x = await V(y * 2);
                    await foreach (var e14 in E(y * 2))
                    {
                        L(x);
                    }
                    /*[a15*/SetAmb(y);/*]a15*/
                    return x;
                }
                await foreach (var e16 in E(y * 2))
                {
                    L(x);
                }
                int z17 = x + 1;
                Add(() => z17++);/*]a18*/
            }
            else if (x < y)
            {
                y = await V(x);
                int z20 = y;
                /*[a21*/Add(() => z20++);/*]a21*/
            }
            else
            {
                /*[a22*/y += await V(y * 2);/*]a22*/
            }
            /*[a24*/int z23 = x;
            Add(() => z23++);
            x = y;
            return 5;/*]a24*/
        }
        else
        {
            /*[a34*/if ((object)x is int p25)
            {
                y += await V(x + 1);
                /*[a26*/return x + y;/*]a26*/
            }
            else if (x < y)
            {
                y = await V(x);
                /*[a28*/return x + y;/*]a28*/
            }
            else
            {
                await Task.Yield();
                if (In(0))
                {
                    /*[a31*/x = x;
                    await using var ad30 = new AD(x);/*]a31*/
                }
                int z32 = y;
                Add(() => z32++);
                /*[a33*/return G();/*]a33*/
            }
            return G();/*]a34*/
        }
        /*[a53*/try
        {
            try
            {
                /*[a36*/int z35 = G();
                Add(() => z35++);/*]a36*/
            }
            catch (Exception)
            {
                try
                {
                    y = x;
                    /*[a37*/L(y);
                    return x + y;/*]a37*/
                }
                catch (Exception)
                {
                    L(G());
                    await Task.Yield();
                    return 5;
                }
                /*[a39*/int z38 = G();
                L(z38);
                return x;/*]a39*/
            }
            finally
            {
                int z40 = G();
                Add(() => z40++);
                y = await V(2);
                if (x % 2 == 0)
                {
                    var d42 = new D(x);
                    L(x);
                }
            }
            L(x);
            switch (x % 2)
            {
                case 0:
                    amb.Value = x;
                    switch (x % 2)
                    {
                        case 0:
                            L(y);
                            break;
                        default:
                            /*[a45*/L(y);
                            return 5;/*]a45*/
                    }
                    if (!In(1))
                    {
                        /*[a48*/int z47 = y;/*]a48*/
                        L(z47);
                        L(y * 2);
                        return 5;
                    }
                    else
                    {
                        L(x);
                        L(x + 1);
                        L(8);
                        /*[a49*/return x;/*]a49*/
                    }
                    return x + y;
                default:
                    SetAmb(y);
                    /*[a51*/x += await V(x + 1);
                    using (var u50 = new D(y))
                    {
                        L(y * 2);
                        y = 6;
                    }
                    return x;/*]a51*/
            }
        }
        finally
        {
            amb.Value = y;
            for (int i52 = 0; i52 < 3; i52++)
            {
                S();
                y = 8;
                y = x + 1;
                y = await V(x);
            }
        }
        return x * 10 + y;/*]a53*/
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

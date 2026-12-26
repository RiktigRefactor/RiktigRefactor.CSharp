// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
// ATTACK i Extracted
// ATTACK j Extracted
// ATTACK k Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
struct Hop : INotifyCompletion
{
    public Hop GetAwaiter() => this;
    public bool IsCompleted => false;
    public void OnCompleted(Action a) => new Thread(() => a()) { Name = "hop" }.Start();
    public void GetResult() { }
}
struct S
{
    public int N;
    public async Task<int> Inc()
    {
        /*[a*/await Task.Yield();
        N++;/*]a*/
        return N;
    }
}
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static string Where() => Thread.CurrentThread.Name == "hop" ? "hop" : "elsewhere";
    static async Task<int> Get(int v) { await Task.Yield(); return v; }
    static async Task A()
    {
        /*[b*/await new Hop();
        L("b in " + Where());/*]b*/
        L("b after " + Where());
    }
    static async Task B()
    {
        var cfg = Get(1).ConfigureAwait(false);
        /*[c*/var v = await cfg;
        L(v);/*]c*/
        /*[d*/await Get(2).ConfigureAwait(false);
        await Get(3);/*]d*/
        /*[e*/await Task.Yield();
        await Get(4).ConfigureAwait(false);/*]e*/
        /*[f*/await Get(5).ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
        L("f");/*]f*/
        bool keep = false;
        /*[g*/await Get(6).ConfigureAwait(keep);
        L("g");/*]g*/
        dynamic d = Get(7);
        /*[h*/var dv = await d;
        L(dv);/*]h*/
    }
    [AsyncMethodBuilder(typeof(PoolingAsyncValueTaskMethodBuilder<>))]
    static async ValueTask<int> C()
    {
        /*[i*/var v = await Get(8);
        L(v);/*]i*/
        return v;
    }
    static async Task D(int[] data)
    {
        ref int first = ref data[0];
        first++;
        /*[j*/await Task.Yield();
        data[0] += 10;/*]j*/
        Span<int> span = data;
        span[0]++;
        var lockObj = new object();
        lock (lockObj)
        {
            L(data[0]);
        }
        /*[k*/var t = Get(data[0]);
        var r = await t + await t;/*]k*/
        L(r);
    }
    static void Main()
    {
        var s = new S(); L(s.Inc().Result); L(s.N);
        A().GetAwaiter().GetResult(); B().GetAwaiter().GetResult(); L(C().AsTask().Result); D(new[] { 1 }).GetAwaiter().GetResult();
    }
}

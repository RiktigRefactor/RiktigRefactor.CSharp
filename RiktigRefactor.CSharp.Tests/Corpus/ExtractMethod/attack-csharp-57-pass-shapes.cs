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
// ATTACK l Extracted
// ATTACK m Extracted
// ATTACK n Extracted
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static int n;
    static async Task<int> Get(int v) { await Task.Yield(); return v; }
    static async ValueTask<int> GetV(int v) { await Task.Yield(); return v; }
    static async Task<int> A(bool c)
    {
        if (c)
        {
            /*[a*/var v = await Get(1);
            return v + 1;/*]a*/
        }
        return 0;
    }
    static async ValueTask<string?> B(bool c)
    {
        /*[b*/var v = await GetV(2);
        string? s = c ? null : "v" + v;/*]b*/
        return s;
    }
    static async void C(TaskCompletionSource<int> done)
    {
        try
        {
            /*[c*/await Task.Yield();
            n++;
            if (n > 0) throw new InvalidOperationException("void");/*]c*/
        }
        catch (InvalidOperationException e) { L(e.Message); done.SetResult(1); }
    }
    static async IAsyncEnumerable<int> D([EnumeratorCancellation] CancellationToken token = default)
    {
        yield return 1;
        /*[d*/var v = await Get(5);
        token.ThrowIfCancellationRequested();/*]d*/
        yield return v;
        /*[e*/await Task.Yield();
        yield return 3;/*]e*/
    }
    static async Task E()
    {
        Func<int, Task<int>> f = async x =>
        {
            /*[f*/var y = await Get(x);
            return y * 2;/*]f*/
        };
        L(await f(4));
        var t = /*[g*/Get(await Get(6))/*]g*/;
        L(await t);
        var vt = GetV(7);
        /*[h*/var first = await vt;/*]h*/
        L(first);
    }
    static async Task F(CancellationToken token)
    {
        try
        {
            /*[i*/await Task.Yield();
            token.ThrowIfCancellationRequested();/*]i*/
        }
        finally { L("f finally"); }
    }
    static async Task G()
    {
        try
        {
            /*[j*/L("sync part");
            if (n > 0) throw new ArgumentException("sync throw");
            await Task.Yield();/*]j*/
        }
        catch (ArgumentException e) { L("caught " + e.Message); }
        try
        {
            /*[k*/try { await Task.Yield(); throw new Exception("inner"); }
            finally { L("inner finally"); }/*]k*/
        }
        catch (Exception e) when (Log("filter " + e.Message)) { L("handler"); }
    }
    static bool Log(string m) { L(m); return true; }
    static async Task H()
    {
        await foreach (var x in D())
        {
            /*[l*/await Task.Yield();
            L("item " + x);/*]l*/
        }
        /*[m*/await foreach (var x in D().ConfigureAwait(false))
        {
            L("cfg " + x);
        }/*]m*/
        /*[n*/await using (var r = new R())
        {
            await Task.Yield();
            L("using");
        }/*]n*/
        L("h end");
    }
    class R : IAsyncDisposable { public async ValueTask DisposeAsync() { await Task.Yield(); L("disposed"); } }
    static async Task Go()
    {
        L(await A(true)); L(await A(false)); L(await B(true)); L(await B(false));
        var done = new TaskCompletionSource<int>(); C(done); await done.Task;
        await foreach (var x in D()) L(x);
        await E();
        var cts = new CancellationTokenSource(); cts.Cancel();
        var ft = F(cts.Token);
        try { await ft; } catch (OperationCanceledException e) { L(e.GetType().Name + " " + ft.Status + " " + (e.CancellationToken == cts.Token)); }
        await G(); await H();
    }
    static void Main() => Go().GetAwaiter().GetResult();
}

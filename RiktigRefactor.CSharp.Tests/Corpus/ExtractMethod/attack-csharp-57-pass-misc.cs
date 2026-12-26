// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
// ATTACK i Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static TaskCompletionSource<int> tcs = new();
    static List<string> order = new();
    static async Task Waiter(string name)
    {
        /*[a*/await tcs.Task;
        order.Add(name + " in");/*]a*/
        order.Add(name + " after");
    }
    static Task<int> Hundred(int v) => Task.FromResult(v * 100);
    static async Task<int> Get(int v) { await Task.Yield(); return v; }
    static async Task B()
    {
        /*[b*/var v = await Get(1);
        L(v);/*]b*/
        L(await Hundred(2));
    }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    static async Task<T?> C<T>(Func<Task<T>> make, bool c) where T : class
    {
        /*[c*/var made = await make();
        T? result = c ? made : null;/*]c*/
        return result;
    }
    static async Task D(bool c)
    {
        var r = c ? /*[d*/await Get(3)/*]d*/ : 0;
        L(r);
        var s = (/*[e*/await Get(4)/*]e*/).ToString() + $"{/*[f*/await Get(5)/*]f*/:D2}";
        L(s);
        var arr = new[] { 1, 2, 3 };
        var x = arr[/*[g*/await Get(1)/*]g*/] + (c && /*[h*/await Get(1)/*]h*/ > 0 ? 1 : 0);
        L(x);
        int i = 0;
        var y = Add(i++, /*[i*/await Get(i)/*]i*/, i++);
        L(y);
    }
    static int Add(int a, int b, int c) => a * 100 + b * 10 + c;
    static async Task Go()
    {
        var w1 = Waiter("one");
        tcs.SetResult(1);
        await w1;
        L(string.Join(", ", order));
        await B(); L(await C(() => Task.FromResult("made"), true)); L(await C(() => Task.FromResult("made"), false)); await D(true); await D(false);
    }
    static void Main() => Go().GetAwaiter().GetResult();
}

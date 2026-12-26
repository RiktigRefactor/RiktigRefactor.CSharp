// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
using System;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static async System.Threading.Tasks.Task<int> Get(int v) { await System.Threading.Tasks.Task.Yield(); return v; }
    static async System.Threading.Tasks.Task A()
    {
        /*[a*/var v = await Get(1);
        L(v);/*]a*/
        var w = /*[b*/await Get(2)/*]b*/ + 1;
        L(w);
    }
    static async void B(System.Threading.ManualResetEventSlim done)
    {
        /*[c*/await System.Threading.Tasks.Task.Yield();
        L("void");/*]c*/
        done.Set();
    }
    static void Main()
    {
        A().GetAwaiter().GetResult();
        var d = new System.Threading.ManualResetEventSlim(); B(d); d.Wait();
    }
}

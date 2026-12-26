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
    static AsyncLocal<int> depth = new();
    static AsyncLocal<string?> tenant = new();
    class Seq : IEnumerable<int>
    {
        public IEnumerator<int> GetEnumerator() { tenant.Value = "seq"; return new List<int> { 1 }.GetEnumerator(); }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
    class Bag : IEnumerable<int> { public void Add(int v) => depth.Value = v; public IEnumerator<int> GetEnumerator() => new List<int>().GetEnumerator(); IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
    class Noisy { public override string ToString() { tenant.Value = "noisy"; return "n"; } public int this[int i] { set => depth.Value = value + i; } public void Deconstruct(out int a, out int b) { depth.Value = 42; a = 1; b = 2; } public int Peek { get { depth.Value = 77; return 1; } } }
    static class Holder { public static int X = Init(); static int Init() { tenant.Value = "init"; return 1; } }
    static Task SetLater() { tenant.Value = "later"; return Task.CompletedTask; }
    static async Task SetAsync() { tenant.Value = "async"; await Task.Yield(); }
    static async Task A()
    {
        /*[a*/depth.Value += 10;
        await Task.Yield();/*]a*/
        L("a " + depth.Value);
    }
    static async Task B()
    {
        /*[b*/--depth.Value;
        await Task.Yield();/*]b*/
        L("b " + depth.Value);
    }
    static async Task C()
    {
        /*[c*/foreach (var x in new Seq()) L(x);
        await Task.Yield();/*]c*/
        L("c " + tenant.Value);
    }
    static async Task D()
    {
        /*[d*/var bag = new Bag { 5 };
        await Task.Yield();/*]d*/
        L("d " + depth.Value + bag.Count());
    }
    static async Task E()
    {
        var n = new Noisy();
        /*[e*/var s = $"{n}";
        await Task.Yield();/*]e*/
        L("e " + tenant.Value + s);
    }
    static async Task F()
    {
        var n = new Noisy();
        /*[f*/n[1] = 5;
        await Task.Yield();/*]f*/
        L("f " + depth.Value);
    }
    static async Task G()
    {
        var n = new Noisy();
        /*[g*/var (a, b) = n;
        await Task.Yield();/*]g*/
        L("g " + depth.Value + a + b);
    }
    static async Task H()
    {
        /*[h*/var x = Holder.X;
        await Task.Yield();/*]h*/
        L("h " + tenant.Value + x);
    }
    static async Task I()
    {
        /*[i*/await SetLater();
        await Task.Yield();/*]i*/
        L("i " + tenant.Value);
    }
    static async Task J()
    {
        /*[j*/await SetAsync();
        await Task.Yield();/*]j*/
        L("j " + tenant.Value);
    }
    static async Task K()
    {
        var n = new Noisy();
        /*[k*/var ok = n is { Peek: 1 };
        await Task.Yield();/*]k*/
        L("k " + depth.Value + ok);
    }
    static async Task M()
    {
        /*[l*/void Local() => tenant.Value = "local";
        Local();
        await Task.Yield();
        L("in " + tenant.Value);/*]l*/
        L("l " + tenant.Value);
    }
    static void Main()
    {
        foreach (var f in new Func<Task>[] { A, B, C, D, E, F, G, H, I, J, K, M })
        {
            depth.Value = 0; tenant.Value = null;
            f().GetAwaiter().GetResult();
        }
    }
}

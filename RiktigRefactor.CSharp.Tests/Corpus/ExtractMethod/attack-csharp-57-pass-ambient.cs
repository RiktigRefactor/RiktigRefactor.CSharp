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
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static AsyncLocal<int> depth = new();
    static AsyncLocal<string?> tenant = new();
    class Scope : IDisposable, IAsyncDisposable
    {
        readonly string? old;
        public Scope(string name) { old = tenant.Value; tenant.Value = name; }
        public void Dispose() => tenant.Value = old;
        public ValueTask DisposeAsync() { tenant.Value = old; return default; }
    }
    static void SetTenant(string v) => tenant.Value = v;
    static string Tenant { get => tenant.Value ?? "-"; set => tenant.Value = value; }
    static event Action? Changed;
    static IEnumerable<int> Marking() { tenant.Value = "marked"; yield return 1; }
    static async Task A()
    {
        /*[a*/depth.Value++;
        await Task.Yield();/*]a*/
        L("a depth " + depth.Value);
    }
    static async Task B()
    {
        int other;
        /*[b*/(depth.Value, other) = (7, 1);
        await Task.Yield();/*]b*/
        L("b depth " + depth.Value + other);
    }
    static async Task C()
    {
        var scope = new Scope("c");
        /*[c*/using (scope)
        {
            await Task.Yield();
        }/*]c*/
        L("c tenant " + tenant.Value);
    }
    static async Task D()
    {
        Action set = () => tenant.Value = "d";
        /*[d*/set();
        await Task.Yield();/*]d*/
        L("d tenant " + tenant.Value);
    }
    static async Task E()
    {
        Changed += () => tenant.Value = "e";
        /*[e*/Changed?.Invoke();
        await Task.Yield();/*]e*/
        L("e tenant " + tenant.Value);
    }
    static async Task F()
    {
        /*[f*/foreach (var x in Marking()) L(x);
        await Task.Yield();/*]f*/
        L("f tenant " + tenant.Value);
    }
    static async Task G()
    {
        /*[g*/Tenant = "g";
        await Task.Yield();/*]g*/
        L("g tenant " + tenant.Value);
    }
    static async Task H()
    {
        /*[h*/SetTenant("h");
        await Task.Yield();/*]h*/
        L("h tenant " + tenant.Value);
    }
    static async Task I()
    {
        /*[i*/CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
        await Task.Yield();/*]i*/
        L("i culture " + CultureInfo.CurrentCulture.Name);
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    }
    static async Task J()
    {
        var scope = new Scope("j");
        /*[j*/await using (scope)
        {
            await Task.Yield();
        }/*]j*/
        L("j tenant " + tenant.Value);
    }
    static async Task K()
    {
        /*[k*/depth.Value += 10;
        await Task.Yield();
        return;/*]k*/
    }
    static async Task M()
    {
        try
        {
            /*[l*/depth.Value = 99;
            await Task.Yield();
            return;/*]l*/
        }
        finally { L("l depth " + depth.Value); }
    }
    static async Task N()
    {
        var local = new AsyncLocal<int>();
        /*[m*/var copy = local;
        copy.Value = 5;
        await Task.Yield();/*]m*/
        L("m local " + local.Value);
    }
    static void Main()
    {
        foreach (var f in new Func<Task>[] { A, B, C, D, E, F, G, H, I, J, K, M, N })
        {
            depth.Value = 0; tenant.Value = null;
            f().GetAwaiter().GetResult();
        }
    }
}

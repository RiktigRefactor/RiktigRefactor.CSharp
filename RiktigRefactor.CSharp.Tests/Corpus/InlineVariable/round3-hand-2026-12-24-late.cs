// ATTACK iter -
// ATTACK iterP -
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
class Gen
{
    readonly int _f;
    readonly IEnumerator<int> _e;
    readonly IEnumerator<int> _e2;
    public int P { get; }
    public Gen() { _e = Iter().GetEnumerator(); _e.MoveNext(); _e2 = IterP().GetEnumerator(); _e2.MoveNext(); _f = 5; P = 6; }
    IEnumerable<int> Iter()
    {
        var /*@iter*/v = _f;
        yield return 1;
        Console.WriteLine(v);
        yield return 2;
    }
    IEnumerable<int> IterP()
    {
        var /*@iterP*/v = P;
        yield return 1;
        Console.WriteLine(v);
        yield return 2;
    }
    public void Go() { _e.MoveNext(); _e2.MoveNext(); }
}
class Late
{
    public static Late? Last;
    readonly int _f;
    public int P { get; init; }
    public int F { init { _f = value; } }
    public Late() { Last = this; }
    static async IAsyncEnumerable<int> Items(TaskCompletionSource<int> t) { await t.Task; yield return 1; }
    public async Task ForEach(TaskCompletionSource<int> t)
    {
        var /*@aforeach*/v = P;
        await foreach (var x in Items(t)) { }
        Console.WriteLine(v);
    }
    public void M(TaskCompletionSource<int> t)
    {
        var v = Program.Fire(t);
        Program.Use(P, v);
    }
    public void M2(TaskCompletionSource<int> t)
    {
        var v = Program.Fire(t);
        Program.Use(_f, v);
    }
    public void M3(TaskCompletionSource<int> t)
    {
        var v = _f;
        Program.Fire(t);
        Program.Use(v, 0);
    }
}
static class Program
{
    public static void Use(int a, int b) { Console.WriteLine($"Use({a},{b})"); }
    public static int Fire(TaskCompletionSource<int> t) { t.SetResult(5); return 1; }
    static async Task Make(TaskCompletionSource<int> t) { var c = new Late { P = await t.Task }; Console.WriteLine("made " + c.P); }
    static async Task MakeF(TaskCompletionSource<int> t) { var c = new Late { F = await t.Task }; Console.WriteLine("made"); }
    static void Main()
    {
        new Gen().Go();
        var t = new TaskCompletionSource<int>();
        var make = Make(t);
        var run = Late.Last!.ForEach(t);
        t.SetResult(8);
        t = new TaskCompletionSource<int>();
        make = Make(t);
        Late.Last!.M(t);
        t = new TaskCompletionSource<int>();
        make = MakeF(t);
        Late.Last!.M2(t);
        t = new TaskCompletionSource<int>();
        make = MakeF(t);
        Late.Last!.M3(t);
    }
}

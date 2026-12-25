// ATTACK lateP -
// ATTACK lateF -
using System;
using System.Threading.Tasks;
class Late
{
    public static Late? Last;
    readonly int _f;
    public int P { get; init; }
    public int F { init { _f = value; } }
    public Late() { Last = this; }
    public void M(TaskCompletionSource<int> t)
    {
        var /*@lateP*/v = Program.Fire(t);
        Program.Use(P, v);
    }
    public void M2(TaskCompletionSource<int> t)
    {
        var /*@lateF*/v = Program.Fire(t);
        Program.Use(_f, v);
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
        var t = new TaskCompletionSource<int>();
        var make = Make(t);
        Late.Last!.M(t);
        t = new TaskCompletionSource<int>();
        make = MakeF(t);
        Late.Last!.M2(t);
    }
}

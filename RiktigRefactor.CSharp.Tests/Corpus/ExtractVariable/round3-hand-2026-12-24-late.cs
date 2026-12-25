// ATTACK lateP V
// ATTACK lateF V
// ATTACK lateR V
using System;
using System.Threading.Tasks;
record Rec(int A)
{
    public static Rec? Last;
    public Rec(int a, int b) : this(a) { Last = this; }
    public void M(TaskCompletionSource<int> t)
    {
        Program.Use(A, /*[lateR*/Program.Fire(t)/*]lateR*/);
    }
}
class Late
{
    public static Late? Last;
    readonly int _f;
    public int P { get; init; }
    public int F { init { _f = value; } }
    public Late() { Last = this; }
    public void M(TaskCompletionSource<int> t)
    {
        Program.Use(P, /*[lateP*/Program.Fire(t)/*]lateP*/);
    }
    public void M2(TaskCompletionSource<int> t)
    {
        Program.Use(_f, /*[lateF*/Program.Fire(t)/*]lateF*/);
    }
}
static class Program
{
    public static void Use(int a, int b) { Console.WriteLine($"Use({a},{b})"); }
    public static int Fire(TaskCompletionSource<int> t) { t.SetResult(5); return 1; }
    static async Task MakeP(TaskCompletionSource<int> t) { var c = new Late { P = await t.Task }; Console.WriteLine("made " + c.P); }
    static async Task MakeF(TaskCompletionSource<int> t) { var c = new Late { F = await t.Task }; Console.WriteLine("made"); }
    static async Task MakeR(TaskCompletionSource<int> t) { var c = new Rec(1, 2) { A = await t.Task }; Console.WriteLine("made " + c.A); }
    static void Main()
    {
        var t = new TaskCompletionSource<int>();
        var task = MakeP(t);
        Late.Last!.M(t);
        t = new TaskCompletionSource<int>();
        task = MakeF(t);
        Late.Last!.M2(t);
        t = new TaskCompletionSource<int>();
        task = MakeR(t);
        Rec.Last!.M(t);
    }
}

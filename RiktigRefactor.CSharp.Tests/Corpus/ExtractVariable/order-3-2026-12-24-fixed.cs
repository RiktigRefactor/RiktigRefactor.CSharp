// ATTACK rname pulled
// ATTACK rby pulled
// ATTACK rid pulled
// ATTACK rplain pulled
// ATTACK lassign pulled
// ATTACK lget pulled
// ATTACK lref pulled
// ATTACK lout pulled
// ATTACK lcell pulled
// ATTACK lafter pulled
// ATTACK lcafter pulled
// ATTACK dx pulled
// ATTACK dy pulled
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
static class T
{
    public static string Log = "";
    public static int I(int x) => x;
    public static void Show(object a, object b) => Log += a + "|" + b + ";";
}
record Rec(int Id)
{
    public static Rec Now;
    public string Name { get; init; } = Keep();
    public int Plain { get; } = 7;
    static string Keep() => "none";
    readonly int _byInit = 1;
    public int ByInit { init => _byInit = value; }
    public Rec(int id, bool publish) : this(id) { Now = this; }
    public void Use(TaskCompletionSource<int> s)
    {
        T.Show(Name, /*[rname*/T.I(Done(s, 1))/*]rname*/);
        T.Show(_byInit, /*[rby*/T.I(Done(s, 2))/*]rby*/);
        T.Show(Id, /*[rid*/T.I(Done(s, 3))/*]rid*/);
        T.Show(Plain, /*[rplain*/T.I(Done(s, 4))/*]rplain*/);
    }
    static int Done(TaskCompletionSource<int> s, int v) { s.TrySetResult(v); return v; }
}
class Lend
{
    readonly int _a;
    readonly int _b;
    readonly int _c;
    readonly Cell _cell;
    public int Get { get; }
    public Lend()
    {
        ByRef(ref _a);
        ByOut(out _b);
        _cell.Fill(this);
        _c = Assigned();
        Get = Assigned();
        _c += Assigned();
        (_c, Get) = (Assigned(), 4);
    }
    int Assigned()
    {
        T.Show(_c, /*[lassign*/T.I(T.Log.Length)/*]lassign*/);
        T.Show(Get, /*[lget*/T.I(T.Log.Length)/*]lget*/);
        return 5;
    }
    void ByRef(ref int x) { Go(ref x); }
    void Go(ref int x)
    {
        T.Show(_a, /*[lref*/T.I(Write(ref x))/*]lref*/);
    }
    void ByOut(out int x)
    {
        x = 1;
        T.Show(_b, /*[lout*/T.I(Write(ref x))/*]lout*/);
    }
    static int Write(ref int x) { x = 9; return x; }
    struct Cell
    {
        public int V;
        public void Fill(Lend owner) { owner.InCell(ref this); }
        public int Up() => V = 8;
    }
    void InCell(ref Cell c)
    {
        T.Show(_cell.V, /*[lcell*/T.I(c.Up())/*]lcell*/);
    }
    public void After()
    {
        T.Show(_c, /*[lafter*/T.I(T.Log.Length)/*]lafter*/);
        T.Show(_cell.V, /*[lcafter*/T.I(T.Log.Length)/*]lcafter*/);
    }
}
abstract class Bas
{
    protected Bas() { Virt(); }
    protected abstract void Virt();
}
class Der : Bas
{
    readonly int _x = 3;
    readonly int _y;
    public Der() { _y = 4; Virt(); }
    int Touch() { T.Log += "t"; return _y; }
    protected override void Virt()
    {
        T.Show(_x, /*[dx*/T.I(Touch())/*]dx*/);
        T.Show(_y, /*[dy*/T.I(Touch())/*]dy*/);
    }
}
static class Program
{
    static async Task Open(TaskCompletionSource<int> a, TaskCompletionSource<int> b)
    {
        var r = new Rec(1, true) { Name = "n" + await a.Task, ByInit = await b.Task };
        T.Show("opened", r.Name);
    }
    static void Main()
    {
        TaskCompletionSource<int> a = new(), b = new();
        var t = Open(a, b);
        Rec.Now.Use(a);
        Rec.Now.Use(b);
        t.Wait();
        new Lend().After();
        new Der();
        Console.WriteLine(T.Log.Replace(";", ";\n"));
    }
}

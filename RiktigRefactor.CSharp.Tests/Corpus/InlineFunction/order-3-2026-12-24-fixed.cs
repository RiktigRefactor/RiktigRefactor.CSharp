// ATTACK dy -
// ATTACK dx -
// ATTACK lcafter -
// ATTACK lafter -
// ATTACK lcell -
// ATTACK lout -
// ATTACK lref -
// ATTACK lget -
// ATTACK lassign -
// ATTACK rplain -
// ATTACK rid -
// ATTACK rby -
// ATTACK rname -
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
        T.Show(Name, T./*@rname*/I(Done(s, 1)));
        T.Show(_byInit, T./*@rby*/I(Done(s, 2)));
        T.Show(Id, T./*@rid*/I(Done(s, 3)));
        T.Show(Plain, T./*@rplain*/I(Done(s, 4)));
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
        T.Show(_c, T./*@lassign*/I(T.Log.Length));
        T.Show(Get, T./*@lget*/I(T.Log.Length));
        return 5;
    }
    void ByRef(ref int x) { Go(ref x); }
    void Go(ref int x)
    {
        T.Show(_a, T./*@lref*/I(Write(ref x)));
    }
    void ByOut(out int x)
    {
        x = 1;
        T.Show(_b, T./*@lout*/I(Write(ref x)));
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
        T.Show(_cell.V, T./*@lcell*/I(c.Up()));
    }
    public void After()
    {
        T.Show(_c, T./*@lafter*/I(T.Log.Length));
        T.Show(_cell.V, T./*@lcafter*/I(T.Log.Length));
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
        T.Show(_x, T./*@dx*/I(Touch()));
        T.Show(_y, T./*@dy*/I(Touch()));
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

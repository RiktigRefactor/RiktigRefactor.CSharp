// ATTACK rname -
// ATTACK rby -
// ATTACK rid -
// ATTACK rplain -
// ATTACK lassign -
// ATTACK lget -
// ATTACK lref -
// ATTACK lout -
// ATTACK lcell -
// ATTACK lafter -
// ATTACK lcafter -
// ATTACK dx -
// ATTACK dy -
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
        var /*@rname*/v_rname = T.I(Done(s, 1));
        T.Show(Name, v_rname);
        var /*@rby*/v_rby = T.I(Done(s, 2));
        T.Show(_byInit, v_rby);
        var /*@rid*/v_rid = T.I(Done(s, 3));
        T.Show(Id, v_rid);
        var /*@rplain*/v_rplain = T.I(Done(s, 4));
        T.Show(Plain, v_rplain);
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
        var /*@lassign*/v_lassign = T.I(T.Log.Length);
        T.Show(_c, v_lassign);
        var /*@lget*/v_lget = T.I(T.Log.Length);
        T.Show(Get, v_lget);
        return 5;
    }
    void ByRef(ref int x) { Go(ref x); }
    void Go(ref int x)
    {
        var /*@lref*/v_lref = T.I(Write(ref x));
        T.Show(_a, v_lref);
    }
    void ByOut(out int x)
    {
        x = 1;
        var /*@lout*/v_lout = T.I(Write(ref x));
        T.Show(_b, v_lout);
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
        var /*@lcell*/v_lcell = T.I(c.Up());
        T.Show(_cell.V, v_lcell);
    }
    public void After()
    {
        var /*@lafter*/v_lafter = T.I(T.Log.Length);
        T.Show(_c, v_lafter);
        var /*@lcafter*/v_lcafter = T.I(T.Log.Length);
        T.Show(_cell.V, v_lcafter);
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
        var /*@dx*/v_dx = T.I(Touch());
        T.Show(_x, v_dx);
        var /*@dy*/v_dy = T.I(Touch());
        T.Show(_y, v_dy);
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

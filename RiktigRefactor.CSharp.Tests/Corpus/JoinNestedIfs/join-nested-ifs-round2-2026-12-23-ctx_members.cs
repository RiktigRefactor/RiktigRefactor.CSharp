// ATTACK dim -
// ATTACK staticabstract -
// ATTACK structctor -
// ATTACK recprop -
// ATTACK primparam -
// ATTACK primparam2 -
// ATTACK ext14 -
// ATTACK ext14prop -
// ATTACK extm -
// ATTACK cctor -
// ATTACK ctor -
// ATTACK indexer -
// ATTACK indexerset -
// ATTACK evadd -
// ATTACK evremove -
// ATTACK op -
// ATTACK conv -
// ATTACK fieldinit -
// ATTACK propinit -
// ATTACK switcharm -
// ATTACK partial -
// ATTACK generic -
// ATTACK iter -
// ATTACK async -
// ATTACK asynciter -
// ATTACK unsafe -
// ATTACK fixed -
// ATTACK try -
// ATTACK catch -
// ATTACK finally -
// ATTACK checked -
// ATTACK lock -
// ATTACK using -
// ATTACK foreach -
// ATTACK anon -
// ATTACK staticlam -
// ATTACK localfn -
// ATTACK staticlocalfn -
// ATTACK querylam -
// ATTACK do -
// ATTACK elseblock -
// ATTACK switchblock -
using System;
using System.Collections.Generic;
using System.Linq;
interface IFace { void Dim(bool p, bool q, object o) { /*@dim*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } static abstract void SA(bool p, bool q, object o); }
struct St : IFace
{
    public static void SA(bool p, bool q, object o) { /*@staticabstract*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
    public St(bool p, bool q, object o) { /*@structctor*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
}
record Rec(bool p, bool q, object o)
{
    public bool Ok { get { /*@recprop*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } return true; } }
}
class Prim(bool p, bool q, object o, int t)
{
    public int Use() { /*@primparam*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } return t; }
    public int Use2() { /*@primparam2*/if (p) { if (o is int t) { P.W(t); } } return this.GetHashCode() * 0; }
}
static class Ext
{
    extension(object o)
    {
        public void E14(bool p, bool q) { /*@ext14*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
        public bool EP { get { bool p = true, q = true; /*@ext14prop*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } return true; } }
    }
    public static void E(this object o, bool p, bool q) { /*@extm*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
}
partial class P
{
    public static bool B(bool b, string s) { Console.WriteLine("B:" + s + "=" + b); return b; }
    public static void W(object? o) { Console.WriteLine(o); }
    static bool p = true, q = true; static object o = 3;
    static P() { /*@cctor*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
    P() { /*@ctor*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
    ~P() { }
    int this[int i] { get { /*@indexer*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } return i; } set { /*@indexerset*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } }
    event Action Ev { add { /*@evadd*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } remove { /*@evremove*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } }
    public static P operator +(P a, P b) { /*@op*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } return a; }
    public static implicit operator int(P a) { /*@conv*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } return 1; }
    static Action fld = () => { /*@fieldinit*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } };
    static Action Prop2 { get; } = () => { /*@propinit*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } };
    static Func<int, int> sw = z => z switch { 1 => ((Func<int>)(() => { /*@switcharm*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } return 1; }))(), _ => 0 };
    partial void PM();
    partial void PM() { /*@partial*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
    static void Gen<T>(T v) where T : notnull { object o = v; /*@generic*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
    static IEnumerable<int> It() { /*@iter*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } yield return 1; }
    static async System.Threading.Tasks.Task As() { /*@async*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } await System.Threading.Tasks.Task.Yield(); }
    static async IAsyncEnumerable<int> AIt() { /*@asynciter*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } await System.Threading.Tasks.Task.Yield(); yield return 1; }
    static unsafe void Un() { int v = 1; int* ptr = &v; /*@unsafe*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } fixed (char* c = "x") { /*@fixed*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } }
    static void Tr() { try { /*@try*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } catch (Exception) when (p) { /*@catch*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } finally { /*@finally*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } }
    static void Main()
    {
        ((IFace)new St(true, true, 3)).Dim(true, true, 3); St.SA(true, true, 3);
        W(new Rec(true, true, 3).Ok); W(new Prim(true, true, 3, 9).Use()); W(new Prim(true, true, 3, 9).Use2());
        o.E14(true, true); W(o.EP); o.E(true, true);
        var x = new P(); _ = x[1]; x[1] = 2; x.Ev += () => { }; x.Ev -= () => { }; _ = x + x; int i = x; fld(); Prop2(); W(sw(1)); x.PM();
        Gen(3); foreach (var z in It()) W(z); As().Wait(); Un(); Tr();
        var e = AIt().GetAsyncEnumerator(); e.MoveNextAsync().AsTask().Wait();
        checked { /*@checked*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
        lock (o) { /*@lock*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
        using (null) { /*@using*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
        foreach (var z in new[] { 1 }) { /*@foreach*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
        Action a1 = delegate { /*@anon*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }; a1();
        Action a2 = static () => { /*@staticlam*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }; a2();
        void LF() { /*@localfn*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } LF();
        static void SLF() { /*@staticlocalfn*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } SLF();
        var q2 = (from z in new[] { 1 } select ((Func<int>)(() => { /*@querylam*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } return z; }))()).ToList();
        do { /*@do*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } } while (false);
        if (p) W(1); else { /*@elseblock*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } }
        switch (1) { default: { /*@switchblock*/if (P.B(p, "p")) { if (o is int t && P.B(q, "q")) { P.W(t); } } break; } }
    }
}

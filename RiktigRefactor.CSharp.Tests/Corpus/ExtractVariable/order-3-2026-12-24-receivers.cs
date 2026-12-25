// ATTACK fro pulled
// ATTACK fmut pulled
// ATTACK frpa pulled
// ATTACK fmpa pulled
// ATTACK fmpb pulled
// ATTACK fmpc pulled
// ATTACK fst pulled
// ATTACK fsr pulled
// ATTACK la pulled
// ATTACK lb pulled
// ATTACK lbp pulled
// ATTACK lc pulled
// ATTACK lai pulled
// ATTACK lbi pulled
// ATTACK lbs pulled
// ATTACK lap pulled
// ATTACK lapc pulled
// ATTACK lais pulled
// ATTACK lav pulled
// ATTACK lqb pulled
// ATTACK lqa pulled
// ATTACK lev pulled
// ATTACK ihas pulled
// ATTACK ifmt pulled
// ATTACK ieq pulled
// ATTACK icmp pulled
// ATTACK ipeq pulled
// ATTACK iseq pulled
// ATTACK iint pulled
// ATTACK iintf pulled
// ATTACK idate pulled
// ATTACK ikv pulled
// ATTACK xval pulled
// ATTACK xref pulled
// ATTACK xin pulled
// ATTACK xrefs pulled
// ATTACK xins pulled
// ATTACK xinv pulled
// ATTACK xbox pulled
// ATTACK xparen pulled
// ATTACK cfe pulled
// ATTACK carr pulled
// ATTACK crr pulled
// ATTACK crw pulled
// ATTACK crwp pulled
// ATTACK cus pulled
// ATTACK ccon pulled
// ATTACK mla pulled
// ATTACK mlb pulled
// ATTACK mlbp pulled
// ATTACK gen pulled
// ATTACK geneq pulled
// ATTACK ngv pulled
// ATTACK neq pulled
// ATTACK nval pulled
// ATTACK ncond pulled
// ATTACK aa pulled
// ATTACK ab pulled
// ATTACK abp pulled
// ATTACK aai pulled
// ATTACK aqb pulled
// ATTACK aqa pulled
// ATTACK ya pulled
// ATTACK yb pulled
// ATTACK pin pulled
// ATTACK pval pulled
// ATTACK ppb pulled
// ATTACK ta pulled
// ATTACK tb pulled
// ATTACK sadd pulled
// ATTACK speek pulled
// ATTACK sin pulled
// ATTACK sri pulled
// ATTACK srip pulled
// ATTACK sthis pulled
// ATTACK sbase pulled
// ATTACK shash pulled
// ATTACK zadd pulled
// ATTACK zpeek pulled
// ATTACK zin pulled
// ATTACK zinp pulled
// ATTACK zrip pulled
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
interface IAdd { int Add(int n); int Num { get; } }
struct St : IAdd
{
    public int V;
    public Action Ev;
    public St(int v) { V = v; Ev = null; }
    public int Add(int n) { V += n; return V; }
    public readonly int Peek(int n) => V * 100 + n;
    public int Num => V;
    public int this[int i] { get { V++; return V * 10 + i; } set => V = i * 10 + value; }
    public readonly int this[string s] => V * 10 + s.Length;
    public int Prop { get => V; set => V = V * 10 + value; }
    public override string ToString() => "St" + V;
    public override bool Equals(object o) { V++; return o is St s && s.V == V - 1; }
    public override int GetHashCode() => V;
    public int Bump() => V += 7;
}
readonly struct Ro { public readonly int V; public Ro(int v) => V = v; public int Peek(int n) => V * 100 + n; public bool Same(object o) => base.Equals(o); }
struct Plain { public int V; }
struct Pair { public St A; public readonly St B; public readonly Ro C; public Pair(int n) { A = new St(n); B = new St(n + 1); C = new Ro(n + 2); } }
static class Ext
{
    public static int ByValue(this St s, int n) => s.V * 100 + n;
    public static int ByRef(ref this St s, int n) => s.V * 100 + n;
    public static int ByIn(in this St s, int n) => s.V * 100 + n;
}
enum E1 : byte { None = 0, A = 1, B = 2 }
static class T
{
    public static string Log = "";
    public static T1 Id<T1>(T1 x) => x;
    public static int I(int x) => x;
    public static object O(object x) => x;
    public static string S(string x) => x;
    public static void Try(string n, Action a) { Log = ""; try { a(); } catch (Exception e) { Log += e.GetType().Name; } Console.WriteLine(n + " " + Log); }
    public static void Show(object o) => Log += o + ";";
}
class Host
{
    readonly St _ro = new St(1);
    St _mut = new St(2);
    readonly Pair _rp = new Pair(3);
    Pair _mp = new Pair(3);
    static St _s = new St(4);
    static readonly St _sr = new St(5);
    int Swap() { _mut = new St(50); _mp = new Pair(60); _s = new St(70); return 1; }
    public void Fields()
    {
        T.Show(_ro.Add(/*[fro*/T.I(Swap())/*]fro*/));
        T.Show(_mut.Add(/*[fmut*/T.I(Swap())/*]fmut*/));
        T.Show(_rp.A.Add(/*[frpa*/T.I(Swap())/*]frpa*/));
        T.Show(_mp.A.Add(/*[fmpa*/T.I(Swap())/*]fmpa*/));
        T.Show(_mp.B.Add(/*[fmpb*/T.I(Swap())/*]fmpb*/));
        T.Show(_mp.C.Peek(/*[fmpc*/T.I(Swap())/*]fmpc*/));
        T.Show(_s.Add(/*[fst*/T.I(Swap())/*]fst*/));
        T.Show(_sr.Add(/*[fsr*/T.I(Swap())/*]fsr*/));
    }
}
static class Program
{
    static void Main()
    {
        T.Try("host", () => new Host().Fields());
        T.Try("locals", Locals);
        T.Try("inherited", Inherited);
        T.Try("ext", Extensions);
        T.Try("copies", Copies);
        T.Try("lambda", Lambdas);
        T.Try("gen", () => Gen(new St(3)));
        T.Try("nul", Nullables);
        T.Try("async", () => Async().Wait());
        T.Try("iter", () => { foreach (var x in Iter()) T.Show(x); });
        T.Try("self", () => { var s = new Self(3); s.Run(ref s); T.Show(s.V); });
        T.Try("params", () => Params(new St(3), new St(4), new Pair(5)));
        T.Try("tuple", Tuples);
    }
    static void Locals()
    {
        var p = new Pair(10);
        int Swap() { p = new Pair(40); return 1; }
        T.Show(p.A.Add(/*[la*/T.I(Swap())/*]la*/));
        T.Show(p.B.Add(/*[lb*/T.I(Swap())/*]lb*/));
        T.Show(p.B.Peek(/*[lbp*/T.I(Swap())/*]lbp*/));
        T.Show(p.C.Peek(/*[lc*/T.I(Swap())/*]lc*/));
        T.Show(p.A[/*[lai*/T.I(Swap())/*]lai*/]);
        T.Show(p.B[/*[lbi*/T.I(Swap())/*]lbi*/]);
        T.Show(p.B[/*[lbs*/T.S(Swap() + "s")/*]lbs*/]);
        p.A.Prop = /*[lap*/T.I(Swap())/*]lap*/;
        T.Show(p.A.V);
        p.A.Prop += /*[lapc*/T.I(Swap())/*]lapc*/;
        T.Show(p.A.V);
        p.A[2] = /*[lais*/T.I(Swap())/*]lais*/;
        T.Show(p.A.V);
        p.A.V = /*[lav*/T.I(Swap())/*]lav*/;
        T.Show(p.A.V + "," + p.B.V);
        var q = new Pair(1);
        T.Show(q.B.Add(/*[lqb*/T.I(5)/*]lqb*/) + q.A.Add(/*[lqa*/T.I(6)/*]lqa*/));
        q.A.Ev += /*[lev*/T.Id<Action>(() => T.Show("ev"))/*]lev*/;
        q.A.Ev();
    }
    static void Inherited()
    {
        var e = E1.A;
        E1 Set(E1 v) { e = v; return E1.B; }
        T.Show(e.HasFlag(/*[ihas*/T.Id(Set(E1.B))/*]ihas*/));
        string Fmt(string f) { e = E1.None; return f; }
        T.Show(e.ToString(/*[ifmt*/T.S(Fmt("G"))/*]ifmt*/));
        e = E1.A;
        T.Show(e.Equals(/*[ieq*/T.O(Set(E1.B))/*]ieq*/));
        e = E1.A;
        T.Show(e.CompareTo(/*[icmp*/T.O(Set(E1.B))/*]icmp*/));
        var p = new Plain { V = 1 };
        object Chg() { var old = p; p = new Plain { V = 2 }; return old; }
        T.Show(p.Equals(/*[ipeq*/T.O(Chg())/*]ipeq*/));
        var s = new St(1);
        object Chs() { var old = s; s = new St(2); return old; }
        T.Show(s.Equals(/*[iseq*/T.O(Chs())/*]iseq*/));
        T.Show(s.V);
        var i = 5;
        int Chi() { i = 9; return 5; }
        T.Show(i.CompareTo(/*[iint*/T.I(Chi())/*]iint*/));
        i = 5;
        string Chf() { i = 9; return "x4"; }
        T.Show(i.ToString(/*[iintf*/T.S(Chf())/*]iintf*/));
        var d = new DateTime(2020, 1, 1);
        int Chd() { d = new DateTime(2030, 1, 1); return 1; }
        T.Show(d.AddDays(/*[idate*/T.I(Chd())/*]idate*/).Year);
        var g = new KeyValuePair<int, int>(1, 2);
        object Chg2() { var old = g; g = new KeyValuePair<int, int>(3, 4); return old; }
        T.Show(g.Equals(/*[ikv*/T.O(Chg2())/*]ikv*/));
    }
    static void Extensions()
    {
        var s = new St(1);
        int Set() { s = new St(s.V + 10); return 1; }
        T.Show(s.ByValue(/*[xval*/T.I(Set())/*]xval*/));
        T.Show(s.ByRef(/*[xref*/T.I(Set())/*]xref*/));
        T.Show(s.ByIn(/*[xin*/T.I(Set())/*]xin*/));
        T.Show(Ext.ByRef(ref s, /*[xrefs*/T.I(Set())/*]xrefs*/));
        T.Show(Ext.ByIn(in s, /*[xins*/T.I(Set())/*]xins*/));
        T.Show(Ext.ByIn(s, /*[xinv*/T.I(Set())/*]xinv*/));
        T.Show(((IAdd)s).Add(/*[xbox*/T.I(Set())/*]xbox*/));
        T.Show((s).Add(/*[xparen*/T.I(Set())/*]xparen*/));
    }
    static void Copies()
    {
        foreach (var f in new[] { new St(1), new St(2) })
        {
            T.Show(f.Add(/*[cfe*/T.I(f.Bump())/*]cfe*/));
            T.Show(f.V);
        }
        var arr = new[] { new St(1), new St(2) };
        int k = 0;
        int Next() { arr[k] = new St(30); k++; return 1; }
        T.Show(arr[k].Add(/*[carr*/T.I(Next())/*]carr*/));
        T.Show(arr[0].V + "," + arr[1].V);
        ref readonly St rr = ref arr[1];
        int Set1() { arr[1] = new St(80); return 1; }
        T.Show(rr.Add(/*[crr*/T.I(Set1())/*]crr*/));
        ref St rw = ref arr[1];
        T.Show(rw.Add(/*[crw*/T.I(Set1())/*]crw*/));
        rw.Prop = /*[crwp*/T.I(Set1())/*]crwp*/;
        T.Show(rw.V);
        using var u = new Dis { V = 1 };
        T.Show(u.Up(/*[cus*/T.I(u.Up(3))/*]cus*/));
        const E1 c = E1.A;
        T.Show(c.HasFlag(/*[ccon*/T.Id(E1.A)/*]ccon*/));
    }
    struct Dis : IDisposable { public int V; public int Up(int n) => V += n; public void Dispose() => T.Show("d" + V); }
    static void Lambdas()
    {
        var p = new Pair(10);
        int Swap() { p = new Pair(p.A.V + 10); return 1; }
        Action a = () =>
        {
            T.Show(p.A.Add(/*[mla*/T.I(Swap())/*]mla*/));
            T.Show(p.B.Add(/*[mlb*/T.I(Swap())/*]mlb*/));
            T.Show(p.B.Peek(/*[mlbp*/T.I(Swap())/*]mlbp*/));
        };
        a();
    }
    static void Gen<T1>(T1 t) where T1 : struct, IAdd
    {
        int Set() { t.Add(100); return 1; }
        T.Show(t.Add(/*[gen*/T.I(Set())/*]gen*/));
        T.Show(t.Equals(/*[geneq*/T.O(Set())/*]geneq*/));
    }
    static void Nullables()
    {
        int? n = null;
        int Set() { n = 5; return 1; }
        T.Show(n.GetValueOrDefault(/*[ngv*/T.I(Set())/*]ngv*/));
        n = null;
        T.Show(n.Equals(/*[neq*/T.O(Set())/*]neq*/));
        St? s = new St(1);
        int Set2() { s = new St(9); return 1; }
        T.Show(s.Value.Add(/*[nval*/T.I(Set2())/*]nval*/));
        T.Show(s?.Add(/*[ncond*/T.I(Set2())/*]ncond*/));
    }
    static async Task<int> Later(int v) { await Task.Yield(); return v; }
    static async Task Async()
    {
        var p = new Pair(10);
        async Task<int> Swap() { await Task.Yield(); p = new Pair(p.A.V + 30); return 1; }
        T.Show(p.A.Add(/*[aa*/await Swap()/*]aa*/));
        T.Show(p.B.Add(/*[ab*/await Swap()/*]ab*/));
        T.Show(p.B.Peek(/*[abp*/await Swap()/*]abp*/));
        T.Show(p.A.Add(/*[aai*/T.I(await Swap())/*]aai*/));
        var q = new Pair(1);
        T.Show(q.B.Add(/*[aqb*/await Later(3)/*]aqb*/));
        T.Show(q.A.Add(/*[aqa*/await Later(3)/*]aqa*/) + q.A.V);
    }
    static IEnumerable<int> Iter()
    {
        var p = new Pair(10);
        int Swap() { p = new Pair(p.A.V + 30); return 1; }
        yield return p.A.Add(/*[ya*/T.I(Swap())/*]ya*/);
        yield return p.B.Add(/*[yb*/T.I(Swap())/*]yb*/);
    }
    static void Params(in St i, St v, Pair p)
    {
        T.Show(i.Add(/*[pin*/T.I(5)/*]pin*/));
        T.Show(v.Add(/*[pval*/T.I(v.Bump())/*]pval*/));
        int Swap() { p = new Pair(90); return 1; }
        T.Show(p.B.Add(/*[ppb*/T.I(Swap())/*]ppb*/));
    }
    static void Tuples()
    {
        var t = (A: new St(1), B: 2);
        int Swap() { t = (new St(20), 5); return 1; }
        T.Show(t.A.Add(/*[ta*/T.I(Swap())/*]ta*/));
        T.Show(t.CompareTo2(/*[tb*/T.I(Swap())/*]tb*/));
    }
    static int CompareTo2(this (St, int) t, int n) => t.Item2 * 100 + n;
    struct Self
    {
        public int V;
        St _in;
        readonly St _ri;
        public Self(int v) { V = v; _in = new St(v); _ri = new St(v); }
        int Add(int n) => V = V * 10 + n;
        readonly int Peek(int n) => V * 10 + n;
        int Set() { this = new Self(V + 1); return 1; }
        static int SetAlias(ref Self a) { a = new Self(a.V + 1); return 1; }
        public void Run(ref Self me)
        {
            T.Show(Add(/*[sadd*/T.I(Set())/*]sadd*/));
            T.Show(Peek(/*[speek*/T.I(Set())/*]speek*/));
            T.Show(_in.Add(/*[sin*/T.I(Set())/*]sin*/));
            T.Show(_ri.Add(/*[sri*/T.I(Set())/*]sri*/));
            T.Show(_ri.Peek(/*[srip*/T.I(Set())/*]srip*/));
            T.Show(this.Add(/*[sthis*/T.I(SetAlias(ref me))/*]sthis*/));
            Frozen(ref me);
            T.Show(base.Equals(/*[sbase*/T.O(this)/*]sbase*/));
            T.Show(base.GetHashCode() == /*[shash*/T.I(base.GetHashCode())/*]shash*/);
        }
        readonly void Frozen(ref Self me)
        {
            T.Show(Add(/*[zadd*/T.I(SetAlias(ref me))/*]zadd*/));
            T.Show(Peek(/*[zpeek*/T.I(SetAlias(ref me))/*]zpeek*/));
            T.Show(_in.Add(/*[zin*/T.I(SetAlias(ref me))/*]zin*/));
            T.Show(_in.Peek(/*[zinp*/T.I(SetAlias(ref me))/*]zinp*/));
            T.Show(_ri.Peek(/*[zrip*/T.I(SetAlias(ref me))/*]zrip*/));
        }
    }
}

// ATTACK fro -
// ATTACK fmut -
// ATTACK frpa -
// ATTACK fmpa -
// ATTACK fmpb -
// ATTACK fmpc -
// ATTACK fst -
// ATTACK fsr -
// ATTACK la -
// ATTACK lb -
// ATTACK lbp -
// ATTACK lc -
// ATTACK lai -
// ATTACK lbi -
// ATTACK lbs -
// ATTACK lap -
// ATTACK lapc -
// ATTACK lais -
// ATTACK lav -
// ATTACK lqb -
// ATTACK lqa -
// ATTACK lev -
// ATTACK ihas -
// ATTACK ifmt -
// ATTACK ieq -
// ATTACK icmp -
// ATTACK ipeq -
// ATTACK iseq -
// ATTACK iint -
// ATTACK iintf -
// ATTACK idate -
// ATTACK ikv -
// ATTACK xval -
// ATTACK xref -
// ATTACK xin -
// ATTACK xrefs -
// ATTACK xins -
// ATTACK xinv -
// ATTACK xbox -
// ATTACK xparen -
// ATTACK cfe -
// ATTACK carr -
// ATTACK crr -
// ATTACK crw -
// ATTACK crwp -
// ATTACK cus -
// ATTACK ccon -
// ATTACK mla -
// ATTACK mlb -
// ATTACK mlbp -
// ATTACK gen -
// ATTACK geneq -
// ATTACK ngv -
// ATTACK neq -
// ATTACK nval -
// ATTACK ncond -
// ATTACK aa -
// ATTACK ab -
// ATTACK abp -
// ATTACK aai -
// ATTACK aqb -
// ATTACK aqa -
// ATTACK ya -
// ATTACK yb -
// ATTACK pin -
// ATTACK pval -
// ATTACK ppb -
// ATTACK ta -
// ATTACK tb -
// ATTACK sadd -
// ATTACK speek -
// ATTACK sin -
// ATTACK sri -
// ATTACK srip -
// ATTACK sthis -
// ATTACK sbase -
// ATTACK shash -
// ATTACK zadd -
// ATTACK zpeek -
// ATTACK zin -
// ATTACK zinp -
// ATTACK zrip -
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
        var /*@fro*/v_fro = T.I(Swap());
        T.Show(_ro.Add(v_fro));
        var /*@fmut*/v_fmut = T.I(Swap());
        T.Show(_mut.Add(v_fmut));
        var /*@frpa*/v_frpa = T.I(Swap());
        T.Show(_rp.A.Add(v_frpa));
        var /*@fmpa*/v_fmpa = T.I(Swap());
        T.Show(_mp.A.Add(v_fmpa));
        var /*@fmpb*/v_fmpb = T.I(Swap());
        T.Show(_mp.B.Add(v_fmpb));
        var /*@fmpc*/v_fmpc = T.I(Swap());
        T.Show(_mp.C.Peek(v_fmpc));
        var /*@fst*/v_fst = T.I(Swap());
        T.Show(_s.Add(v_fst));
        var /*@fsr*/v_fsr = T.I(Swap());
        T.Show(_sr.Add(v_fsr));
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
        var /*@la*/v_la = T.I(Swap());
        T.Show(p.A.Add(v_la));
        var /*@lb*/v_lb = T.I(Swap());
        T.Show(p.B.Add(v_lb));
        var /*@lbp*/v_lbp = T.I(Swap());
        T.Show(p.B.Peek(v_lbp));
        var /*@lc*/v_lc = T.I(Swap());
        T.Show(p.C.Peek(v_lc));
        var /*@lai*/v_lai = T.I(Swap());
        T.Show(p.A[v_lai]);
        var /*@lbi*/v_lbi = T.I(Swap());
        T.Show(p.B[v_lbi]);
        var /*@lbs*/v_lbs = T.S(Swap() + "s");
        T.Show(p.B[v_lbs]);
        var /*@lap*/v_lap = T.I(Swap());
        p.A.Prop = v_lap;
        T.Show(p.A.V);
        var /*@lapc*/v_lapc = T.I(Swap());
        p.A.Prop += v_lapc;
        T.Show(p.A.V);
        var /*@lais*/v_lais = T.I(Swap());
        p.A[2] = v_lais;
        T.Show(p.A.V);
        var /*@lav*/v_lav = T.I(Swap());
        p.A.V = v_lav;
        T.Show(p.A.V + "," + p.B.V);
        var q = new Pair(1);
        var /*@lqb*/v_lqb = T.I(5);
        var /*@lqa*/v_lqa = T.I(6);
        T.Show(q.B.Add(v_lqb) + q.A.Add(v_lqa));
        var /*@lev*/v_lev = T.Id<Action>(() => T.Show("ev"));
        q.A.Ev += v_lev;
        q.A.Ev();
    }
    static void Inherited()
    {
        var e = E1.A;
        E1 Set(E1 v) { e = v; return E1.B; }
        var /*@ihas*/v_ihas = T.Id(Set(E1.B));
        T.Show(e.HasFlag(v_ihas));
        string Fmt(string f) { e = E1.None; return f; }
        var /*@ifmt*/v_ifmt = T.S(Fmt("G"));
        T.Show(e.ToString(v_ifmt));
        e = E1.A;
        var /*@ieq*/v_ieq = T.O(Set(E1.B));
        T.Show(e.Equals(v_ieq));
        e = E1.A;
        var /*@icmp*/v_icmp = T.O(Set(E1.B));
        T.Show(e.CompareTo(v_icmp));
        var p = new Plain { V = 1 };
        object Chg() { var old = p; p = new Plain { V = 2 }; return old; }
        var /*@ipeq*/v_ipeq = T.O(Chg());
        T.Show(p.Equals(v_ipeq));
        var s = new St(1);
        object Chs() { var old = s; s = new St(2); return old; }
        var /*@iseq*/v_iseq = T.O(Chs());
        T.Show(s.Equals(v_iseq));
        T.Show(s.V);
        var i = 5;
        int Chi() { i = 9; return 5; }
        var /*@iint*/v_iint = T.I(Chi());
        T.Show(i.CompareTo(v_iint));
        i = 5;
        string Chf() { i = 9; return "x4"; }
        var /*@iintf*/v_iintf = T.S(Chf());
        T.Show(i.ToString(v_iintf));
        var d = new DateTime(2020, 1, 1);
        int Chd() { d = new DateTime(2030, 1, 1); return 1; }
        var /*@idate*/v_idate = T.I(Chd());
        T.Show(d.AddDays(v_idate).Year);
        var g = new KeyValuePair<int, int>(1, 2);
        object Chg2() { var old = g; g = new KeyValuePair<int, int>(3, 4); return old; }
        var /*@ikv*/v_ikv = T.O(Chg2());
        T.Show(g.Equals(v_ikv));
    }
    static void Extensions()
    {
        var s = new St(1);
        int Set() { s = new St(s.V + 10); return 1; }
        var /*@xval*/v_xval = T.I(Set());
        T.Show(s.ByValue(v_xval));
        var /*@xref*/v_xref = T.I(Set());
        T.Show(s.ByRef(v_xref));
        var /*@xin*/v_xin = T.I(Set());
        T.Show(s.ByIn(v_xin));
        var /*@xrefs*/v_xrefs = T.I(Set());
        T.Show(Ext.ByRef(ref s, v_xrefs));
        var /*@xins*/v_xins = T.I(Set());
        T.Show(Ext.ByIn(in s, v_xins));
        var /*@xinv*/v_xinv = T.I(Set());
        T.Show(Ext.ByIn(s, v_xinv));
        var /*@xbox*/v_xbox = T.I(Set());
        T.Show(((IAdd)s).Add(v_xbox));
        var /*@xparen*/v_xparen = T.I(Set());
        T.Show((s).Add(v_xparen));
    }
    static void Copies()
    {
        foreach (var f in new[] { new St(1), new St(2) })
        {
            var /*@cfe*/v_cfe = T.I(f.Bump());
            T.Show(f.Add(v_cfe));
            T.Show(f.V);
        }
        var arr = new[] { new St(1), new St(2) };
        int k = 0;
        int Next() { arr[k] = new St(30); k++; return 1; }
        var /*@carr*/v_carr = T.I(Next());
        T.Show(arr[k].Add(v_carr));
        T.Show(arr[0].V + "," + arr[1].V);
        ref readonly St rr = ref arr[1];
        int Set1() { arr[1] = new St(80); return 1; }
        var /*@crr*/v_crr = T.I(Set1());
        T.Show(rr.Add(v_crr));
        ref St rw = ref arr[1];
        var /*@crw*/v_crw = T.I(Set1());
        T.Show(rw.Add(v_crw));
        var /*@crwp*/v_crwp = T.I(Set1());
        rw.Prop = v_crwp;
        T.Show(rw.V);
        using var u = new Dis { V = 1 };
        var /*@cus*/v_cus = T.I(u.Up(3));
        T.Show(u.Up(v_cus));
        const E1 c = E1.A;
        var /*@ccon*/v_ccon = T.Id(E1.A);
        T.Show(c.HasFlag(v_ccon));
    }
    struct Dis : IDisposable { public int V; public int Up(int n) => V += n; public void Dispose() => T.Show("d" + V); }
    static void Lambdas()
    {
        var p = new Pair(10);
        int Swap() { p = new Pair(p.A.V + 10); return 1; }
        Action a = () =>
        {
            var /*@mla*/v_mla = T.I(Swap());
            T.Show(p.A.Add(v_mla));
            var /*@mlb*/v_mlb = T.I(Swap());
            T.Show(p.B.Add(v_mlb));
            var /*@mlbp*/v_mlbp = T.I(Swap());
            T.Show(p.B.Peek(v_mlbp));
        };
        a();
    }
    static void Gen<T1>(T1 t) where T1 : struct, IAdd
    {
        int Set() { t.Add(100); return 1; }
        var /*@gen*/v_gen = T.I(Set());
        T.Show(t.Add(v_gen));
        var /*@geneq*/v_geneq = T.O(Set());
        T.Show(t.Equals(v_geneq));
    }
    static void Nullables()
    {
        int? n = null;
        int Set() { n = 5; return 1; }
        var /*@ngv*/v_ngv = T.I(Set());
        T.Show(n.GetValueOrDefault(v_ngv));
        n = null;
        var /*@neq*/v_neq = T.O(Set());
        T.Show(n.Equals(v_neq));
        St? s = new St(1);
        int Set2() { s = new St(9); return 1; }
        var /*@nval*/v_nval = T.I(Set2());
        T.Show(s.Value.Add(v_nval));
        var /*@ncond*/v_ncond = T.I(Set2());
        T.Show(s?.Add(v_ncond));
    }
    static async Task<int> Later(int v) { await Task.Yield(); return v; }
    static async Task Async()
    {
        var p = new Pair(10);
        async Task<int> Swap() { await Task.Yield(); p = new Pair(p.A.V + 30); return 1; }
        var /*@aa*/v_aa = await Swap();
        T.Show(p.A.Add(v_aa));
        var /*@ab*/v_ab = await Swap();
        T.Show(p.B.Add(v_ab));
        var /*@abp*/v_abp = await Swap();
        T.Show(p.B.Peek(v_abp));
        var /*@aai*/v_aai = T.I(await Swap());
        T.Show(p.A.Add(v_aai));
        var q = new Pair(1);
        var /*@aqb*/v_aqb = await Later(3);
        T.Show(q.B.Add(v_aqb));
        var /*@aqa*/v_aqa = await Later(3);
        T.Show(q.A.Add(v_aqa) + q.A.V);
    }
    static IEnumerable<int> Iter()
    {
        var p = new Pair(10);
        int Swap() { p = new Pair(p.A.V + 30); return 1; }
        var /*@ya*/v_ya = T.I(Swap());
        yield return p.A.Add(v_ya);
        var /*@yb*/v_yb = T.I(Swap());
        yield return p.B.Add(v_yb);
    }
    static void Params(in St i, St v, Pair p)
    {
        var /*@pin*/v_pin = T.I(5);
        T.Show(i.Add(v_pin));
        var /*@pval*/v_pval = T.I(v.Bump());
        T.Show(v.Add(v_pval));
        int Swap() { p = new Pair(90); return 1; }
        var /*@ppb*/v_ppb = T.I(Swap());
        T.Show(p.B.Add(v_ppb));
    }
    static void Tuples()
    {
        var t = (A: new St(1), B: 2);
        int Swap() { t = (new St(20), 5); return 1; }
        var /*@ta*/v_ta = T.I(Swap());
        T.Show(t.A.Add(v_ta));
        var /*@tb*/v_tb = T.I(Swap());
        T.Show(t.CompareTo2(v_tb));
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
            var /*@sadd*/v_sadd = T.I(Set());
            T.Show(Add(v_sadd));
            var /*@speek*/v_speek = T.I(Set());
            T.Show(Peek(v_speek));
            var /*@sin*/v_sin = T.I(Set());
            T.Show(_in.Add(v_sin));
            var /*@sri*/v_sri = T.I(Set());
            T.Show(_ri.Add(v_sri));
            var /*@srip*/v_srip = T.I(Set());
            T.Show(_ri.Peek(v_srip));
            var /*@sthis*/v_sthis = T.I(SetAlias(ref me));
            T.Show(this.Add(v_sthis));
            Frozen(ref me);
            var /*@sbase*/v_sbase = T.O(this);
            T.Show(base.Equals(v_sbase));
            var /*@shash*/v_shash = T.I(base.GetHashCode());
            T.Show(base.GetHashCode() == v_shash);
        }
        readonly void Frozen(ref Self me)
        {
            var /*@zadd*/v_zadd = T.I(SetAlias(ref me));
            T.Show(Add(v_zadd));
            var /*@zpeek*/v_zpeek = T.I(SetAlias(ref me));
            T.Show(Peek(v_zpeek));
            var /*@zin*/v_zin = T.I(SetAlias(ref me));
            T.Show(_in.Add(v_zin));
            var /*@zinp*/v_zinp = T.I(SetAlias(ref me));
            T.Show(_in.Peek(v_zinp));
            var /*@zrip*/v_zrip = T.I(SetAlias(ref me));
            T.Show(_ri.Peek(v_zrip));
        }
    }
}

// ATTACK zrip -
// ATTACK zinp -
// ATTACK zin -
// ATTACK zpeek -
// ATTACK zadd -
// ATTACK shash -
// ATTACK sbase -
// ATTACK sthis -
// ATTACK srip -
// ATTACK sri -
// ATTACK sin -
// ATTACK speek -
// ATTACK sadd -
// ATTACK tb -
// ATTACK ta -
// ATTACK ppb -
// ATTACK pval -
// ATTACK pin -
// ATTACK yb -
// ATTACK ya -
// ATTACK aai -
// ATTACK ncond -
// ATTACK nval -
// ATTACK neq -
// ATTACK ngv -
// ATTACK geneq -
// ATTACK gen -
// ATTACK mlbp -
// ATTACK mlb -
// ATTACK mla -
// ATTACK cus -
// ATTACK crwp -
// ATTACK crw -
// ATTACK crr -
// ATTACK carr -
// ATTACK cfe -
// ATTACK xparen -
// ATTACK xbox -
// ATTACK xinv -
// ATTACK xins -
// ATTACK xrefs -
// ATTACK xin -
// ATTACK xref -
// ATTACK xval -
// ATTACK ikv -
// ATTACK idate -
// ATTACK iintf -
// ATTACK iint -
// ATTACK iseq -
// ATTACK ipeq -
// ATTACK icmp -
// ATTACK ieq -
// ATTACK ifmt -
// ATTACK lqb -
// ATTACK lqa -
// ATTACK lav -
// ATTACK lais -
// ATTACK lapc -
// ATTACK lap -
// ATTACK lbs -
// ATTACK lbi -
// ATTACK lai -
// ATTACK lc -
// ATTACK lbp -
// ATTACK lb -
// ATTACK la -
// ATTACK fsr -
// ATTACK fst -
// ATTACK fmpc -
// ATTACK fmpb -
// ATTACK fmpa -
// ATTACK frpa -
// ATTACK fmut -
// ATTACK fro -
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
        T.Show(_ro.Add(T./*@fro*/I(Swap())));
        T.Show(_mut.Add(T./*@fmut*/I(Swap())));
        T.Show(_rp.A.Add(T./*@frpa*/I(Swap())));
        T.Show(_mp.A.Add(T./*@fmpa*/I(Swap())));
        T.Show(_mp.B.Add(T./*@fmpb*/I(Swap())));
        T.Show(_mp.C.Peek(T./*@fmpc*/I(Swap())));
        T.Show(_s.Add(T./*@fst*/I(Swap())));
        T.Show(_sr.Add(T./*@fsr*/I(Swap())));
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
        T.Show(p.A.Add(T./*@la*/I(Swap())));
        T.Show(p.B.Add(T./*@lb*/I(Swap())));
        T.Show(p.B.Peek(T./*@lbp*/I(Swap())));
        T.Show(p.C.Peek(T./*@lc*/I(Swap())));
        T.Show(p.A[T./*@lai*/I(Swap())]);
        T.Show(p.B[T./*@lbi*/I(Swap())]);
        T.Show(p.B[T./*@lbs*/S(Swap() + "s")]);
        p.A.Prop = T./*@lap*/I(Swap());
        T.Show(p.A.V);
        p.A.Prop += T./*@lapc*/I(Swap());
        T.Show(p.A.V);
        p.A[2] = T./*@lais*/I(Swap());
        T.Show(p.A.V);
        p.A.V = T./*@lav*/I(Swap());
        T.Show(p.A.V + "," + p.B.V);
        var q = new Pair(1);
        T.Show(q.B.Add(T./*@lqb*/I(5)) + q.A.Add(T./*@lqa*/I(6)));
        q.A.Ev += T.Id<Action>(() => T.Show("ev"));
        q.A.Ev();
    }
    static void Inherited()
    {
        var e = E1.A;
        E1 Set(E1 v) { e = v; return E1.B; }
        T.Show(e.HasFlag(T.Id(Set(E1.B))));
        string Fmt(string f) { e = E1.None; return f; }
        T.Show(e.ToString(T./*@ifmt*/S(Fmt("G"))));
        e = E1.A;
        T.Show(e.Equals(T./*@ieq*/O(Set(E1.B))));
        e = E1.A;
        T.Show(e.CompareTo(T./*@icmp*/O(Set(E1.B))));
        var p = new Plain { V = 1 };
        object Chg() { var old = p; p = new Plain { V = 2 }; return old; }
        T.Show(p.Equals(T./*@ipeq*/O(Chg())));
        var s = new St(1);
        object Chs() { var old = s; s = new St(2); return old; }
        T.Show(s.Equals(T./*@iseq*/O(Chs())));
        T.Show(s.V);
        var i = 5;
        int Chi() { i = 9; return 5; }
        T.Show(i.CompareTo(T./*@iint*/I(Chi())));
        i = 5;
        string Chf() { i = 9; return "x4"; }
        T.Show(i.ToString(T./*@iintf*/S(Chf())));
        var d = new DateTime(2020, 1, 1);
        int Chd() { d = new DateTime(2030, 1, 1); return 1; }
        T.Show(d.AddDays(T./*@idate*/I(Chd())).Year);
        var g = new KeyValuePair<int, int>(1, 2);
        object Chg2() { var old = g; g = new KeyValuePair<int, int>(3, 4); return old; }
        T.Show(g.Equals(T./*@ikv*/O(Chg2())));
    }
    static void Extensions()
    {
        var s = new St(1);
        int Set() { s = new St(s.V + 10); return 1; }
        T.Show(s.ByValue(T./*@xval*/I(Set())));
        T.Show(s.ByRef(T./*@xref*/I(Set())));
        T.Show(s.ByIn(T./*@xin*/I(Set())));
        T.Show(Ext.ByRef(ref s, T./*@xrefs*/I(Set())));
        T.Show(Ext.ByIn(in s, T./*@xins*/I(Set())));
        T.Show(Ext.ByIn(s, T./*@xinv*/I(Set())));
        T.Show(((IAdd)s).Add(T./*@xbox*/I(Set())));
        T.Show((s).Add(T./*@xparen*/I(Set())));
    }
    static void Copies()
    {
        foreach (var f in new[] { new St(1), new St(2) })
        {
            T.Show(f.Add(T./*@cfe*/I(f.Bump())));
            T.Show(f.V);
        }
        var arr = new[] { new St(1), new St(2) };
        int k = 0;
        int Next() { arr[k] = new St(30); k++; return 1; }
        T.Show(arr[k].Add(T./*@carr*/I(Next())));
        T.Show(arr[0].V + "," + arr[1].V);
        ref readonly St rr = ref arr[1];
        int Set1() { arr[1] = new St(80); return 1; }
        T.Show(rr.Add(T./*@crr*/I(Set1())));
        ref St rw = ref arr[1];
        T.Show(rw.Add(T./*@crw*/I(Set1())));
        rw.Prop = T./*@crwp*/I(Set1());
        T.Show(rw.V);
        using var u = new Dis { V = 1 };
        T.Show(u.Up(T./*@cus*/I(u.Up(3))));
        const E1 c = E1.A;
        T.Show(c.HasFlag(T.Id(E1.A)));
    }
    struct Dis : IDisposable { public int V; public int Up(int n) => V += n; public void Dispose() => T.Show("d" + V); }
    static void Lambdas()
    {
        var p = new Pair(10);
        int Swap() { p = new Pair(p.A.V + 10); return 1; }
        Action a = () =>
        {
            T.Show(p.A.Add(T./*@mla*/I(Swap())));
            T.Show(p.B.Add(T./*@mlb*/I(Swap())));
            T.Show(p.B.Peek(T./*@mlbp*/I(Swap())));
        };
        a();
    }
    static void Gen<T1>(T1 t) where T1 : struct, IAdd
    {
        int Set() { t.Add(100); return 1; }
        T.Show(t.Add(T./*@gen*/I(Set())));
        T.Show(t.Equals(T./*@geneq*/O(Set())));
    }
    static void Nullables()
    {
        int? n = null;
        int Set() { n = 5; return 1; }
        T.Show(n.GetValueOrDefault(T./*@ngv*/I(Set())));
        n = null;
        T.Show(n.Equals(T./*@neq*/O(Set())));
        St? s = new St(1);
        int Set2() { s = new St(9); return 1; }
        T.Show(s.Value.Add(T./*@nval*/I(Set2())));
        T.Show(s?.Add(T./*@ncond*/I(Set2())));
    }
    static async Task<int> Later(int v) { await Task.Yield(); return v; }
    static async Task Async()
    {
        var p = new Pair(10);
        async Task<int> Swap() { await Task.Yield(); p = new Pair(p.A.V + 30); return 1; }
        T.Show(p.A.Add(await Swap()));
        T.Show(p.B.Add(await Swap()));
        T.Show(p.B.Peek(await Swap()));
        T.Show(p.A.Add(T./*@aai*/I(await Swap())));
        var q = new Pair(1);
        T.Show(q.B.Add(await Later(3)));
        T.Show(q.A.Add(await Later(3)) + q.A.V);
    }
    static IEnumerable<int> Iter()
    {
        var p = new Pair(10);
        int Swap() { p = new Pair(p.A.V + 30); return 1; }
        yield return p.A.Add(T./*@ya*/I(Swap()));
        yield return p.B.Add(T./*@yb*/I(Swap()));
    }
    static void Params(in St i, St v, Pair p)
    {
        T.Show(i.Add(T./*@pin*/I(5)));
        T.Show(v.Add(T./*@pval*/I(v.Bump())));
        int Swap() { p = new Pair(90); return 1; }
        T.Show(p.B.Add(T./*@ppb*/I(Swap())));
    }
    static void Tuples()
    {
        var t = (A: new St(1), B: 2);
        int Swap() { t = (new St(20), 5); return 1; }
        T.Show(t.A.Add(T./*@ta*/I(Swap())));
        T.Show(t.CompareTo2(T./*@tb*/I(Swap())));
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
            T.Show(Add(T./*@sadd*/I(Set())));
            T.Show(Peek(T./*@speek*/I(Set())));
            T.Show(_in.Add(T./*@sin*/I(Set())));
            T.Show(_ri.Add(T./*@sri*/I(Set())));
            T.Show(_ri.Peek(T./*@srip*/I(Set())));
            T.Show(this.Add(T./*@sthis*/I(SetAlias(ref me))));
            Frozen(ref me);
            T.Show(base.Equals(T./*@sbase*/O(this)));
            T.Show(base.GetHashCode() == T./*@shash*/I(base.GetHashCode()));
        }
        readonly void Frozen(ref Self me)
        {
            T.Show(Add(T./*@zadd*/I(SetAlias(ref me))));
            T.Show(Peek(T./*@zpeek*/I(SetAlias(ref me))));
            T.Show(_in.Add(T./*@zin*/I(SetAlias(ref me))));
            T.Show(_in.Peek(T./*@zinp*/I(SetAlias(ref me))));
            T.Show(_ri.Peek(T./*@zrip*/I(SetAlias(ref me))));
        }
    }
}

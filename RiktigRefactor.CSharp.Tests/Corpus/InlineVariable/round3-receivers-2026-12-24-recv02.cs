// ATTACK rocls_idx -
// ATTACK rocls_eq -
// ATTACK rocls_ext -
// ATTACK rocls_fmt -
// ATTACK rocls_iface -
// ATTACK rocls_cmp -
// ATTACK par_get -
// ATTACK par_roget -
// ATTACK par_idx -
// ATTACK par_eq -
// ATTACK par_ext -
// ATTACK par_refext -
// ATTACK par_fmt -
// ATTACK par_iface -
// ATTACK par_setidx -
// ATTACK par_cmp -
// ATTACK inp_get -
// ATTACK inp_roget -
// ATTACK inp_idx -
// ATTACK inp_eq -
// ATTACK inp_ext -
// ATTACK inp_fmt -
// ATTACK inp_iface -
// ATTACK inp_cmp -
// ATTACK refp_get -
// ATTACK refp_roget -
// ATTACK refp_idx -
// ATTACK refp_eq -
// ATTACK refp_ext -
// ATTACK refp_refext -
using System;
interface IGet { int Get(int x); }
struct Inner : IGet, IFormattable, IComparable<int>
{
    public int N;
    public int Get(int x) => N * 10 + x;
    public readonly int RoGet(int x) => N * 10 + x;
    public int this[int i] { get => N * 100 + i; set => N += 1000; }
    public string ToString(string? f, IFormatProvider? p) => "fmt" + N;
    public int CompareTo(int other) => N * 7 + other;
}
readonly record struct RR(int N)
{
    public int Get(int x) => N * 10 + x;
    public int RoGet(int x) => N * 10 + x;
    public int this[int i] => N * 100 + i;
    public string ToString(string? f, IFormatProvider? p) => "fmt" + N;
    public int CompareTo(int other) => N * 7 + other;
}
struct Outer { public readonly Inner In; public Outer(int n) { In = new Inner { N = n }; } }
struct Holder { public Inner In; public Holder(int n) { In = new Inner { N = n }; } }
struct H2 { public Holder H; public H2(int n) { H = new Holder(n); } }
struct O2 { public Outer O; public O2(int n) { O = new Outer(n); } }
class HoldC { public Inner In = new Inner { N = 1 }; }
static class Ext
{
    public static int ExtGet(this Inner i, int x) => i.N * 10 + x;
    public static int RefGet(ref this Inner i, int x) => i.N * 10 + x;
    public static int ExtGet(this RR i, int x) => i.N * 10 + x;
}
class K
{
    public static Inner Glob = new Inner { N = 1 };
    Inner _st = new Inner { N = 1 }; readonly Inner _rst = new Inner { N = 1 }; HoldC _hold = new HoldC(); Inner _p = new Inner { N = 1 };
    Inner PropS => _p;
    static void W(object? o) { Console.Write($"W({o}) "); }
    static int Gen<T>(T t, int x) where T : IGet => t.Get(x);
    void T_rocls_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rocls_idx*/v = LB();
            W(_rst[v]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rocls_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rocls_eq*/v = LB();
            W(_rst.Equals((object)v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rocls_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rocls_ext*/v = LB();
            W(_rst.ExtGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rocls_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rocls_fmt*/v = LB();
            W(_rst.ToString(v > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rocls_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rocls_iface*/v = LB();
            W(Gen(_rst, v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rocls_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rocls_cmp*/v = LB();
            W(_rst.CompareTo(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_par_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@par_get*/v = LB();
            W(ps.Get(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_par_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@par_roget*/v = LB();
            W(ps.RoGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_par_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@par_idx*/v = LB();
            W(ps[v]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_par_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@par_eq*/v = LB();
            W(ps.Equals((object)v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_par_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@par_ext*/v = LB();
            W(ps.ExtGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_par_refext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@par_refext*/v = LB();
            W(ps.RefGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_par_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@par_fmt*/v = LB();
            W(ps.ToString(v > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_par_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@par_iface*/v = LB();
            W(Gen(ps, v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_par_setidx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@par_setidx*/v = LB();
            ps[v] = 3;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_par_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@par_cmp*/v = LB();
            W(ps.CompareTo(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_inp_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@inp_get*/v = LB();
            W(pin.Get(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_inp_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@inp_roget*/v = LB();
            W(pin.RoGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_inp_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@inp_idx*/v = LB();
            W(pin[v]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_inp_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@inp_eq*/v = LB();
            W(pin.Equals((object)v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_inp_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@inp_ext*/v = LB();
            W(pin.ExtGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_inp_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@inp_fmt*/v = LB();
            W(pin.ToString(v > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_inp_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@inp_iface*/v = LB();
            W(Gen(pin, v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_inp_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@inp_cmp*/v = LB();
            W(pin.CompareTo(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refp_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refp_get*/v = LB();
            W(pr.Get(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refp_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refp_roget*/v = LB();
            W(pr.RoGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refp_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refp_idx*/v = LB();
            W(pr[v]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refp_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refp_eq*/v = LB();
            W(pr.Equals((object)v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refp_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refp_ext*/v = LB();
            W(pr.ExtGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refp_refext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refp_refext*/v = LB();
            W(pr.RefGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    static void Main()
    {
        Glob = new Inner { N = 1 };
        new K().T_rocls_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rocls_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rocls_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rocls_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rocls_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rocls_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_par_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_par_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_par_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_par_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_par_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_par_refext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_par_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_par_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_par_setidx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_par_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_inp_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_inp_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_inp_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_inp_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_inp_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_inp_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_inp_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_inp_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refp_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refp_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refp_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refp_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refp_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refp_refext(new Inner { N = 1 }, in Glob, ref Glob);
    }
}

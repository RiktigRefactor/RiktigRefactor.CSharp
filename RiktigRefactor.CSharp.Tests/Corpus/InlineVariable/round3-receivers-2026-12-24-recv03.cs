// ATTACK refp_fmt -
// ATTACK refp_iface -
// ATTACK refp_setidx -
// ATTACK refp_cmp -
// ATTACK refl_get -
// ATTACK refl_roget -
// ATTACK refl_idx -
// ATTACK refl_eq -
// ATTACK refl_ext -
// ATTACK refl_refext -
// ATTACK refl_fmt -
// ATTACK refl_iface -
// ATTACK refl_setidx -
// ATTACK refl_cmp -
// ATTACK nul_get -
// ATTACK nul_roget -
// ATTACK nul_idx -
// ATTACK nul_eq -
// ATTACK nul_ext -
// ATTACK nul_fmt -
// ATTACK nul_iface -
// ATTACK nul_cmp -
// ATTACK nest_get -
// ATTACK nest_roget -
// ATTACK nest_idx -
// ATTACK nest_eq -
// ATTACK nest_ext -
// ATTACK nest_refext -
// ATTACK nest_fmt -
// ATTACK nest_iface -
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
    void T_refp_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refp_fmt*/v = LB();
            W(pr.ToString(v > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refp_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refp_iface*/v = LB();
            W(Gen(pr, v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refp_setidx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refp_setidx*/v = LB();
            pr[v] = 3;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refp_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refp_cmp*/v = LB();
            W(pr.CompareTo(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refl_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refl_get*/v = LB();
            W(rl.Get(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refl_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refl_roget*/v = LB();
            W(rl.RoGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refl_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refl_idx*/v = LB();
            W(rl[v]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refl_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refl_eq*/v = LB();
            W(rl.Equals((object)v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refl_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refl_ext*/v = LB();
            W(rl.ExtGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refl_refext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refl_refext*/v = LB();
            W(rl.RefGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refl_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refl_fmt*/v = LB();
            W(rl.ToString(v > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refl_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refl_iface*/v = LB();
            W(Gen(rl, v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refl_setidx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refl_setidx*/v = LB();
            rl[v] = 3;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_refl_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@refl_cmp*/v = LB();
            W(rl.CompareTo(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nul_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nul_get*/v = LB();
            W(nq.Value.Get(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nul_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nul_roget*/v = LB();
            W(nq.Value.RoGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nul_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nul_idx*/v = LB();
            W(nq.Value[v]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nul_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nul_eq*/v = LB();
            W(nq.Value.Equals((object)v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nul_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nul_ext*/v = LB();
            W(nq.Value.ExtGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nul_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nul_fmt*/v = LB();
            W(nq.Value.ToString(v > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nul_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nul_iface*/v = LB();
            W(Gen(nq.Value, v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nul_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nul_cmp*/v = LB();
            W(nq.Value.CompareTo(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nest_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nest_get*/v = LB();
            W(h2.H.In.Get(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nest_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nest_roget*/v = LB();
            W(h2.H.In.RoGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nest_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nest_idx*/v = LB();
            W(h2.H.In[v]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nest_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nest_eq*/v = LB();
            W(h2.H.In.Equals((object)v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nest_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nest_ext*/v = LB();
            W(h2.H.In.ExtGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nest_refext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nest_refext*/v = LB();
            W(h2.H.In.RefGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nest_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nest_fmt*/v = LB();
            W(h2.H.In.ToString(v > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nest_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@nest_iface*/v = LB();
            W(Gen(h2.H.In, v));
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
        new K().T_refp_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refp_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refp_setidx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refp_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refl_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refl_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refl_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refl_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refl_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refl_refext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refl_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refl_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refl_setidx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_refl_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nul_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nul_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nul_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nul_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nul_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nul_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nul_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nul_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nest_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nest_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nest_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nest_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nest_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nest_refext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nest_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nest_iface(new Inner { N = 1 }, in Glob, ref Glob);
    }
}

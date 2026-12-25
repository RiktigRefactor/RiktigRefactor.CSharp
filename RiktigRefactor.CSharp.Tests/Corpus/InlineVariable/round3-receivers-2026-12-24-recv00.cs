// ATTACK loc_get -
// ATTACK loc_roget -
// ATTACK loc_idx -
// ATTACK loc_eq -
// ATTACK loc_ext -
// ATTACK loc_refext -
// ATTACK loc_fmt -
// ATTACK loc_iface -
// ATTACK loc_setidx -
// ATTACK loc_cmp -
// ATTACK rof_get -
// ATTACK rof_roget -
// ATTACK rof_idx -
// ATTACK rof_eq -
// ATTACK rof_ext -
// ATTACK rof_fmt -
// ATTACK rof_iface -
// ATTACK rof_cmp -
// ATTACK rwf_get -
// ATTACK rwf_roget -
// ATTACK rwf_idx -
// ATTACK rwf_eq -
// ATTACK rwf_ext -
// ATTACK rwf_refext -
// ATTACK rwf_fmt -
// ATTACK rwf_iface -
// ATTACK rwf_setidx -
// ATTACK rwf_cmp -
// ATTACK tup_get -
// ATTACK tup_roget -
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
    void T_loc_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@loc_get*/v = LB();
            W(ls.Get(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_loc_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@loc_roget*/v = LB();
            W(ls.RoGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_loc_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@loc_idx*/v = LB();
            W(ls[v]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_loc_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@loc_eq*/v = LB();
            W(ls.Equals((object)v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_loc_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@loc_ext*/v = LB();
            W(ls.ExtGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_loc_refext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@loc_refext*/v = LB();
            W(ls.RefGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_loc_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@loc_fmt*/v = LB();
            W(ls.ToString(v > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_loc_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@loc_iface*/v = LB();
            W(Gen(ls, v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_loc_setidx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@loc_setidx*/v = LB();
            ls[v] = 3;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_loc_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@loc_cmp*/v = LB();
            W(ls.CompareTo(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rof_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rof_get*/v = LB();
            W(o.In.Get(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rof_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rof_roget*/v = LB();
            W(o.In.RoGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rof_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rof_idx*/v = LB();
            W(o.In[v]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rof_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rof_eq*/v = LB();
            W(o.In.Equals((object)v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rof_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rof_ext*/v = LB();
            W(o.In.ExtGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rof_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rof_fmt*/v = LB();
            W(o.In.ToString(v > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rof_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rof_iface*/v = LB();
            W(Gen(o.In, v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rof_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rof_cmp*/v = LB();
            W(o.In.CompareTo(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rwf_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rwf_get*/v = LB();
            W(h.In.Get(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rwf_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rwf_roget*/v = LB();
            W(h.In.RoGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rwf_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rwf_idx*/v = LB();
            W(h.In[v]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rwf_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rwf_eq*/v = LB();
            W(h.In.Equals((object)v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rwf_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rwf_ext*/v = LB();
            W(h.In.ExtGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rwf_refext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rwf_refext*/v = LB();
            W(h.In.RefGet(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rwf_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rwf_fmt*/v = LB();
            W(h.In.ToString(v > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rwf_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rwf_iface*/v = LB();
            W(Gen(h.In, v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rwf_setidx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rwf_setidx*/v = LB();
            h.In[v] = 3;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rwf_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@rwf_cmp*/v = LB();
            W(h.In.CompareTo(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_tup_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@tup_get*/v = LB();
            W(tp.Item1.Get(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_tup_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            var /*@tup_roget*/v = LB();
            W(tp.Item1.RoGet(v));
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
        new K().T_loc_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_loc_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_loc_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_loc_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_loc_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_loc_refext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_loc_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_loc_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_loc_setidx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_loc_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rof_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rof_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rof_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rof_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rof_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rof_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rof_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rof_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rwf_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rwf_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rwf_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rwf_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rwf_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rwf_refext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rwf_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rwf_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rwf_setidx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rwf_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_tup_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_tup_roget(new Inner { N = 1 }, in Glob, ref Glob);
    }
}

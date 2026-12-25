// ATTACK refp_fmt V
// ATTACK refp_iface V
// ATTACK refp_setidx V
// ATTACK refp_cmp V
// ATTACK refl_get V
// ATTACK refl_roget V
// ATTACK refl_idx V
// ATTACK refl_eq V
// ATTACK refl_ext V
// ATTACK refl_refext V
// ATTACK refl_fmt V
// ATTACK refl_iface V
// ATTACK refl_setidx V
// ATTACK refl_cmp V
// ATTACK nul_get V
// ATTACK nul_roget V
// ATTACK nul_idx V
// ATTACK nul_eq V
// ATTACK nul_ext V
// ATTACK nul_fmt V
// ATTACK nul_iface V
// ATTACK nul_cmp V
// ATTACK nest_get V
// ATTACK nest_roget V
// ATTACK nest_idx V
// ATTACK nest_eq V
// ATTACK nest_ext V
// ATTACK nest_refext V
// ATTACK nest_fmt V
// ATTACK nest_iface V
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
            W(pr.ToString(/*[refp_fmt*/LB()/*]refp_fmt*/ > 0 ? "x" : "y", null));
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
            W(Gen(pr, /*[refp_iface*/LB()/*]refp_iface*/));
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
            pr[/*[refp_setidx*/LB()/*]refp_setidx*/] = 3;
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
            W(pr.CompareTo(/*[refp_cmp*/LB()/*]refp_cmp*/));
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
            W(rl.Get(/*[refl_get*/LB()/*]refl_get*/));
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
            W(rl.RoGet(/*[refl_roget*/LB()/*]refl_roget*/));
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
            W(rl[/*[refl_idx*/LB()/*]refl_idx*/]);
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
            W(rl.Equals((object)/*[refl_eq*/LB()/*]refl_eq*/));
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
            W(rl.ExtGet(/*[refl_ext*/LB()/*]refl_ext*/));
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
            W(rl.RefGet(/*[refl_refext*/LB()/*]refl_refext*/));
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
            W(rl.ToString(/*[refl_fmt*/LB()/*]refl_fmt*/ > 0 ? "x" : "y", null));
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
            W(Gen(rl, /*[refl_iface*/LB()/*]refl_iface*/));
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
            rl[/*[refl_setidx*/LB()/*]refl_setidx*/] = 3;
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
            W(rl.CompareTo(/*[refl_cmp*/LB()/*]refl_cmp*/));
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
            W(nq.Value.Get(/*[nul_get*/LB()/*]nul_get*/));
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
            W(nq.Value.RoGet(/*[nul_roget*/LB()/*]nul_roget*/));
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
            W(nq.Value[/*[nul_idx*/LB()/*]nul_idx*/]);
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
            W(nq.Value.Equals((object)/*[nul_eq*/LB()/*]nul_eq*/));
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
            W(nq.Value.ExtGet(/*[nul_ext*/LB()/*]nul_ext*/));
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
            W(nq.Value.ToString(/*[nul_fmt*/LB()/*]nul_fmt*/ > 0 ? "x" : "y", null));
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
            W(Gen(nq.Value, /*[nul_iface*/LB()/*]nul_iface*/));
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
            W(nq.Value.CompareTo(/*[nul_cmp*/LB()/*]nul_cmp*/));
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
            W(h2.H.In.Get(/*[nest_get*/LB()/*]nest_get*/));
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
            W(h2.H.In.RoGet(/*[nest_roget*/LB()/*]nest_roget*/));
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
            W(h2.H.In[/*[nest_idx*/LB()/*]nest_idx*/]);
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
            W(h2.H.In.Equals((object)/*[nest_eq*/LB()/*]nest_eq*/));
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
            W(h2.H.In.ExtGet(/*[nest_ext*/LB()/*]nest_ext*/));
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
            W(h2.H.In.RefGet(/*[nest_refext*/LB()/*]nest_refext*/));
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
            W(h2.H.In.ToString(/*[nest_fmt*/LB()/*]nest_fmt*/ > 0 ? "x" : "y", null));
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
            W(Gen(h2.H.In, /*[nest_iface*/LB()/*]nest_iface*/));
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

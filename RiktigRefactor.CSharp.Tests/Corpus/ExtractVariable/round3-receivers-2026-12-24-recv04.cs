// ATTACK nest_setidx V
// ATTACK nest_cmp V
// ATTACK ronest_get V
// ATTACK ronest_roget V
// ATTACK ronest_idx V
// ATTACK ronest_eq V
// ATTACK ronest_ext V
// ATTACK ronest_fmt V
// ATTACK ronest_iface V
// ATTACK ronest_cmp V
// ATTACK clsf_get V
// ATTACK clsf_roget V
// ATTACK clsf_idx V
// ATTACK clsf_eq V
// ATTACK clsf_ext V
// ATTACK clsf_refext V
// ATTACK clsf_fmt V
// ATTACK clsf_iface V
// ATTACK clsf_setidx V
// ATTACK clsf_cmp V
// ATTACK prop_get V
// ATTACK prop_roget V
// ATTACK prop_idx V
// ATTACK prop_eq V
// ATTACK prop_ext V
// ATTACK prop_fmt V
// ATTACK prop_iface V
// ATTACK prop_cmp V
// ATTACK rr_get V
// ATTACK rr_roget V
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
    void T_nest_setidx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            h2.H.In[/*[nest_setidx*/LB()/*]nest_setidx*/] = 3;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_nest_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(h2.H.In.CompareTo(/*[nest_cmp*/LB()/*]nest_cmp*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_ronest_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(o2.O.In.Get(/*[ronest_get*/LB()/*]ronest_get*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_ronest_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(o2.O.In.RoGet(/*[ronest_roget*/LB()/*]ronest_roget*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_ronest_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(o2.O.In[/*[ronest_idx*/LB()/*]ronest_idx*/]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_ronest_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(o2.O.In.Equals((object)/*[ronest_eq*/LB()/*]ronest_eq*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_ronest_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(o2.O.In.ExtGet(/*[ronest_ext*/LB()/*]ronest_ext*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_ronest_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(o2.O.In.ToString(/*[ronest_fmt*/LB()/*]ronest_fmt*/ > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_ronest_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(Gen(o2.O.In, /*[ronest_iface*/LB()/*]ronest_iface*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_ronest_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(o2.O.In.CompareTo(/*[ronest_cmp*/LB()/*]ronest_cmp*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_clsf_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(_hold.In.Get(/*[clsf_get*/LB()/*]clsf_get*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_clsf_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(_hold.In.RoGet(/*[clsf_roget*/LB()/*]clsf_roget*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_clsf_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(_hold.In[/*[clsf_idx*/LB()/*]clsf_idx*/]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_clsf_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(_hold.In.Equals((object)/*[clsf_eq*/LB()/*]clsf_eq*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_clsf_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(_hold.In.ExtGet(/*[clsf_ext*/LB()/*]clsf_ext*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_clsf_refext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(_hold.In.RefGet(/*[clsf_refext*/LB()/*]clsf_refext*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_clsf_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(_hold.In.ToString(/*[clsf_fmt*/LB()/*]clsf_fmt*/ > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_clsf_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(Gen(_hold.In, /*[clsf_iface*/LB()/*]clsf_iface*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_clsf_setidx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            _hold.In[/*[clsf_setidx*/LB()/*]clsf_setidx*/] = 3;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_clsf_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(_hold.In.CompareTo(/*[clsf_cmp*/LB()/*]clsf_cmp*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_prop_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(PropS.Get(/*[prop_get*/LB()/*]prop_get*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_prop_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(PropS.RoGet(/*[prop_roget*/LB()/*]prop_roget*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_prop_idx(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(PropS[/*[prop_idx*/LB()/*]prop_idx*/]);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_prop_eq(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(PropS.Equals((object)/*[prop_eq*/LB()/*]prop_eq*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_prop_ext(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(PropS.ExtGet(/*[prop_ext*/LB()/*]prop_ext*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_prop_fmt(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(PropS.ToString(/*[prop_fmt*/LB()/*]prop_fmt*/ > 0 ? "x" : "y", null));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_prop_iface(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(Gen(PropS, /*[prop_iface*/LB()/*]prop_iface*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_prop_cmp(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(PropS.CompareTo(/*[prop_cmp*/LB()/*]prop_cmp*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rr_get(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(rr.Get(/*[rr_get*/LB()/*]rr_get*/));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine();
    }
    void T_rr_roget(Inner ps, in Inner pin, ref Inner pr)
    {
        var ls = new Inner { N = 1 }; var o = new Outer(1); var h = new Holder(1); var tp = (new Inner { N = 1 }, 0); var sa = new[] { new Inner { N = 1 } }; Inner? nq = new Inner { N = 1 }; var h2 = new H2(1); var o2 = new O2(1); var rr = new RR(1);
        var sb = new[] { new Inner { N = 1 } };
        ref Inner rl = ref sb[0];
        int LB() { ls = new Inner { N = 2 }; o = new Outer(2); h = new Holder(2); tp = (new Inner { N = 2 }, 0); sa[0] = new Inner { N = 2 }; sa = new[] { new Inner { N = 2 } }; nq = new Inner { N = 2 }; h2 = new H2(2); o2 = new O2(2); rr = new RR(2); sb[0] = new Inner { N = 2 }; _st = new Inner { N = 2 }; _hold.In = new Inner { N = 2 }; _hold = new HoldC { In = new Inner { N = 2 } }; _p = new Inner { N = 2 }; ps = new Inner { N = 2 }; Glob = new Inner { N = 2 }; return 5; }
        try
        {
            W(rr.RoGet(/*[rr_roget*/LB()/*]rr_roget*/));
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
        new K().T_nest_setidx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_nest_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_ronest_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_ronest_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_ronest_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_ronest_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_ronest_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_ronest_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_ronest_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_ronest_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_clsf_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_clsf_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_clsf_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_clsf_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_clsf_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_clsf_refext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_clsf_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_clsf_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_clsf_setidx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_clsf_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_prop_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_prop_roget(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_prop_idx(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_prop_eq(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_prop_ext(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_prop_fmt(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_prop_iface(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_prop_cmp(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rr_get(new Inner { N = 1 }, in Glob, ref Glob);
        Glob = new Inner { N = 1 };
        new K().T_rr_roget(new Inner { N = 1 }, in Glob, ref Glob);
    }
}

// ATTACK a -
using System;

class W
{
    public bool V; public string N = "";
    public W(bool v, string n) { V = v; N = n; }
    public static bool operator true(W w) { Console.Write("T" + w.N + " "); return w.V; }
    public static bool operator false(W w) { Console.Write("F" + w.N + " "); return !w.V; }
    public static W operator &(W a, W b) { Console.Write("&" + a.N + b.N + " "); return new W(a.V & b.V, a.N + b.N); }
    public static W operator !(W a) { Console.Write("!" + a.N + " "); return new W(!a.V, "n" + a.N); }
}
class C
{
    public bool V; public string N = "";
    public C(bool v, string n) { V = v; N = n; }
    public static implicit operator bool(C c) { Console.Write("conv" + c.N + " "); return c.V; }
    public static C operator ==(C a, C b) { Console.Write("==" + " "); return new C(a.V == b.V, "eq"); }
    public static C operator !=(C a, C b) => new C(a.V != b.V, "ne");
    public override bool Equals(object? o) => false; public override int GetHashCode() => 0;
}
class P
{
    static bool A(bool v = true) { Console.Write("A "); return v; }
    static bool B(bool v = true) { Console.Write("B "); return v; }
    static W Wt(string n, bool v = true) => new W(v, n);
    static C Ct(string n, bool v = true) => new C(v, n);
    static dynamic D(object o) => o;
    static bool rf;
    static ref bool R(bool v) { Console.Write("R "); rf = v; return ref rf; }
    static bool G<T>(T v) where T : struct { Console.Write("G "); return v is true; }
    static T Id<T>(T v, T w) { return v; }
    static bool Io(out bool q, in bool v) { q = v; return true; }
    static unsafe void Main()
    {
        foreach (var f in new[] { true, false })
        foreach (var g in new[] { true, false })
        {
            bool? nb = g ? true : f ? false : null;
            try {
            /*@a*/if (A(f) && nb.GetValueOrDefault() && nb!.Value) Console.Write("body ");
            } catch (Exception e) { Console.Write(e.Message); }
            Console.WriteLine();
        }
    }
}

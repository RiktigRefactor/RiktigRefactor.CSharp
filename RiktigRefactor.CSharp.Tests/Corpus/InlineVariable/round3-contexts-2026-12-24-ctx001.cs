// ATTACK condacc_tick -
// ATTACK condacc_div0 -
// ATTACK condacc_k1 -
// ATTACK condacc_cF -
// ATTACK condacc_loc5 -
// ATTACK condacc_ro -
// ATTACK lam_tick -
// ATTACK lam_div0 -
// ATTACK lam_k1 -
// ATTACK lam_cF -
// ATTACK lam_loc5 -
// ATTACK lam_ro -
// ATTACK locfn_tick -
// ATTACK locfn_div0 -
// ATTACK locfn_k1 -
// ATTACK locfn_cF -
// ATTACK locfn_loc5 -
// ATTACK locfn_ro -
// ATTACK query_tick -
// ATTACK query_div0 -
// ATTACK query_k1 -
// ATTACK query_cF -
// ATTACK query_loc5 -
// ATTACK query_ro -
// ATTACK queryx_tick -
// ATTACK queryx_div0 -
// ATTACK queryx_k1 -
// ATTACK queryx_cF -
// ATTACK queryx_loc5 -
// ATTACK queryx_ro -
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
class Pt { public int X; public Pt() { Console.Write("Pt() "); } public Pt(int x) { Console.Write("Pt(x) "); X = x; } public override string ToString() { Console.Write("Pt.ToString "); return "pt"; } }
class Bag : IEnumerable<int> { public int Count; public Bag() { Console.Write("Bag() "); } public void Add(int x) { Count++; } public IEnumerator<int> GetEnumerator() => new List<int>().GetEnumerator(); IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
class Res : IDisposable { public Res(int x) { Console.Write("Res() "); } public void Dispose() { Console.Write("Dispose "); } }
record R(int A) { protected R(R o) { Console.Write("copy "); A = o.A; } }
class Bx { public int F = 1; }
class St { public static int Fld = Init(); public int V; static int Init() { Console.Write("St.cctor "); return 1; } public St(int v) { V = v; } public static int Make(int v) => v; }
class K
{
    readonly int _ro = 3; Bx _c = new Bx(); static readonly object Gate = new object(); int _p; int[] _big = new int[400]; event Action? Ev;
    int Prop { get { Console.Write("get "); return _p; } set { Console.Write("set "); _p = value; } }
    int this[int i] { get => _big[i]; set { Console.Write("idx "); _big[i] = value; } }
    static int Use(int a, int b) { Console.Write($"Use({a},{b}) "); return a * 3 + b; }
    static void W(object? o) { Console.Write($"W({o}) "); }
    static int Tick() { Console.Write("T "); return 2; }
    static string Str(int x) => x.ToString();
    static Action Handler(int x) { Console.Write("H "); return () => { }; }
    static int Ret(bool c, int x) => x;
    static int Sum(params int[] xs) => xs.Sum();
    static int Ref(ref int a, int b) => a + b;
    static int Out(out int a, int b) { a = b; return b; }
    static int In(in int a, int b) => a + b;
    static void SetRef(ref int a) { a = 60; }
    int Add(int x) => x;
    void T_condacc_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@condacc_tick*/v = Tick();
            W(nb?.Add(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_condacc_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@condacc_div0*/v = n / z;
            W(nb?.Add(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_condacc_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@condacc_k1*/v = k + 1;
            W(nb?.Add(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_condacc_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@condacc_cF*/v = _c.F;
            W(nb?.Add(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_condacc_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@condacc_loc5*/v = loc[5];
            W(nb?.Add(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_condacc_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@condacc_ro*/v = _ro + 0;
            W(nb?.Add(v));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lam_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@lam_tick*/v = Tick();
            Func<int> f = () => v;
            W(1);
            Bump();
            W(f() + f());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lam_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@lam_div0*/v = n / z;
            Func<int> f = () => v;
            W(1);
            Bump();
            W(f() + f());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lam_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@lam_k1*/v = k + 1;
            Func<int> f = () => v;
            W(1);
            Bump();
            W(f() + f());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lam_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@lam_cF*/v = _c.F;
            Func<int> f = () => v;
            W(1);
            Bump();
            W(f() + f());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lam_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@lam_loc5*/v = loc[5];
            Func<int> f = () => v;
            W(1);
            Bump();
            W(f() + f());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lam_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@lam_ro*/v = _ro + 0;
            Func<int> f = () => v;
            W(1);
            Bump();
            W(f() + f());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_locfn_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@locfn_tick*/v = Tick();
            int L()
            {
                return v;
            }
            W(1);
            Bump();
            W(L());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_locfn_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@locfn_div0*/v = n / z;
            int L()
            {
                return v;
            }
            W(1);
            Bump();
            W(L());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_locfn_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@locfn_k1*/v = k + 1;
            int L()
            {
                return v;
            }
            W(1);
            Bump();
            W(L());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_locfn_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@locfn_cF*/v = _c.F;
            int L()
            {
                return v;
            }
            W(1);
            Bump();
            W(L());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_locfn_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@locfn_loc5*/v = loc[5];
            int L()
            {
                return v;
            }
            W(1);
            Bump();
            W(L());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_locfn_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@locfn_ro*/v = _ro + 0;
            int L()
            {
                return v;
            }
            W(1);
            Bump();
            W(L());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_query_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@query_tick*/v = Tick();
            W(new[] { 1, 2 }.Select(q => q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_query_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@query_div0*/v = n / z;
            W(new[] { 1, 2 }.Select(q => q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_query_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@query_k1*/v = k + 1;
            W(new[] { 1, 2 }.Select(q => q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_query_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@query_cF*/v = _c.F;
            W(new[] { 1, 2 }.Select(q => q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_query_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@query_loc5*/v = loc[5];
            W(new[] { 1, 2 }.Select(q => q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_query_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@query_ro*/v = _ro + 0;
            W(new[] { 1, 2 }.Select(q => q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_queryx_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@queryx_tick*/v = Tick();
            W((from q in new[] { 1, 2 } select q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_queryx_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@queryx_div0*/v = n / z;
            W((from q in new[] { 1, 2 } select q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_queryx_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@queryx_k1*/v = k + 1;
            W((from q in new[] { 1, 2 } select q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_queryx_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@queryx_cF*/v = _c.F;
            W((from q in new[] { 1, 2 } select q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_queryx_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@queryx_loc5*/v = loc[5];
            W((from q in new[] { 1, 2 } select q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_queryx_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            var /*@queryx_ro*/v = _ro + 0;
            W((from q in new[] { 1, 2 } select q + v).Sum());
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    static void Main()
    {
        new K().T_condacc_tick();
        new K().T_condacc_div0();
        new K().T_condacc_k1();
        new K().T_condacc_cF();
        new K().T_condacc_loc5();
        new K().T_condacc_ro();
        new K().T_lam_tick();
        new K().T_lam_div0();
        new K().T_lam_k1();
        new K().T_lam_cF();
        new K().T_lam_loc5();
        new K().T_lam_ro();
        new K().T_locfn_tick();
        new K().T_locfn_div0();
        new K().T_locfn_k1();
        new K().T_locfn_cF();
        new K().T_locfn_loc5();
        new K().T_locfn_ro();
        new K().T_query_tick();
        new K().T_query_div0();
        new K().T_query_k1();
        new K().T_query_cF();
        new K().T_query_loc5();
        new K().T_query_ro();
        new K().T_queryx_tick();
        new K().T_queryx_div0();
        new K().T_queryx_k1();
        new K().T_queryx_cF();
        new K().T_queryx_loc5();
        new K().T_queryx_ro();
    }
}

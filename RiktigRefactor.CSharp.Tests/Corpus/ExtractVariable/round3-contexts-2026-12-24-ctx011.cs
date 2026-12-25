// ATTACK nested_tick V
// ATTACK nested_div0 V
// ATTACK nested_k1 V
// ATTACK nested_cF V
// ATTACK nested_loc5 V
// ATTACK nested_ro V
// ATTACK ispat_tick V
// ATTACK ispat_div0 V
// ATTACK ispat_k1 V
// ATTACK ispat_cF V
// ATTACK ispat_loc5 V
// ATTACK ispat_ro V
// ATTACK swstmt_tick V
// ATTACK swstmt_div0 V
// ATTACK swstmt_k1 V
// ATTACK swstmt_cF V
// ATTACK swstmt_loc5 V
// ATTACK swstmt_ro V
// ATTACK propset_tick V
// ATTACK propset_div0 V
// ATTACK propset_k1 V
// ATTACK propset_cF V
// ATTACK propset_loc5 V
// ATTACK propset_ro V
// ATTACK evt_tick V
// ATTACK evt_div0 V
// ATTACK evt_k1 V
// ATTACK evt_cF V
// ATTACK evt_loc5 V
// ATTACK evt_ro V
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
    void T_nested_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(Use(Tick(), c ? /*[nested_tick*/Tick()/*]nested_tick*/ : 1));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_nested_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(Use(Tick(), c ? /*[nested_div0*/n / z/*]nested_div0*/ : 1));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_nested_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(Use(Tick(), c ? /*[nested_k1*/k + 1/*]nested_k1*/ : 1));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_nested_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(Use(Tick(), c ? /*[nested_cF*/_c.F/*]nested_cF*/ : 1));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_nested_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(Use(Tick(), c ? /*[nested_loc5*/loc[5]/*]nested_loc5*/ : 1));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_nested_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(Use(Tick(), c ? /*[nested_ro*/_ro + 0/*]nested_ro*/ : 1));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_ispat_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(obj is string s2 && s2.Length > /*[ispat_tick*/Tick()/*]ispat_tick*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_ispat_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(obj is string s2 && s2.Length > /*[ispat_div0*/n / z/*]ispat_div0*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_ispat_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(obj is string s2 && s2.Length > /*[ispat_k1*/k + 1/*]ispat_k1*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_ispat_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(obj is string s2 && s2.Length > /*[ispat_cF*/_c.F/*]ispat_cF*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_ispat_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(obj is string s2 && s2.Length > /*[ispat_loc5*/loc[5]/*]ispat_loc5*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_ispat_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(obj is string s2 && s2.Length > /*[ispat_ro*/_ro + 0/*]ispat_ro*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_swstmt_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            switch (/*[swstmt_tick*/Tick()/*]swstmt_tick*/)
            {
                default:
                    W(1);
                    break;
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_swstmt_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            switch (/*[swstmt_div0*/n / z/*]swstmt_div0*/)
            {
                default:
                    W(1);
                    break;
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_swstmt_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            switch (/*[swstmt_k1*/k + 1/*]swstmt_k1*/)
            {
                default:
                    W(1);
                    break;
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_swstmt_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            switch (/*[swstmt_cF*/_c.F/*]swstmt_cF*/)
            {
                default:
                    W(1);
                    break;
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_swstmt_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            switch (/*[swstmt_loc5*/loc[5]/*]swstmt_loc5*/)
            {
                default:
                    W(1);
                    break;
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_swstmt_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            switch (/*[swstmt_ro*/_ro + 0/*]swstmt_ro*/)
            {
                default:
                    W(1);
                    break;
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_propset_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop = /*[propset_tick*/Tick()/*]propset_tick*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_propset_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop = /*[propset_div0*/n / z/*]propset_div0*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_propset_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop = /*[propset_k1*/k + 1/*]propset_k1*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_propset_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop = /*[propset_cF*/_c.F/*]propset_cF*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_propset_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop = /*[propset_loc5*/loc[5]/*]propset_loc5*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_propset_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop = /*[propset_ro*/_ro + 0/*]propset_ro*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_evt_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Ev += Handler(/*[evt_tick*/Tick()/*]evt_tick*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_evt_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Ev += Handler(/*[evt_div0*/n / z/*]evt_div0*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_evt_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Ev += Handler(/*[evt_k1*/k + 1/*]evt_k1*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_evt_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Ev += Handler(/*[evt_cF*/_c.F/*]evt_cF*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_evt_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Ev += Handler(/*[evt_loc5*/loc[5]/*]evt_loc5*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_evt_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Ev += Handler(/*[evt_ro*/_ro + 0/*]evt_ro*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    static void Main()
    {
        new K().T_nested_tick();
        new K().T_nested_div0();
        new K().T_nested_k1();
        new K().T_nested_cF();
        new K().T_nested_loc5();
        new K().T_nested_ro();
        new K().T_ispat_tick();
        new K().T_ispat_div0();
        new K().T_ispat_k1();
        new K().T_ispat_cF();
        new K().T_ispat_loc5();
        new K().T_ispat_ro();
        new K().T_swstmt_tick();
        new K().T_swstmt_div0();
        new K().T_swstmt_k1();
        new K().T_swstmt_cF();
        new K().T_swstmt_loc5();
        new K().T_swstmt_ro();
        new K().T_propset_tick();
        new K().T_propset_div0();
        new K().T_propset_k1();
        new K().T_propset_cF();
        new K().T_propset_loc5();
        new K().T_propset_ro();
        new K().T_evt_tick();
        new K().T_evt_div0();
        new K().T_evt_k1();
        new K().T_evt_cF();
        new K().T_evt_loc5();
        new K().T_evt_ro();
    }
}

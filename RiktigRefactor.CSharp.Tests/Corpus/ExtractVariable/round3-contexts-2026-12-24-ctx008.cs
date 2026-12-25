// ATTACK cmpprop_tick V
// ATTACK cmpprop_div0 V
// ATTACK cmpprop_k1 V
// ATTACK cmpprop_cF V
// ATTACK cmpprop_loc5 V
// ATTACK cmpprop_ro V
// ATTACK cmparr_tick V
// ATTACK cmparr_div0 V
// ATTACK cmparr_k1 V
// ATTACK cmparr_cF V
// ATTACK cmparr_loc5 V
// ATTACK cmparr_ro V
// ATTACK concat_tick V
// ATTACK concat_div0 V
// ATTACK concat_k1 V
// ATTACK concat_cF V
// ATTACK concat_loc5 V
// ATTACK concat_ro V
// ATTACK interp_tick V
// ATTACK interp_div0 V
// ATTACK interp_k1 V
// ATTACK interp_cF V
// ATTACK interp_loc5 V
// ATTACK interp_ro V
// ATTACK throwx_tick V
// ATTACK throwx_div0 V
// ATTACK throwx_k1 V
// ATTACK throwx_cF V
// ATTACK throwx_loc5 V
// ATTACK throwx_ro V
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
    void T_cmpprop_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop += /*[cmpprop_tick*/Tick()/*]cmpprop_tick*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmpprop_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop += /*[cmpprop_div0*/n / z/*]cmpprop_div0*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmpprop_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop += /*[cmpprop_k1*/k + 1/*]cmpprop_k1*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmpprop_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop += /*[cmpprop_cF*/_c.F/*]cmpprop_cF*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmpprop_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop += /*[cmpprop_loc5*/loc[5]/*]cmpprop_loc5*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmpprop_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            Prop += /*[cmpprop_ro*/_ro + 0/*]cmpprop_ro*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmparr_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            big[Tick()] += /*[cmparr_tick*/Tick()/*]cmparr_tick*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmparr_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            big[Tick()] += /*[cmparr_div0*/n / z/*]cmparr_div0*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmparr_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            big[Tick()] += /*[cmparr_k1*/k + 1/*]cmparr_k1*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmparr_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            big[Tick()] += /*[cmparr_cF*/_c.F/*]cmparr_cF*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmparr_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            big[Tick()] += /*[cmparr_loc5*/loc[5]/*]cmparr_loc5*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_cmparr_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            big[Tick()] += /*[cmparr_ro*/_ro + 0/*]cmparr_ro*/;
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_concat_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(pt + "" + /*[concat_tick*/Tick()/*]concat_tick*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_concat_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(pt + "" + /*[concat_div0*/n / z/*]concat_div0*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_concat_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(pt + "" + /*[concat_k1*/k + 1/*]concat_k1*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_concat_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(pt + "" + /*[concat_cF*/_c.F/*]concat_cF*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_concat_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(pt + "" + /*[concat_loc5*/loc[5]/*]concat_loc5*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_concat_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(pt + "" + /*[concat_ro*/_ro + 0/*]concat_ro*/);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_interp_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W($"{pt}{/*[interp_tick*/Tick()/*]interp_tick*/}");
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_interp_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W($"{pt}{/*[interp_div0*/n / z/*]interp_div0*/}");
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_interp_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W($"{pt}{/*[interp_k1*/k + 1/*]interp_k1*/}");
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_interp_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W($"{pt}{/*[interp_cF*/_c.F/*]interp_cF*/}");
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_interp_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W($"{pt}{/*[interp_loc5*/loc[5]/*]interp_loc5*/}");
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_interp_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W($"{pt}{/*[interp_ro*/_ro + 0/*]interp_ro*/}");
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_throwx_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(sn ?? throw new InvalidOperationException(Str(/*[throwx_tick*/Tick()/*]throwx_tick*/)));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_throwx_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(sn ?? throw new InvalidOperationException(Str(/*[throwx_div0*/n / z/*]throwx_div0*/)));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_throwx_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(sn ?? throw new InvalidOperationException(Str(/*[throwx_k1*/k + 1/*]throwx_k1*/)));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_throwx_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(sn ?? throw new InvalidOperationException(Str(/*[throwx_cF*/_c.F/*]throwx_cF*/)));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_throwx_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(sn ?? throw new InvalidOperationException(Str(/*[throwx_loc5*/loc[5]/*]throwx_loc5*/)));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_throwx_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(sn ?? throw new InvalidOperationException(Str(/*[throwx_ro*/_ro + 0/*]throwx_ro*/)));
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    static void Main()
    {
        new K().T_cmpprop_tick();
        new K().T_cmpprop_div0();
        new K().T_cmpprop_k1();
        new K().T_cmpprop_cF();
        new K().T_cmpprop_loc5();
        new K().T_cmpprop_ro();
        new K().T_cmparr_tick();
        new K().T_cmparr_div0();
        new K().T_cmparr_k1();
        new K().T_cmparr_cF();
        new K().T_cmparr_loc5();
        new K().T_cmparr_ro();
        new K().T_concat_tick();
        new K().T_concat_div0();
        new K().T_concat_k1();
        new K().T_concat_cF();
        new K().T_concat_loc5();
        new K().T_concat_ro();
        new K().T_interp_tick();
        new K().T_interp_div0();
        new K().T_interp_k1();
        new K().T_interp_cF();
        new K().T_interp_loc5();
        new K().T_interp_ro();
        new K().T_throwx_tick();
        new K().T_throwx_div0();
        new K().T_throwx_k1();
        new K().T_throwx_cF();
        new K().T_throwx_loc5();
        new K().T_throwx_ro();
    }
}

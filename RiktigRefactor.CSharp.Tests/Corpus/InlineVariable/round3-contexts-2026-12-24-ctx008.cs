// ATTACK cmpprop_tick -
// ATTACK cmpprop_div0 -
// ATTACK cmpprop_k1 -
// ATTACK cmpprop_cF -
// ATTACK cmpprop_loc5 -
// ATTACK cmpprop_ro -
// ATTACK cmparr_tick -
// ATTACK cmparr_div0 -
// ATTACK cmparr_k1 -
// ATTACK cmparr_cF -
// ATTACK cmparr_loc5 -
// ATTACK cmparr_ro -
// ATTACK concat_tick -
// ATTACK concat_div0 -
// ATTACK concat_k1 -
// ATTACK concat_cF -
// ATTACK concat_loc5 -
// ATTACK concat_ro -
// ATTACK interp_tick -
// ATTACK interp_div0 -
// ATTACK interp_k1 -
// ATTACK interp_cF -
// ATTACK interp_loc5 -
// ATTACK interp_ro -
// ATTACK throwx_tick -
// ATTACK throwx_div0 -
// ATTACK throwx_k1 -
// ATTACK throwx_cF -
// ATTACK throwx_loc5 -
// ATTACK throwx_ro -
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
            var /*@cmpprop_tick*/v = Tick();
            Prop += v;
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
            var /*@cmpprop_div0*/v = n / z;
            Prop += v;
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
            var /*@cmpprop_k1*/v = k + 1;
            Prop += v;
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
            var /*@cmpprop_cF*/v = _c.F;
            Prop += v;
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
            var /*@cmpprop_loc5*/v = loc[5];
            Prop += v;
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
            var /*@cmpprop_ro*/v = _ro + 0;
            Prop += v;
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
            var /*@cmparr_tick*/v = Tick();
            big[Tick()] += v;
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
            var /*@cmparr_div0*/v = n / z;
            big[Tick()] += v;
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
            var /*@cmparr_k1*/v = k + 1;
            big[Tick()] += v;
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
            var /*@cmparr_cF*/v = _c.F;
            big[Tick()] += v;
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
            var /*@cmparr_loc5*/v = loc[5];
            big[Tick()] += v;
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
            var /*@cmparr_ro*/v = _ro + 0;
            big[Tick()] += v;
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
            var /*@concat_tick*/v = Tick();
            W(pt + "" + v);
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
            var /*@concat_div0*/v = n / z;
            W(pt + "" + v);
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
            var /*@concat_k1*/v = k + 1;
            W(pt + "" + v);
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
            var /*@concat_cF*/v = _c.F;
            W(pt + "" + v);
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
            var /*@concat_loc5*/v = loc[5];
            W(pt + "" + v);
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
            var /*@concat_ro*/v = _ro + 0;
            W(pt + "" + v);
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
            var /*@interp_tick*/v = Tick();
            W($"{pt}{v}");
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
            var /*@interp_div0*/v = n / z;
            W($"{pt}{v}");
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
            var /*@interp_k1*/v = k + 1;
            W($"{pt}{v}");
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
            var /*@interp_cF*/v = _c.F;
            W($"{pt}{v}");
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
            var /*@interp_loc5*/v = loc[5];
            W($"{pt}{v}");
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
            var /*@interp_ro*/v = _ro + 0;
            W($"{pt}{v}");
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
            var /*@throwx_tick*/v = Tick();
            W(sn ?? throw new InvalidOperationException(Str(v)));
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
            var /*@throwx_div0*/v = n / z;
            W(sn ?? throw new InvalidOperationException(Str(v)));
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
            var /*@throwx_k1*/v = k + 1;
            W(sn ?? throw new InvalidOperationException(Str(v)));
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
            var /*@throwx_cF*/v = _c.F;
            W(sn ?? throw new InvalidOperationException(Str(v)));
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
            var /*@throwx_loc5*/v = loc[5];
            W(sn ?? throw new InvalidOperationException(Str(v)));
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
            var /*@throwx_ro*/v = _ro + 0;
            W(sn ?? throw new InvalidOperationException(Str(v)));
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

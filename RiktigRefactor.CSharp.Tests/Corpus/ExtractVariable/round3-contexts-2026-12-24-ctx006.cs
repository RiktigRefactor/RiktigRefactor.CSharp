// ATTACK lock_tick V
// ATTACK lock_div0 V
// ATTACK lock_k1 V
// ATTACK lock_cF V
// ATTACK lock_loc5 V
// ATTACK lock_ro V
// ATTACK objinit_tick V
// ATTACK objinit_div0 V
// ATTACK objinit_k1 V
// ATTACK objinit_cF V
// ATTACK objinit_loc5 V
// ATTACK objinit_ro V
// ATTACK objinit2_tick V
// ATTACK objinit2_div0 V
// ATTACK objinit2_k1 V
// ATTACK objinit2_cF V
// ATTACK objinit2_loc5 V
// ATTACK objinit2_ro V
// ATTACK collinit_tick V
// ATTACK collinit_div0 V
// ATTACK collinit_k1 V
// ATTACK collinit_cF V
// ATTACK collinit_loc5 V
// ATTACK collinit_ro V
// ATTACK collinit1_tick V
// ATTACK collinit1_div0 V
// ATTACK collinit1_k1 V
// ATTACK collinit1_cF V
// ATTACK collinit1_loc5 V
// ATTACK collinit1_ro V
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
    void T_lock_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            lock (Gate)
            {
                W(/*[lock_tick*/Tick()/*]lock_tick*/);
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lock_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            lock (Gate)
            {
                W(/*[lock_div0*/n / z/*]lock_div0*/);
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lock_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            lock (Gate)
            {
                W(/*[lock_k1*/k + 1/*]lock_k1*/);
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lock_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            lock (Gate)
            {
                W(/*[lock_cF*/_c.F/*]lock_cF*/);
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lock_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            lock (Gate)
            {
                W(/*[lock_loc5*/loc[5]/*]lock_loc5*/);
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_lock_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            lock (Gate)
            {
                W(/*[lock_ro*/_ro + 0/*]lock_ro*/);
            }
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt { X = /*[objinit_tick*/Tick()/*]objinit_tick*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt { X = /*[objinit_div0*/n / z/*]objinit_div0*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt { X = /*[objinit_k1*/k + 1/*]objinit_k1*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt { X = /*[objinit_cF*/_c.F/*]objinit_cF*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt { X = /*[objinit_loc5*/loc[5]/*]objinit_loc5*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt { X = /*[objinit_ro*/_ro + 0/*]objinit_ro*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit2_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt(Tick()) { X = /*[objinit2_tick*/Tick()/*]objinit2_tick*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit2_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt(Tick()) { X = /*[objinit2_div0*/n / z/*]objinit2_div0*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit2_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt(Tick()) { X = /*[objinit2_k1*/k + 1/*]objinit2_k1*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit2_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt(Tick()) { X = /*[objinit2_cF*/_c.F/*]objinit2_cF*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit2_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt(Tick()) { X = /*[objinit2_loc5*/loc[5]/*]objinit2_loc5*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_objinit2_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Pt(Tick()) { X = /*[objinit2_ro*/_ro + 0/*]objinit2_ro*/ }.X);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new List<int> { Tick(), /*[collinit_tick*/Tick()/*]collinit_tick*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new List<int> { Tick(), /*[collinit_div0*/n / z/*]collinit_div0*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new List<int> { Tick(), /*[collinit_k1*/k + 1/*]collinit_k1*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new List<int> { Tick(), /*[collinit_cF*/_c.F/*]collinit_cF*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new List<int> { Tick(), /*[collinit_loc5*/loc[5]/*]collinit_loc5*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new List<int> { Tick(), /*[collinit_ro*/_ro + 0/*]collinit_ro*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit1_tick()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Bag { /*[collinit1_tick*/Tick()/*]collinit1_tick*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit1_div0()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Bag { /*[collinit1_div0*/n / z/*]collinit1_div0*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit1_k1()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Bag { /*[collinit1_k1*/k + 1/*]collinit1_k1*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit1_cF()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Bag { /*[collinit1_cF*/_c.F/*]collinit1_cF*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit1_loc5()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Bag { /*[collinit1_loc5*/loc[5]/*]collinit1_loc5*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    void T_collinit1_ro()
    {
        int n = 2, z = 0, k = 4, acc = 1; bool c = n > 5, d = n < 5; string? sn = "sn"; K? nb = null; var loc = new int[] { 1, 2, 3 }; var big = new int[400]; var pt = new Pt(); var rec = new R(1); object obj = "str"; object obj2 = "notint"; object[] objs = new Uri[1]; Pt? nullPt = null;
        void Bump() { _c = new Bx { F = _c.F + 10 }; k += 100; Console.Write("B "); }
        try
        {
            W(new Bag { /*[collinit1_ro*/_ro + 0/*]collinit1_ro*/ }.Count);
        }
        catch (Exception x)
        {
            Console.Write(x.GetType().Name);
        }
        Console.WriteLine($" | {k} {acc} {_c.F} {_p} {sn} {string.Join(",", big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))} {string.Join(",", _big.Select((v, i) => (v, i)).Where(t => t.v != 0).Select(t => t.i + ":" + t.v))}");
    }
    static void Main()
    {
        new K().T_lock_tick();
        new K().T_lock_div0();
        new K().T_lock_k1();
        new K().T_lock_cF();
        new K().T_lock_loc5();
        new K().T_lock_ro();
        new K().T_objinit_tick();
        new K().T_objinit_div0();
        new K().T_objinit_k1();
        new K().T_objinit_cF();
        new K().T_objinit_loc5();
        new K().T_objinit_ro();
        new K().T_objinit2_tick();
        new K().T_objinit2_div0();
        new K().T_objinit2_k1();
        new K().T_objinit2_cF();
        new K().T_objinit2_loc5();
        new K().T_objinit2_ro();
        new K().T_collinit_tick();
        new K().T_collinit_div0();
        new K().T_collinit_k1();
        new K().T_collinit_cF();
        new K().T_collinit_loc5();
        new K().T_collinit_ro();
        new K().T_collinit1_tick();
        new K().T_collinit1_div0();
        new K().T_collinit1_k1();
        new K().T_collinit1_cF();
        new K().T_collinit1_loc5();
        new K().T_collinit1_ro();
    }
}

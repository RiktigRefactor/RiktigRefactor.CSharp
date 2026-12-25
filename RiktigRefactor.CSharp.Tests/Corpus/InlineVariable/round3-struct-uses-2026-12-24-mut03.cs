// ATTACK par_tostr -
// ATTACK par_interp -
// ATTACK par_concat -
// ATTACK par_decon -
// ATTACK par_foreach -
// ATTACK par_using -
// ATTACK par_next -
// ATTACK par_pat -
// ATTACK par_ref -
// ATTACK par_in -
// ATTACK par_in2 -
// ATTACK par_fset -
// ATTACK par_finc -
// ATTACK par_show -
// ATTACK par_hash -
// ATTACK par_eq -
// ATTACK par_out -
// ATTACK par_iface -
// ATTACK par_gen -
// ATTACK par_genref -
// ATTACK par_ext -
// ATTACK par_extv -
// ATTACK par_cmp -
// ATTACK par_swp -
// ATTACK par_lam -
// ATTACK par_sw -
// ATTACK span_inc -
// ATTACK span_set -
// ATTACK span_idx -
// ATTACK span_tostr -
using System;
using System.Collections;
using System.Collections.Generic;
interface IBump { int Bump(); }
struct Cnt : IBump, IDisposable
{
    public int N;
    public void Inc() { N++; }
    public int Val { get => N; set => N = value; }
    public int this[int i] { get => N; set => N = value + i; }
    public override string ToString() { N += 10; return "Cnt"; }
    public override int GetHashCode() { N += 10; return 1; }
    public override bool Equals(object? o) { N += 10; return false; }
    public void Deconstruct(out int a, out int b) { N += 10; a = 1; b = 2; }
    public IEnumerator<int> GetEnumerator() { N += 10; return new List<int>().GetEnumerator(); }
    public void Dispose() { N += 10; }
    public int Next { get { N += 10; return N; } }
    public int Bump() { N += 10; return N; }
    public readonly void Show(Action a) { a(); Console.Write("show " + N + " "); }
    public static Cnt operator +(Cnt c, int i) => new Cnt { N = c.N + i };
}
class Hold { public Cnt S; }
static class Ext
{
    public static int ExtBump(ref this Cnt c) { c.N += 10; return c.N; }
    public static int ExtVal(this Cnt c) { c.N += 10; return c.N; }
}
class K
{
    Cnt _s; Cnt[] _arr = new Cnt[2]; Hold _h = new Hold();
    ref Cnt RefP => ref _arr[1];
    static void W(object? o) { Console.Write($"W({o}) "); }
    static void Take(ref Cnt c) { c.N += 20; }
    static void Make(out Cnt c) { c = new Cnt { N = 30 }; }
    static void TakeIn(in Cnt c, Action a) { a(); Console.Write("in " + c.N + " "); }
    static int Gen<T>(T t) where T : IBump => t.Bump();
    static int GenRef<T>(ref T t) where T : IBump => t.Bump();
    void T_par_tostr(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_tostr*/v = ps;
        W(v.ToString());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_interp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_interp*/v = ps;
        W($"{v}");
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_concat(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_concat*/v = ps;
        W("" + v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_decon(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_decon*/v = ps;
        var (a, b) = v;
        W(a + b);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_foreach(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_foreach*/v = ps;
        foreach (var q in v)
        {
        }
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_using(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_using*/v = ps;
        using (v)
        {
        }
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_next(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_next*/v = ps;
        W(v.Next);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_pat(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_pat*/v = ps;
        W(v is { Next: 1 });
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_ref(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_ref*/v = ps;
        Take(ref v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_in(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_in*/v = ps;
        TakeIn(in v, () => ps.N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_in2(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_in2*/v = ps;
        TakeIn(v, () => ps.N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_fset(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_fset*/v = ps;
        v.N = 5;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_finc(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_finc*/v = ps;
        v.N++;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_show(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_show*/v = ps;
        v.Show(() => ps.N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_hash(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_hash*/v = ps;
        W(v.GetHashCode());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_eq(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_eq*/v = ps;
        W(v.Equals(null));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_out(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_out*/v = ps;
        Make(out v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_iface(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_iface*/v = ps;
        W(((IBump)v).Bump());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_gen(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_gen*/v = ps;
        W(Gen(v));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_genref(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_genref*/v = ps;
        W(GenRef(ref v));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_ext(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_ext*/v = ps;
        W(v.ExtBump());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_extv(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_extv*/v = ps;
        W(v.ExtVal());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_cmp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_cmp*/v = ps;
        v += 1;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_swp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_swp*/v = ps;
        v = new Cnt { N = 70 };
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_lam(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_lam*/v = ps;
        Action act = () => v.Inc();
        act();
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_sw(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_sw*/v = ps;
        W(v switch { { Next: 1 } => 1, _ => 2 });
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_span_inc(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@span_inc*/v = sp[0];
        v.Inc();
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_span_set(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@span_set*/v = sp[0];
        v.Val = 3;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_span_idx(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@span_idx*/v = sp[0];
        v[0] = 3;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_span_tostr(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@span_tostr*/v = sp[0];
        W(v.ToString());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    static void Main()
    {
        new K().T_par_tostr(new Cnt());
        new K().T_par_interp(new Cnt());
        new K().T_par_concat(new Cnt());
        new K().T_par_decon(new Cnt());
        new K().T_par_foreach(new Cnt());
        new K().T_par_using(new Cnt());
        new K().T_par_next(new Cnt());
        new K().T_par_pat(new Cnt());
        new K().T_par_ref(new Cnt());
        new K().T_par_in(new Cnt());
        new K().T_par_in2(new Cnt());
        new K().T_par_fset(new Cnt());
        new K().T_par_finc(new Cnt());
        new K().T_par_show(new Cnt());
        new K().T_par_hash(new Cnt());
        new K().T_par_eq(new Cnt());
        new K().T_par_out(new Cnt());
        new K().T_par_iface(new Cnt());
        new K().T_par_gen(new Cnt());
        new K().T_par_genref(new Cnt());
        new K().T_par_ext(new Cnt());
        new K().T_par_extv(new Cnt());
        new K().T_par_cmp(new Cnt());
        new K().T_par_swp(new Cnt());
        new K().T_par_lam(new Cnt());
        new K().T_par_sw(new Cnt());
        new K().T_span_inc(new Cnt());
        new K().T_span_set(new Cnt());
        new K().T_span_idx(new Cnt());
        new K().T_span_tostr(new Cnt());
    }
}

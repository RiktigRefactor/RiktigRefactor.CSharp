// ATTACK fld_set -
// ATTACK fld_idx -
// ATTACK fld_tostr -
// ATTACK fld_interp -
// ATTACK fld_concat -
// ATTACK fld_decon -
// ATTACK fld_foreach -
// ATTACK fld_using -
// ATTACK fld_next -
// ATTACK fld_pat -
// ATTACK fld_ref -
// ATTACK fld_in -
// ATTACK fld_in2 -
// ATTACK fld_fset -
// ATTACK fld_finc -
// ATTACK fld_show -
// ATTACK fld_hash -
// ATTACK fld_eq -
// ATTACK fld_out -
// ATTACK fld_iface -
// ATTACK fld_gen -
// ATTACK fld_genref -
// ATTACK fld_ext -
// ATTACK fld_extv -
// ATTACK fld_cmp -
// ATTACK fld_swp -
// ATTACK fld_lam -
// ATTACK fld_sw -
// ATTACK arr_inc -
// ATTACK arr_set -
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
    void T_fld_set(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_set*/v = _s;
        v.Val = 3;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_idx(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_idx*/v = _s;
        v[0] = 3;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_tostr(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_tostr*/v = _s;
        W(v.ToString());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_interp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_interp*/v = _s;
        W($"{v}");
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_concat(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_concat*/v = _s;
        W("" + v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_decon(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_decon*/v = _s;
        var (a, b) = v;
        W(a + b);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_foreach(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_foreach*/v = _s;
        foreach (var q in v)
        {
        }
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_using(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_using*/v = _s;
        using (v)
        {
        }
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_next(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_next*/v = _s;
        W(v.Next);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_pat(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_pat*/v = _s;
        W(v is { Next: 1 });
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_ref(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_ref*/v = _s;
        Take(ref v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_in(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_in*/v = _s;
        TakeIn(in v, () => _s.N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_in2(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_in2*/v = _s;
        TakeIn(v, () => _s.N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_fset(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_fset*/v = _s;
        v.N = 5;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_finc(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_finc*/v = _s;
        v.N++;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_show(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_show*/v = _s;
        v.Show(() => _s.N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_hash(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_hash*/v = _s;
        W(v.GetHashCode());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_eq(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_eq*/v = _s;
        W(v.Equals(null));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_out(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_out*/v = _s;
        Make(out v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_iface(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_iface*/v = _s;
        W(((IBump)v).Bump());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_gen(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_gen*/v = _s;
        W(Gen(v));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_genref(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_genref*/v = _s;
        W(GenRef(ref v));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_ext(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_ext*/v = _s;
        W(v.ExtBump());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_extv(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_extv*/v = _s;
        W(v.ExtVal());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_cmp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_cmp*/v = _s;
        v += 1;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_swp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_swp*/v = _s;
        v = new Cnt { N = 70 };
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_lam(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_lam*/v = _s;
        Action act = () => v.Inc();
        act();
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_fld_sw(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@fld_sw*/v = _s;
        W(v switch { { Next: 1 } => 1, _ => 2 });
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_inc(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_inc*/v = _arr[0];
        v.Inc();
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_set(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_set*/v = _arr[0];
        v.Val = 3;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    static void Main()
    {
        new K().T_fld_set(new Cnt());
        new K().T_fld_idx(new Cnt());
        new K().T_fld_tostr(new Cnt());
        new K().T_fld_interp(new Cnt());
        new K().T_fld_concat(new Cnt());
        new K().T_fld_decon(new Cnt());
        new K().T_fld_foreach(new Cnt());
        new K().T_fld_using(new Cnt());
        new K().T_fld_next(new Cnt());
        new K().T_fld_pat(new Cnt());
        new K().T_fld_ref(new Cnt());
        new K().T_fld_in(new Cnt());
        new K().T_fld_in2(new Cnt());
        new K().T_fld_fset(new Cnt());
        new K().T_fld_finc(new Cnt());
        new K().T_fld_show(new Cnt());
        new K().T_fld_hash(new Cnt());
        new K().T_fld_eq(new Cnt());
        new K().T_fld_out(new Cnt());
        new K().T_fld_iface(new Cnt());
        new K().T_fld_gen(new Cnt());
        new K().T_fld_genref(new Cnt());
        new K().T_fld_ext(new Cnt());
        new K().T_fld_extv(new Cnt());
        new K().T_fld_cmp(new Cnt());
        new K().T_fld_swp(new Cnt());
        new K().T_fld_lam(new Cnt());
        new K().T_fld_sw(new Cnt());
        new K().T_arr_inc(new Cnt());
        new K().T_arr_set(new Cnt());
    }
}

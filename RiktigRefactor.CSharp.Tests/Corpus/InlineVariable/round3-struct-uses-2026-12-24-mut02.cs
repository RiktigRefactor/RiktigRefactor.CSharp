// ATTACK arr_idx -
// ATTACK arr_tostr -
// ATTACK arr_interp -
// ATTACK arr_concat -
// ATTACK arr_decon -
// ATTACK arr_foreach -
// ATTACK arr_using -
// ATTACK arr_next -
// ATTACK arr_pat -
// ATTACK arr_ref -
// ATTACK arr_in -
// ATTACK arr_in2 -
// ATTACK arr_fset -
// ATTACK arr_finc -
// ATTACK arr_show -
// ATTACK arr_hash -
// ATTACK arr_eq -
// ATTACK arr_out -
// ATTACK arr_iface -
// ATTACK arr_gen -
// ATTACK arr_genref -
// ATTACK arr_ext -
// ATTACK arr_extv -
// ATTACK arr_cmp -
// ATTACK arr_swp -
// ATTACK arr_lam -
// ATTACK arr_sw -
// ATTACK par_inc -
// ATTACK par_set -
// ATTACK par_idx -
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
    void T_arr_idx(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_idx*/v = _arr[0];
        v[0] = 3;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_tostr(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_tostr*/v = _arr[0];
        W(v.ToString());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_interp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_interp*/v = _arr[0];
        W($"{v}");
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_concat(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_concat*/v = _arr[0];
        W("" + v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_decon(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_decon*/v = _arr[0];
        var (a, b) = v;
        W(a + b);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_foreach(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_foreach*/v = _arr[0];
        foreach (var q in v)
        {
        }
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_using(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_using*/v = _arr[0];
        using (v)
        {
        }
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_next(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_next*/v = _arr[0];
        W(v.Next);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_pat(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_pat*/v = _arr[0];
        W(v is { Next: 1 });
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_ref(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_ref*/v = _arr[0];
        Take(ref v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_in(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_in*/v = _arr[0];
        TakeIn(in v, () => _arr[0].N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_in2(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_in2*/v = _arr[0];
        TakeIn(v, () => _arr[0].N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_fset(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_fset*/v = _arr[0];
        v.N = 5;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_finc(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_finc*/v = _arr[0];
        v.N++;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_show(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_show*/v = _arr[0];
        v.Show(() => _arr[0].N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_hash(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_hash*/v = _arr[0];
        W(v.GetHashCode());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_eq(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_eq*/v = _arr[0];
        W(v.Equals(null));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_out(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_out*/v = _arr[0];
        Make(out v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_iface(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_iface*/v = _arr[0];
        W(((IBump)v).Bump());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_gen(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_gen*/v = _arr[0];
        W(Gen(v));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_genref(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_genref*/v = _arr[0];
        W(GenRef(ref v));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_ext(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_ext*/v = _arr[0];
        W(v.ExtBump());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_extv(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_extv*/v = _arr[0];
        W(v.ExtVal());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_cmp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_cmp*/v = _arr[0];
        v += 1;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_swp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_swp*/v = _arr[0];
        v = new Cnt { N = 70 };
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_lam(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_lam*/v = _arr[0];
        Action act = () => v.Inc();
        act();
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_arr_sw(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@arr_sw*/v = _arr[0];
        W(v switch { { Next: 1 } => 1, _ => 2 });
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_inc(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_inc*/v = ps;
        v.Inc();
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_set(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_set*/v = ps;
        v.Val = 3;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_par_idx(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@par_idx*/v = ps;
        v[0] = 3;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    static void Main()
    {
        new K().T_arr_idx(new Cnt());
        new K().T_arr_tostr(new Cnt());
        new K().T_arr_interp(new Cnt());
        new K().T_arr_concat(new Cnt());
        new K().T_arr_decon(new Cnt());
        new K().T_arr_foreach(new Cnt());
        new K().T_arr_using(new Cnt());
        new K().T_arr_next(new Cnt());
        new K().T_arr_pat(new Cnt());
        new K().T_arr_ref(new Cnt());
        new K().T_arr_in(new Cnt());
        new K().T_arr_in2(new Cnt());
        new K().T_arr_fset(new Cnt());
        new K().T_arr_finc(new Cnt());
        new K().T_arr_show(new Cnt());
        new K().T_arr_hash(new Cnt());
        new K().T_arr_eq(new Cnt());
        new K().T_arr_out(new Cnt());
        new K().T_arr_iface(new Cnt());
        new K().T_arr_gen(new Cnt());
        new K().T_arr_genref(new Cnt());
        new K().T_arr_ext(new Cnt());
        new K().T_arr_extv(new Cnt());
        new K().T_arr_cmp(new Cnt());
        new K().T_arr_swp(new Cnt());
        new K().T_arr_lam(new Cnt());
        new K().T_arr_sw(new Cnt());
        new K().T_par_inc(new Cnt());
        new K().T_par_set(new Cnt());
        new K().T_par_idx(new Cnt());
    }
}

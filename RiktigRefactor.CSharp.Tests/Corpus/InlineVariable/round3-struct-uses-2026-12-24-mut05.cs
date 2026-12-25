// ATTACK refp_using -
// ATTACK refp_next -
// ATTACK refp_pat -
// ATTACK refp_ref -
// ATTACK refp_in -
// ATTACK refp_in2 -
// ATTACK refp_fset -
// ATTACK refp_finc -
// ATTACK refp_show -
// ATTACK refp_hash -
// ATTACK refp_eq -
// ATTACK refp_out -
// ATTACK refp_iface -
// ATTACK refp_gen -
// ATTACK refp_genref -
// ATTACK refp_ext -
// ATTACK refp_extv -
// ATTACK refp_cmp -
// ATTACK refp_swp -
// ATTACK refp_lam -
// ATTACK refp_sw -
// ATTACK tup_inc -
// ATTACK tup_set -
// ATTACK tup_idx -
// ATTACK tup_tostr -
// ATTACK tup_interp -
// ATTACK tup_concat -
// ATTACK tup_decon -
// ATTACK tup_foreach -
// ATTACK tup_using -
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
    void T_refp_using(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_using*/v = RefP;
        using (v)
        {
        }
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_next(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_next*/v = RefP;
        W(v.Next);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_pat(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_pat*/v = RefP;
        W(v is { Next: 1 });
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_ref(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_ref*/v = RefP;
        Take(ref v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_in(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_in*/v = RefP;
        TakeIn(in v, () => RefP.N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_in2(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_in2*/v = RefP;
        TakeIn(v, () => RefP.N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_fset(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_fset*/v = RefP;
        v.N = 5;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_finc(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_finc*/v = RefP;
        v.N++;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_show(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_show*/v = RefP;
        v.Show(() => RefP.N = 50);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_hash(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_hash*/v = RefP;
        W(v.GetHashCode());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_eq(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_eq*/v = RefP;
        W(v.Equals(null));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_out(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_out*/v = RefP;
        Make(out v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_iface(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_iface*/v = RefP;
        W(((IBump)v).Bump());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_gen(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_gen*/v = RefP;
        W(Gen(v));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_genref(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_genref*/v = RefP;
        W(GenRef(ref v));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_ext(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_ext*/v = RefP;
        W(v.ExtBump());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_extv(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_extv*/v = RefP;
        W(v.ExtVal());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_cmp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_cmp*/v = RefP;
        v += 1;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_swp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_swp*/v = RefP;
        v = new Cnt { N = 70 };
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_lam(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_lam*/v = RefP;
        Action act = () => v.Inc();
        act();
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refp_sw(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refp_sw*/v = RefP;
        W(v switch { { Next: 1 } => 1, _ => 2 });
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_tup_inc(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@tup_inc*/v = tp.Item1;
        v.Inc();
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_tup_set(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@tup_set*/v = tp.Item1;
        v.Val = 3;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_tup_idx(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@tup_idx*/v = tp.Item1;
        v[0] = 3;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_tup_tostr(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@tup_tostr*/v = tp.Item1;
        W(v.ToString());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_tup_interp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@tup_interp*/v = tp.Item1;
        W($"{v}");
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_tup_concat(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@tup_concat*/v = tp.Item1;
        W("" + v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_tup_decon(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@tup_decon*/v = tp.Item1;
        var (a, b) = v;
        W(a + b);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_tup_foreach(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@tup_foreach*/v = tp.Item1;
        foreach (var q in v)
        {
        }
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_tup_using(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@tup_using*/v = tp.Item1;
        using (v)
        {
        }
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    static void Main()
    {
        new K().T_refp_using(new Cnt());
        new K().T_refp_next(new Cnt());
        new K().T_refp_pat(new Cnt());
        new K().T_refp_ref(new Cnt());
        new K().T_refp_in(new Cnt());
        new K().T_refp_in2(new Cnt());
        new K().T_refp_fset(new Cnt());
        new K().T_refp_finc(new Cnt());
        new K().T_refp_show(new Cnt());
        new K().T_refp_hash(new Cnt());
        new K().T_refp_eq(new Cnt());
        new K().T_refp_out(new Cnt());
        new K().T_refp_iface(new Cnt());
        new K().T_refp_gen(new Cnt());
        new K().T_refp_genref(new Cnt());
        new K().T_refp_ext(new Cnt());
        new K().T_refp_extv(new Cnt());
        new K().T_refp_cmp(new Cnt());
        new K().T_refp_swp(new Cnt());
        new K().T_refp_lam(new Cnt());
        new K().T_refp_sw(new Cnt());
        new K().T_tup_inc(new Cnt());
        new K().T_tup_set(new Cnt());
        new K().T_tup_idx(new Cnt());
        new K().T_tup_tostr(new Cnt());
        new K().T_tup_interp(new Cnt());
        new K().T_tup_concat(new Cnt());
        new K().T_tup_decon(new Cnt());
        new K().T_tup_foreach(new Cnt());
        new K().T_tup_using(new Cnt());
    }
}

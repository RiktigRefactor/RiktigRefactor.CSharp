// ATTACK refl_ref -
// ATTACK refl_fset -
// ATTACK refl_finc -
// ATTACK refl_hash -
// ATTACK refl_eq -
// ATTACK refl_out -
// ATTACK refl_iface -
// ATTACK refl_gen -
// ATTACK refl_genref -
// ATTACK refl_ext -
// ATTACK refl_extv -
// ATTACK refl_cmp -
// ATTACK refl_swp -
// ATTACK refl_lam -
// ATTACK refl_sw -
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
    void T_refl_ref(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_ref*/v = rl;
        Take(ref v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_fset(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_fset*/v = rl;
        v.N = 5;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_finc(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_finc*/v = rl;
        v.N++;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_hash(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_hash*/v = rl;
        W(v.GetHashCode());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_eq(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_eq*/v = rl;
        W(v.Equals(null));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_out(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_out*/v = rl;
        Make(out v);
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_iface(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_iface*/v = rl;
        W(((IBump)v).Bump());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_gen(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_gen*/v = rl;
        W(Gen(v));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_genref(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_genref*/v = rl;
        W(GenRef(ref v));
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_ext(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_ext*/v = rl;
        W(v.ExtBump());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_extv(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_extv*/v = rl;
        W(v.ExtVal());
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_cmp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_cmp*/v = rl;
        v += 1;
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_swp(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_swp*/v = rl;
        v = new Cnt { N = 70 };
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_lam(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_lam*/v = rl;
        Action act = () => v.Inc();
        act();
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    void T_refl_sw(Cnt ps)
    {
        var ls = new Cnt(); var tp = (new Cnt(), 1); Span<Cnt> sp = _arr; ref Cnt rl = ref _arr[1];
        var /*@refl_sw*/v = rl;
        W(v switch { { Next: 1 } => 1, _ => 2 });
        Console.WriteLine($" | {ls.N} {_s.N} {_arr[0].N} {_arr[1].N} {ps.N} {tp.Item1.N} {_h.S.N}");
    }
    static void Main()
    {
        new K().T_refl_ref(new Cnt());
        new K().T_refl_fset(new Cnt());
        new K().T_refl_finc(new Cnt());
        new K().T_refl_hash(new Cnt());
        new K().T_refl_eq(new Cnt());
        new K().T_refl_out(new Cnt());
        new K().T_refl_iface(new Cnt());
        new K().T_refl_gen(new Cnt());
        new K().T_refl_genref(new Cnt());
        new K().T_refl_ext(new Cnt());
        new K().T_refl_extv(new Cnt());
        new K().T_refl_cmp(new Cnt());
        new K().T_refl_swp(new Cnt());
        new K().T_refl_lam(new Cnt());
        new K().T_refl_sw(new Cnt());
    }
}

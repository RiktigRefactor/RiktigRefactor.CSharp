// ATTACK a y,x
using System;
using System.Collections.Generic;
struct S
{
    public int F;
    public int Bump() => ++F;
    public int Prop { get => ++F; }
    public int this[int i] => ++F;
    public override string ToString() => "S" + (++F);
    public void Deconstruct(out int a, out int b) { a = ++F; b = 0; }
    public static bool operator ==(S a, S b) => true;
    public static bool operator !=(S a, S b) => false;
    public static explicit operator int(S a) => a.F;
    public static int operator +(S a, int b) => a.F;
    public static S operator ++(S a) { a.F += 10; return a; }
    public static int operator +(S a) => 0;
    public override bool Equals(object o) => true;
    public override int GetHashCode() => 0;
    public event Action E;
    public int Ev() { E += () => { }; F++; return 0; }
}
static class Ex
{
    public static int ExtMut(this ref S s) => ++s.F;
}
class C { public int F; public int P { get => ++F; set => F = value; } public int Q => F * 100; public int BumpF() => ++F; }
ref struct Holder { ref int r; public Holder(ref int x) { r = ref x; } public int Bump() => ++r; public override string ToString() => "" + (++r); }
ref struct Mon { ref int r; public Mon(ref int x) { r = ref x; } public static bool operator ==(Mon m, object o) { m.r++; return false; } public static bool operator !=(Mon m, object o) => true; public override bool Equals(object o) => false; public override int GetHashCode() => 0; }
static class Lazy3 { public static int V = Init(); static int Init() { P.sf += 100; return 1; } }
static class Lazy4 { public static int V = Init(); static Lazy4() { } static int Init() { P.sf += 1000; return 1; } }
class Eff { public Eff() { P.sf += 7; } }
struct Imp { }
class Imp2 { public Func<int> f; public Imp2(Func<int> f) { this.f = f; } public static implicit operator string(Imp2 i) { i.f(); return "s"; } public static implicit operator long(Imp2 i) { i.f(); return 1; } }
class Fm : IFormattable { Func<int> f; public Fm(Func<int> f) { this.f = f; } public string ToString(string a, IFormatProvider b) { f(); return "f"; } }
class Enum2 { Func<int> f; public Enum2(Func<int> f) { this.f = f; } public int Length { get { f(); return 3; } } public int this[int i] { get { f(); return 1; } } }
class Disp : IDisposable { Func<int> f; public Disp(Func<int> f) { this.f = f; } public void Dispose() { } public override int GetHashCode() => f(); }
unsafe class P
{
    public static int sf = 1;
    static readonly int ro = 5;
    const int K = 6;
    static int Bump() => ++sf;
    static int Mut(ref int v) => ++v;
    static int BumpRef(ref int v) => ++v;
    static int BumpPtr(int* p) => ++*p;
    static int BumpSpan(Span<int> s) => ++s[0];
    static int ExtIn(in S s) => 0;
    static int Out(out int v) { v = 9; return 0; }
    static int Call(Func<int> f) => f();
    static int Call2(Action f) { f(); return 0; }
    static long Take(long v) => v;
    static IEnumerable<int> Gen(Func<int> f) { while (true) yield return f(); }
    static string Fmt(object o) => o is System.Collections.IStructuralEquatable ? o.ToString() : o is S s ? "S:" + s.F : o is List<int>.Enumerator ? "enum" : o?.ToString() ?? "null";
    static string /*@a*/M(object x, object y) => Fmt(x) + " | " + Fmt(y);
    static string T0_0() { var s = new S(); return M(s, s.Bump()); }
    static string T0_1() { var s = new S(); return M(s.Bump(), s); }
    static string T1_0() { var s = new S(); return M(s.F, s.Bump()); }
    static string T1_1() { var s = new S(); return M(s.Bump(), s.F); }
    static string T2_0() { var s = new S(); return M(s, s.Prop); }
    static string T2_1() { var s = new S(); return M(s.Prop, s); }
    static string T3_0() { var s = new S(); return M(s, s[0]); }
    static string T3_1() { var s = new S(); return M(s[0], s); }
    static string T4_0() { var s = new S(); return M(s, s.ToString()); }
    static string T4_1() { var s = new S(); return M(s.ToString(), s); }
    static string T5_0() { var s = new S(); return M(s, $"{s}"); }
    static string T5_1() { var s = new S(); return M($"{s}", s); }
    static string T6_0() { var s = new S(); return M(s, s is { Prop: 1 }); }
    static string T6_1() { var s = new S(); return M(s is { Prop: 1 }, s); }
    static string T7_0() { var s = new S(); return M(s, s is (1, _)); }
    static string T7_1() { var s = new S(); return M(s is (1, _), s); }
    static string T8_0() { var s = new S(); return M(s, s.F++); }
    static string T8_1() { var s = new S(); return M(s.F++, s); }
    static string T9_0() { var s = new S(); return M(s, (s.F = 3)); }
    static string T9_1() { var s = new S(); return M((s.F = 3), s); }
    static string T10_0() { var s = new S(); return M(s, Mut(ref s.F)); }
    static string T10_1() { var s = new S(); return M(Mut(ref s.F), s); }
    static string T11_0() { var s = new S(); return M(s, s.ExtMut()); }
    static string T11_1() { var s = new S(); return M(s.ExtMut(), s); }
    static string T12_0() { var s = new S(); return M(s.F, s.ExtMut()); }
    static string T12_1() { var s = new S(); return M(s.ExtMut(), s.F); }
    static string T13_0() { var s = new S(); return M(s, ExtIn(in s)); }
    static string T13_1() { var s = new S(); return M(ExtIn(in s), s); }
    static string T14_0() { var s = new S(); return M(s, s == s); }
    static string T14_1() { var s = new S(); return M(s == s, s); }
    static string T15_0() { var s = new S(); return M(s, s switch { { Prop: 1 } => 1, _ => 2 }); }
    static string T15_1() { var s = new S(); return M(s switch { { Prop: 1 } => 1, _ => 2 }, s); }
    static string T16_0() { var s = new S(); return M(s, (int)s); }
    static string T16_1() { var s = new S(); return M((int)s, s); }
    static string T17_0() { var s = new S(); return M(s, s + 1); }
    static string T17_1() { var s = new S(); return M(s + 1, s); }
    static string T18_0() { var s = new S(); return M(s, s++); }
    static string T18_1() { var s = new S(); return M(s++, s); }
    static string T19_0() { var s = new S(); return M(s.F, s++); }
    static string T19_1() { var s = new S(); return M(s++, s.F); }
    static string T20_0() { var s = new S(); return M(s, +s); }
    static string T20_1() { var s = new S(); return M(+s, s); }
    static string T21_0() { var s = new S(); S? n = s; return M(n, n.Value.Bump()); }
    static string T21_1() { var s = new S(); S? n = s; return M(n.Value.Bump(), n); }
    static string T22_0() { var s = new S(); S? n = s; return M(n, n?.Bump()); }
    static string T22_1() { var s = new S(); S? n = s; return M(n?.Bump(), n); }
    static string T23_0() { var s = new S(); return M(s, s.Ev()); }
    static string T23_1() { var s = new S(); return M(s.Ev(), s); }
    static string T24_0() { var t = (new S(), 1); return M(t, t.Item1.Bump()); }
    static string T24_1() { var t = (new S(), 1); return M(t.Item1.Bump(), t); }
    static string T25_0() { var t = (new S(), 1); return M(t.Item1, t.Item1.Bump()); }
    static string T25_1() { var t = (new S(), 1); return M(t.Item1.Bump(), t.Item1); }
    static string T26_0() { var t = (new S(), 1); return M(t.Item1.F, t.Item1.Bump()); }
    static string T26_1() { var t = (new S(), 1); return M(t.Item1.Bump(), t.Item1.F); }
    static string T27_0() { var a = new S[1]; return M(a[0], a[0].Bump()); }
    static string T27_1() { var a = new S[1]; return M(a[0].Bump(), a[0]); }
    static string T28_0() { var a = new S[1]; return M(a[0].F, a[0].Bump()); }
    static string T28_1() { var a = new S[1]; return M(a[0].Bump(), a[0].F); }
    static string T29_0() { int x = 1; return M(x, x++); }
    static string T29_1() { int x = 1; return M(x++, x); }
    static string T30_0() { int x = 1; return M(x, (x += 1)); }
    static string T30_1() { int x = 1; return M((x += 1), x); }
    static string T31_0() { int x = 1, y = 2; return M(x, ((x, y) = (y, x)).Item1); }
    static string T31_1() { int x = 1, y = 2; return M(((x, y) = (y, x)).Item1, x); }
    static string T32_0() { int? x = null; return M(x, (x ??= 5)); }
    static string T32_1() { int? x = null; return M((x ??= 5), x); }
    static string T33_0() { int x = 1; return M(x, Out(out x)); }
    static string T33_1() { int x = 1; return M(Out(out x), x); }
    static string T34_0() { int x = 1; return M(x, int.TryParse("5", out x)); }
    static string T34_1() { int x = 1; return M(int.TryParse("5", out x), x); }
    static string T35_0() { int x = 1; return M(x, new C { P = x = 4 }.P); }
    static string T35_1() { int x = 1; return M(new C { P = x = 4 }.P, x); }
    static string T36_0() { int x = 1; return M(x, Call(() => x = 4)); }
    static string T36_1() { int x = 1; return M(Call(() => x = 4), x); }
    static string T37_0() { int x = 1; return M(x, ((Func<int>)(() => x = 5))()); }
    static string T37_1() { int x = 1; return M(((Func<int>)(() => x = 5))(), x); }
    static string T38_0() { int x = 1; return M(x, x switch { _ when (x = 5) > 0 => 1, _ => 2 }); }
    static string T38_1() { int x = 1; return M(x switch { _ when (x = 5) > 0 => 1, _ => 2 }, x); }
    static string T39_0() { int x = 1; return M(x, $"{x = 5}"); }
    static string T39_1() { int x = 1; return M($"{x = 5}", x); }
    static string T40_0() { int x = 1; return M(x, new { A = x = 5 }.A); }
    static string T40_1() { int x = 1; return M(new { A = x = 5 }.A, x); }
    static string T41_0() { int x = 1; ref int r = ref x; return M(x, r++); }
    static string T41_1() { int x = 1; ref int r = ref x; return M(r++, x); }
    static string T42_0() { int x = 1; ref int r = ref x; return M(r, x++); }
    static string T42_1() { int x = 1; ref int r = ref x; return M(x++, r); }
    static string T43_0() { int x = 1; ref int r = ref x; return M(x, Mut(ref r)); }
    static string T43_1() { int x = 1; ref int r = ref x; return M(Mut(ref r), x); }
    static string T44_0() { int x = 1; ref int r = ref x; return M(x, BumpRef(ref r)); }
    static string T44_1() { int x = 1; ref int r = ref x; return M(BumpRef(ref r), x); }
    static string T45_0() { int x = 1; int* p = &x; return M(x, (*p)++); }
    static string T45_1() { int x = 1; int* p = &x; return M((*p)++, x); }
    static string T46_0() { int x = 1; int* p = &x; return M(x, BumpPtr(p)); }
    static string T46_1() { int x = 1; int* p = &x; return M(BumpPtr(p), x); }
    static string T47_0() { int x = 1; var sp = new Span<int>(ref x); return M(x, sp[0]++); }
    static string T47_1() { int x = 1; var sp = new Span<int>(ref x); return M(sp[0]++, x); }
    static string T48_0() { int x = 1; var sp = new Span<int>(ref x); return M(x, BumpSpan(sp)); }
    static string T48_1() { int x = 1; var sp = new Span<int>(ref x); return M(BumpSpan(sp), x); }
    static string T49_0() { int x = 1; var h = new Holder(ref x); return M(x, h.Bump()); }
    static string T49_1() { int x = 1; var h = new Holder(ref x); return M(h.Bump(), x); }
    static string T50_0() { int x = 1; var h = new Holder(ref x); return M(x, h.ToString()); }
    static string T50_1() { int x = 1; var h = new Holder(ref x); return M(h.ToString(), x); }
    static string T51_0() { int x = 1; int Inc() => ++x; return M(x, Inc()); }
    static string T51_1() { int x = 1; int Inc() => ++x; return M(Inc(), x); }
    static string T52_0() { int x = 1; Func<int> inc = () => ++x; return M(x, inc()); }
    static string T52_1() { int x = 1; Func<int> inc = () => ++x; return M(inc(), x); }
    static string T53_0() { int x = 1; Func<int> inc = () => ++x; return M(x, Call(inc)); }
    static string T53_1() { int x = 1; Func<int> inc = () => ++x; return M(Call(inc), x); }
    static string T54_0() { int x = 1; Func<int> inc = () => ++x; var lz = new Lazy<int>(inc); return M(x, lz.Value); }
    static string T54_1() { int x = 1; Func<int> inc = () => ++x; var lz = new Lazy<int>(inc); return M(lz.Value, x); }
    static string T55_0() { int x = 1; Func<int> inc = () => ++x; var en = Gen(inc).GetEnumerator();  return M(x, en.MoveNext()); }
    static string T55_1() { int x = 1; Func<int> inc = () => ++x; var en = Gen(inc).GetEnumerator();  return M(en.MoveNext(), x); }
    static string T56_0() { int x = 1; void Inc() => ++x; Action a = Inc; return M(x, Call2(a)); }
    static string T56_1() { int x = 1; void Inc() => ++x; Action a = Inc; return M(Call2(a), x); }
    static string T57_0() { int x = 1; ref int r = ref x; int Inc() => 0; return M(x, BumpRef(ref r) + Inc()); }
    static string T57_1() { int x = 1; ref int r = ref x; int Inc() => 0; return M(BumpRef(ref r) + Inc(), x); }
    static string T58_0() { var c = new C(); return M(c.P, c.Q); }
    static string T58_1() { var c = new C(); return M(c.Q, c.P); }
    static string T59_0() { var c = new C(); return M(c, (c = new C()).P); }
    static string T59_1() { var c = new C(); return M((c = new C()).P, c); }
    static string T60_0() { var c = new C(); var d = c; return M(c.F, d.F++); }
    static string T60_1() { var c = new C(); var d = c; return M(d.F++, c.F); }
    static string T61_0() { var c = new C(); return M(c.F, c.BumpF()); }
    static string T61_1() { var c = new C(); return M(c.BumpF(), c.F); }
    static string T62_0() {  return M(sf, Bump()); }
    static string T62_1() {  return M(Bump(), sf); }
    static string T63_0() {  return M(P.sf, Bump()); }
    static string T63_1() {  return M(Bump(), P.sf); }
    static string T64_0() {  return M(sf, Lazy3.V); }
    static string T64_1() {  return M(Lazy3.V, sf); }
    static string T65_0() {  return M(sf, new Eff().ToString().Length); }
    static string T65_1() {  return M(new Eff().ToString().Length, sf); }
    static string T66_0() {  return M(sf, typeof(Lazy4).GetHashCode() * 0 + Lazy4.V); }
    static string T66_1() {  return M(typeof(Lazy4).GetHashCode() * 0 + Lazy4.V, sf); }
    static string T67_0() {  return M(ro, Bump()); }
    static string T67_1() {  return M(Bump(), ro); }
    static string T68_0() {  return M(K, Bump()); }
    static string T68_1() {  return M(Bump(), K); }
    static string T69_0() { int x = 1; return M((object)x, x++); }
    static string T69_1() { int x = 1; return M(x++, (object)x); }
    static string T70_0() { int x = 1; return M(x + 0, x++); }
    static string T70_1() { int x = 1; return M(x++, x + 0); }
    static string T71_0() { int x = 1; return M(-x, x++); }
    static string T71_1() { int x = 1; return M(x++, -x); }
    static string T72_0() { int x = 1; return M((long)x, x++); }
    static string T72_1() { int x = 1; return M(x++, (long)x); }
    static string T73_0() { int x = 1; return M(x == 1, x++); }
    static string T73_1() { int x = 1; return M(x++, x == 1); }
    static string T74_0() { int x = 1; return M((x, 2), x++); }
    static string T74_1() { int x = 1; return M(x++, (x, 2)); }
    static string T75_0() { int x = 1; return M(x > 0 ? 1 : 2, x++); }
    static string T75_1() { int x = 1; return M(x++, x > 0 ? 1 : 2); }
    static string T76_0() { int x = 1; return M(checked(x + 1), x++); }
    static string T76_1() { int x = 1; return M(x++, checked(x + 1)); }
    static string T77_0() { int x = 1; return M(x, checked(x++)); }
    static string T77_1() { int x = 1; return M(checked(x++), x); }
    static string T78_0() { int x = 1; return M((x), (x++)); }
    static string T78_1() { int x = 1; return M((x++), (x)); }
    static string T79_0() { int x = 1; return M(x!, x++); }
    static string T79_1() { int x = 1; return M(x++, x!); }
    static string T80_0() { string z = "a"; return M(z, (z += "b")); }
    static string T80_1() { string z = "a"; return M((z += "b"), z); }
    static string T81_0() { string z = "a"; return M(z + "c", (z += "b")); }
    static string T81_1() { string z = "a"; return M((z += "b"), z + "c"); }
    static string T82_0() { string z = "a"; return M(z?.Length, (z = null)); }
    static string T82_1() { string z = "a"; return M((z = null), z?.Length); }
    static string T83_0() { int[] a = { 1 }; return M(a.Length, (a = new int[5]).Length); }
    static string T83_1() { int[] a = { 1 }; return M((a = new int[5]).Length, a.Length); }
    static string T84_0() { int[] a = { 1 }; return M(a[0], a[0]++); }
    static string T84_1() { int[] a = { 1 }; return M(a[0]++, a[0]); }
    static string T85_0() { int[] a = { 1 }; int i = 0; return M(i, a[i++]); }
    static string T85_1() { int[] a = { 1 }; int i = 0; return M(a[i++], i); }
    static string T86_0() { var e = new List<int> { 1, 2 }.GetEnumerator(); return M(e.Current, e.MoveNext()); }
    static string T86_1() { var e = new List<int> { 1, 2 }.GetEnumerator(); return M(e.MoveNext(), e.Current); }
    static string T87_0() { var e = new List<int> { 1, 2 }.GetEnumerator(); return M(e, e.MoveNext()); }
    static string T87_1() { var e = new List<int> { 1, 2 }.GetEnumerator(); return M(e.MoveNext(), e); }
    static string T88_0() { int x = 1; Mon mon = new(ref x); return M(x, mon == null); }
    static string T88_1() { int x = 1; Mon mon = new(ref x); return M(mon == null, x); }
    static string T89_0() { int x = 1; return M(x, default(Imp)); }
    static string T89_1() { int x = 1; return M(default(Imp), x); }
    static string T90_0() { int x = 1; object o = new Imp2(() => x++); return M(x, (string)(dynamic)o == null ? 0 : 1); }
    static string T90_1() { int x = 1; object o = new Imp2(() => x++); return M((string)(dynamic)o == null ? 0 : 1, x); }
    static string T91_0() { int x = 1; var conv = new Imp2(() => x++); return M(x, Take(conv)); }
    static string T91_1() { int x = 1; var conv = new Imp2(() => x++); return M(Take(conv), x); }
    static string T92_0() { int x = 1; IFormattable f = new Fm(() => x++); return M(x, $"{f}"); }
    static string T92_1() { int x = 1; IFormattable f = new Fm(() => x++); return M($"{f}", x); }
    static string T93_0() { int x = 1; var en2 = new Enum2(() => x++); return M(x, en2 is [1, ..]); }
    static string T93_1() { int x = 1; var en2 = new Enum2(() => x++); return M(en2 is [1, ..], x); }
    static string T94_0() { int x = 1; var en2 = new Enum2(() => x++); return M(x, en2[^1]); }
    static string T94_1() { int x = 1; var en2 = new Enum2(() => x++); return M(en2[^1], x); }
    static string T95_0() { int x = 1; var en2 = new Enum2(() => x++); return M(x, en2?[0]); }
    static string T95_1() { int x = 1; var en2 = new Enum2(() => x++); return M(en2?[0], x); }
    static string T96_0() { int x = 1; using var dz = new Disp(() => x++); return M(x, dz.GetHashCode()); }
    static string T96_1() { int x = 1; using var dz = new Disp(() => x++); return M(dz.GetHashCode(), x); }
    static string T97_0() { int x = 1; var w = new WeakReference(null); return M(x, x = 2); }
    static string T97_1() { int x = 1; var w = new WeakReference(null); return M(x = 2, x); }
    static void Main()
    {
        Console.WriteLine("0_0 " + T0_0());
        Console.WriteLine("0_1 " + T0_1());
        Console.WriteLine("1_0 " + T1_0());
        Console.WriteLine("1_1 " + T1_1());
        Console.WriteLine("2_0 " + T2_0());
        Console.WriteLine("2_1 " + T2_1());
        Console.WriteLine("3_0 " + T3_0());
        Console.WriteLine("3_1 " + T3_1());
        Console.WriteLine("4_0 " + T4_0());
        Console.WriteLine("4_1 " + T4_1());
        Console.WriteLine("5_0 " + T5_0());
        Console.WriteLine("5_1 " + T5_1());
        Console.WriteLine("6_0 " + T6_0());
        Console.WriteLine("6_1 " + T6_1());
        Console.WriteLine("7_0 " + T7_0());
        Console.WriteLine("7_1 " + T7_1());
        Console.WriteLine("8_0 " + T8_0());
        Console.WriteLine("8_1 " + T8_1());
        Console.WriteLine("9_0 " + T9_0());
        Console.WriteLine("9_1 " + T9_1());
        Console.WriteLine("10_0 " + T10_0());
        Console.WriteLine("10_1 " + T10_1());
        Console.WriteLine("11_0 " + T11_0());
        Console.WriteLine("11_1 " + T11_1());
        Console.WriteLine("12_0 " + T12_0());
        Console.WriteLine("12_1 " + T12_1());
        Console.WriteLine("13_0 " + T13_0());
        Console.WriteLine("13_1 " + T13_1());
        Console.WriteLine("14_0 " + T14_0());
        Console.WriteLine("14_1 " + T14_1());
        Console.WriteLine("15_0 " + T15_0());
        Console.WriteLine("15_1 " + T15_1());
        Console.WriteLine("16_0 " + T16_0());
        Console.WriteLine("16_1 " + T16_1());
        Console.WriteLine("17_0 " + T17_0());
        Console.WriteLine("17_1 " + T17_1());
        Console.WriteLine("18_0 " + T18_0());
        Console.WriteLine("18_1 " + T18_1());
        Console.WriteLine("19_0 " + T19_0());
        Console.WriteLine("19_1 " + T19_1());
        Console.WriteLine("20_0 " + T20_0());
        Console.WriteLine("20_1 " + T20_1());
        Console.WriteLine("21_0 " + T21_0());
        Console.WriteLine("21_1 " + T21_1());
        Console.WriteLine("22_0 " + T22_0());
        Console.WriteLine("22_1 " + T22_1());
        Console.WriteLine("23_0 " + T23_0());
        Console.WriteLine("23_1 " + T23_1());
        Console.WriteLine("24_0 " + T24_0());
        Console.WriteLine("24_1 " + T24_1());
        Console.WriteLine("25_0 " + T25_0());
        Console.WriteLine("25_1 " + T25_1());
        Console.WriteLine("26_0 " + T26_0());
        Console.WriteLine("26_1 " + T26_1());
        Console.WriteLine("27_0 " + T27_0());
        Console.WriteLine("27_1 " + T27_1());
        Console.WriteLine("28_0 " + T28_0());
        Console.WriteLine("28_1 " + T28_1());
        Console.WriteLine("29_0 " + T29_0());
        Console.WriteLine("29_1 " + T29_1());
        Console.WriteLine("30_0 " + T30_0());
        Console.WriteLine("30_1 " + T30_1());
        Console.WriteLine("31_0 " + T31_0());
        Console.WriteLine("31_1 " + T31_1());
        Console.WriteLine("32_0 " + T32_0());
        Console.WriteLine("32_1 " + T32_1());
        Console.WriteLine("33_0 " + T33_0());
        Console.WriteLine("33_1 " + T33_1());
        Console.WriteLine("34_0 " + T34_0());
        Console.WriteLine("34_1 " + T34_1());
        Console.WriteLine("35_0 " + T35_0());
        Console.WriteLine("35_1 " + T35_1());
        Console.WriteLine("36_0 " + T36_0());
        Console.WriteLine("36_1 " + T36_1());
        Console.WriteLine("37_0 " + T37_0());
        Console.WriteLine("37_1 " + T37_1());
        Console.WriteLine("38_0 " + T38_0());
        Console.WriteLine("38_1 " + T38_1());
        Console.WriteLine("39_0 " + T39_0());
        Console.WriteLine("39_1 " + T39_1());
        Console.WriteLine("40_0 " + T40_0());
        Console.WriteLine("40_1 " + T40_1());
        Console.WriteLine("41_0 " + T41_0());
        Console.WriteLine("41_1 " + T41_1());
        Console.WriteLine("42_0 " + T42_0());
        Console.WriteLine("42_1 " + T42_1());
        Console.WriteLine("43_0 " + T43_0());
        Console.WriteLine("43_1 " + T43_1());
        Console.WriteLine("44_0 " + T44_0());
        Console.WriteLine("44_1 " + T44_1());
        Console.WriteLine("45_0 " + T45_0());
        Console.WriteLine("45_1 " + T45_1());
        Console.WriteLine("46_0 " + T46_0());
        Console.WriteLine("46_1 " + T46_1());
        Console.WriteLine("47_0 " + T47_0());
        Console.WriteLine("47_1 " + T47_1());
        Console.WriteLine("48_0 " + T48_0());
        Console.WriteLine("48_1 " + T48_1());
        Console.WriteLine("49_0 " + T49_0());
        Console.WriteLine("49_1 " + T49_1());
        Console.WriteLine("50_0 " + T50_0());
        Console.WriteLine("50_1 " + T50_1());
        Console.WriteLine("51_0 " + T51_0());
        Console.WriteLine("51_1 " + T51_1());
        Console.WriteLine("52_0 " + T52_0());
        Console.WriteLine("52_1 " + T52_1());
        Console.WriteLine("53_0 " + T53_0());
        Console.WriteLine("53_1 " + T53_1());
        Console.WriteLine("54_0 " + T54_0());
        Console.WriteLine("54_1 " + T54_1());
        Console.WriteLine("55_0 " + T55_0());
        Console.WriteLine("55_1 " + T55_1());
        Console.WriteLine("56_0 " + T56_0());
        Console.WriteLine("56_1 " + T56_1());
        Console.WriteLine("57_0 " + T57_0());
        Console.WriteLine("57_1 " + T57_1());
        Console.WriteLine("58_0 " + T58_0());
        Console.WriteLine("58_1 " + T58_1());
        Console.WriteLine("59_0 " + T59_0());
        Console.WriteLine("59_1 " + T59_1());
        Console.WriteLine("60_0 " + T60_0());
        Console.WriteLine("60_1 " + T60_1());
        Console.WriteLine("61_0 " + T61_0());
        Console.WriteLine("61_1 " + T61_1());
        Console.WriteLine("62_0 " + T62_0());
        Console.WriteLine("62_1 " + T62_1());
        Console.WriteLine("63_0 " + T63_0());
        Console.WriteLine("63_1 " + T63_1());
        Console.WriteLine("64_0 " + T64_0());
        Console.WriteLine("64_1 " + T64_1());
        Console.WriteLine("65_0 " + T65_0());
        Console.WriteLine("65_1 " + T65_1());
        Console.WriteLine("66_0 " + T66_0());
        Console.WriteLine("66_1 " + T66_1());
        Console.WriteLine("67_0 " + T67_0());
        Console.WriteLine("67_1 " + T67_1());
        Console.WriteLine("68_0 " + T68_0());
        Console.WriteLine("68_1 " + T68_1());
        Console.WriteLine("69_0 " + T69_0());
        Console.WriteLine("69_1 " + T69_1());
        Console.WriteLine("70_0 " + T70_0());
        Console.WriteLine("70_1 " + T70_1());
        Console.WriteLine("71_0 " + T71_0());
        Console.WriteLine("71_1 " + T71_1());
        Console.WriteLine("72_0 " + T72_0());
        Console.WriteLine("72_1 " + T72_1());
        Console.WriteLine("73_0 " + T73_0());
        Console.WriteLine("73_1 " + T73_1());
        Console.WriteLine("74_0 " + T74_0());
        Console.WriteLine("74_1 " + T74_1());
        Console.WriteLine("75_0 " + T75_0());
        Console.WriteLine("75_1 " + T75_1());
        Console.WriteLine("76_0 " + T76_0());
        Console.WriteLine("76_1 " + T76_1());
        Console.WriteLine("77_0 " + T77_0());
        Console.WriteLine("77_1 " + T77_1());
        Console.WriteLine("78_0 " + T78_0());
        Console.WriteLine("78_1 " + T78_1());
        Console.WriteLine("79_0 " + T79_0());
        Console.WriteLine("79_1 " + T79_1());
        Console.WriteLine("80_0 " + T80_0());
        Console.WriteLine("80_1 " + T80_1());
        Console.WriteLine("81_0 " + T81_0());
        Console.WriteLine("81_1 " + T81_1());
        Console.WriteLine("82_0 " + T82_0());
        Console.WriteLine("82_1 " + T82_1());
        Console.WriteLine("83_0 " + T83_0());
        Console.WriteLine("83_1 " + T83_1());
        Console.WriteLine("84_0 " + T84_0());
        Console.WriteLine("84_1 " + T84_1());
        Console.WriteLine("85_0 " + T85_0());
        Console.WriteLine("85_1 " + T85_1());
        Console.WriteLine("86_0 " + T86_0());
        Console.WriteLine("86_1 " + T86_1());
        Console.WriteLine("87_0 " + T87_0());
        Console.WriteLine("87_1 " + T87_1());
        Console.WriteLine("88_0 " + T88_0());
        Console.WriteLine("88_1 " + T88_1());
        Console.WriteLine("89_0 " + T89_0());
        Console.WriteLine("89_1 " + T89_1());
        Console.WriteLine("90_0 " + T90_0());
        Console.WriteLine("90_1 " + T90_1());
        Console.WriteLine("91_0 " + T91_0());
        Console.WriteLine("91_1 " + T91_1());
        Console.WriteLine("92_0 " + T92_0());
        Console.WriteLine("92_1 " + T92_1());
        Console.WriteLine("93_0 " + T93_0());
        Console.WriteLine("93_1 " + T93_1());
        Console.WriteLine("94_0 " + T94_0());
        Console.WriteLine("94_1 " + T94_1());
        Console.WriteLine("95_0 " + T95_0());
        Console.WriteLine("95_1 " + T95_1());
        Console.WriteLine("96_0 " + T96_0());
        Console.WriteLine("96_1 " + T96_1());
        Console.WriteLine("97_0 " + T97_0());
        Console.WriteLine("97_1 " + T97_1());
    }
}

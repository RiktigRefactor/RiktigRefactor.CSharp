// ATTACK m0_1 extracted --all
// ATTACK m0_2 extracted --all
// ATTACK m0_3 extracted --all
// ATTACK m0_4 extracted --all
// ATTACK m0_5 extracted --all
// ATTACK m0_6 extracted --all
// ATTACK m0_7 extracted --all
// ATTACK m0_8 extracted --all
// ATTACK m1_1 extracted --all
// ATTACK m1_2 extracted --all
// ATTACK m1_3 extracted --all
// ATTACK m1_4 extracted --all
// ATTACK m2_1 extracted --all
// ATTACK m2_2 extracted --all
// ATTACK m2_3 extracted --all
// ATTACK m2_4 extracted --all
// ATTACK m2_5 extracted --all
// ATTACK m3_1 extracted --all
// ATTACK m3_2 extracted --all
// ATTACK m3_3 extracted --all
// ATTACK m4_1 extracted --all
// ATTACK m4_2 extracted --all
// ATTACK m4_3 extracted --all
// ATTACK m4_4 extracted --all
// ATTACK m4_5 extracted --all
// ATTACK m4_6 extracted --all
// ATTACK m4_7 extracted --all
// ATTACK m5_1 extracted --all
#nullable disable
#pragma warning disable
using System;
using System.Collections;
using System.Collections.Generic;
class St { public int V; }
struct Pt { public int X; public int V { get; set; } public int Inc() => ++X; }
static class S { public const int C = 4; public static int F = 2; }
class Seq : IEnumerable<int> { public Box B; public IEnumerator<int> GetEnumerator() { B.X += 3; yield return 1; B.X += 2; yield return 2; } IEnumerator IEnumerable.GetEnumerator() => GetEnumerator(); }
class Disp : IDisposable { public Box B; public void Dispose() => B.X += 7; }
class Box
{
    public int X { get; set; }
    public string Name { get; set; } = "nm";
    public Box In; public Box Next; public Pt Pt; public int[] Arr = { 1, 2 };
    int w; public int W { get => w; set { w = value; X += value; } }
    public int Calc => X + w; public int Get() => ++w;
    public void Mut() => X++;
    public override string ToString() { X += 5; return "box"; }
    public static Box operator +(Box b, int i) { b.X += i; return b; }
    public static implicit operator int(Box b) { b.X += 1; return 1; }
    public void Deconstruct(out int a, out int b) { a = X; b = X++; }
}
class P
{
    int f = 3; readonly int r = 5; St g = new St(); St st; const int K = 11;
    static int H(object o) => o switch { null => 0, int i => i, long l => (int)l + 1, bool b => b ? 5 : 6, string t => t.Length * 7 + (t.Length > 0 ? t[^1] : 0), _ => 9 };
    int M0(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => q.X++; Action inc = () => q.X--;
        void Loc() { x--; }
        h = (/*[m0_1*/this.f/*]m0_1*/);
        foreach (var i1 in new[] { 1, 2, 3 })
        {
            h = /*[m0_2*/this.f/*]m0_2*/;
            h = (/*[m0_3*/this.f/*]m0_3*/);
            h = /*[m0_4*/this.f/*]m0_4*/;
            if (x > 6) break;
        }
        h = /*[m0_5*/this.f/*]m0_5*/;
        for (var i2 = 0; i2 < 3; i2++)
        {
            x = p.X;
            var t3 = /*[m0_6*/this.f/*]m0_6*/;
        }
        h = /*[m0_7*/this.f/*]m0_7*/;
        h = /*[m0_8*/this.f/*]m0_8*/;
        return acc + H(h);
    }

    int M1(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => acc++; Action inc = () => q.X--;
        void Loc() { acc--; }
        st.V = 1;
        acc += H((/*[m1_1*/x / y/*]m1_1*/)) + H(/*[m1_2*/"k"/*]m1_2*/);
        acc = acc * 31 + H((/*[m1_3*/x / y/*]m1_3*/));
        try
        {
            acc = acc * 31 + H(/*[m1_4*/"k"/*]m1_4*/);
        }
        catch (Exception) { acc += 100; }
        return acc + H(h);
    }

    int M2(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => y = 1; Action inc = () => s = "w";
        void Loc() { p.X--; }
        h = (/*[m2_1*/$"{s}b"/*]m2_1*/);
        h = (/*[m2_2*/$"{s}b"/*]m2_2*/);
        h = (/*[m2_3*/$"{s}b"/*]m2_3*/);
        h = (/*[m2_4*/x + y/*]m2_4*/);
        h = (/*[m2_5*/x + y/*]m2_5*/);
        return acc + H(h);
    }

    int M3(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => q.X++; Action inc = () => acc += 2;
        void Loc() { this.f = 4; }
        acc = acc * 31 + H((/*[m3_1*/x > y/*]m3_1*/));
        acc = acc * 31 + H((/*[m3_2*/x > y/*]m3_2*/));
        acc = acc * 31 + H((/*[m3_3*/x > y/*]m3_3*/));
        return acc + H(h);
    }

    int M4(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => p.X += 2; Action inc = () => a[0]++;
        void Loc() { this.f = 4; }
        acc = acc * 31 + H(/*[m4_1*/"k"/*]m4_1*/);
        acc = acc * 31 + H((/*[m4_2*/"k"/*]m4_2*/));
        acc = acc * 31 + H(/*[m4_3*/"k"/*]m4_3*/);
        try
        {
            acc += H(/*[m4_4*/"k"/*]m4_4*/) + H(/*[m4_5*/"k"/*]m4_5*/);
            x += 2;
        }
        catch (Exception) { acc += 100; }
        acc = acc * 31 + H(/*[m4_6*/"k"/*]m4_6*/);
        (p.X, q.X) = (1, 5);
        foreach (var i3 in a)
        {
            acc = acc * 31 + H(/*[m4_7*/"k"/*]m4_7*/);
            x++;
            if (y == 2) continue;
        }
        return acc + H(h);
    }

    int M5(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => y = 1; Action inc = () => acc += 2;
        void Loc() { this.f = 4; }
        Loc();
        x = y;
        foreach (var i3 in new[] { 1, 2, 3 })
        {
            int.TryParse("5", out x);
        }
        inc();
        acc = acc * 31 + H((/*[m5_1*/(x, p.X).Item2/*]m5_1*/));
        p.Name = "abcd";
        return acc + H(h);
    }

    static void Main()
    {
        for (var k = 0; k < 16; k++)
        {
            Try("M0", k, (o, p, q) => o.M0(k & 3, (k >> 1) & 3, p, q, new[] { 1, k }, k % 3 == 0 ? null : k));
            Try("M1", k, (o, p, q) => o.M1(k & 3, (k >> 1) & 3, p, q, new[] { 1, k }, k % 3 == 0 ? null : k));
            Try("M2", k, (o, p, q) => o.M2(k & 3, (k >> 1) & 3, p, q, new[] { 1, k }, k % 3 == 0 ? null : k));
            Try("M3", k, (o, p, q) => o.M3(k & 3, (k >> 1) & 3, p, q, new[] { 1, k }, k % 3 == 0 ? null : k));
            Try("M4", k, (o, p, q) => o.M4(k & 3, (k >> 1) & 3, p, q, new[] { 1, k }, k % 3 == 0 ? null : k));
            Try("M5", k, (o, p, q) => o.M5(k & 3, (k >> 1) & 3, p, q, new[] { 1, k }, k % 3 == 0 ? null : k));
        }
    }
    static void Try(string name, int k, Func<P, Box, Box, int> run)
    {
        S.F = 2;
        var p = new Box { X = k }; p.In = new Box { X = 6 }; p.Next = k == 5 ? null : p;
        var q = (k & 4) != 0 ? p : new Box { X = 2 };
        string result;
        try { result = run(new P(), p, q).ToString(); } catch (Exception e) { result = e.GetType().Name; }
        Console.WriteLine(name + " " + k + " " + result + " " + p.X + " " + q.X);
    }
}

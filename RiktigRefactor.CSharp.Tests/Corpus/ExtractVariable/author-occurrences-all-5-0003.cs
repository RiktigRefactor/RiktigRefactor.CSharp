// ATTACK m0_1 extracted --all
// ATTACK m0_2 extracted --all
// ATTACK m0_3 extracted --all
// ATTACK m1_1 extracted --all
// ATTACK m1_2 extracted --all
// ATTACK m1_3 extracted --all
// ATTACK m1_4 extracted --all
// ATTACK m1_5 extracted --all
// ATTACK m1_6 extracted --all
// ATTACK m2_1 extracted --all
// ATTACK m2_2 extracted --all
// ATTACK m3_1 extracted --all
// ATTACK m3_2 extracted --all
// ATTACK m4_1 extracted --all
// ATTACK m4_2 extracted --all
// ATTACK m4_3 extracted --all
// ATTACK m4_4 extracted --all
// ATTACK m4_5 extracted --all
// ATTACK m4_6 extracted --all
// ATTACK m4_7 extracted --all
// ATTACK m4_8 extracted --all
// ATTACK m4_9 extracted --all
// ATTACK m5_1 extracted --all
// ATTACK m5_2 extracted --all
// ATTACK m5_3 extracted --all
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
        Action act = () => x++; Action inc = () => s = "w";
        void Loc() { p.X--; }
        acc = acc * 31 + H(/*[m0_1*/x/*]m0_1*/);
        acc = acc * 31 + H((/*[m0_2*/x/*]m0_2*/));
        Func<object> l1 = () => (/*[m0_3*/p.In.X/*]m0_3*/);
        acc += H(l1());
        return acc + H(h);
    }

    int M1(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => acc++; Action inc = () => acc += 2;
        void Loc() { this.f = 4; }
        L1:
        acc++;
        acc = acc * 31 + H((/*[m1_1*/s/*]m1_1*/));
        acc = acc * 31 + H(/*[m1_2*/s/*]m1_2*/);
        if (jumps++ < 2) goto L1;
        try
        {
            acc = acc * 31 + H(/*[m1_3*/s/*]m1_3*/);
            acc = acc * 31 + H(/*[m1_4*/s/*]m1_4*/);
            x = y;
        }
        catch (Exception) { acc += 100; }
        q += 1;
        switch (x)
        {
            case 1:
            {
                acc += H((/*[m1_5*/s/*]m1_5*/)) + H((/*[m1_6*/s/*]m1_6*/));
                break;
            }
            default:
                acc += 3;
                break;
        }
        x = y;
        p.In = q;
        return acc + H(h);
    }

    int M2(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => x++; Action inc = () => a[0]++;
        void Loc() { acc--; }
        acc = acc * 31 + H((/*[m2_1*/x / y/*]m2_1*/));
        acc = acc * 31 + H((/*[m2_2*/x > y/*]m2_2*/));
        int.TryParse("5", out x);
        _ = $"{q}";
        return acc + H(h);
    }

    int M3(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => p.X += 2; Action inc = () => q.X--;
        void Loc() { x--; }
        n = null;
        if (acc % 2 == 0)
        {
            h = (/*[m3_1*/-x/*]m3_1*/);
        }
        var t3 = (/*[m3_2*/-x/*]m3_2*/);
        s = s + "q";
        _ = $"{q}";
        p.Arr[1] = 6;
        return acc + H(h);
    }

    int M4(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => acc++; Action inc = () => acc += 2;
        void Loc() { p.X--; }
        h = /*[m4_1*/this.f/*]m4_1*/;
        h = (/*[m4_2*/K + x/*]m4_2*/);
        h = (/*[m4_3*/K + x/*]m4_3*/);
        switch (x)
        {
            case 1:
            {
                acc++;
                h = /*[m4_4*/this.f/*]m4_4*/;
                break;
            }
            default:
                acc += 3;
                break;
        }
        foreach (var i1 in a)
        {
            try
            {
                int.TryParse("5", out x);
                if (x > 1)
                {
                    x++;
                    x = p.X;
                    if (p.X < 4)
                    {
                        x = p.X;
                    }
                    else
                    {
                        h = (/*[m4_5*/K + x/*]m4_5*/);
                        h = /*[m4_6*/this.f/*]m4_6*/;
                        h = (/*[m4_7*/K + x/*]m4_7*/);
                    }
                }
                else
                {
                    pt.X++;
                }
                h = /*[m4_8*/this.f/*]m4_8*/;
            }
            catch (Exception) { acc += 100; }
            h = (/*[m4_9*/K + x/*]m4_9*/);
            if (y == 2) continue;
        }
        return acc + H(h);
    }

    int M5(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => acc++; Action inc = () => a[0]++;
        void Loc() { p.X--; }
        h = (/*[m5_1*/-x/*]m5_1*/);
        var t1 = (/*[m5_2*/-x/*]m5_2*/);
        h = (/*[m5_3*/-x/*]m5_3*/);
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

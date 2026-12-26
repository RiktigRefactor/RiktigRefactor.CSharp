// ATTACK m0_1 extracted --all
// ATTACK m0_2 extracted --all
// ATTACK m1_1 extracted --all
// ATTACK m1_2 extracted --all
// ATTACK m1_3 extracted --all
// ATTACK m1_4 extracted --all
// ATTACK m1_5 extracted --all
// ATTACK m1_6 extracted --all
// ATTACK m2_1 extracted --all
// ATTACK m2_2 extracted --all
// ATTACK m2_3 extracted --all
// ATTACK m2_4 extracted --all
// ATTACK m2_5 extracted --all
// ATTACK m2_6 extracted --all
// ATTACK m2_7 extracted --all
// ATTACK m3_1 extracted --all
// ATTACK m3_2 extracted --all
// ATTACK m3_3 extracted --all
// ATTACK m3_4 extracted --all
// ATTACK m3_5 extracted --all
// ATTACK m3_6 extracted --all
// ATTACK m3_7 extracted --all
// ATTACK m3_8 extracted --all
// ATTACK m3_9 extracted --all
// ATTACK m3_10 extracted --all
// ATTACK m3_11 extracted --all
// ATTACK m3_12 extracted --all
// ATTACK m3_13 extracted --all
// ATTACK m3_14 extracted --all
// ATTACK m4_1 extracted --all
// ATTACK m4_2 extracted --all
// ATTACK m4_3 extracted --all
// ATTACK m4_4 extracted --all
// ATTACK m4_5 extracted --all
// ATTACK m4_6 extracted --all
// ATTACK m4_7 extracted --all
// ATTACK m4_8 extracted --all
// ATTACK m4_9 extracted --all
// ATTACK m4_10 extracted --all
// ATTACK m4_11 extracted --all
// ATTACK m4_12 extracted --all
// ATTACK m4_13 extracted --all
// ATTACK m4_14 extracted --all
// ATTACK m5_1 extracted --all
// ATTACK m5_2 extracted --all
// ATTACK m5_3 extracted --all
// ATTACK m5_4 extracted --all
// ATTACK m5_5 extracted --all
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
        Action act = () => this.f++; Action inc = () => q.X--;
        void Loc() { this.f = 4; }
        act();
        h = (/*[m0_1*/S.C/*]m0_1*/);
        foreach (var i3 in new[] { 1, 2, 3 })
        {
            a[0] += 2;
            if (x > 6) break;
        }
        int.TryParse("5", out x);
        x += 2;
        h = /*[m0_2*/S.C/*]m0_2*/;
        return acc + H(h);
    }

    int M1(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => x++; Action inc = () => acc += 2;
        void Loc() { this.f = 4; }
        if (p.X < 4)
        {
            acc = acc * 31 + H(/*[m1_1*/p.X/*]m1_1*/);
            acc = acc * 31 + H(/*[m1_2*/p.X/*]m1_2*/);
        }
        acc = acc * 31 + H((/*[m1_3*/p.X/*]m1_3*/));
        acc += H(/*[m1_4*/p.X/*]m1_4*/) + H((/*[m1_5*/p.X/*]m1_5*/));
        acc = acc * 31 + H((/*[m1_6*/p.X/*]m1_6*/));
        return acc + H(h);
    }

    int M2(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => acc++; Action inc = () => s = "w";
        void Loc() { p.X--; }
        if (y != 0)
        {
            acc += H((/*[m2_1*/p.X + 1/*]m2_1*/)) + H((/*[m2_2*/p.X / y/*]m2_2*/));
        }
        foreach (var i1 in a)
        {
            acc = acc * 31 + H((/*[m2_3*/p.X + 1/*]m2_3*/));
            acc = acc * 31 + H((/*[m2_4*/p.X + 1/*]m2_4*/));
            if (y == 2) continue;
        }
        acc = acc * 31 + H((/*[m2_5*/p.X / y/*]m2_5*/));
        acc = acc * 31 + H((/*[m2_6*/p.X / y/*]m2_6*/));
        acc = acc * 31 + H((/*[m2_7*/p.X + 1/*]m2_7*/));
        return acc + H(h);
    }

    int M3(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => q.X++; Action inc = () => s = "w";
        void Loc() { this.f = 4; }
        h = (/*[m3_1*/p.Pt.X/*]m3_1*/);
        if (y != 0)
        {
            h = /*[m3_2*/s/*]m3_2*/;
        }
        else
        {
            if (acc % 2 == 0)
            {
                foreach (var i1 in a)
                {
                    if (acc % 2 == 0)
                    {
                        h = /*[m3_3*/s/*]m3_3*/;
                        acc++;
                        acc++;
                    }
                    else
                    {
                        var t2 = (/*[m3_4*/p.Pt.X/*]m3_4*/);
                        acc++;
                        acc++;
                    }
                    h = /*[m3_5*/s/*]m3_5*/;
                    h = (/*[m3_6*/p.Pt.X/*]m3_6*/);
                    if (y == 2) continue;
                }
                throw new InvalidOperationException("e");
            }
            else
            {
                if (x > 1)
                {
                    if (y != 0)
                    {
                        acc++;
                        acc++;
                    }
                    acc++;
                    h = /*[m3_7*/s/*]m3_7*/;
                    return acc;
                }
                if (x > 1)
                {
                    if (p.X < 4)
                    {
                        acc++;
                        h = (/*[m3_8*/p.Pt.X/*]m3_8*/);
                        acc++;
                        return acc;
                    }
                    if (x > 1)
                    {
                        h = (/*[m3_9*/p.Pt.X/*]m3_9*/);
                        h = (/*[m3_10*/p.Pt.X/*]m3_10*/);
                        h = /*[m3_11*/s/*]m3_11*/;
                    }
                    else
                    {
                        acc++;
                    }
                    acc++;
                }
            }
            if (x > 1)
            {
                h = /*[m3_12*/s/*]m3_12*/;
            }
            h = /*[m3_13*/s/*]m3_13*/;
        }
        if (p.X < 4)
        {
            if (acc % 2 == 0)
            {
                h = (/*[m3_14*/s/*]m3_14*/);
                return acc;
            }
        }
        return acc + H(h);
    }

    int M4(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => x++; Action inc = () => a[0]++;
        void Loc() { this.f = 4; }
        if (y != 0)
        {
            acc = acc * 31 + H((/*[m4_1*/p.Next.X/*]m4_1*/));
        }
        if (p.X < 4)
        {
            acc = acc * 31 + H((/*[m4_2*/p.Next.X/*]m4_2*/));
            foreach (var i1 in new[] { 1, 2, 3 })
            {
                acc = acc * 31 + H((/*[m4_3*/p.Next.X/*]m4_3*/));
                if (p.X < 4)
                {
                    if (y != 0)
                    {
                        acc = acc * 31 + H((/*[m4_4*/p.Next.X/*]m4_4*/));
                    }
                    return acc;
                }
                else
                {
                    if (p.X < 4)
                    {
                        acc++;
                        return acc;
                    }
                    else
                    {
                        acc = acc * 31 + H((/*[m4_5*/p.Next.X/*]m4_5*/));
                        acc++;
                        acc++;
                    }
                }
            }
        }
        else
        {
            foreach (var i2 in a)
            {
                acc = acc * 31 + H((/*[m4_6*/p.Next.X/*]m4_6*/));
                acc = acc * 31 + H((/*[m4_7*/p.Next.X/*]m4_7*/));
                acc = acc * 31 + H((/*[m4_8*/p.Next.X/*]m4_8*/));
            }
            if (x > 1)
            {
                if (x > 1)
                {
                    acc = acc * 31 + H((/*[m4_9*/p.Next.X/*]m4_9*/));
                }
                else
                {
                    acc = acc * 31 + H((/*[m4_10*/p.Next.X/*]m4_10*/));
                    acc = acc * 31 + H((/*[m4_11*/p.Next.X/*]m4_11*/));
                    switch (x)
                    {
                        case 1:
                        {
                            acc++;
                            acc++;
                            break;
                        }
                        default:
                            acc += 3;
                            break;
                    }
                }
            }
            Func<object> l3 = () => (/*[m4_12*/p.Next.X/*]m4_12*/);
            acc += H(l3());
        }
        acc = acc * 31 + H((/*[m4_13*/p.Next.X/*]m4_13*/));
        acc = acc * 31 + H((/*[m4_14*/p.Next.X/*]m4_14*/));
        return acc + H(h);
    }

    int M5(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => this.f++; Action inc = () => q.X--;
        void Loc() { acc--; }
        var t1 = (/*[m5_1*/p.X + 1/*]m5_1*/);
        if (acc % 2 == 0)
        {
            acc++;
        }
        try
        {
            var t2 = (/*[m5_2*/p.X + 1/*]m5_2*/);
            h = (/*[m5_3*/p.X + 1/*]m5_3*/);
            h = (/*[m5_4*/p.X + 1/*]m5_4*/);
        }
        catch (Exception) { acc += 100; }
        foreach (var i3 in a)
        {
            acc++;
            var t4 = (/*[m5_5*/p.X + 1/*]m5_5*/);
        }
        x += 2;
        x = y;
        lock (p) { }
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

// ATTACK m0_1 extracted --all
// ATTACK m0_2 extracted --all
// ATTACK m0_3 extracted --all
// ATTACK m0_4 extracted --all
// ATTACK m0_5 extracted --all
// ATTACK m1_1 extracted --all
// ATTACK m1_2 extracted --all
// ATTACK m1_3 extracted --all
// ATTACK m1_4 extracted --all
// ATTACK m1_5 extracted --all
// ATTACK m1_6 extracted --all
// ATTACK m1_7 extracted --all
// ATTACK m1_8 extracted --all
// ATTACK m1_9 extracted --all
// ATTACK m1_10 extracted --all
// ATTACK m1_11 extracted --all
// ATTACK m1_12 extracted --all
// ATTACK m1_13 extracted --all
// ATTACK m2_1 extracted --all
// ATTACK m2_2 extracted --all
// ATTACK m2_3 extracted --all
// ATTACK m3_1 extracted --all
// ATTACK m3_2 extracted --all
// ATTACK m3_3 extracted --all
// ATTACK m3_4 extracted --all
// ATTACK m3_5 extracted --all
// ATTACK m4_1 extracted --all
// ATTACK m4_2 extracted --all
// ATTACK m4_3 extracted --all
// ATTACK m4_4 extracted --all
// ATTACK m4_5 extracted --all
// ATTACK m4_6 extracted --all
// ATTACK m5_1 extracted --all
// ATTACK m5_2 extracted --all
// ATTACK m5_3 extracted --all
// ATTACK m5_4 extracted --all
// ATTACK m5_5 extracted --all
// ATTACK m5_6 extracted --all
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
        Action act = () => acc++; Action inc = () => a[0]++;
        void Loc() { this.f = 4; }
        h = (/*[m0_1*/-x/*]m0_1*/);
        h = (/*[m0_2*/-x/*]m0_2*/);
        h = (/*[m0_3*/-x/*]m0_3*/);
        h = (/*[m0_4*/p.In.X/*]m0_4*/);
        h = (/*[m0_5*/-x/*]m0_5*/);
        x += 2;
        return acc + H(h);
    }

    int M1(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => x++; Action inc = () => q.X--;
        void Loc() { p.X--; }
        for (var i1 = 0; i1 < 3; i1++)
        {
            foreach (var i2 in a)
            {
                var (d3, e3) = q;
                if (x > 6) break;
            }
            if (acc % 2 == 0)
            {
                using (new Disp { B = p }) { }
                S.F++;
            }
            h = (/*[m1_1*/n ?? x/*]m1_1*/);
        }
        switch (x)
        {
            case 1:
            {
                h = (/*[m1_2*/n ?? x/*]m1_2*/);
                if (x > 1)
                {
                    foreach (var i9 in a)
                    {
                        h = (/*[m1_3*/n ?? x/*]m1_3*/);
                        if (y == 2) continue;
                    }
                    h = (/*[m1_4*/n ?? x/*]m1_4*/);
                    h = (/*[m1_5*/n ?? x/*]m1_5*/);
                }
                else
                {
                    h = (/*[m1_6*/n ?? x/*]m1_6*/);
                }
                break;
            }
            default:
                acc += 3;
                break;
        }
        foreach (var i10 in new[] { 1, 2, 3 })
        {
            h = (/*[m1_7*/n ?? x/*]m1_7*/);
            p.In = q;
            h = (/*[m1_8*/n ?? x/*]m1_8*/);
        }
        try
        {
            h = (/*[m1_9*/n ?? x/*]m1_9*/);
            this.f = x;
            h = (/*[m1_10*/n ?? x/*]m1_10*/);
        }
        catch (Exception) { acc += 100; }
        h = (/*[m1_11*/n ?? x/*]m1_11*/);
        if (acc % 2 == 0)
        {
            h = (/*[m1_12*/n ?? x/*]m1_12*/);
            h = (/*[m1_13*/n ?? x/*]m1_13*/);
            throw new InvalidOperationException("e");
        }
        pt.X++;
        return acc + H(h);
    }

    int M2(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => q.X++; Action inc = () => q.X--;
        void Loc() { this.f = 4; }
        h = (/*[m2_1*/p.X + 1/*]m2_1*/);
        h = (/*[m2_2*/p.X + 1/*]m2_2*/);
        h = (/*[m2_3*/p.X + 1/*]m2_3*/);
        if (y != 0)
        {
            acc++;
        }
        return acc + H(h);
    }

    int M3(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => y = 1; Action inc = () => a[0]++;
        void Loc() { this.f = 4; }
        h = (/*[m3_1*/(long)x/*]m3_1*/);
        s += "r";
        h = (/*[m3_2*/(x + 1) * y/*]m3_2*/);
        foreach (var i1 in a)
        {
            if (y != 0)
            {
                for (var i2 = 0; i2 < 3; i2++)
                {
                    switch (x)
                    {
                        case 1:
                        {
                            h = (/*[m3_3*/(long)x/*]m3_3*/);
                            acc++;
                            acc++;
                            break;
                        }
                        default:
                            acc += 3;
                            break;
                    }
                    acc++;
                    h = (/*[m3_4*/(x + 1) * y/*]m3_4*/);
                }
                throw new InvalidOperationException("e");
            }
            else
            {
                h = (/*[m3_5*/(long)x/*]m3_5*/);
                switch (x)
                {
                    case 1:
                    {
                        Loc();
                        break;
                    }
                    default:
                        acc += 3;
                        break;
                }
            }
            if (x > 6) break;
        }
        return acc + H(h);
    }

    int M4(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => q.X++; Action inc = () => s = "w";
        void Loc() { p.X--; }
        acc = acc * 31 + H((/*[m4_1*/(long)x/*]m4_1*/));
        acc = acc * 31 + H((/*[m4_2*/-x/*]m4_2*/));
        if (p.X < 4)
        {
            if (acc % 2 == 0)
            {
                switch (x)
                {
                    case 1:
                    {
                        acc = acc * 31 + H((/*[m4_3*/(long)x/*]m4_3*/));
                        inc();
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
                        break;
                    }
                    default:
                        acc += 3;
                        break;
                }
                acc = acc * 31 + H((/*[m4_4*/-x/*]m4_4*/));
                throw new InvalidOperationException("e");
            }
            acc = acc * 31 + H((/*[m4_5*/(long)x/*]m4_5*/));
        }
        else
        {
            acc = acc * 31 + H((/*[m4_6*/-x/*]m4_6*/));
        }
        return acc + H(h);
    }

    int M5(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => this.f++; Action inc = () => acc += 2;
        void Loc() { p.X--; }
        acc = acc * 31 + H((/*[m5_1*/y - x/*]m5_1*/));
        if (x > 1)
        {
            Func<object> l1 = () => (/*[m5_2*/y - x/*]m5_2*/);
            acc += H(l1());
        }
        acc = acc * 31 + H((/*[m5_3*/y - x/*]m5_3*/));
        acc = acc * 31 + H((/*[m5_4*/y - x/*]m5_4*/));
        acc = acc * 31 + H((/*[m5_5*/y - x/*]m5_5*/));
        acc = acc * 31 + H((/*[m5_6*/y - x/*]m5_6*/));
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

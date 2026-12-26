// ATTACK m0_1 extracted --all
// ATTACK m0_2 extracted --all
// ATTACK m0_3 extracted --all
// ATTACK m0_4 extracted --all
// ATTACK m0_5 extracted --all
// ATTACK m0_6 extracted --all
// ATTACK m0_7 extracted --all
// ATTACK m0_8 extracted --all
// ATTACK m0_9 extracted --all
// ATTACK m0_10 extracted --all
// ATTACK m0_11 extracted --all
// ATTACK m0_12 extracted --all
// ATTACK m0_13 extracted --all
// ATTACK m0_14 extracted --all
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
// ATTACK m2_1 extracted --all
// ATTACK m2_2 extracted --all
// ATTACK m2_3 extracted --all
// ATTACK m2_4 extracted --all
// ATTACK m3_1 extracted --all
// ATTACK m3_2 extracted --all
// ATTACK m3_3 extracted --all
// ATTACK m3_4 extracted --all
// ATTACK m3_5 extracted --all
// ATTACK m3_6 extracted --all
// ATTACK m3_7 extracted --all
// ATTACK m3_8 extracted --all
// ATTACK m4_1 extracted --all
// ATTACK m4_2 extracted --all
// ATTACK m5_1 extracted --all
// ATTACK m5_2 extracted --all
// ATTACK m5_3 extracted --all
// ATTACK m5_4 extracted --all
// ATTACK m5_5 extracted --all
// ATTACK m5_6 extracted --all
// ATTACK m5_7 extracted --all
// ATTACK m5_8 extracted --all
// ATTACK m5_9 extracted --all
// ATTACK m5_10 extracted --all
// ATTACK m5_11 extracted --all
// ATTACK m5_12 extracted --all
// ATTACK m5_13 extracted --all
// ATTACK m5_14 extracted --all
// ATTACK m5_15 extracted --all
// ATTACK m5_16 extracted --all
// ATTACK m5_17 extracted --all
// ATTACK m5_18 extracted --all
// ATTACK m5_19 extracted --all
// ATTACK m5_20 extracted --all
// ATTACK m5_21 extracted --all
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
        Action act = () => this.f++; Action inc = () => s = "w";
        void Loc() { p.X--; }
        Func<object> l1 = () => (/*[m0_1*/(long)x/*]m0_1*/);
        acc += H(l1());
        if (p.X < 4)
        {
            acc = acc * 31 + H((/*[m0_2*/(long)x/*]m0_2*/));
            return acc;
        }
        else
        {
            acc = acc * 31 + H((/*[m0_3*/(long)x/*]m0_3*/));
            if (x > 1)
            {
                if (p.X < 4)
                {
                    foreach (var i2 in a)
                    {
                        acc++;
                        acc++;
                    }
                    acc = acc * 31 + H((/*[m0_4*/(long)x/*]m0_4*/));
                    acc = acc * 31 + H((/*[m0_5*/(long)x/*]m0_5*/));
                    return acc;
                }
                else
                {
                    try
                    {
                        acc++;
                        acc = acc * 31 + H((/*[m0_6*/(long)x/*]m0_6*/));
                        acc++;
                    }
                    catch (Exception) { acc += 100; }
                    if (p.X < 4)
                    {
                        acc = acc * 31 + H((/*[m0_7*/(long)x/*]m0_7*/));
                    }
                    else
                    {
                        acc++;
                    }
                    acc = acc * 31 + H((/*[m0_8*/(long)x/*]m0_8*/));
                }
            }
            acc = acc * 31 + H((/*[m0_9*/(long)x/*]m0_9*/));
        }
        acc += H((/*[m0_10*/(long)x/*]m0_10*/)) + H((/*[m0_11*/(long)x/*]m0_11*/));
        try
        {
            acc = acc * 31 + H((/*[m0_12*/(long)x/*]m0_12*/));
            acc = acc * 31 + H((/*[m0_13*/(long)x/*]m0_13*/));
        }
        catch (Exception) { acc += 100; }
        acc = acc * 31 + H((/*[m0_14*/(long)x/*]m0_14*/));
        return acc + H(h);
    }

    int M1(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => this.f++; Action inc = () => q.X--;
        void Loc() { x--; }
        switch (x)
        {
            case 1:
            {
                try
                {
                    foreach (var i1 in new[] { 1, 2, 3 })
                    {
                        acc = acc * 31 + H((/*[m1_1*/7/*]m1_1*/));
                    }
                    acc = acc * 31 + H(/*[m1_2*/7/*]m1_2*/);
                    acc = acc * 31 + H(/*[m1_3*/7/*]m1_3*/);
                }
                catch (Exception) { acc += 100; }
                break;
            }
            default:
                acc += 3;
                break;
        }
        for (var i2 = 0; i2 < 3; i2++)
        {
            acc = acc * 31 + H((/*[m1_4*/7/*]m1_4*/));
            acc = acc * 31 + H(/*[m1_5*/7/*]m1_5*/);
        }
        n = null;
        if (y != 0)
        {
            acc += H((/*[m1_6*/7/*]m1_6*/)) + H((/*[m1_7*/7/*]m1_7*/));
            acc = acc * 31 + H(/*[m1_8*/7/*]m1_8*/);
            switch (x)
            {
                case 1:
                {
                    s = s + "q";
                    break;
                }
                default:
                    acc += 3;
                    break;
            }
            throw new InvalidOperationException("e");
        }
        foreach (var i5 in new[] { 1, 2, 3 })
        {
            acc = acc * 31 + H(/*[m1_9*/7/*]m1_9*/);
            lock (p) { }
        }
        if (x > 1)
        {
            acc = acc * 31 + H(/*[m1_10*/7/*]m1_10*/);
            acc = acc * 31 + H(/*[m1_11*/7/*]m1_11*/);
            return acc;
        }
        return acc + H(h);
    }

    int M2(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => q.X++; Action inc = () => a[0]++;
        void Loc() { this.f = 4; }
        acc = acc * 31 + H((/*[m2_1*/x == 3/*]m2_1*/));
        acc = acc * 31 + H((/*[m2_2*/x == 3/*]m2_2*/));
        acc = acc * 31 + H((/*[m2_3*/x == 3/*]m2_3*/));
        Func<object> l1 = () => (/*[m2_4*/x == 3/*]m2_4*/);
        acc += H(l1());
        return acc + H(h);
    }

    int M3(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => y = 1; Action inc = () => acc += 2;
        void Loc() { x--; }
        switch (x)
        {
            case 1:
            {
                this.g.V++;
                p.Mut();
                acc = acc * 31 + H((/*[m3_1*/(long)x/*]m3_1*/));
                break;
            }
            default:
                acc += 3;
                break;
        }
        foreach (var i5 in new[] { 1, 2, 3 })
        {
            acc++;
            if (y == 2) continue;
        }
        if (p.X < 4)
        {
            if (acc % 2 == 0)
            {
                acc = acc * 31 + H((/*[m3_2*/(long)x/*]m3_2*/));
                acc = acc * 31 + H((/*[m3_3*/(long)x/*]m3_3*/));
            }
            else
            {
                if (acc % 2 == 0)
                {
                    q.X++;
                }
                else
                {
                    acc = acc * 31 + H((/*[m3_4*/x * 2/*]m3_4*/));
                }
            }
            s += "r";
        }
        acc = acc * 31 + H((/*[m3_5*/x * 2/*]m3_5*/));
        acc = acc * 31 + H((/*[m3_6*/x * 2/*]m3_6*/));
        for (var i8 = 0; i8 < 3; i8++)
        {
            if (p.X < 4)
            {
                acc = acc * 31 + H((/*[m3_7*/x * 2/*]m3_7*/));
                return acc;
            }
            if (x > 6) break;
        }
        acc = acc * 31 + H((/*[m3_8*/(long)x/*]m3_8*/));
        return acc + H(h);
    }

    int M4(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => acc++; Action inc = () => a[0]++;
        void Loc() { p.X--; }
        x++;
        h = (/*[m4_1*/this.r + x/*]m4_1*/);
        int.TryParse("5", out x);
        h = (/*[m4_2*/this.r + x/*]m4_2*/);
        return acc + H(h);
    }

    int M5(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => x++; Action inc = () => q.X--;
        void Loc() { x--; }
        if (acc % 2 == 0)
        {
            foreach (var i1 in a)
            {
                var t2 = (/*[m5_1*/a[x & 1] + 1/*]m5_1*/);
                h = (/*[m5_2*/n ?? x/*]m5_2*/);
                h = (/*[m5_3*/n ?? x/*]m5_3*/);
            }
            h = (/*[m5_4*/n ?? x/*]m5_4*/);
            throw new InvalidOperationException("e");
        }
        if (x > 1)
        {
            h = (/*[m5_5*/n ?? x/*]m5_5*/);
            h = (/*[m5_6*/n ?? x/*]m5_6*/);
            h = (/*[m5_7*/a[x & 1] + 1/*]m5_7*/);
        }
        foreach (var i3 in a)
        {
            h = (/*[m5_8*/a[x & 1] + 1/*]m5_8*/);
            if (acc % 2 == 0)
            {
                h = (/*[m5_9*/a[x & 1] + 1/*]m5_9*/);
                h = (/*[m5_10*/a[x & 1] + 1/*]m5_10*/);
                h = (/*[m5_11*/n ?? x/*]m5_11*/);
            }
            else
            {
                if (x > 1)
                {
                    if (acc % 2 == 0)
                    {
                        acc++;
                        h = (/*[m5_12*/a[x & 1] + 1/*]m5_12*/);
                        acc++;
                    }
                    if (p.X < 4)
                    {
                        acc++;
                        h = (/*[m5_13*/n ?? x/*]m5_13*/);
                        h = (/*[m5_14*/n ?? x/*]m5_14*/);
                    }
                    else
                    {
                        acc++;
                        acc++;
                    }
                    var t4 = (/*[m5_15*/a[x & 1] + 1/*]m5_15*/);
                    throw new InvalidOperationException("e");
                }
                else
                {
                    switch (x)
                    {
                        case 1:
                        {
                            var t5 = (/*[m5_16*/a[x & 1] + 1/*]m5_16*/);
                            break;
                        }
                        default:
                            acc += 3;
                            break;
                    }
                    h = (/*[m5_17*/n ?? x/*]m5_17*/);
                }
            }
            if (x > 6) break;
        }
        if (acc % 2 == 0)
        {
            h = (/*[m5_18*/n ?? x/*]m5_18*/);
        }
        switch (x)
        {
            case 1:
            {
                try
                {
                    var t6 = (/*[m5_19*/n ?? x/*]m5_19*/);
                }
                catch (Exception) { acc += 100; }
                acc++;
                break;
            }
            default:
                acc += 3;
                break;
        }
        h = (/*[m5_20*/a[x & 1] + 1/*]m5_20*/);
        h = (/*[m5_21*/n ?? x/*]m5_21*/);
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

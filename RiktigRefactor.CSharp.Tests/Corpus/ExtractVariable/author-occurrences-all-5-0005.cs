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
// ATTACK m0_15 extracted --all
// ATTACK m0_16 extracted --all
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
// ATTACK m1_14 extracted --all
// ATTACK m1_15 extracted --all
// ATTACK m1_16 extracted --all
// ATTACK m1_17 extracted --all
// ATTACK m1_18 extracted --all
// ATTACK m1_19 extracted --all
// ATTACK m1_20 extracted --all
// ATTACK m1_21 extracted --all
// ATTACK m1_22 extracted --all
// ATTACK m1_23 extracted --all
// ATTACK m1_24 extracted --all
// ATTACK m1_25 extracted --all
// ATTACK m1_26 extracted --all
// ATTACK m1_27 extracted --all
// ATTACK m1_28 extracted --all
// ATTACK m1_29 extracted --all
// ATTACK m1_30 extracted --all
// ATTACK m1_31 extracted --all
// ATTACK m1_32 extracted --all
// ATTACK m2_1 extracted --all
// ATTACK m2_2 extracted --all
// ATTACK m2_3 extracted --all
// ATTACK m3_1 extracted --all
// ATTACK m3_2 extracted --all
// ATTACK m3_3 extracted --all
// ATTACK m3_4 extracted --all
// ATTACK m3_5 extracted --all
// ATTACK m3_6 extracted --all
// ATTACK m4_1 extracted --all
// ATTACK m4_2 extracted --all
// ATTACK m4_3 extracted --all
// ATTACK m4_4 extracted --all
// ATTACK m5_1 extracted --all
// ATTACK m5_2 extracted --all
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
        Action act = () => x++; Action inc = () => q.X--;
        void Loc() { this.f = 4; }
        h = /*[m0_1*/x/*]m0_1*/;
        h = (/*[m0_2*/p?.X ?? 3/*]m0_2*/);
        if (acc % 2 == 0)
        {
            var t1 = /*[m0_3*/x/*]m0_3*/;
            if (y != 0)
            {
                if (p.X < 4)
                {
                    if (x > 1)
                    {
                        h = /*[m0_4*/x/*]m0_4*/;
                        throw new InvalidOperationException("e");
                    }
                    throw new InvalidOperationException("e");
                }
                if (x > 1)
                {
                    switch (x)
                    {
                        case 1:
                        {
                            h = (/*[m0_5*/p?.X ?? 3/*]m0_5*/);
                            h = (/*[m0_6*/p?.X ?? 3/*]m0_6*/);
                            acc++;
                            break;
                        }
                        default:
                            acc += 3;
                            break;
                    }
                    if (y != 0)
                    {
                        acc++;
                    }
                    h = (/*[m0_7*/p?.X ?? 3/*]m0_7*/);
                }
                h = (/*[m0_8*/x/*]m0_8*/);
                throw new InvalidOperationException("e");
            }
            else
            {
                if (acc % 2 == 0)
                {
                    if (p.X < 4)
                    {
                        h = (/*[m0_9*/p?.X ?? 3/*]m0_9*/);
                        acc++;
                        acc++;
                    }
                    else
                    {
                        acc++;
                        acc++;
                        acc++;
                    }
                    h = /*[m0_10*/x/*]m0_10*/;
                }
                else
                {
                    h = (/*[m0_11*/p?.X ?? 3/*]m0_11*/);
                    if (p.X < 4)
                    {
                        var t2 = /*[m0_12*/x/*]m0_12*/;
                    }
                    else
                    {
                        acc++;
                    }
                }
            }
        }
        if (y != 0)
        {
            h = (/*[m0_13*/p?.X ?? 3/*]m0_13*/);
            h = (/*[m0_14*/p?.X ?? 3/*]m0_14*/);
            h = (/*[m0_15*/x/*]m0_15*/);
            return acc;
        }
        h = (/*[m0_16*/p?.X ?? 3/*]m0_16*/);
        return acc + H(h);
    }

    int M1(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => x++; Action inc = () => acc += 2;
        void Loc() { p.X--; }
        if (y != 0)
        {
            if (y != 0)
            {
                if (y != 0)
                {
                    foreach (var i1 in a)
                    {
                        acc++;
                        acc++;
                        acc = acc * 31 + H(/*[m1_1*/this.f/*]m1_1*/);
                    }
                    if (y != 0)
                    {
                        acc++;
                        acc += H(/*[m1_2*/this.f/*]m1_2*/) + H((/*[m1_3*/p == q/*]m1_3*/));
                        throw new InvalidOperationException("e");
                    }
                    acc = acc * 31 + H(/*[m1_4*/this.f/*]m1_4*/);
                    throw new InvalidOperationException("e");
                }
                else
                {
                    if (x > 1)
                    {
                        acc++;
                    }
                    else
                    {
                        acc = acc * 31 + H(/*[m1_5*/this.f/*]m1_5*/);
                        acc++;
                        acc = acc * 31 + H((/*[m1_6*/p == q/*]m1_6*/));
                    }
                    acc = acc * 31 + H(/*[m1_7*/this.f/*]m1_7*/);
                    acc = acc * 31 + H((/*[m1_8*/p == q/*]m1_8*/));
                }
                if (p.X < 4)
                {
                    if (acc % 2 == 0)
                    {
                        acc++;
                        return acc;
                    }
                }
                return acc;
            }
            else
            {
                acc = acc * 31 + H((/*[m1_9*/p == q/*]m1_9*/));
            }
            acc = acc * 31 + H(/*[m1_10*/this.f/*]m1_10*/);
            return acc;
        }
        if (acc % 2 == 0)
        {
            acc = acc * 31 + H(/*[m1_11*/this.f/*]m1_11*/);
            acc = acc * 31 + H(/*[m1_12*/this.f/*]m1_12*/);
        }
        acc = acc * 31 + H(/*[m1_13*/this.f/*]m1_13*/);
        acc = acc * 31 + H(/*[m1_14*/this.f/*]m1_14*/);
        acc = acc * 31 + H((/*[m1_15*/p == q/*]m1_15*/));
        if (p.X < 4)
        {
            if (x > 1)
            {
                acc = acc * 31 + H(/*[m1_16*/this.f/*]m1_16*/);
                try
                {
                    acc = acc * 31 + H((/*[m1_17*/this.f/*]m1_17*/));
                    try
                    {
                        acc = acc * 31 + H(/*[m1_18*/this.f/*]m1_18*/);
                        acc++;
                    }
                    catch (Exception) { acc += 100; }
                }
                catch (Exception) { acc += 100; }
            }
            else
            {
                acc = acc * 31 + H((/*[m1_19*/this.f/*]m1_19*/));
                acc = acc * 31 + H((/*[m1_20*/p == q/*]m1_20*/));
                if (y != 0)
                {
                    foreach (var i2 in new[] { 1, 2, 3 })
                    {
                        acc += H(/*[m1_21*/this.f/*]m1_21*/) + H((/*[m1_22*/p == q/*]m1_22*/));
                        acc++;
                    }
                    acc = acc * 31 + H((/*[m1_23*/this.f/*]m1_23*/));
                    acc += H(/*[m1_24*/this.f/*]m1_24*/) + H((/*[m1_25*/p == q/*]m1_25*/));
                    return acc;
                }
                else
                {
                    if (p.X < 4)
                    {
                        acc++;
                    }
                    if (acc % 2 == 0)
                    {
                        acc += H(/*[m1_26*/this.f/*]m1_26*/) + H((/*[m1_27*/p == q/*]m1_27*/));
                        acc = acc * 31 + H((/*[m1_28*/p == q/*]m1_28*/));
                        acc = acc * 31 + H(/*[m1_29*/this.f/*]m1_29*/);
                    }
                    else
                    {
                        acc = acc * 31 + H((/*[m1_30*/p == q/*]m1_30*/));
                        acc++;
                        acc++;
                    }
                    if (x > 1)
                    {
                        acc++;
                        acc++;
                    }
                }
            }
        }
        if (acc % 2 == 0)
        {
            acc += H((/*[m1_31*/p == q/*]m1_31*/)) + H(/*[m1_32*/this.f/*]m1_32*/);
        }
        return acc + H(h);
    }

    int M2(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => q.X++; Action inc = () => a[0]++;
        void Loc() { p.X--; }
        s += "r";
        try
        {
            s += "r";
            h = (/*[m2_1*/n ?? x/*]m2_1*/);
            h = (/*[m2_2*/st.V + 1/*]m2_2*/);
        }
        catch (Exception) { acc += 100; }
        h = (/*[m2_3*/st.V + 1/*]m2_3*/);
        return acc + H(h);
    }

    int M3(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => q.X++; Action inc = () => s = "w";
        void Loc() { this.f = 4; }
        acc++;
        acc = acc * 31 + H((/*[m3_1*/y - x/*]m3_1*/));
        acc = acc * 31 + H((/*[m3_2*/y - x/*]m3_2*/));
        acc = acc * 31 + H((/*[m3_3*/y - x/*]m3_3*/));
        foreach (var i1 in new[] { 1, 2, 3 })
        {
            acc = acc * 31 + H((/*[m3_4*/p.Calc/*]m3_4*/));
            acc = acc * 31 + H((/*[m3_5*/p.Calc/*]m3_5*/));
            if (y == 2) continue;
        }
        acc = acc * 31 + H((/*[m3_6*/y - x/*]m3_6*/));
        return acc + H(h);
    }

    int M4(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => x++; Action inc = () => s = "w";
        void Loc() { acc--; }
        h = (/*[m4_1*/p.X + 1/*]m4_1*/);
        int.TryParse("5", out x);
        h = (/*[m4_2*/p.X + 1/*]m4_2*/);
        foreach (var i1 in a)
        {
            acc += q.Get();
            try
            {
                y = 2;
                this.g.V++;
                h = (/*[m4_3*/p.Pt.X/*]m4_3*/);
            }
            catch (Exception) { acc += 100; }
            if (x > 6) break;
        }
        this.f = x;
        S.F++;
        h = (/*[m4_4*/p.X + 1/*]m4_4*/);
        return acc + H(h);
    }

    int M5(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => y = 1; Action inc = () => acc += 2;
        void Loc() { p.X--; }
        acc = acc * 31 + H((/*[m5_1*/(x + 1) * y/*]m5_1*/));
        Func<object> l1 = () => (/*[m5_2*/(x + 1) * y/*]m5_2*/);
        acc += H(l1());
        acc++;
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

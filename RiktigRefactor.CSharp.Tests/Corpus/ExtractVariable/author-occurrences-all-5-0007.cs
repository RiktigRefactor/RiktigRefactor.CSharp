// ATTACK m0_1 extracted --all
// ATTACK m0_2 extracted --all
// ATTACK m0_3 extracted --all
// ATTACK m0_4 extracted --all
// ATTACK m0_5 extracted --all
// ATTACK m0_6 extracted --all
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
// ATTACK m1_33 extracted --all
// ATTACK m1_34 extracted --all
// ATTACK m1_35 extracted --all
// ATTACK m2_1 extracted --all
// ATTACK m2_2 extracted --all
// ATTACK m2_3 extracted --all
// ATTACK m2_4 extracted --all
// ATTACK m2_5 extracted --all
// ATTACK m2_6 extracted --all
// ATTACK m2_7 extracted --all
// ATTACK m2_8 extracted --all
// ATTACK m2_9 extracted --all
// ATTACK m2_10 extracted --all
// ATTACK m2_11 extracted --all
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
// ATTACK m4_7 extracted --all
// ATTACK m4_8 extracted --all
// ATTACK m4_9 extracted --all
// ATTACK m4_10 extracted --all
// ATTACK m4_11 extracted --all
// ATTACK m4_12 extracted --all
// ATTACK m4_13 extracted --all
// ATTACK m4_14 extracted --all
// ATTACK m4_15 extracted --all
// ATTACK m4_16 extracted --all
// ATTACK m4_17 extracted --all
// ATTACK m4_18 extracted --all
// ATTACK m4_19 extracted --all
// ATTACK m4_20 extracted --all
// ATTACK m4_21 extracted --all
// ATTACK m4_22 extracted --all
// ATTACK m4_23 extracted --all
// ATTACK m4_24 extracted --all
// ATTACK m4_25 extracted --all
// ATTACK m4_26 extracted --all
// ATTACK m4_27 extracted --all
// ATTACK m4_28 extracted --all
// ATTACK m4_29 extracted --all
// ATTACK m4_30 extracted --all
// ATTACK m4_31 extracted --all
// ATTACK m4_32 extracted --all
// ATTACK m4_33 extracted --all
// ATTACK m4_34 extracted --all
// ATTACK m4_35 extracted --all
// ATTACK m4_36 extracted --all
// ATTACK m4_37 extracted --all
// ATTACK m4_38 extracted --all
// ATTACK m4_39 extracted --all
// ATTACK m4_40 extracted --all
// ATTACK m4_41 extracted --all
// ATTACK m4_42 extracted --all
// ATTACK m4_43 extracted --all
// ATTACK m4_44 extracted --all
// ATTACK m4_45 extracted --all
// ATTACK m4_46 extracted --all
// ATTACK m4_47 extracted --all
// ATTACK m4_48 extracted --all
// ATTACK m4_49 extracted --all
// ATTACK m4_50 extracted --all
// ATTACK m4_51 extracted --all
// ATTACK m4_52 extracted --all
// ATTACK m4_53 extracted --all
// ATTACK m4_54 extracted --all
// ATTACK m4_55 extracted --all
// ATTACK m4_56 extracted --all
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
        Action act = () => acc++; Action inc = () => q.X--;
        void Loc() { x--; }
        h = (/*[m0_1*/p.X + 1/*]m0_1*/);
        var t1 = (/*[m0_2*/p.X + 1/*]m0_2*/);
        n = x;
        if (p.X < 4)
        {
            h = (/*[m0_3*/this.f + x/*]m0_3*/);
            h = (/*[m0_4*/p.X + 1/*]m0_4*/);
            h = (/*[m0_5*/this.f + x/*]m0_5*/);
            return acc;
        }
        h = (/*[m0_6*/p.X + 1/*]m0_6*/);
        return acc + H(h);
    }

    int M1(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => y = 1; Action inc = () => a[0]++;
        void Loc() { this.f = 4; }
        if (x > 1)
        {
            acc += H((/*[m1_1*/this.g.V + 1/*]m1_1*/)) + H((/*[m1_2*/this.g.V + 1/*]m1_2*/));
            if (x > 1)
            {
                switch (x)
                {
                    case 1:
                    {
                        if (p.X < 4)
                        {
                            acc = acc * 31 + H((/*[m1_3*/this.g.V + 1/*]m1_3*/));
                            acc = acc * 31 + H((/*[m1_4*/this.g.V + 1/*]m1_4*/));
                            throw new InvalidOperationException("e");
                        }
                        break;
                    }
                    default:
                        acc += 3;
                        break;
                }
                acc = acc * 31 + H((/*[m1_5*/this.g.V + 1/*]m1_5*/));
                acc += H((/*[m1_6*/this.g.V + 1/*]m1_6*/)) + H((/*[m1_7*/this.g.V + 1/*]m1_7*/));
            }
            acc = acc * 31 + H((/*[m1_8*/this.g.V + 1/*]m1_8*/));
        }
        acc = acc * 31 + H((/*[m1_9*/this.g.V + 1/*]m1_9*/));
        foreach (var i1 in new[] { 1, 2, 3 })
        {
            switch (x)
            {
                case 1:
                {
                    acc += H((/*[m1_10*/this.g.V + 1/*]m1_10*/)) + H((/*[m1_11*/this.g.V + 1/*]m1_11*/));
                    break;
                }
                default:
                    acc += 3;
                    break;
            }
            foreach (var i2 in a)
            {
                acc = acc * 31 + H((/*[m1_12*/this.g.V + 1/*]m1_12*/));
                if (y == 2) continue;
            }
            acc = acc * 31 + H((/*[m1_13*/this.g.V + 1/*]m1_13*/));
            if (x > 6) break;
        }
        acc = acc * 31 + H((/*[m1_14*/this.g.V + 1/*]m1_14*/));
        if (p.X < 4)
        {
            for (var i3 = 0; i3 < 3; i3++)
            {
                if (p.X < 4)
                {
                    Func<object> l4 = () => (/*[m1_15*/this.g.V + 1/*]m1_15*/);
                    acc += H(l4());
                    acc = acc * 31 + H((/*[m1_16*/this.g.V + 1/*]m1_16*/));
                    acc = acc * 31 + H((/*[m1_17*/this.g.V + 1/*]m1_17*/));
                    return acc;
                }
                acc = acc * 31 + H((/*[m1_18*/this.g.V + 1/*]m1_18*/));
                acc++;
                if (x > 6) break;
            }
            acc = acc * 31 + H((/*[m1_19*/this.g.V + 1/*]m1_19*/));
            acc = acc * 31 + H((/*[m1_20*/this.g.V + 1/*]m1_20*/));
            throw new InvalidOperationException("e");
        }
        if (y != 0)
        {
            acc = acc * 31 + H((/*[m1_21*/this.g.V + 1/*]m1_21*/));
            if (p.X < 4)
            {
                Func<object> l5 = () => (/*[m1_22*/this.g.V + 1/*]m1_22*/);
                acc += H(l5());
                if (p.X < 4)
                {
                    acc = acc * 31 + H((/*[m1_23*/this.g.V + 1/*]m1_23*/));
                    if (p.X < 4)
                    {
                        acc = acc * 31 + H((/*[m1_24*/this.g.V + 1/*]m1_24*/));
                        acc++;
                        acc++;
                    }
                }
                if (x > 1)
                {
                    acc = acc * 31 + H((/*[m1_25*/this.g.V + 1/*]m1_25*/));
                }
                else
                {
                    if (acc % 2 == 0)
                    {
                        acc++;
                        throw new InvalidOperationException("e");
                    }
                    try
                    {
                        acc = acc * 31 + H((/*[m1_26*/this.g.V + 1/*]m1_26*/));
                    }
                    catch (Exception) { acc += 100; }
                    if (y != 0)
                    {
                        acc = acc * 31 + H((/*[m1_27*/this.g.V + 1/*]m1_27*/));
                    }
                    else
                    {
                        acc = acc * 31 + H((/*[m1_28*/this.g.V + 1/*]m1_28*/));
                        acc++;
                    }
                }
                throw new InvalidOperationException("e");
            }
            else
            {
                acc = acc * 31 + H((/*[m1_29*/this.g.V + 1/*]m1_29*/));
                if (y != 0)
                {
                    if (y != 0)
                    {
                        acc++;
                    }
                    else
                    {
                        acc++;
                    }
                    if (p.X < 4)
                    {
                        acc++;
                        acc += H((/*[m1_30*/this.g.V + 1/*]m1_30*/)) + H((/*[m1_31*/this.g.V + 1/*]m1_31*/));
                    }
                    else
                    {
                        acc++;
                        acc = acc * 31 + H((/*[m1_32*/this.g.V + 1/*]m1_32*/));
                    }
                    throw new InvalidOperationException("e");
                }
            }
            try
            {
                if (x > 1)
                {
                    acc = acc * 31 + H((/*[m1_33*/this.g.V + 1/*]m1_33*/));
                }
            }
            catch (Exception) { acc += 100; }
        }
        else
        {
            for (var i6 = 0; i6 < 3; i6++)
            {
                acc = acc * 31 + H((/*[m1_34*/this.g.V + 1/*]m1_34*/));
                acc = acc * 31 + H((/*[m1_35*/this.g.V + 1/*]m1_35*/));
                if (y == 2) continue;
            }
        }
        return acc + H(h);
    }

    int M2(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => x++; Action inc = () => a[0]++;
        void Loc() { this.f = 4; }
        if (x > 1)
        {
            if (y != 0)
            {
                acc++;
                h = (/*[m2_1*/st.V + 1/*]m2_1*/);
                acc++;
            }
            foreach (var i1 in a)
            {
                if (p.X < 4)
                {
                    var t2 = (/*[m2_2*/st.V + 1/*]m2_2*/);
                    try
                    {
                        acc++;
                        h = (/*[m2_3*/st.V + 1/*]m2_3*/);
                        acc++;
                    }
                    catch (Exception) { acc += 100; }
                    h = (/*[m2_4*/st.V + 1/*]m2_4*/);
                    return acc;
                }
                if (x > 6) break;
            }
            h = (/*[m2_5*/st.V + 1/*]m2_5*/);
        }
        h = (/*[m2_6*/st.V + 1/*]m2_6*/);
        h = (/*[m2_7*/st.V + 1/*]m2_7*/);
        h = (/*[m2_8*/st.V + 1/*]m2_8*/);
        var t3 = (/*[m2_9*/st.V + 1/*]m2_9*/);
        if (x > 1)
        {
            h = (/*[m2_10*/st.V + 1/*]m2_10*/);
            h = (/*[m2_11*/st.V + 1/*]m2_11*/);
        }
        return acc + H(h);
    }

    int M3(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => acc++; Action inc = () => s = "w";
        void Loc() { x--; }
        p.Name = "abcd";
        h = (/*[m3_1*/p.Name ?? "z"/*]m3_1*/);
        h = (/*[m3_2*/p.Name ?? "z"/*]m3_2*/);
        for (var i3 = 0; i3 < 3; i3++)
        {
            h = (/*[m3_3*/p.Name ?? "z"/*]m3_3*/);
            S.F++;
            h = (/*[m3_4*/p.Name ?? "z"/*]m3_4*/);
            if (y == 2) continue;
        }
        switch (x)
        {
            case 1:
            {
                if (p.X < 4)
                {
                    int c6 = q;
                    try
                    {
                        p.In = q;
                    }
                    catch (Exception) { acc += 100; }
                    x++;
                    throw new InvalidOperationException("e");
                }
                h = (/*[m3_5*/p.Name ?? "z"/*]m3_5*/);
                break;
            }
            default:
                acc += 3;
                break;
        }
        return acc + H(h);
    }

    int M4(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => q.X++; Action inc = () => q.X--;
        void Loc() { this.f = 4; }
        try
        {
            if (p.X < 4)
            {
                if (acc % 2 == 0)
                {
                    foreach (var i1 in a)
                    {
                        acc = acc * 31 + H((/*[m4_1*/x / y/*]m4_1*/));
                        if (y == 2) continue;
                    }
                    if (p.X < 4)
                    {
                        acc++;
                        acc++;
                        acc = acc * 31 + H((/*[m4_2*/x / y/*]m4_2*/));
                        return acc;
                    }
                    else
                    {
                        acc++;
                        acc++;
                        acc++;
                    }
                    throw new InvalidOperationException("e");
                }
                else
                {
                    if (acc % 2 == 0)
                    {
                        acc++;
                        acc++;
                    }
                    acc = acc * 31 + H((/*[m4_3*/x / y/*]m4_3*/));
                    acc = acc * 31 + H((/*[m4_4*/x / y/*]m4_4*/));
                }
                acc = acc * 31 + H((/*[m4_5*/x / y/*]m4_5*/));
                switch (x)
                {
                    case 1:
                    {
                        acc = acc * 31 + H((/*[m4_6*/x / y/*]m4_6*/));
                        break;
                    }
                    default:
                        acc += 3;
                        break;
                }
            }
        }
        catch (Exception) { acc += 100; }
        if (y != 0)
        {
            acc += H((/*[m4_7*/x / y/*]m4_7*/)) + H((/*[m4_8*/x / y/*]m4_8*/));
            if (p.X < 4)
            {
                if (p.X < 4)
                {
                    acc = acc * 31 + H((/*[m4_9*/x / y/*]m4_9*/));
                    throw new InvalidOperationException("e");
                }
                if (x > 1)
                {
                    if (x > 1)
                    {
                        acc = acc * 31 + H((/*[m4_10*/x / y/*]m4_10*/));
                        acc++;
                        acc++;
                        return acc;
                    }
                    throw new InvalidOperationException("e");
                }
                else
                {
                    acc = acc * 31 + H((/*[m4_11*/x / y/*]m4_11*/));
                    acc = acc * 31 + H((/*[m4_12*/x / y/*]m4_12*/));
                }
                throw new InvalidOperationException("e");
            }
            else
            {
                if (x > 1)
                {
                    if (p.X < 4)
                    {
                        acc++;
                        acc++;
                        return acc;
                    }
                    else
                    {
                        acc = acc * 31 + H((/*[m4_13*/x / y/*]m4_13*/));
                    }
                    return acc;
                }
                else
                {
                    acc = acc * 31 + H((/*[m4_14*/x / y/*]m4_14*/));
                }
            }
            acc = acc * 31 + H((/*[m4_15*/x / y/*]m4_15*/));
        }
        else
        {
            try
            {
                acc = acc * 31 + H((/*[m4_16*/x / y/*]m4_16*/));
                acc = acc * 31 + H((/*[m4_17*/x / y/*]m4_17*/));
            }
            catch (Exception) { acc += 100; }
            try
            {
                if (acc % 2 == 0)
                {
                    if (p.X < 4)
                    {
                        acc = acc * 31 + H((/*[m4_18*/x / y/*]m4_18*/));
                    }
                    else
                    {
                        acc++;
                    }
                }
                if (p.X < 4)
                {
                    for (var i2 = 0; i2 < 3; i2++)
                    {
                        acc = acc * 31 + H((/*[m4_19*/x / y/*]m4_19*/));
                        acc++;
                    }
                    throw new InvalidOperationException("e");
                }
                if (x > 1)
                {
                    Func<object> l3 = () => (/*[m4_20*/x / y/*]m4_20*/);
                    acc += H(l3());
                }
            }
            catch (Exception) { acc += 100; }
            switch (x)
            {
                case 1:
                {
                    try
                    {
                        if (y != 0)
                        {
                            acc++;
                            acc = acc * 31 + H((/*[m4_21*/x / y/*]m4_21*/));
                        }
                        else
                        {
                            acc++;
                            acc++;
                        }
                    }
                    catch (Exception) { acc += 100; }
                    acc = acc * 31 + H((/*[m4_22*/x / y/*]m4_22*/));
                    break;
                }
                default:
                    acc += 3;
                    break;
            }
        }
        if (y != 0)
        {
            acc = acc * 31 + H((/*[m4_23*/x / y/*]m4_23*/));
            if (x > 1)
            {
                acc = acc * 31 + H((/*[m4_24*/x / y/*]m4_24*/));
                throw new InvalidOperationException("e");
            }
            else
            {
                acc = acc * 31 + H((/*[m4_25*/x / y/*]m4_25*/));
                acc = acc * 31 + H((/*[m4_26*/x / y/*]m4_26*/));
                if (x > 1)
                {
                    if (y != 0)
                    {
                        acc++;
                    }
                    else
                    {
                        acc++;
                    }
                    acc += H((/*[m4_27*/x / y/*]m4_27*/)) + H((/*[m4_28*/x / y/*]m4_28*/));
                    acc++;
                    return acc;
                }
            }
            acc += H((/*[m4_29*/x / y/*]m4_29*/)) + H((/*[m4_30*/x / y/*]m4_30*/));
            return acc;
        }
        else
        {
            acc = acc * 31 + H((/*[m4_31*/x / y/*]m4_31*/));
            foreach (var i4 in a)
            {
                acc = acc * 31 + H((/*[m4_32*/x / y/*]m4_32*/));
                if (p.X < 4)
                {
                    if (p.X < 4)
                    {
                        acc = acc * 31 + H((/*[m4_33*/x / y/*]m4_33*/));
                        acc = acc * 31 + H((/*[m4_34*/x / y/*]m4_34*/));
                    }
                    for (var i5 = 0; i5 < 3; i5++)
                    {
                        acc++;
                    }
                    acc = acc * 31 + H((/*[m4_35*/x / y/*]m4_35*/));
                }
                else
                {
                    acc = acc * 31 + H((/*[m4_36*/x / y/*]m4_36*/));
                    if (acc % 2 == 0)
                    {
                        acc++;
                    }
                }
                if (x > 6) break;
            }
            acc = acc * 31 + H((/*[m4_37*/x / y/*]m4_37*/));
        }
        if (y != 0)
        {
            acc = acc * 31 + H((/*[m4_38*/x / y/*]m4_38*/));
            acc = acc * 31 + H((/*[m4_39*/x / y/*]m4_39*/));
            return acc;
        }
        if (p.X < 4)
        {
            acc = acc * 31 + H((/*[m4_40*/x / y/*]m4_40*/));
            acc = acc * 31 + H((/*[m4_41*/x / y/*]m4_41*/));
        }
        else
        {
            if (y != 0)
            {
                if (y != 0)
                {
                    acc = acc * 31 + H((/*[m4_42*/x / y/*]m4_42*/));
                    acc = acc * 31 + H((/*[m4_43*/x / y/*]m4_43*/));
                    throw new InvalidOperationException("e");
                }
                acc += H((/*[m4_44*/x / y/*]m4_44*/)) + H((/*[m4_45*/x / y/*]m4_45*/));
                acc = acc * 31 + H((/*[m4_46*/x / y/*]m4_46*/));
            }
            else
            {
                Func<object> l6 = () => (/*[m4_47*/x / y/*]m4_47*/);
                acc += H(l6());
                if (x > 1)
                {
                    acc = acc * 31 + H((/*[m4_48*/x / y/*]m4_48*/));
                }
            }
        }
        if (x > 1)
        {
            try
            {
                for (var i7 = 0; i7 < 3; i7++)
                {
                    if (x > 1)
                    {
                        acc++;
                        acc++;
                        return acc;
                    }
                    acc = acc * 31 + H((/*[m4_49*/x / y/*]m4_49*/));
                    try
                    {
                        acc = acc * 31 + H((/*[m4_50*/x / y/*]m4_50*/));
                        acc = acc * 31 + H((/*[m4_51*/x / y/*]m4_51*/));
                        acc++;
                    }
                    catch (Exception) { acc += 100; }
                }
                if (p.X < 4)
                {
                    if (y != 0)
                    {
                        acc++;
                        acc++;
                        throw new InvalidOperationException("e");
                    }
                    else
                    {
                        acc = acc * 31 + H((/*[m4_52*/x / y/*]m4_52*/));
                        acc = acc * 31 + H((/*[m4_53*/x / y/*]m4_53*/));
                    }
                    acc = acc * 31 + H((/*[m4_54*/x / y/*]m4_54*/));
                    return acc;
                }
                else
                {
                    if (x > 1)
                    {
                        acc++;
                    }
                    else
                    {
                        acc++;
                    }
                }
                if (acc % 2 == 0)
                {
                    if (p.X < 4)
                    {
                        acc++;
                    }
                    throw new InvalidOperationException("e");
                }
            }
            catch (Exception) { acc += 100; }
            if (x > 1)
            {
                acc = acc * 31 + H((/*[m4_55*/x / y/*]m4_55*/));
                throw new InvalidOperationException("e");
            }
            acc = acc * 31 + H((/*[m4_56*/x / y/*]m4_56*/));
            throw new InvalidOperationException("e");
        }
        return acc + H(h);
    }

    int M5(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => q.X++; Action inc = () => acc += 2;
        void Loc() { p.X--; }
        try
        {
            if (acc % 2 == 0)
            {
                acc = acc * 31 + H((/*[m5_1*/this.g.V + 1/*]m5_1*/));
            }
            else
            {
                acc = acc * 31 + H((/*[m5_2*/this.g.V + 1/*]m5_2*/));
                acc = acc * 31 + H((/*[m5_3*/this.g.V + 1/*]m5_3*/));
            }
        }
        catch (Exception) { acc += 100; }
        try
        {
            if (acc % 2 == 0)
            {
                acc = acc * 31 + H((/*[m5_4*/this.g.V + 1/*]m5_4*/));
                if (acc % 2 == 0)
                {
                    switch (x)
                    {
                        case 1:
                        {
                            acc = acc * 31 + H((/*[m5_5*/this.g.V + 1/*]m5_5*/));
                            acc++;
                            acc++;
                            break;
                        }
                        default:
                            acc += 3;
                            break;
                    }
                }
                if (acc % 2 == 0)
                {
                    acc += H((/*[m5_6*/this.g.V + 1/*]m5_6*/)) + H((/*[m5_7*/this.g.V + 1/*]m5_7*/));
                    if (p.X < 4)
                    {
                        acc++;
                        acc++;
                    }
                    else
                    {
                        acc = acc * 31 + H((/*[m5_8*/this.g.V + 1/*]m5_8*/));
                        acc = acc * 31 + H((/*[m5_9*/this.g.V + 1/*]m5_9*/));
                        acc++;
                    }
                    throw new InvalidOperationException("e");
                }
            }
        }
        catch (Exception) { acc += 100; }
        if (x > 1)
        {
            acc = acc * 31 + H((/*[m5_10*/this.g.V + 1/*]m5_10*/));
            acc = acc * 31 + H((/*[m5_11*/this.g.V + 1/*]m5_11*/));
            foreach (var i1 in a)
            {
                foreach (var i2 in new[] { 1, 2, 3 })
                {
                    if (p.X < 4)
                    {
                        acc++;
                        acc = acc * 31 + H((/*[m5_12*/this.g.V + 1/*]m5_12*/));
                        acc++;
                    }
                    acc += H((/*[m5_13*/this.g.V + 1/*]m5_13*/)) + H((/*[m5_14*/this.g.V + 1/*]m5_14*/));
                }
                foreach (var i3 in a)
                {
                    if (p.X < 4)
                    {
                        acc++;
                        acc++;
                        acc++;
                    }
                    else
                    {
                        acc = acc * 31 + H((/*[m5_15*/this.g.V + 1/*]m5_15*/));
                    }
                    acc += H((/*[m5_16*/this.g.V + 1/*]m5_16*/)) + H((/*[m5_17*/this.g.V + 1/*]m5_17*/));
                    if (x > 1)
                    {
                        acc = acc * 31 + H((/*[m5_18*/this.g.V + 1/*]m5_18*/));
                        acc++;
                    }
                    if (x > 6) break;
                }
                if (x > 6) break;
            }
        }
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

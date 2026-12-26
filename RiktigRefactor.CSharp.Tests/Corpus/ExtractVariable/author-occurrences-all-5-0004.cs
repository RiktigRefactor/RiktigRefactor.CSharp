// ATTACK m0_1 extracted --all
// ATTACK m0_2 extracted --all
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
// ATTACK m4_1 extracted --all
// ATTACK m4_2 extracted --all
// ATTACK m4_3 extracted --all
// ATTACK m4_4 extracted --all
// ATTACK m5_1 extracted --all
// ATTACK m5_2 extracted --all
// ATTACK m5_3 extracted --all
// ATTACK m5_4 extracted --all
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
        Action act = () => y = 1; Action inc = () => acc += 2;
        void Loc() { x--; }
        x = y;
        h = (/*[m0_1*/sb.V/*]m0_1*/);
        var t1 = (/*[m0_2*/sb.V/*]m0_2*/);
        return acc + H(h);
    }

    int M1(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => this.f++; Action inc = () => s = "w";
        void Loc() { this.f = 4; }
        h = (/*[m1_1*/x == 3/*]m1_1*/);
        x += 2;
        Loc();
        foreach (var i3 in new[] { 1, 2, 3 })
        {
            try
            {
                foreach (var i4 in a)
                {
                    h = (/*[m1_2*/x == 3/*]m1_2*/);
                    Loc();
                    if (y != 0)
                    {
                        p.Arr[1] = 6;
                        int c9 = q;
                    }
                    else
                    {
                        h = (/*[m1_3*/x == 3/*]m1_3*/);
                        p.X ^= 3;
                        h = (/*[m1_4*/x == 3/*]m1_4*/);
                    }
                    if (y == 2) continue;
                }
                var t13 = (/*[m1_5*/x == 3/*]m1_5*/);
            }
            catch (Exception) { acc += 100; }
        }
        try
        {
            h = (/*[m1_6*/x == 3/*]m1_6*/);
            if (p.X < 4)
            {
                foreach (var i14 in new[] { 1, 2, 3 })
                {
                    acc++;
                    h = (/*[m1_7*/x == 3/*]m1_7*/);
                    var t15 = (/*[m1_8*/x == 3/*]m1_8*/);
                    if (x > 6) break;
                }
                h = (/*[m1_9*/x == 3/*]m1_9*/);
                throw new InvalidOperationException("e");
            }
        }
        catch (Exception) { acc += 100; }
        h = (/*[m1_10*/x == 3/*]m1_10*/);
        return acc + H(h);
    }

    int M2(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => acc++; Action inc = () => s = "w";
        void Loc() { p.X--; }
        try
        {
            try
            {
                q.X++;
                x = p.X;
                acc = acc * 31 + H((/*[m2_1*/y - x/*]m2_1*/));
            }
            catch (Exception) { acc += 100; }
            acc = acc * 31 + H((/*[m2_2*/y - x/*]m2_2*/));
            Func<object> l3 = () => (/*[m2_3*/y - x/*]m2_3*/);
            acc += H(l3());
        }
        catch (Exception) { acc += 100; }
        foreach (var i4 in a)
        {
            switch (x)
            {
                case 1:
                {
                    acc = acc * 31 + H((/*[m2_4*/y - x/*]m2_4*/));
                    switch (x)
                    {
                        case 1:
                        {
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
            if (x > 6) break;
        }
        try
        {
            using (new Disp { B = p }) { }
            acc = acc * 31 + H((/*[m2_5*/y - x/*]m2_5*/));
        }
        catch (Exception) { acc += 100; }
        using (new Disp { B = p }) { }
        (p.X, q.X) = (1, 5);
        acc = acc * 31 + H((/*[m2_6*/y - x/*]m2_6*/));
        acc = acc * 31 + H((/*[m2_7*/y - x/*]m2_7*/));
        return acc + H(h);
    }

    int M3(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => acc++; Action inc = () => acc += 2;
        void Loc() { p.X--; }
        h = (/*[m3_1*/p == q/*]m3_1*/);
        try
        {
            if (acc % 2 == 0)
            {
                h = (/*[m3_2*/p == q/*]m3_2*/);
            }
            h = (/*[m3_3*/p == q/*]m3_3*/);
        }
        catch (Exception) { acc += 100; }
        h = (/*[m3_4*/p == q/*]m3_4*/);
        q.X++;
        var t3 = (/*[m3_5*/p == q/*]m3_5*/);
        h = (/*[m3_6*/p == q/*]m3_6*/);
        return acc + H(h);
    }

    int M4(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => p.X += 2; Action inc = () => s = "w";
        void Loc() { this.f = 4; }
        switch (x)
        {
            case 1:
            {
                switch (x)
                {
                    case 1:
                    {
                        acc = acc * 31 + H((/*[m4_1*/s + "a"/*]m4_1*/));
                        break;
                    }
                    default:
                        acc += 3;
                        break;
                }
                acc = acc * 31 + H((/*[m4_2*/s + "a"/*]m4_2*/));
                break;
            }
            default:
                acc += 3;
                break;
        }
        acc = acc * 31 + H((/*[m4_3*/s + "a"/*]m4_3*/));
        q += 1;
        acc = acc * 31 + H((/*[m4_4*/s + "a"/*]m4_4*/));
        using (new Disp { B = p }) { }
        return acc + H(h);
    }

    int M5(int x, int y, Box p, Box q, int[] a, int? n)
    {
        var acc = 1; object h = null; var s = "ab" + x; var jumps = 0; Pt pt = default; st = new St(); var sb = new St { V = x };
        Action act = () => y = 1; Action inc = () => q.X--;
        void Loc() { p.X--; }
        if (p.X < 4)
        {
            acc = acc * 31 + H((/*[m5_1*/x + y/*]m5_1*/));
            switch (x)
            {
                case 1:
                {
                    acc = acc * 31 + H((/*[m5_2*/x + y/*]m5_2*/));
                    break;
                }
                default:
                    acc += 3;
                    break;
            }
        }
        acc = acc * 31 + H((/*[m5_3*/x + y/*]m5_3*/));
        acc = acc * 31 + H((/*[m5_4*/x + y/*]m5_4*/));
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

// ATTACK a0 -
// ATTACK a1 -
// ATTACK a2 -
// ATTACK a3 -
// ATTACK a4 -
// ATTACK a5 -
// ATTACK a6 -
// ATTACK a7 -
// ATTACK a8 -
// ATTACK a9 -
// ATTACK a10 -
// ATTACK a11 -
// ATTACK a12 -
// ATTACK a13 -
// ATTACK a14 -
// ATTACK a15 -
// ATTACK a16 -
// ATTACK a17 -
// ATTACK a18 -
// ATTACK a19 -
// ATTACK a20 -
// ATTACK a21 -
// ATTACK a22 -
// ATTACK a23 -
// ATTACK a24 -
// ATTACK a25 -
// ATTACK a26 -
// ATTACK a27 -
// ATTACK a28 -
// ATTACK a29 -
// ATTACK a30 -
// ATTACK a31 -
// ATTACK a32 -
// ATTACK a33 -
// ATTACK a34 -
// ATTACK a35 -
// ATTACK a36 -
// ATTACK a37 -
// ATTACK a38 -
// ATTACK a39 -
// ATTACK a40 -
// ATTACK a41 -
// ATTACK a42 -
// ATTACK a43 -
// ATTACK a44 -
using System;
using System.Collections.Generic;
struct S { public int F; public int Bump() => ++F; public int Prop { set => F = value; } public int Get => ++F; public int this[int i] { set => F = value; } public static S operator ++(S s) => new S { F = s.F + 1 }; public override string ToString() => "" + (++F); }
static class X { public static void ExtBump(this ref S s) => s.F++; }
class C { public int F; public void Inc() => F++; static int counter; public static int Counter => ++counter; }
static class Lz { public static int V = 1; static Lz() { Console.WriteLine("init"); } }
static class Lz2 { public static readonly string K = "k"; static Lz2() { Console.WriteLine("init2"); } }
class P
{
    public static int sf = 1;
    static S sfS;
    static int[] arr = { 1 };
    int inst = 2;
    static int Bump() => ++sf;
    int BumpInst() => ++inst;
    static void Out(out int o) { o = 33; }
    int T0()
    {
        S s = new S();
        var /*@a0*/v = s;
        s.Bump();
        return v.F * 10 + v.F;
    }
    int T1()
    {
        S s = new S();
        var /*@a1*/v = s;
        s.Prop = 3;
        return v.F * 10 + v.F;
    }
    int T2()
    {
        S s = new S();
        var /*@a2*/v = s;
        s[0] = 3;
        return v.F * 10 + v.F;
    }
    int T3()
    {
        S s = new S();
        var /*@a3*/v = s;
        s.ExtBump();
        return v.F * 10 + v.F;
    }
    int T4()
    {
        S s = new S();
        var /*@a4*/v = s;
        s++;
        return v.F * 10 + v.F;
    }
    int T5()
    {
        S s = new S();
        var /*@a5*/v = s;
        _ = s.ToString();
        return v.F * 10 + v.F;
    }
    int T6()
    {
        S s = new S();
        var /*@a6*/v = s;
        _ = $"{s}";
        return v.F * 10 + v.F;
    }
    int T7()
    {
        S s = new S();
        var /*@a7*/v = s;
        _ = s is { Get: 1 };
        return v.F * 10 + v.F;
    }
    int T8()
    {
        S s = new S();
        var /*@a8*/v = s.F;
        s.Bump();
        return v * 10 + v;
    }
    int T9()
    {
        S s = new S();
        var /*@a9*/v = s.F;
        s = new S { F = 7 };
        return v * 10 + v;
    }
    int T10()
    {
        var t = (1, 2);
        var /*@a10*/v = t.Item1;
        t.Item1 = 5;
        return v * 10 + v;
    }
    int T11()
    {
        var t = (1, 2);
        var /*@a11*/v = t;
        t.Item1 = 5;
        return v.Item1 * 10 + v.Item1;
    }
    int T12()
    {
        var c = new C();
        var /*@a12*/v = c.F;
        c.F = 5;
        return v * 10 + v;
    }
    int T13()
    {
        var c = new C();
        var /*@a13*/v = c.F;
        c.Inc();
        return v * 10 + v;
    }
    int T14()
    {
        var c = new C();
        var /*@a14*/v = c;
        c = new C { F = 9 };
        return v.F * 10 + v.F;
    }
    int T15()
    {
        var /*@a15*/v = sf;
        Bump();
        return v * 10 + v;
    }
    int T16()
    {
        var /*@a16*/v = Lz.V;
        Console.WriteLine("mid");
        return v * 10 + v;
    }
    int T17()
    {
        var /*@a17*/v = Lz2.K;
        Console.WriteLine("mid");
        return v.Length;
    }
    int T18(ref int p)
    {
        var /*@a18*/v = p;
        sf = 9;
        return v * 10 + v;
    }
    int T19(in int p)
    {
        var /*@a19*/v = p;
        sf = 9;
        return v * 10 + v;
    }
    int T20(in S p)
    {
        var /*@a20*/v = p.F;
        sfS.F = 9;
        return v * 10 + v;
    }
    int T21(in S p)
    {
        var /*@a21*/v = p;
        sfS.F = 9;
        return v.F * 10 + v.F;
    }
    int T22(ref readonly int p)
    {
        var /*@a22*/v = p;
        Bump();
        return v * 10 + v;
    }
    int T23()
    {
        ref int p = ref sf;
        var /*@a23*/v = p;
        Bump();
        return v * 10 + v;
    }
    int T24()
    {
        ref readonly int p = ref sf;
        var /*@a24*/v = p;
        Bump();
        return v * 10 + v;
    }
    int T25()
    {
        Span<int> sp = arr;
        var /*@a25*/v = sp;
        sp = new int[] { 7 };
        return v[0] * 10 + v[0];
    }
    int T26()
    {
        int x = 1;
        var /*@a26*/v = x;
        Func<int> f = () => x++;
        f();
        return v * 10 + v;
    }
    int T27()
    {
        int x = 1;
        var /*@a27*/v = x;
        int L() => x++;
        L();
        return v * 10 + v;
    }
    int T28()
    {
        int x = 1;
        var /*@a28*/v = x;
        Out(out x);
        return v * 10 + v;
    }
    int T29()
    {
        int x = 1, y = 2;
        var /*@a29*/v = x;
        (x, y) = (y, x);
        return v * 10 + v;
    }
    int T30()
    {
        int x = 1;
        var /*@a30*/v = x;
        if (arr is [var q] && (x = q) > 0) { }
        return v * 10 + v;
    }
    int T31()
    {
        int x = 1;
        var /*@a31*/v = x;
        foreach (var q in arr) x += q;
        return v * 10 + v;
    }
    int T32()
    {
        int x = 1;
        var /*@a32*/v = x;
        _ = int.TryParse("5", out x);
        return v * 10 + v;
    }
    int T33()
    {
        int x = 1;
        var /*@a33*/v = x;
        x = x + 1 > 0 ? x + 1 : x;
        return v * 10 + v;
    }
    int T34()
    {
        int x = 1;
        var /*@a34*/v = x;
        System.Threading.Interlocked.Increment(ref x);
        return v * 10 + v;
    }
    int T35()
    {
        int x = 1;
        var /*@a35*/v = x;
        System.Runtime.CompilerServices.Unsafe.AsRef(in x) = 5;
        return v * 10 + v;
    }
    int T36()
    {
        int x = 1;
        ref readonly int rr = ref x;
        var /*@a36*/v = rr;
        x = 5;
        return v * 10 + v;
    }
    int T37()
    {
        var /*@a37*/v = this.inst;
        BumpInst();
        return v * 10 + v;
    }
    int T38()
    {
        var /*@a38*/v = inst;
        inst = 9;
        return v * 10 + v;
    }
    int T39()
    {
        var /*@a39*/v = arr.Length;
        arr = new int[4];
        return v * 10 + v;
    }
    int T40()
    {
        var /*@a40*/v = Environment.TickCount64;
        return (int)(v - v);
    }
    int T41()
    {
        var /*@a41*/v = C.Counter;
        return v * 10 + v;
    }
    int T42()
    {
        var /*@a42*/v = string.Empty;
        return v.Length + v.Length;
    }
    int T43()
    {
        var /*@a43*/v = int.MaxValue;
        return v / 2 + v / 2 > 0 ? 1 : 0;
    }
    int T44()
    {
        var e = new List<int> { 1, 2 }.GetEnumerator();
        var /*@a44*/v = e;
        e.MoveNext();
        v.MoveNext();
        return v.Current * 10 + e.Current;
    }
    static void Main()
    {
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("0 " + new P().T0() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("1 " + new P().T1() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("2 " + new P().T2() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("3 " + new P().T3() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("4 " + new P().T4() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("5 " + new P().T5() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("6 " + new P().T6() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("7 " + new P().T7() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("8 " + new P().T8() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("9 " + new P().T9() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("10 " + new P().T10() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("11 " + new P().T11() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("12 " + new P().T12() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("13 " + new P().T13() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("14 " + new P().T14() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("15 " + new P().T15() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("16 " + new P().T16() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("17 " + new P().T17() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("18 " + new P().T18(ref sf) + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("19 " + new P().T19(in sf) + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("20 " + new P().T20(in sfS) + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("21 " + new P().T21(in sfS) + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("22 " + new P().T22(ref sf) + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("23 " + new P().T23() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("24 " + new P().T24() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("25 " + new P().T25() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("26 " + new P().T26() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("27 " + new P().T27() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("28 " + new P().T28() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("29 " + new P().T29() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("30 " + new P().T30() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("31 " + new P().T31() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("32 " + new P().T32() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("33 " + new P().T33() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("34 " + new P().T34() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("35 " + new P().T35() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("36 " + new P().T36() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("37 " + new P().T37() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("38 " + new P().T38() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("39 " + new P().T39() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("40 " + new P().T40() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("41 " + new P().T41() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("42 " + new P().T42() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("43 " + new P().T43() + " " + sf);
        sf = 1; sfS = default; arr = new[] { 1 }; Console.WriteLine("44 " + new P().T44() + " " + sf);
    }
}

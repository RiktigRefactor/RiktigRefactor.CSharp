// ATTACK a0 value
// ATTACK a1 value
// ATTACK a2 value
// ATTACK a3 value
// ATTACK a4 value
// ATTACK a5 value
// ATTACK a6 value
// ATTACK a7 value
// ATTACK a8 value
// ATTACK a9 value
// ATTACK a10 value
// ATTACK a11 value
// ATTACK a12 value
// ATTACK a13 value
// ATTACK a14 value
// ATTACK a15 value
// ATTACK a16 value
// ATTACK a17 value
// ATTACK a18 value
// ATTACK b18 value
// ATTACK a19 value
// ATTACK a20 value
// ATTACK a21 value
// ATTACK a22 value
// ATTACK a23 value
// ATTACK a24 value
// ATTACK a25 value
// ATTACK a26 value
// ATTACK a27 value
// ATTACK a28 value
// ATTACK a29 value
// ATTACK b29 value
// ATTACK a30 value
// ATTACK a31 value
// ATTACK a32 value
// ATTACK b32 value
// ATTACK a33 value
// ATTACK a34 value
// ATTACK a35 value
// ATTACK a36 value
// ATTACK a37 value
using System;
struct S { public int F; public int BumpS() => ++F; }
class C { public int P, Q; public int Add(int a) => a; }
class D : IDisposable { public D() { P.sf += 10; } public void Dispose() { P.sf += 100; } }
class P
{
    public static int sf = 1;
    static int left = 3;
    static object nul = null;
    static C nul2 = null;
    static int[] arr = { 1 };
    static S st;
    static int Bump() => ++sf;
    static int Next() => left--;
    static object Make() { sf += 10; return sf; }
    static D Make2() => new D();
    static int M2(int a, int b) => a * 100 + b;
    static int T0()
    {
        int r = 0;
        while (/*[a0*/Next()/*]a0*/ > 0)
        {
            r++;
        }
        return r;
    }
    static int T1()
    {
        int r = 0;
        for (int i = 0; i < /*[a1*/Next()/*]a1*/; i++)
        {
            r++;
        }
        return r;
    }
    static int T2()
    {
        int r = 0;
        for (int i = 0; i < 3; i += /*[a2*/Bump() * 0 + 1/*]a2*/)
        {
            r++;
        }
        return r + sf;
    }
    static int T3()
    {
        if (sf > 0)
        {
            return 1;
        }
        else if (/*[a3*/Bump()/*]a3*/ > 0)
        {
            return 2;
        }
        return 3;
    }
    static int T4()
    {
        return sf > 0 || /*[a4*/Bump()/*]a4*/ > 0 ? 1 : 2;
    }
    static int T5()
    {
        return sf < 0 && /*[a5*/Bump()/*]a5*/ > 0 ? 1 : 2;
    }
    static int T6()
    {
        return sf > 0 ? 1 : /*[a6*/Bump()/*]a6*/;
    }
    static object T7()
    {
        return nul ?? /*[a7*/Make()/*]a7*/;
    }
    static int T8()
    {
        Func<int> f = () => /*[a8*/Bump()/*]a8*/;
        return f() + f();
    }
    static int T9()
    {
        int r = 0, i = 0;
        while (i++ < 3)
            r += /*[a9*/Bump()/*]a9*/;
        return r;
    }
    static int T10()
    {
        if (sf < 0)
            return /*[a10*/Bump()/*]a10*/;
        return 0;
    }
    static int T11()
    {
        int r = 0, i = 0;
        L:
        r += /*[a11*/Bump()/*]a11*/;
        if (i++ < 2) goto L;
        return r;
    }
    static int T12()
    {
        int r = 0, i = 0;
        L: r += /*[a12*/Bump()/*]a12*/;
        if (i++ < 2) goto L;
        return r;
    }
    static int T13()
    {
        int r = 0, i = 0;
        do
        {
            r++;
        }
        while (/*[a13*/Next()/*]a13*/ > 0);
        return r;
    }
    static int T14()
    {
        try
        {
            throw new Exception();
        }
        catch when (/*[a14*/Bump()/*]a14*/ > 100)
        {
            return 1;
        }
        catch
        {
            return sf;
        }
    }
    static int T15()
    {
        return M2(Bump(), /*[a15*/sf/*]a15*/);
    }
    static int T16()
    {
        return M2(Bump(), /*[a16*/Bump()/*]a16*/);
    }
    static int T17()
    {
        return sf switch { 100 => /*[a17*/Bump()/*]a17*/, _ => 0 };
    }
    static int T18()
    {
        switch (sf)
        {
            case 1 when /*[a18*/Bump()/*]a18*/ > 0:
                return 1;
            case 2:
                return /*[b18*/Bump()/*]b18*/;
        }
        return 0;
    }
    static int T19()
    {
        int Local() => /*[a19*/Bump()/*]a19*/;
        return Local() + Local();
    }
    static int T20()
    {
        using (Make2())
        {
            return /*[a20*/sf/*]a20*/;
        }
    }
    static int T21()
    {
        using (D a = Make2(), b = /*[a21*/Make2()/*]a21*/)
        {
            return sf;
        }
    }
    static int T22()
    {
        return (nul2?.Add(/*[a22*/Bump()/*]a22*/) ?? 0) + sf;
    }
    static int T23()
    {
        int x = Bump(), y = /*[a23*/sf/*]a23*/;
        return x * 10 + y;
    }
    static int T24()
    {
        int r = 0;
        foreach (var q in new[] { 1, 2 })
            if (q > 1) r += /*[a24*/Bump()/*]a24*/;
        return r + sf;
    }
    static int T25()
    {
        int r = 0;
        for (int i = 0, j = /*[a25*/Bump()/*]a25*/; i < 2; i++)
        {
            r += j;
        }
        return r;
    }
    static int T26()
    {
        checked
        {
            return unchecked(/*[a26*/int.MaxValue + sf/*]a26*/);
        }
    }
    static int T27()
    {
        sf += /*[a27*/Bump()/*]a27*/;
        return sf;
    }
    static int T28()
    {
        arr[Bump() % 1] = /*[a28*/sf/*]a28*/;
        return arr[0];
    }
    static int T29()
    {
        return /*[a29*/sf/*]a29*/ + Bump() + /*[b29*/sf/*]b29*/;
    }
    static int T30()
    {
        var t = (Bump(), /*[a30*/sf/*]a30*/);
        return t.Item2;
    }
    static int T31()
    {
        return new C { P = Bump(), Q = /*[a31*/sf/*]a31*/ }.Q;
    }
    static int T32()
    {
        return $"{Bump()}{/*[a32*/sf/*]a32*/}".Length + int.Parse($"{Bump()}{/*[b32*/sf/*]b32*/}");
    }
    static int T33()
    {
        return new[] { Bump(), /*[a33*/sf/*]a33*/ }[1];
    }
    static int T34()
    {
        var s = new S();
        return /*[a34*/s/*]a34*/.BumpS() + s.F;
    }
    static int T35()
    {
        return /*[a35*/st/*]a35*/.BumpS() + st.F;
    }
    static int T36()
    {
        return /*[a36*/arr[0]/*]a36*/++ + arr[0];
    }
    static int T37()
    {
        return /*[a37*/arr/*]a37*/[0]++ + arr[0];
    }
    static void Main()
    {
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("0 " + T0() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("1 " + T1() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("2 " + T2() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("3 " + T3() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("4 " + T4() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("5 " + T5() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("6 " + T6() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("7 " + T7() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("8 " + T8() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("9 " + T9() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("10 " + T10() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("11 " + T11() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("12 " + T12() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("13 " + T13() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("14 " + T14() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("15 " + T15() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("16 " + T16() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("17 " + T17() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("18 " + T18() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("19 " + T19() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("20 " + T20() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("21 " + T21() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("22 " + T22() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("23 " + T23() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("24 " + T24() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("25 " + T25() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("26 " + T26() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("27 " + T27() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("28 " + T28() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("29 " + T29() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("30 " + T30() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("31 " + T31() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("32 " + T32() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("33 " + T33() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("34 " + T34() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("35 " + T35() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("36 " + T36() + " " + sf);
        sf = 1; left = 3; arr = new[] { 1 }; st = default; Console.WriteLine("37 " + T37() + " " + sf);
    }
}

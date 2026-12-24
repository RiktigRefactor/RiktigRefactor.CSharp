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
// ATTACK a45 -
// ATTACK a46 -
using System;
using System.Collections.Generic;
using System.Linq;
struct S { public int F; public int BumpS() => ++F; }
class Imp { public static int Count; public static implicit operator long(Imp i) => ++Count; }
static class Lz { public static int V = Init(); static int Init() { P.sf += 50; return 1; } }
class P
{
    public static int sf = 1;
    static int[] arr = { 1 };
    static string nul = null;
    static int Prop { get { sf += 7; return 1; } }
    static int Bump() => ++sf;
    static void Throw() => throw new Exception();
    static int M2(int a, int b) => a * 100 + b;
    [System.Diagnostics.Conditional("NOPE")] static void Log(int v) { }
    static int Wrap(Func<int> f) => f();
    static int T0()
    {
        int x = 0;
        /*@a0*/x = Bump();
        return sf;
    }
    static int T1()
    {
        int x = 0;
        ref int r = ref x;
        /*@a1*/x = 5;
        return r;
    }
    static int T2()
    {
        int x = 0;
        Func<int> f = () => x;
        /*@a2*/x = 5;
        return f();
    }
    static int T3()
    {
        int x = 0;
        int L() => x;
        /*@a3*/x = 5;
        return L();
    }
    static int T4()
    {
        int x = 0;
        try
        {
            /*@a4*/x = 5;
            Throw();
        }
        catch
        {
            return x;
        }
        return 0;
    }
    static int T5()
    {
        int x = 0;
        try
        {
            /*@a5*/x = 5;
            Throw();
            x = 6;
        }
        catch
        {
        }
        return x;
    }
    static int T6()
    {
        int x = 0;
        try
        {
            /*@a6*/x = 5;
            Throw();
            x = 6;
            return 1;
        }
        finally
        {
            Console.WriteLine(x);
        }
    }
    static int T7()
    {
        int x = 0, i = 0;
        L:
        int y = x;
        /*@a7*/x = 5;
        if (i++ < 1) goto L;
        return y;
    }
    static int T8()
    {
        int x = 0, y = 0;
        for (int i = 0; i < 2; i++)
        {
            y += x;
            /*@a8*/x = 5;
        }
        return y;
    }
    static int T9()
    {
        S s = default;
        /*@a9*/s.F = 5;
        return s.BumpS();
    }
    static int T10()
    {
        S s = default;
        /*@a10*/s = new S { F = 5 };
        s.F++;
        return s.F;
    }
    static int T11()
    {
        int x = 0;
        /*@a11*/x = 5;
        x += 1;
        return x;
    }
    static int T12()
    {
        int x = 0;
        /*@a12*/x = 5;
        x++;
        return x;
    }
    static int T13()
    {
        int x = 0, y;
        /*@a13*/x = y = 5;
        return y;
    }
    static int T14()
    {
        int x = 0, y;
        y = /*@a14*/x = 5;
        return y;
    }
    static int T15()
    {
        long x = 0;
        /*@a15*/x = new Imp();
        return Imp.Count;
    }
    static int T16()
    {
        byte x = 0;
        int big = 300 + sf;
        /*@a16*/x = checked((byte)big);
        return 1;
    }
    static int T17()
    {
        int x = 0;
        object o = "s";
        /*@a17*/x = (int)o;
        return 1;
    }
    static int T18()
    {
        int x = 0;
        /*@a18*/x = arr[5];
        return 1;
    }
    static int T19()
    {
        int x = 0;
        /*@a19*/x = 1 / (sf - 1);
        return 1;
    }
    static int T20()
    {
        int x = 0;
        /*@a20*/x = nul.Length;
        return 1;
    }
    static int T21()
    {
        int x = 0;
        /*@a21*/x = Prop;
        return sf;
    }
    static int T22()
    {
        int x = 0;
        /*@a22*/x = Lz.V;
        return sf;
    }
    static int T23()
    {
        int x = 0;
        /*@a23*/x += Bump();
        return sf;
    }
    static int T24()
    {
        int x = 0;
        /*@a24*/x++;
        return sf;
    }
    static int T25()
    {
        int x = 0;
        /*@a25*/x = 5;
        Log(x);
        return sf;
    }
    static int T26()
    {
        int x = 0;
        /*@a26*/x = 5;
        System.Diagnostics.Debug.Assert(x == 5);
        return sf;
    }
    static int T27()
    {
        int x = 0;
        /*@a27*/x = 5;
        return nameof(x).Length;
    }
    static int T28()
    {
        int x = 0;
        ref int p = ref x;
        /*@a28*/x = 5;
        return p;
    }
    static int T29()
    {
        int x = 0;
        var sp = new Span<int>(ref x);
        /*@a29*/x = 5;
        return sp[0];
    }
    static int T30(out int o)
    {
        /*@a30*/o = 5;
        Throw();
        o = 6;
        return 0;
    }
    static int T31(ref int rf)
    {
        /*@a31*/rf = 5;
        return 0;
    }
    static int T32()
    {
        int x = 0;
        /*@a32*/x = 5;
        x = x;
        return x;
    }
    static int T33()
    {
        int x = 0;
        if (sf > 0)
            /*@a33*/x = Bump();
        return sf;
    }
    static int T34()
    {
        int x;
        /*@a34*/(x, var q) = (Bump(), 2);
        return q + sf;
    }
    static int T35()
    {
        int x = 0;
        /*@a35*/x = 5;
        x = M2(x, 1);
        return x;
    }
    static int T36()
    {
        int x = 0;
        /*@a36*/x = 5;
        return x switch { _ => 1 };
    }
    static int T37()
    {
        int x = 0;
        /*@a37*/x = 5;
        return x is var _ ? 1 : 0;
    }
    static int T38()
    {
        int x = 0;
        /*@a38*/x = 5;
        _ = x;
        return 1;
    }
    static int T39()
    {
        dynamic x = 0;
        /*@a39*/x = Bump();
        return sf;
    }
    static int T40()
    {
        string x = "";
        /*@a40*/x = $"{Bump()}";
        return sf;
    }
    static async System.Threading.Tasks.Task<int> T41()
    {
        int x = 0;
        /*@a41*/x = await System.Threading.Tasks.Task.FromResult(Bump());
        return sf;
    }
    static IEnumerable<int> T42()
    {
        int x = 0;
        /*@a42*/x = 5;
        yield return 1;
        yield return x;
    }
    static int T43()
    {
        int x = 0;
        var a = new { V = 1 };
        /*@a43*/x = a.V;
        return 1;
    }
    static int T44()
    {
        int x = 0;
        lock (arr)
        {
            /*@a44*/x = 5;
        }
        return x;
    }
    static int T45()
    {
        int x = 0;
        while (true)
        {
            /*@a45*/x = 5;
            if (x > 0) break;
        }
        return 1;
    }
    static int T46()
    {
        int x = 0;
        do
        {
            /*@a46*/x = x + 1;
        }
        while (x < 3);
        return 1;
    }
    static void Main()
    {
        sf = 1; Imp.Count = 0; try { Console.WriteLine("0 " + T0() + " " + sf); } catch (Exception e) { Console.WriteLine("0 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("1 " + T1() + " " + sf); } catch (Exception e) { Console.WriteLine("1 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("2 " + T2() + " " + sf); } catch (Exception e) { Console.WriteLine("2 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("3 " + T3() + " " + sf); } catch (Exception e) { Console.WriteLine("3 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("4 " + T4() + " " + sf); } catch (Exception e) { Console.WriteLine("4 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("5 " + T5() + " " + sf); } catch (Exception e) { Console.WriteLine("5 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("6 " + T6() + " " + sf); } catch (Exception e) { Console.WriteLine("6 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("7 " + T7() + " " + sf); } catch (Exception e) { Console.WriteLine("7 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("8 " + T8() + " " + sf); } catch (Exception e) { Console.WriteLine("8 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("9 " + T9() + " " + sf); } catch (Exception e) { Console.WriteLine("9 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("10 " + T10() + " " + sf); } catch (Exception e) { Console.WriteLine("10 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("11 " + T11() + " " + sf); } catch (Exception e) { Console.WriteLine("11 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("12 " + T12() + " " + sf); } catch (Exception e) { Console.WriteLine("12 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("13 " + T13() + " " + sf); } catch (Exception e) { Console.WriteLine("13 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("14 " + T14() + " " + sf); } catch (Exception e) { Console.WriteLine("14 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("15 " + T15() + " " + sf); } catch (Exception e) { Console.WriteLine("15 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("16 " + T16() + " " + sf); } catch (Exception e) { Console.WriteLine("16 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("17 " + T17() + " " + sf); } catch (Exception e) { Console.WriteLine("17 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("18 " + T18() + " " + sf); } catch (Exception e) { Console.WriteLine("18 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("19 " + T19() + " " + sf); } catch (Exception e) { Console.WriteLine("19 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("20 " + T20() + " " + sf); } catch (Exception e) { Console.WriteLine("20 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("21 " + T21() + " " + sf); } catch (Exception e) { Console.WriteLine("21 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("22 " + T22() + " " + sf); } catch (Exception e) { Console.WriteLine("22 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("23 " + T23() + " " + sf); } catch (Exception e) { Console.WriteLine("23 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("24 " + T24() + " " + sf); } catch (Exception e) { Console.WriteLine("24 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("25 " + T25() + " " + sf); } catch (Exception e) { Console.WriteLine("25 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("26 " + T26() + " " + sf); } catch (Exception e) { Console.WriteLine("26 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("27 " + T27() + " " + sf); } catch (Exception e) { Console.WriteLine("27 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("28 " + T28() + " " + sf); } catch (Exception e) { Console.WriteLine("28 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("29 " + T29() + " " + sf); } catch (Exception e) { Console.WriteLine("29 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("30 " + Wrap(() => { int z = 0; try { T30(out z); } catch { } return z; }) + " " + sf); } catch (Exception e) { Console.WriteLine("30 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("31 " + Wrap(() => { int z = 0; T31(ref z); return z; }) + " " + sf); } catch (Exception e) { Console.WriteLine("31 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("32 " + T32() + " " + sf); } catch (Exception e) { Console.WriteLine("32 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("33 " + T33() + " " + sf); } catch (Exception e) { Console.WriteLine("33 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("34 " + T34() + " " + sf); } catch (Exception e) { Console.WriteLine("34 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("35 " + T35() + " " + sf); } catch (Exception e) { Console.WriteLine("35 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("36 " + T36() + " " + sf); } catch (Exception e) { Console.WriteLine("36 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("37 " + T37() + " " + sf); } catch (Exception e) { Console.WriteLine("37 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("38 " + T38() + " " + sf); } catch (Exception e) { Console.WriteLine("38 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("39 " + T39() + " " + sf); } catch (Exception e) { Console.WriteLine("39 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("40 " + T40() + " " + sf); } catch (Exception e) { Console.WriteLine("40 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("41 " + T41().Result + " " + sf); } catch (Exception e) { Console.WriteLine("41 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("42 " + T42().Sum() + " " + sf); } catch (Exception e) { Console.WriteLine("42 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("43 " + T43() + " " + sf); } catch (Exception e) { Console.WriteLine("43 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("44 " + T44() + " " + sf); } catch (Exception e) { Console.WriteLine("44 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("45 " + T45() + " " + sf); } catch (Exception e) { Console.WriteLine("45 " + e.GetType().Name + sf); }
        sf = 1; Imp.Count = 0; try { Console.WriteLine("46 " + T46() + " " + sf); } catch (Exception e) { Console.WriteLine("46 " + e.GetType().Name + sf); }
    }
}

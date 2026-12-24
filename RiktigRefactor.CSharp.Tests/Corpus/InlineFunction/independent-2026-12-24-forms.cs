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
using System;
struct S { public int F; public int BumpS() => ++F; }
class P
{
    public static int sf = 1;
    static bool flag = false;
    static int[] arr = { 1 };
    static S st;
    static int loc2 = 1000;
    static int Bump() => ++sf;
    static int M2(int a, int b) => a * 100 + b;
    static int K(int x) => 1; static int K(long x) => 2; static int K(object x) => 3; static int K(char x) => 7;
    static int F0(int a, int b) => b + a * 10;
    static int T0()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a0*/F0(Bump(), Bump());
        return r + loc2 * 0;
    }
    static int F1(int a) => a + a;
    static int T1()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a1*/F1(Bump());
        return r + loc2 * 0;
    }
    static int F2(int a) => flag ? a : 0;
    static int T2()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a2*/F2(Bump());
        return r + loc2 * 0;
    }
    static int F3(int a) => 5;
    static int T3()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a3*/F3(Bump());
        return r + loc2 * 0;
    }
    static int F4(int a) => sf * 100 + a;
    static int T4()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a4*/F4(Bump());
        return r + loc2 * 0;
    }
    static int F5(int a) => Bump() * 100 + a;
    static int T5()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a5*/F5(sf);
        return r + loc2 * 0;
    }
    static int F6(int a) => Bump() * 100 + a;
    static int T6()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a6*/F6(loc);
        return r + loc2 * 0;
    }
    static int F7(int a) => Bump() * 100 + a;
    static int T7()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a7*/F7(arr[0]);
        return r + loc2 * 0;
    }
    static int F8(long a) => K(a);
    static int T8()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a8*/F8(1);
        return r + loc2 * 0;
    }
    static int F9(int a) => K(a);
    static int T9()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a9*/F9('a');
        return r + loc2 * 0;
    }
    static int F10(object a) => K(a);
    static int T10()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a10*/F10(1);
        return r + loc2 * 0;
    }
    static int F11(int a) => a;
    static int T11()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a11*/F11(Bump()) + sf;
        return r + loc2 * 0;
    }
    static int F12() => sf;
    static int T12()
    {
        int loc = sf, loc2 = 5;
        var r = Bump() + /*@a12*/F12();
        return r + loc2 * 0;
    }
    static int F13() => Bump();
    static int T13()
    {
        int loc = sf, loc2 = 5;
        var r = sf + /*@a13*/F13() * 100;
        return r + loc2 * 0;
    }
    static int F14(in int a) => Bump() * 100 + a;
    static int T14()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a14*/F14(sf);
        return r + loc2 * 0;
    }
    static int F15(in int a) => Bump() * 100 + a;
    static int T15()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a15*/F15(in sf);
        return r + loc2 * 0;
    }
    static int F16(int a) => checked(a + 1);
    static int T16()
    {
        int loc = sf, loc2 = 5;
        var r = unchecked(/*@a16*/F16(int.MaxValue - sf + 1) + 1);
        return r + loc2 * 0;
    }
    static int F17(int a) => a + 1;
    static int T17()
    {
        int loc = sf, loc2 = 5;
        var r = checked(/*@a17*/F17(int.MaxValue - 1 + sf - 1));
        return r + loc2 * 0;
    }
    static int F18(int a = 7) => a;
    static int T18()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a18*/F18();
        return r + loc2 * 0;
    }
    static int F19(params int[] a) => a.Length;
    static int T19()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a19*/F19(1, 2);
        return r + loc2 * 0;
    }
    static int F20(S s) => s.BumpS();
    static int T20()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a20*/F20(st) + st.F;
        return r + loc2 * 0;
    }
    static int F21(S s) => s.BumpS() + s.F;
    static int T21()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a21*/F21(new S());
        return r + loc2 * 0;
    }
    static int F22(int a) { return a + a; }
    static int T22()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a22*/F22(Bump());
        return r + loc2 * 0;
    }
    static T G23<T>(T a) => a;
    static int T23()
    {
        int loc = sf, loc2 = 5;
        var r = K(/*@a23*/G23<long>(1));
        return r + loc2 * 0;
    }
    static int F24(int a, int b = 2, int c = 3) => a * 100 + b * 10 + c;
    static int T24()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a24*/F24(c: Bump(), a: Bump());
        return r + loc2 * 0;
    }
    static int F25(Func<int> f) => f() + f();
    static int T25()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a25*/F25(() => Bump());
        return r + loc2 * 0;
    }
    static int F26(int a) => loc2 + a;
    static int T26()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a26*/F26(1);
        return r + loc2 * 0;
    }
    static int F27(int a) => nameof(a).Length;
    static int T27()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a27*/F27(Bump());
        return r + loc2 * 0;
    }
    static int F28(int a) => a is var z ? z + z : 0;
    static int T28()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a28*/F28(Bump());
        return r + loc2 * 0;
    }
    static int F29(double a) => (int)(a * 10);
    static int T29()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a29*/F29(1 / 2);
        return r + loc2 * 0;
    }
    static int F30(int a) => a / 2 * 2;
    static int T30()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a30*/F30(3 + sf * 0);
        return r + loc2 * 0;
    }
    static int F31(int a) => -a;
    static int T31()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a31*/F31(1 - 2);
        return r + loc2 * 0;
    }
    static int F32(int a) => a * 2;
    static int T32()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a32*/F32(1 + 2);
        return r + loc2 * 0;
    }
    static int F33(string a) => a.Length;
    static int T33()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a33*/F33(null ?? "ab");
        return r + loc2 * 0;
    }
    static int F34(int? a) => a.HasValue ? 1 : 0;
    static int T34()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a34*/F34(null);
        return r + loc2 * 0;
    }
    static int F35(int a) => M2(Bump(), a);
    static int T35()
    {
        int loc = sf, loc2 = 5;
        var r = /*@a35*/F35(Bump());
        return r + loc2 * 0;
    }
    static void Main()
    {
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("0 " + T0() + " " + sf); } catch (Exception e) { Console.WriteLine("0 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("1 " + T1() + " " + sf); } catch (Exception e) { Console.WriteLine("1 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("2 " + T2() + " " + sf); } catch (Exception e) { Console.WriteLine("2 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("3 " + T3() + " " + sf); } catch (Exception e) { Console.WriteLine("3 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("4 " + T4() + " " + sf); } catch (Exception e) { Console.WriteLine("4 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("5 " + T5() + " " + sf); } catch (Exception e) { Console.WriteLine("5 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("6 " + T6() + " " + sf); } catch (Exception e) { Console.WriteLine("6 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("7 " + T7() + " " + sf); } catch (Exception e) { Console.WriteLine("7 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("8 " + T8() + " " + sf); } catch (Exception e) { Console.WriteLine("8 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("9 " + T9() + " " + sf); } catch (Exception e) { Console.WriteLine("9 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("10 " + T10() + " " + sf); } catch (Exception e) { Console.WriteLine("10 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("11 " + T11() + " " + sf); } catch (Exception e) { Console.WriteLine("11 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("12 " + T12() + " " + sf); } catch (Exception e) { Console.WriteLine("12 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("13 " + T13() + " " + sf); } catch (Exception e) { Console.WriteLine("13 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("14 " + T14() + " " + sf); } catch (Exception e) { Console.WriteLine("14 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("15 " + T15() + " " + sf); } catch (Exception e) { Console.WriteLine("15 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("16 " + T16() + " " + sf); } catch (Exception e) { Console.WriteLine("16 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("17 " + T17() + " " + sf); } catch (Exception e) { Console.WriteLine("17 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("18 " + T18() + " " + sf); } catch (Exception e) { Console.WriteLine("18 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("19 " + T19() + " " + sf); } catch (Exception e) { Console.WriteLine("19 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("20 " + T20() + " " + sf); } catch (Exception e) { Console.WriteLine("20 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("21 " + T21() + " " + sf); } catch (Exception e) { Console.WriteLine("21 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("22 " + T22() + " " + sf); } catch (Exception e) { Console.WriteLine("22 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("23 " + T23() + " " + sf); } catch (Exception e) { Console.WriteLine("23 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("24 " + T24() + " " + sf); } catch (Exception e) { Console.WriteLine("24 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("25 " + T25() + " " + sf); } catch (Exception e) { Console.WriteLine("25 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("26 " + T26() + " " + sf); } catch (Exception e) { Console.WriteLine("26 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("27 " + T27() + " " + sf); } catch (Exception e) { Console.WriteLine("27 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("28 " + T28() + " " + sf); } catch (Exception e) { Console.WriteLine("28 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("29 " + T29() + " " + sf); } catch (Exception e) { Console.WriteLine("29 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("30 " + T30() + " " + sf); } catch (Exception e) { Console.WriteLine("30 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("31 " + T31() + " " + sf); } catch (Exception e) { Console.WriteLine("31 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("32 " + T32() + " " + sf); } catch (Exception e) { Console.WriteLine("32 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("33 " + T33() + " " + sf); } catch (Exception e) { Console.WriteLine("33 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("34 " + T34() + " " + sf); } catch (Exception e) { Console.WriteLine("34 " + e.GetType().Name); }
        sf = 1; arr = new[] { 1 }; st = default; try { Console.WriteLine("35 " + T35() + " " + sf); } catch (Exception e) { Console.WriteLine("35 " + e.GetType().Name); }
    }
}

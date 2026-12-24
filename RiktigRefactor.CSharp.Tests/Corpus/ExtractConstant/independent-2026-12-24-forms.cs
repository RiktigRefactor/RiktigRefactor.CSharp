// ATTACK opt Limit
// ATTACK a0 Limit
// ATTACK a1 Fresh
// ATTACK a2 Limit
// ATTACK a3 Fresh
// ATTACK a4 Limit
// ATTACK a5 Fresh
// ATTACK a6 Limit
// ATTACK a7 Fresh
// ATTACK a8 Limit
// ATTACK a9 Fresh
// ATTACK a10 Limit
// ATTACK a11 Fresh
// ATTACK a12 Limit
// ATTACK a13 Fresh
// ATTACK a14 Limit
// ATTACK a15 Fresh
// ATTACK a16 Limit
// ATTACK a17 Fresh
// ATTACK a18 Limit
// ATTACK a19 Fresh
// ATTACK a20 Limit
// ATTACK a21 Fresh
// ATTACK a22 Limit
// ATTACK a23 Fresh
// ATTACK a24 Limit
// ATTACK a25 Fresh
// ATTACK a26 Limit
// ATTACK a27 Fresh
// ATTACK a28 Limit
// ATTACK a29 Fresh
// ATTACK a30 Limit
// ATTACK b30 Limit
// ATTACK a32 Limit
// ATTACK a33 Fresh
// ATTACK a34 Limit
// ATTACK a35 Fresh
// ATTACK a36 Limit
// ATTACK a37 Fresh
// ATTACK a38 Limit
// ATTACK a39 Fresh
using System;
enum E { A, B }
class Base { protected static int Limit = 77; }
class P : Base
{
    public static int sf = 1;
    static string K(int x) => "int" + x; static string K(long x) => "long" + x; static string K(uint x) => "uint" + x; static string K(ulong x) => "ulong" + x; static string K(object x) => "obj" + x; static string K(double x) => "dbl" + x; static string K(float x) => "flt" + x; static string K(string x) => "str" + x; static string K(bool x) => "bool" + x; static string K(char x) => "chr" + x; static string K(byte x) => "byte" + x; static string K(decimal x) => "dec" + x;
    static string KE(E x) => "E" + x; static string KE(object x) => "obj" + x;
    static string KB(byte x) => "byte" + x; static string KB(object x) => "obj" + x;
    static string KO(short a, long b) => "sl"; static string KO(object a, object b) => "oo";
    static int Opt(int v = /*[opt*/5/*]opt*/) => v;
    static int UsesBase() => Limit;
    static string T0()
    {
        return K(-/*[a0*/2147483648/*]a0*/);
    }
    static string T1()
    {
        return K(-/*[a1*/9223372036854775808/*]a1*/);
    }
    static string T2()
    {
        return K(/*[a2*/-2147483648/*]a2*/);
    }
    static string T3()
    {
        return K(/*[a3*/0/*]a3*/);
    }
    static string T4()
    {
        return KE(/*[a4*/0/*]a4*/);
    }
    static string T5()
    {
        return KB(/*[a5*/5/*]a5*/);
    }
    static string T6()
    {
        return K(/*[a6*/0xFFFFFFFF/*]a6*/);
    }
    static string T7()
    {
        return K(/*[a7*/5/*]a7*/ + 1L);
    }
    static string T8()
    {
        return K(/*[a8*/'a'/*]a8*/ + 1);
    }
    static string T9()
    {
        return K(/*[a9*/1/*]a9*/ / 2 * 2.0);
    }
    static string T10()
    {
        return K(unchecked(/*[a10*/2147483647/*]a10*/ + 1));
    }
    static string T11()
    {
        return K(/*[a11*/null/*]a11*/);
    }
    static string T12()
    {
        return K(/*[a12*/"a"/*]a12*/ + "b" == "ab" ? 1 : 2);
    }
    static string T13()
    {
        return K((object)/*[a13*/"lit"/*]a13*/ == (object)"lit");
    }
    static string T14()
    {
        return K(/*[a14*/1.0f/*]a14*/ / 3);
    }
    static string T15()
    {
        return K(/*[a15*/true/*]a15*/ ? 1 : 2L);
    }
    static string T16()
    {
        return K(/*[a16*/default/*]a16*/(int));
    }
    static string T17()
    {
        return K(sf is /*[a17*/1/*]a17*/ ? 1 : 2L);
    }
    static string T18()
    {
        return K(sf switch { /*[a18*/1/*]a18*/ => 1, _ => 2 });
    }
    static string T19()
    {
        return K(new int[/*[a19*/2/*]a19*/].Length);
    }
    static string T20()
    {
        return K($"{/*[a20*/5/*]a20*/,3}");
    }
    static string T21()
    {
        return K($"{5,/*[a21*/3/*]a21*/}");
    }
    static string T22()
    {
        return K(/*[a22*/5/*]a22*/.ToString());
    }
    static string T23()
    {
        return K(/*[a23*/5/*]a23*/.Equals(5L));
    }
    static string T24()
    {
        return K(nameof(/*[a24*/P/*]a24*/));
    }
    static string T25()
    {
        return K(unchecked((byte)/*[a25*/300/*]a25*/) + 0);
    }
    static string T26()
    {
        return K(checked((byte)(/*[a26*/200/*]a26*/ + sf)));
    }
    static string T27()
    {
        return K(/*[a27*/1/*]a27*/ << 33);
    }
    static string T28()
    {
        return K(/*[a28*/1L/*]a28*/ << 33);
    }
    static string T29()
    {
        return K(unchecked(/*[a29*/1u/*]a29*/ - 2));
    }
    static string T30()
    {
        return KO(/*[a30*/5/*]a30*/, /*[b30*/5/*]b30*/);
    }
    static string T31()
    {
        return K(Opt());
    }
    static string T32()
    {
        return K((/*[a32*/1/*]a32*/, 2).GetType().Name);
    }
    static string T33()
    {
        return K(/*[a33*/1_000/*]a33*/);
    }
    static string T34()
    {
        return K(/*[a34*/"""raw"""/*]a34*/);
    }
    static string T35()
    {
        return K(/*[a35*/'\u0041'/*]a35*/);
    }
    static string T36()
    {
        return K(/*[a36*/1e300/*]a36*/ > 0 ? 1.0 : 2);
    }
    static string T37()
    {
        return K(/*[a37*/0.1/*]a37*/ + 0.2 == 0.3);
    }
    static string T38()
    {
        return K(/*[a38*/0.1f/*]a38*/ + 0.2f == 0.3f);
    }
    static string T39()
    {
        return K(/*[a39*/16777217f/*]a39*/ == 16777217);
    }
    static void Main()
    {
        try { Console.WriteLine("0 " + T0() + UsesBase()); } catch (Exception e) { Console.WriteLine("0 " + e.GetType().Name); }
        try { Console.WriteLine("1 " + T1() + UsesBase()); } catch (Exception e) { Console.WriteLine("1 " + e.GetType().Name); }
        try { Console.WriteLine("2 " + T2() + UsesBase()); } catch (Exception e) { Console.WriteLine("2 " + e.GetType().Name); }
        try { Console.WriteLine("3 " + T3() + UsesBase()); } catch (Exception e) { Console.WriteLine("3 " + e.GetType().Name); }
        try { Console.WriteLine("4 " + T4() + UsesBase()); } catch (Exception e) { Console.WriteLine("4 " + e.GetType().Name); }
        try { Console.WriteLine("5 " + T5() + UsesBase()); } catch (Exception e) { Console.WriteLine("5 " + e.GetType().Name); }
        try { Console.WriteLine("6 " + T6() + UsesBase()); } catch (Exception e) { Console.WriteLine("6 " + e.GetType().Name); }
        try { Console.WriteLine("7 " + T7() + UsesBase()); } catch (Exception e) { Console.WriteLine("7 " + e.GetType().Name); }
        try { Console.WriteLine("8 " + T8() + UsesBase()); } catch (Exception e) { Console.WriteLine("8 " + e.GetType().Name); }
        try { Console.WriteLine("9 " + T9() + UsesBase()); } catch (Exception e) { Console.WriteLine("9 " + e.GetType().Name); }
        try { Console.WriteLine("10 " + T10() + UsesBase()); } catch (Exception e) { Console.WriteLine("10 " + e.GetType().Name); }
        try { Console.WriteLine("11 " + T11() + UsesBase()); } catch (Exception e) { Console.WriteLine("11 " + e.GetType().Name); }
        try { Console.WriteLine("12 " + T12() + UsesBase()); } catch (Exception e) { Console.WriteLine("12 " + e.GetType().Name); }
        try { Console.WriteLine("13 " + T13() + UsesBase()); } catch (Exception e) { Console.WriteLine("13 " + e.GetType().Name); }
        try { Console.WriteLine("14 " + T14() + UsesBase()); } catch (Exception e) { Console.WriteLine("14 " + e.GetType().Name); }
        try { Console.WriteLine("15 " + T15() + UsesBase()); } catch (Exception e) { Console.WriteLine("15 " + e.GetType().Name); }
        try { Console.WriteLine("16 " + T16() + UsesBase()); } catch (Exception e) { Console.WriteLine("16 " + e.GetType().Name); }
        try { Console.WriteLine("17 " + T17() + UsesBase()); } catch (Exception e) { Console.WriteLine("17 " + e.GetType().Name); }
        try { Console.WriteLine("18 " + T18() + UsesBase()); } catch (Exception e) { Console.WriteLine("18 " + e.GetType().Name); }
        try { Console.WriteLine("19 " + T19() + UsesBase()); } catch (Exception e) { Console.WriteLine("19 " + e.GetType().Name); }
        try { Console.WriteLine("20 " + T20() + UsesBase()); } catch (Exception e) { Console.WriteLine("20 " + e.GetType().Name); }
        try { Console.WriteLine("21 " + T21() + UsesBase()); } catch (Exception e) { Console.WriteLine("21 " + e.GetType().Name); }
        try { Console.WriteLine("22 " + T22() + UsesBase()); } catch (Exception e) { Console.WriteLine("22 " + e.GetType().Name); }
        try { Console.WriteLine("23 " + T23() + UsesBase()); } catch (Exception e) { Console.WriteLine("23 " + e.GetType().Name); }
        try { Console.WriteLine("24 " + T24() + UsesBase()); } catch (Exception e) { Console.WriteLine("24 " + e.GetType().Name); }
        try { Console.WriteLine("25 " + T25() + UsesBase()); } catch (Exception e) { Console.WriteLine("25 " + e.GetType().Name); }
        try { Console.WriteLine("26 " + T26() + UsesBase()); } catch (Exception e) { Console.WriteLine("26 " + e.GetType().Name); }
        try { Console.WriteLine("27 " + T27() + UsesBase()); } catch (Exception e) { Console.WriteLine("27 " + e.GetType().Name); }
        try { Console.WriteLine("28 " + T28() + UsesBase()); } catch (Exception e) { Console.WriteLine("28 " + e.GetType().Name); }
        try { Console.WriteLine("29 " + T29() + UsesBase()); } catch (Exception e) { Console.WriteLine("29 " + e.GetType().Name); }
        try { Console.WriteLine("30 " + T30() + UsesBase()); } catch (Exception e) { Console.WriteLine("30 " + e.GetType().Name); }
        try { Console.WriteLine("31 " + T31() + UsesBase()); } catch (Exception e) { Console.WriteLine("31 " + e.GetType().Name); }
        try { Console.WriteLine("32 " + T32() + UsesBase()); } catch (Exception e) { Console.WriteLine("32 " + e.GetType().Name); }
        try { Console.WriteLine("33 " + T33() + UsesBase()); } catch (Exception e) { Console.WriteLine("33 " + e.GetType().Name); }
        try { Console.WriteLine("34 " + T34() + UsesBase()); } catch (Exception e) { Console.WriteLine("34 " + e.GetType().Name); }
        try { Console.WriteLine("35 " + T35() + UsesBase()); } catch (Exception e) { Console.WriteLine("35 " + e.GetType().Name); }
        try { Console.WriteLine("36 " + T36() + UsesBase()); } catch (Exception e) { Console.WriteLine("36 " + e.GetType().Name); }
        try { Console.WriteLine("37 " + T37() + UsesBase()); } catch (Exception e) { Console.WriteLine("37 " + e.GetType().Name); }
        try { Console.WriteLine("38 " + T38() + UsesBase()); } catch (Exception e) { Console.WriteLine("38 " + e.GetType().Name); }
        try { Console.WriteLine("39 " + T39() + UsesBase()); } catch (Exception e) { Console.WriteLine("39 " + e.GetType().Name); }
    }
}

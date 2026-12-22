// ATTACK g0 Extracted
// ATTACK g1 Extracted
// ATTACK g2 Extracted
// ATTACK g3 Extracted
// ATTACK g4 Extracted
// ATTACK g5 Extracted
// ATTACK g6 Extracted
// ATTACK g7 Extracted
// ATTACK g8 Extracted
// ATTACK g9 Extracted
// ATTACK g10 Extracted
// ATTACK g11 Extracted
// ATTACK g12 Extracted
// ATTACK g13 Extracted
// ATTACK g14 Extracted
// ATTACK g15 Extracted
// ATTACK g16 Extracted
// ATTACK g17 Extracted
// ATTACK g18 Extracted
// ATTACK g19 Extracted
// ATTACK g20 Extracted
// ATTACK g21 Extracted
// ATTACK g22 Extracted
// ATTACK g23 Extracted
// ATTACK g24 Extracted
// ATTACK g25 Extracted
// ATTACK g26 Extracted
// ATTACK g27 Extracted
// ATTACK g28 Extracted
// ATTACK g29 Extracted
// ATTACK g30 Extracted
// ATTACK g31 Extracted
// ATTACK g32 Extracted
// ATTACK g33 Extracted
// ATTACK g34 Extracted
// ATTACK g35 Extracted
// ATTACK g36 Extracted
// ATTACK g37 Extracted
// ATTACK g38 Extracted
// ATTACK g39 Extracted
// ATTACK g40 Extracted
// ATTACK g41 Extracted
// ATTACK g42 Extracted
// ATTACK g43 Extracted
// ATTACK g44 Extracted
// ATTACK g45 Extracted
// ATTACK g46 Extracted
// ATTACK g47 Extracted
// ATTACK g48 Extracted
// ATTACK g49 Extracted
// ATTACK g50 Extracted
// ATTACK g51 Extracted
// ATTACK g52 Extracted
// ATTACK g53 Extracted
// ATTACK g54 Extracted
// ATTACK g55 Extracted
// ATTACK g56 Extracted
// ATTACK g57 Extracted
// ATTACK g58 Extracted
// ATTACK g59 Extracted
// ATTACK g60 Extracted
// ATTACK g61 Extracted
// ATTACK g62 Extracted
// ATTACK g63 Extracted
// ATTACK g64 Extracted
// ATTACK g65 Extracted
// ATTACK g66 Extracted
// ATTACK g67 Extracted
// ATTACK g68 Extracted
// ATTACK g69 Extracted
// ATTACK g70 Extracted
// ATTACK g71 Extracted
// ATTACK g72 Extracted
// ATTACK g73 Extracted
// ATTACK g74 Extracted
// ATTACK g75 Extracted
// ATTACK g76 Extracted
// ATTACK g77 Extracted
// ATTACK g78 Extracted
// ATTACK g79 Extracted
// ATTACK g80 Extracted
// ATTACK g81 Extracted
// ATTACK g82 Extracted
// ATTACK g83 Extracted
// ATTACK g84 Extracted
// ATTACK g85 Extracted
// ATTACK g86 Extracted
// ATTACK g87 Extracted
// ATTACK g88 Extracted
// ATTACK g89 Extracted
// ATTACK g90 Extracted
// ATTACK g91 Extracted
// ATTACK g92 Extracted
// ATTACK g93 Extracted
// ATTACK g94 Extracted
// ATTACK g95 Extracted
// ATTACK g96 Extracted
// ATTACK g97 Extracted
// ATTACK g98 Extracted
// ATTACK g99 Extracted
// ATTACK g100 Extracted
// ATTACK g101 Extracted
// ATTACK g102 Extracted
// ATTACK g103 Extracted
// ATTACK g104 Extracted
// ATTACK g105 Extracted
// ATTACK g106 Extracted
// ATTACK g107 Extracted
// ATTACK g108 Extracted
// ATTACK g109 Extracted
// ATTACK g110 Extracted
// ATTACK g111 Extracted
// ATTACK g112 Extracted
// ATTACK g113 Extracted
// ATTACK g114 Extracted
// ATTACK g115 Extracted
// ATTACK g116 Extracted
// ATTACK g117 Extracted
// ATTACK g118 Extracted
// ATTACK g119 Extracted
using System;
class /*[g46*//*[g34*/MyEx : /*[g71*/Exception /*[g36*/{ public int Code/*]g36*/; public MyEx/*[g32*/(int c/*[g105*/)/*]g32*/ :/*]g34*/ base/*]g46*/("my" +/*]g71*/ c) { /*[g69*/Code = c/*[g111*/; } }
class P/*]g111*/
{
    static int F(/*]g105*/int n/*]g69*//*[g11*/) { /*[g8*/Console.WriteLine/*]g8*//*[g87*/(/*]g11*/"F" + n)/*]g87*/; return /*[g31*/n;/*]g31*/ }
    /*[g100*/static /*[g110*/int Thrower(int n/*]g100*//*[g19*/)/*]g110*/ { if /*[g49*/(n >/*]g49*//*]g19*/ 2/*[g83*/) throw new/*]g83*/ MyEx(n); /*[g9*/return n/*[g21*/; /*[g93*/}
    static bool Log/*]g21*/(/*]g9*/string/*]g93*/ s) { Console.WriteLine("filter " + /*[g51*/s); /*[g104*/return true; }
    static int M(int/*]g51*/ /*[g13*/k)
    {/*]g104*/
        int x = /*[g48*/0/*[g43*/, y/*]g43*/ /*[g97*/= 0;
        try
        {/*]g97*/
            x = /*[g101*/F/*]g101*/(1);/*]g13*/
            y = Thrower/*]g48*/(/*[g33*/k);
            /*[g116*//*[g60*/x = x/*]g60*/ + /*[g112*/y/*]g112*//*[g44*/;/*]g116*//*]g44*/
            try {/*]g33*/ /*[g117*/x += Thrower/*[g94*/(k /*[g15*/+ 1); /*[g64*/} finally { Console./*]g64*//*[g45*/WriteLine(/*]g45*/"inner finally " /*[g12*/+/*]g15*//*]g12*/ x/*]g117*/); x += 100; }
            y/*]g94*/ /*[g85*/= checked(x */*]g85*/ 1000000);
            /*[g54*//*[g37*//*[g4*/x = 10 //*]g54*/ (k - 2);
        /*[g55*/}
        catch /*[g14*/(/*]g14*/MyEx/*]g37*/ /*[g1*/e/*]g1*//*[g26*/) when (Log(/*]g4*/"x=" + /*[g28*/x) && e/*]g26*//*[g35*/.Code/*]g28*/ /*[g115*/> 2)/*]g115*/
        /*[g95*//*[g24*/{/*]g35*/
            Console.WriteLine/*]g55*/(/*]g95*//*[g70*//*[g41*/"caught " + e/*]g70*//*]g24*/.Message +/*]g41*/ " x=" + x /*[g63*/+ " y=" + /*[g59*/y)/*[g47*/;/*]g63*/
            x =/*]g59*//*]g47*/ -/*[g99*/1;
        }
        /*[g98*/catch (OverflowException)/*]g98*/
        /*[g38*/{
            Console.WriteLine/*]g99*//*[g25*/(/*[g17*/"overflow x=" + x /*[g5*/+ " y="/*]g25*/ + y/*[g16*/)/*]g17*/;
        }
        /*[g96*/catch (Exception /*[g92*//*[g75*/e/*]g96*/)/*]g5*/ when (e/*]g38*/ is DivideByZeroException)
        {
            x += 5/*]g92*/; Console./*[g58*/WriteLine/*]g58*//*]g16*/("div x="/*]g75*/ + /*[g62*//*[g52*/x);
        }
        finally
        {
            /*[g29*/Console/*]g29*//*[g108*/./*]g62*/WriteLine(/*[g30*/"finally x=" +/*]g108*/ x + " y="/*]g30*/ + y/*[g72*/);/*]g52*/
            y++/*[g65*/;/*]g65*/
        }
        return /*[g78*/x + y;
    /*[g42*/}/*]g72*//*]g42*/
    static void Main()
    /*[g10*/{
        for (/*[g102*/int /*[g84*/k/*]g84*/ = 0/*[g76*/; /*[g20*/k < /*[g22*/5; /*[g74*//*[g61*/k++/*]g78*//*]g22*/)
        {
            /*[g50*//*[g2*/int/*]g74*/ r /*[g91*/=/*]g2*/ 0/*]g91*/;
            try/*]g102*/ {/*]g10*/ /*[g81*/r = M/*[g88*/(/*]g81*//*]g61*/k/*]g20*/)/*]g76*/;/*]g50*/ r = r /*[g106*/* /*[g90*//*[g67*/2;/*]g106*/ } /*[g68*/catch/*]g67*/ (/*[g103*/Exception/*]g88*/ /*[g3*/e/*]g103*//*[g40*/) {/*]g40*/ Console/*]g3*/.WriteLine/*[g86*/("outer "/*]g86*/ + e.GetType(/*]g90*//*[g113*/)./*[g79*/Name +/*]g68*/ /*[g6*/" r=" +/*]g113*/ r); }
            Console.WriteLine/*]g6*/(/*[g80*/"r=" + /*[g89*/r/*]g89*/)/*[g0*/;/*]g80*/
        }
        int /*[g82*/z/*]g79*/ = 0/*]g82*/;
        /*[g7*/try { z = 1/*[g107*/;/*]g107*/ /*[g119*/z /*[g23*/=/*]g0*/ Thrower/*[g77*/(/*]g23*/3/*]g7*//*[g27*/) + z; z = 2; } catch /*[g57*/{ Console./*]g77*/WriteLine("z=" + z)/*]g119*/; /*[g39*/}
        int /*[g66*/w/*]g57*//*]g27*/ = 0/*]g66*/;
        try { w = 5; throw new MyEx(w); } catch (MyEx e/*]g39*/) { w += e/*[g114*/./*[g53*/Code; } /*[g56*/finally { w *= /*[g118*/2; }
        Console/*]g114*/./*]g118*/WriteLine(w/*[g73*/)/*[g109*/;
    /*[g18*/}
}/*]g109*//*]g73*//*]g56*//*]g53*//*]g18*/

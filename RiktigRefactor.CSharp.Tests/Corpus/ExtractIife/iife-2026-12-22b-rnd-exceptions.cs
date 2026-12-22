// ATTACK g0 -
// ATTACK g1 -
// ATTACK g2 -
// ATTACK g3 -
// ATTACK g4 -
// ATTACK g5 -
// ATTACK g6 -
// ATTACK g7 -
// ATTACK g8 -
// ATTACK g9 -
// ATTACK g10 -
// ATTACK g11 -
// ATTACK g12 -
// ATTACK g13 -
// ATTACK g14 -
// ATTACK g15 -
// ATTACK g16 -
// ATTACK g17 -
// ATTACK g18 -
// ATTACK g19 -
// ATTACK g20 -
// ATTACK g21 -
// ATTACK g22 -
// ATTACK g23 -
// ATTACK g24 -
// ATTACK g25 -
// ATTACK g26 -
// ATTACK g27 -
// ATTACK g28 -
// ATTACK g29 -
// ATTACK g30 -
// ATTACK g31 -
// ATTACK g32 -
// ATTACK g33 -
// ATTACK g34 -
// ATTACK g35 -
// ATTACK g36 -
// ATTACK g37 -
// ATTACK g38 -
// ATTACK g39 -
// ATTACK g40 -
// ATTACK g41 -
// ATTACK g42 -
// ATTACK g43 -
// ATTACK g44 -
// ATTACK g45 -
// ATTACK g46 -
// ATTACK g47 -
// ATTACK g48 -
// ATTACK g49 -
// ATTACK g50 -
// ATTACK g51 -
// ATTACK g52 -
// ATTACK g53 -
// ATTACK g54 -
// ATTACK g55 -
// ATTACK g56 -
// ATTACK g57 -
// ATTACK g58 -
// ATTACK g59 -
// ATTACK g60 -
// ATTACK g61 -
// ATTACK g62 -
// ATTACK g63 -
// ATTACK g64 -
// ATTACK g65 -
// ATTACK g66 -
// ATTACK g67 -
// ATTACK g68 -
// ATTACK g69 -
// ATTACK g70 -
// ATTACK g71 -
// ATTACK g72 -
// ATTACK g73 -
// ATTACK g74 -
// ATTACK g75 -
// ATTACK g76 -
// ATTACK g77 -
// ATTACK g78 -
// ATTACK g79 -
// ATTACK g80 -
// ATTACK g81 -
// ATTACK g82 -
// ATTACK g83 -
// ATTACK g84 -
// ATTACK g85 -
// ATTACK g86 -
// ATTACK g87 -
// ATTACK g88 -
// ATTACK g89 -
// ATTACK g90 -
// ATTACK g91 -
// ATTACK g92 -
// ATTACK g93 -
// ATTACK g94 -
// ATTACK g95 -
// ATTACK g96 -
// ATTACK g97 -
// ATTACK g98 -
// ATTACK g99 -
// ATTACK g100 -
// ATTACK g101 -
// ATTACK g102 -
// ATTACK g103 -
// ATTACK g104 -
// ATTACK g105 -
// ATTACK g106 -
// ATTACK g107 -
// ATTACK g108 -
// ATTACK g109 -
// ATTACK g110 -
// ATTACK g111 -
// ATTACK g112 -
// ATTACK g113 -
// ATTACK g114 -
// ATTACK g115 -
// ATTACK g116 -
// ATTACK g117 -
// ATTACK g118 -
// ATTACK g119 -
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

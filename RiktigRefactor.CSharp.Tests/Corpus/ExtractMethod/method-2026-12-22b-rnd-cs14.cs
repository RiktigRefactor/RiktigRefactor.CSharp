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
using /*[g117*//*[g98*/System;
/*[g29*/struct/*]g117*/ /*[g71*/S/*]g98*/ {/*]g71*/ /*[g11*/public int x; public /*[g31*/override string /*[g88*/ToString() =>/*]g31*/ "S" + x; }
/*[g109*/class C/*]g29*/
{
    public/*]g88*/ int/*]g11*/ v/*]g109*/;
    public C? next;
    public int P /*[g48*/{ /*[g19*/get /*[g96*/=> /*[g91*/field/*]g91*/ +/*]g96*/ /*[g7*/1/*[g68*/; set/*]g7*/ /*[g24*/{ field =/*]g24*/ value * /*[g77*/2/*]g19*//*[g104*/; Console/*]g48*/./*[g87*//*[g45*/WriteLine/*[g33*/(/*]g68*/"set " +/*]g33*/ field/*]g87*//*[g107*//*[g42*/)/*[g94*/;/*]g42*/ }/*]g107*/ }
    public/*]g104*/ /*[g101*/static/*]g94*/ /*[g114*/int Q/*]g114*/ /*[g85*/{ get { field/*]g77*/++/*]g101*//*]g45*//*[g41*/;/*]g41*/ return field; /*[g17*/} /*[g93*/}
    public /*[g92*//*[g37*/void operator/*]g17*/ +=(int/*]g92*/ n/*]g37*/) { v += n;/*]g85*/ /*[g81*//*[g47*//*[g43*/Console./*]g93*/WriteLine("op+= "/*]g47*/ /*[g115*/+/*]g43*/ /*[g21*/v/*]g81*/)/*]g21*/;/*]g115*/ }
    public void operator ++/*[g95*/() /*[g49*/{ /*[g119*/v/*[g50*/++/*[g16*/;/*]g49*/ }/*]g119*/
/*[g0*/}/*]g50*/
static/*]g95*//*]g16*/ class/*]g0*/ Ext
{
    extension/*[g36*/(ref S s)/*]g36*/
    {
        public void Inc() => s/*[g57*/.x/*[g82*/++;/*]g82*/
        public int /*[g62*/Bump /*[g35*//*[g9*/{ get/*]g35*/ { s.x /*[g4*/+= /*[g27*/10/*[g67*//*[g65*/;/*]g67*/ return/*]g27*/ s.x/*]g65*/;/*]g57*/ } }/*]g62*/
    }
    /*[g64*/extension(S s) /*[g2*/{/*]g64*//*]g9*/ public/*]g4*/ /*[g78*//*[g28*/int/*]g2*/ Twice =>/*]g28*/ s/*]g78*//*[g113*/./*]g113*/x * 2; /*[g80*/public /*[g58*/int Plus/*[g60*/(/*]g80*/int/*]g60*/ n) /*[g105*//*[g18*/=> s.x + n/*]g18*/; /*[g63*/}
    extension/*[g89*/(S/*]g63*/)/*]g89*/ { public/*]g58*/ static/*]g105*/ S Make(int n) => new S { x = n /*[g110*/}; }
    extension(C c)/*]g110*/ /*[g44*//*[g34*/{ public int V2/*]g34*/ /*[g106*/{ get /*[g99*/=> c/*]g106*/./*[g73*/v * 2/*]g99*/; set => /*[g59*/c.v/*]g59*/ = value; } }
/*[g13*/}
class/*]g44*/ P
{
    /*[g53*/static int/*]g13*/ F/*]g73*/(int n/*]g53*/) /*[g22*/{ Console./*[g10*/WriteLine("F"/*]g22*/ + n); return /*[g97*/n; }/*]g97*/
    static void Main/*[g84*/()
    {
        S/*]g10*/ s/*]g84*/ /*[g83*/= /*[g51*/S/*]g83*/.Make(/*]g51*/F(1));
        s.Inc();
        int /*[g20*/b/*]g20*/ = /*[g3*/s./*]g3*/Bump;
        /*[g39*/Console./*[g102*//*[g5*/WriteLine(/*]g102*/s./*]g5*/Twice /*[g74*/+ s./*]g74*/Plus/*[g15*/(b/*[g108*/) /*[g52*/+ " " +/*]g52*/ s/*]g39*//*[g14*/)/*]g108*//*[g103*/;
        C/*]g14*/? c/*]g15*/ =/*]g103*/ /*[g6*/new C();
        C? /*[g86*/nul/*]g86*/ = /*[g61*/null;
        c?.v = F(2);
        nul?./*]g6*/v = F(3/*[g90*/)/*[g1*/;/*]g61*/
        c/*[g100*/?/*]g90*/.next = new C/*[g118*//*[g70*/()/*]g70*/;/*]g1*/
        c/*[g8*/?.next?./*]g8*/v += F/*]g100*/(4/*]g118*/)/*[g69*/;
        /*[g66*/nul/*[g55*/?/*]g69*/.next?./*]g66*/P = F/*]g55*/(5);
        c /*[g56*/+= /*[g30*/F/*[g12*/(6/*]g30*/);/*]g12*/
        c++/*[g32*/;
        /*[g54*//*[g23*/c/*]g32*/.P/*]g56*//*]g54*/ /*[g111*/= F(/*]g23*//*[g79*/7/*]g79*/)/*]g111*/;
        c.V2 = c.P + /*[g46*/C./*]g46*/Q + /*[g76*/C.Q/*]g76*/;
        /*[g112*/Console.WriteLine(/*[g75*/c/*[g40*/.v + /*[g26*/" " /*[g72*/+/*]g72*/ c/*]g26*/./*[g25*/next/*]g112*//*[g116*/!/*]g75*/.v +/*]g25*/ " " + c/*]g116*/.P +/*]g40*/ " " + c.V2);
    /*[g38*/}
}/*]g38*/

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

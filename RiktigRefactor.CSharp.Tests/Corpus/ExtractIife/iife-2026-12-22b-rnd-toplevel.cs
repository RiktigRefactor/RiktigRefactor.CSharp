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
/*[g12*/using System;/*]g12*/
/*[g107*/using System.Linq;
int n/*]g107*/ /*[g90*//*[g78*//*[g71*/= args/*[g26*/./*]g26*/Length/*]g90*/ + 2/*]g71*//*[g15*/;
string s /*[g69*/=/*]g15*/ "v" + n;/*]g69*/
Console.WriteLine/*[g84*/(/*[g32*/s/*[g91*//*[g11*/)/*]g11*//*[g77*/;/*]g91*/
int/*]g78*//*]g77*/ Local(/*[g66*//*[g23*/int x/*[g89*//*[g88*/) /*[g76*/=>/*]g88*/ /*[g96*/x /*[g42*//*[g36*/* /*[g85*/2/*[g35*/;
static /*[g56*/int/*]g36*/ /*[g79*/SLocal/*]g85*//*]g35*//*[g72*/(/*[g58*/int/*]g56*/ x/*]g84*//*]g58*/) /*[g62*//*[g25*/=>/*]g89*//*]g32*/ x/*]g72*//*]g25*/ +/*]g62*/ 1/*]g76*//*[g110*//*[g43*/;/*]g96*//*]g42*/
/*[g87*/n =/*]g43*/ Local/*]g23*/(n/*]g110*//*]g66*//*[g60*/) /*[g65*/+ /*[g8*/SLocal/*]g65*//*]g8*/(n/*]g79*//*[g57*/)/*]g60*/;/*]g87*/
var arr /*[g7*/=/*]g57*//*]g7*/ /*[g118*/Enumerable/*[g63*/./*[g59*/Range/*]g59*//*[g99*/(0/*[g24*/, /*[g94*/n/*]g63*//*[g67*/)./*]g24*//*[g13*/Select(x/*]g94*//*]g13*/ /*[g61*/=> x /*[g75*//*[g70*/*/*]g99*/ /*[g33*/x/*[g18*/)/*]g70*//*]g61*//*[g10*/./*[g48*//*[g9*/ToArray/*[g95*/(/*]g118*//*[g55*/)/*[g17*/;/*]g10*/
/*[g113*//*[g46*/int/*]g55*//*]g48*/ total/*]g9*/ =/*]g67*/ /*[g98*//*[g22*/0;
/*[g30*/foreach/*]g75*/ (/*[g117*/var/*]g98*/ x/*]g18*/ /*[g104*/in/*]g46*/ arr/*]g95*//*]g30*//*[g86*/) /*[g114*/total/*]g33*/ /*[g3*/+=/*]g113*/ x;/*]g86*/
Console/*]g17*//*]g3*/./*]g114*//*[g64*/WriteLine(/*]g104*//*[g37*/total /*[g73*//*[g38*/+ " " + T/*]g38*//*]g22*//*[g27*/./*]g73*//*[g45*/Twice/*[g14*/(total/*]g37*//*]g14*/)/*]g27*/)/*]g117*//*[g68*/;
var/*]g64*/ /*[g47*/t = new/*]g47*/ /*[g2*/T { /*[g41*/V/*]g41*/ = n/*]g45*//*]g2*/ /*[g105*/};
/*[g51*//*[g39*/t./*[g81*/V +=/*]g105*//*]g51*/ /*[g106*/total;/*]g39*/
/*[g100*/Console/*[g40*/./*]g106*//*]g100*/WriteLine/*]g68*/(t.V/*[g83*//*[g52*/);/*]g81*//*]g52*/
if/*]g83*/ /*[g93*//*[g34*/(t/*[g20*/.V/*]g20*/ > 3/*]g34*/)/*]g40*/ /*[g16*/{/*]g16*/ int/*]g93*/ /*[g103*/inner = /*[g53*/t/*]g53*//*[g102*//*[g4*/./*]g102*/V/*[g49*/; /*[g54*/Console./*]g54*//*]g4*//*[g5*/WriteLine(/*]g49*//*[g112*/inner/*]g112*/ + /*[g116*/n/*]g5*/)/*[g119*//*[g28*//*[g21*/; }/*]g28*/
static/*]g103*/ /*[g109*/class TExt/*]g21*/ { /*[g101*//*[g19*/public /*[g31*//*[g6*//*[g1*/static int/*]g109*//*]g101*/ Sq/*[g82*/(/*]g116*/this/*]g82*/ /*[g0*/int /*[g111*//*[g92*/x) => x /*[g50*/* x/*]g92*/;/*]g19*/ }/*]g119*/
class T/*]g50*//*]g6*/ { public int V;/*]g1*/ public static int/*]g31*/ /*[g108*//*[g44*/Twice(int x/*]g111*//*[g74*/)/*]g108*/ =>/*]g0*/ /*[g97*/x * /*[g115*/2/*[g80*/;/*]g74*/ /*[g29*/}/*]g115*//*]g97*//*]g80*//*]g44*//*]g29*/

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

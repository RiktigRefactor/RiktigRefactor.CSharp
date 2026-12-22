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
using /*[g0*/System/*]g0*/;
using System.Linq;
int n = /*[g3*//*[g2*//*[g1*/args/*]g3*/.Length/*]g2*/ + 2/*]g1*/;
string s = /*[g4*/"v" + /*[g5*/n/*]g5*//*]g4*/;
/*[g8*//*[g7*//*[g6*/Console/*]g8*/.WriteLine/*]g7*/(/*[g9*/s/*]g9*/)/*]g6*/;
int Local(int x) => /*[g11*//*[g10*/x/*]g11*/ * 2/*]g10*/;
static int SLocal(int x) => /*[g13*//*[g12*/x/*]g13*/ + 1/*]g12*/;
/*[g15*//*[g14*/n/*]g15*/ = /*[g18*//*[g17*//*[g16*/Local/*]g18*/(/*[g19*/n/*]g19*/)/*]g17*/ + /*[g21*//*[g20*/SLocal/*]g21*/(/*[g22*/n/*]g22*/)/*]g20*//*]g16*//*]g14*/;
var arr = /*[g29*//*[g28*//*[g27*//*[g26*//*[g25*//*[g24*//*[g23*/Enumerable/*]g29*/.Range/*]g28*/(0, /*[g30*/n/*]g30*/)/*]g27*/.Select/*]g26*/(/*[g31*/x => /*[g33*//*[g32*/x/*]g33*/ * /*[g34*/x/*]g34*//*]g32*//*]g31*/)/*]g25*/.ToArray/*]g24*/()/*]g23*/;
int total = 0;
foreach (/*[g35*/var/*]g35*/ x in /*[g36*/arr/*]g36*/) /*[g39*//*[g38*//*[g37*/total/*]g39*/ += /*[g40*/x/*]g40*//*]g38*/;/*]g37*/
/*[g43*//*[g42*//*[g41*/Console/*]g43*/.WriteLine/*]g42*/(/*[g46*//*[g45*//*[g44*/total/*]g46*/ + " "/*]g45*/ + /*[g49*//*[g48*//*[g47*/T/*]g49*/.Twice/*]g48*/(/*[g50*/total/*]g50*/)/*]g47*//*]g44*/)/*]g41*/;
var t = /*[g51*/new T /*[g52*/{ /*[g54*//*[g53*/V/*]g54*/ = /*[g55*/n/*]g55*//*]g53*/ }/*]g52*//*]g51*/;
/*[g58*//*[g57*//*[g56*/t/*]g58*/.V/*]g57*/ += /*[g59*/total/*]g59*//*]g56*/;
/*[g62*//*[g61*//*[g60*/Console/*]g62*/.WriteLine/*]g61*/(/*[g64*//*[g63*/t/*]g64*/.V/*]g63*/)/*]g60*/;
if (/*[g67*//*[g66*//*[g65*/t/*]g67*/.V/*]g66*/ > 3/*]g65*/) { /*[g69*//*[g68*/int inner = /*[g72*//*[g71*/t/*]g72*/.V/*]g71*/;/*]g68*/ /*[g75*//*[g74*//*[g73*//*[g70*/Console/*]g75*/.WriteLine/*]g74*/(/*[g77*//*[g76*/inner/*]g77*/ + /*[g78*/n/*]g78*//*]g76*/)/*]g73*/;/*]g70*//*]g69*/ }
static class TExt { public static int Sq(this int x) => /*[g80*//*[g79*/x/*]g80*/ * /*[g81*/x/*]g81*//*]g79*/; }
class T { public int V; public static int Twice(int x) => /*[g83*//*[g82*/x/*]g83*/ * 2/*]g82*/; }

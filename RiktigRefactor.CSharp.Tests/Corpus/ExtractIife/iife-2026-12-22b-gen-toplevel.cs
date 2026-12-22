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

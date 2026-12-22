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
// ATTACK g120 -
// ATTACK g121 -
// ATTACK g122 -
// ATTACK g123 -
// ATTACK g124 -
// ATTACK g125 -
// ATTACK g126 -
// ATTACK g127 -
// ATTACK g128 -
// ATTACK g129 -
// ATTACK g130 -
// ATTACK g131 -
// ATTACK g132 -
// ATTACK g133 -
// ATTACK g134 -
// ATTACK g135 -
// ATTACK g136 -
// ATTACK g137 -
// ATTACK g138 -
// ATTACK g139 -
// ATTACK g140 -
// ATTACK g141 -
// ATTACK g142 -
// ATTACK g143 -
// ATTACK g144 -
// ATTACK g145 -
// ATTACK g146 -
// ATTACK g147 -
// ATTACK g148 -
// ATTACK g149 -
// ATTACK g150 -
// ATTACK g151 -
// ATTACK g152 -
// ATTACK g153 -
// ATTACK g154 -
// ATTACK g155 -
// ATTACK g156 -
// ATTACK g157 -
// ATTACK g158 -
// ATTACK g159 -
// ATTACK g160 -
// ATTACK g161 -
// ATTACK g162 -
// ATTACK g163 -
// ATTACK g164 -
// ATTACK g165 -
// ATTACK g166 -
// ATTACK g167 -
// ATTACK g168 -
// ATTACK g169 -
// ATTACK g170 -
// ATTACK g171 -
// ATTACK g172 -
// ATTACK g173 -
// ATTACK g174 -
// ATTACK g175 -
// ATTACK g176 -
// ATTACK g177 -
// ATTACK g178 -
// ATTACK g179 -
// ATTACK g180 -
// ATTACK g181 -
// ATTACK g182 -
// ATTACK g183 -
// ATTACK g184 -
// ATTACK g185 -
// ATTACK g186 -
// ATTACK g187 -
// ATTACK g188 -
// ATTACK g189 -
// ATTACK g190 -
// ATTACK g191 -
// ATTACK g192 -
// ATTACK g193 -
// ATTACK g194 -
// ATTACK g195 -
using /*[g0*/System/*]g0*/;
using System.Collections.Generic;
record R(int A, string B) { public int Calls; public int Side { get { /*[g6*//*[g5*//*[g4*//*[g2*//*[g1*/Console/*]g6*/.WriteLine/*]g5*/("Side")/*]g4*/;/*]g1*/ /*[g3*/return /*[g7*/A/*]g7*/;/*]g3*//*]g2*/ } } }
class P
{
    static int F(int n) { /*[g13*//*[g12*//*[g11*//*[g9*//*[g8*/Console/*]g13*/.WriteLine/*]g12*/(/*[g14*/"F" + /*[g15*/n/*]g15*//*]g14*/)/*]g11*/;/*]g8*/ /*[g10*/return /*[g16*/n/*]g16*/;/*]g10*//*]g9*/ }
    static string Classify(object? o) => /*[g18*//*[g17*/o/*]g18*/ switch
    {
        null => "null",
        int i when /*[g20*//*[g19*/i/*]g20*/ > /*[g22*//*[g21*/F/*]g22*/(10)/*]g21*//*]g19*/ => /*[g23*/"big" + /*[g24*/i/*]g24*//*]g23*/,
        int and (< 0 or > 5) => "odd",
        /*[g25*/R/*]g25*/ { /*[g26*/A/*]g26*/: > 1, /*[g27*/B/*]g27*/: { /*[g28*/Length/*]g28*/: var l } } r => /*[g30*//*[g29*/"R" + /*[g31*/l/*]g31*//*]g30*/ + /*[g33*//*[g32*/r/*]g33*/.Side/*]g32*//*]g29*/,
        (int a, string b) => /*[g35*//*[g34*/"tuple" + /*[g36*/a/*]g36*//*]g35*/ + /*[g37*/b/*]g37*//*]g34*/,
        int[] and [1, .. var rest, 3] => /*[g38*/"list" + /*[g40*//*[g39*/rest/*]g40*/.Length/*]g39*//*]g38*/,
        string { /*[g41*/Length/*]g41*/: 0 } => "empty",
        string s => /*[g42*/s/*]g42*/,
        _ => "other"
    }/*]g17*/;
    static void Main()
    {
        /*[g45*//*[g44*//*[g43*/object?[] xs = /*[g82*/{ null, 20, /*[g83*/-1/*]g83*/, 3, /*[g84*/new R(2, "bb")/*]g84*/, /*[g85*/(1, "t")/*]g85*/, /*[g86*/new[] /*[g87*/{ 1, 2, 2, 3 }/*]g87*//*]g86*/, "", "str", 2.5 }/*]g82*/;/*]g43*/
        /*[g48*//*[g47*//*[g46*/foreach (/*[g88*/var/*]g88*/ x in /*[g89*/xs/*]g89*/) /*[g93*//*[g92*//*[g91*//*[g90*/Console/*]g93*/.WriteLine/*]g92*/(/*[g95*//*[g94*/Classify/*]g95*/(/*[g96*/x/*]g96*/)/*]g94*/)/*]g91*/;/*]g90*//*]g46*//*]g44*/
        /*[g51*//*[g50*//*[g49*/var r = /*[g97*/new R(/*[g99*//*[g98*/F/*]g99*/(1)/*]g98*/, "x")/*]g97*/;/*]g49*//*]g47*//*]g45*/
        /*[g54*//*[g53*//*[g52*/if (/*[g102*//*[g101*//*[g100*/r/*]g102*/ is { /*[g103*/A/*]g103*/: 1 } q/*]g101*/ && /*[g106*//*[g105*//*[g104*/q/*]g106*/.B/*]g105*/ is ['x']/*]g104*//*]g100*/) /*[g110*//*[g109*//*[g108*//*[g107*/Console/*]g110*/.WriteLine/*]g109*/(/*[g111*/"ok " + /*[g113*//*[g112*/q/*]g113*/.Side/*]g112*//*]g111*/)/*]g108*/;/*]g107*//*]g52*//*]g50*//*]g48*/
        /*[g116*//*[g115*//*[g114*//*[g57*//*[g56*//*[g55*/var/*]g116*/ (a, b)/*]g115*/ = /*[g117*/r/*]g117*//*]g114*/;/*]g55*//*]g53*//*]g51*/
        /*[g60*//*[g59*//*[g58*/var r2 = /*[g119*//*[g118*/r/*]g119*/ with /*[g120*/{ /*[g122*//*[g121*/A/*]g122*/ = /*[g124*//*[g123*/F/*]g124*/(/*[g126*//*[g125*/a/*]g126*/ + 1/*]g125*/)/*]g123*//*]g121*/ }/*]g120*//*]g118*/;/*]g58*//*]g56*//*]g54*/
        /*[g129*//*[g128*//*[g127*//*[g63*//*[g62*//*[g61*/Console/*]g129*/.WriteLine/*]g128*/(/*[g134*//*[g133*//*[g132*//*[g131*//*[g130*/r2/*]g134*/ + " "/*]g133*/ + /*[g135*/(/*[g137*//*[g136*/r/*]g137*/ == /*[g138*/r2/*]g138*//*]g136*/)/*]g135*//*]g132*/ + " "/*]g131*/ + /*[g139*/b/*]g139*//*]g130*/)/*]g127*/;/*]g61*//*]g59*//*]g57*/
        /*[g66*//*[g65*//*[g64*/int n = /*[g141*//*[g140*/F/*]g141*/(7)/*]g140*/;/*]g64*//*]g62*//*]g60*/
        /*[g69*//*[g68*//*[g67*/string t = /*[g143*//*[g142*/n/*]g143*/ switch { < 3 => "low", >= 3 and < 9 => "mid", _ => "hi" }/*]g142*/;/*]g67*//*]g65*//*]g63*/
        /*[g146*//*[g145*//*[g144*//*[g72*//*[g71*//*[g70*/Console/*]g146*/.WriteLine/*]g145*/(/*[g147*/t/*]g147*/)/*]g144*/;/*]g70*//*]g68*//*]g66*/
        /*[g75*//*[g74*//*[g73*/List<int> list = /*[g148*/[1, 2, 3]/*]g148*/;/*]g73*//*]g71*//*]g69*/
        /*[g78*//*[g77*//*[g76*/if (/*[g151*//*[g150*//*[g149*/list/*]g151*/ is [var first, .., var last]/*]g150*/ && /*[g153*//*[g152*/first/*]g153*/ < /*[g154*/last/*]g154*//*]g152*//*]g149*/) /*[g158*//*[g157*//*[g156*//*[g155*/Console/*]g158*/.WriteLine/*]g157*/(/*[g160*//*[g159*/first/*]g160*/ + /*[g161*/last/*]g161*//*]g159*/)/*]g156*/;/*]g155*//*]g76*//*]g74*//*]g72*/
        /*[g164*//*[g163*//*[g162*//*[g80*//*[g79*/Console/*]g164*/.WriteLine/*]g163*/(/*[g167*//*[g166*//*[g165*/(/*[g168*/n/*]g168*/, /*[g169*/t/*]g169*/)/*]g167*/ is (7, "mid")/*]g166*/ ? "yes" : "no"/*]g165*/)/*]g162*/;/*]g79*//*]g77*//*]g75*/
        /*[g81*/switch /*[g170*/(/*[g171*/n/*]g171*/, /*[g173*//*[g172*/t/*]g173*/.Length/*]g172*/)/*]g170*/
        {
            case (7, var len) when /*[g178*//*[g177*/len/*]g178*/ == /*[g180*//*[g179*/F/*]g180*/(3)/*]g179*//*]g177*/: /*[g183*//*[g182*//*[g181*//*[g175*//*[g174*/Console/*]g183*/.WriteLine/*]g182*/("case1")/*]g181*/;/*]g174*/ /*[g176*/break;/*]g176*//*]g175*/
            case (_, 3): /*[g189*//*[g188*//*[g187*//*[g185*//*[g184*/Console/*]g189*/.WriteLine/*]g188*/("case2")/*]g187*/;/*]g184*/ /*[g186*/break;/*]g186*//*]g185*/
            default: /*[g195*//*[g194*//*[g193*//*[g191*//*[g190*/Console/*]g195*/.WriteLine/*]g194*/("dflt")/*]g193*/;/*]g190*/ /*[g192*/break;/*]g192*//*]g191*/
        }/*]g81*//*]g80*//*]g78*/
    }
}

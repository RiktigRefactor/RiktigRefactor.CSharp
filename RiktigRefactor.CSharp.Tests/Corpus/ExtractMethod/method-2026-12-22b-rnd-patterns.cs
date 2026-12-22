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
/*[g82*//*[g4*/using System/*[g54*//*[g3*/./*]g3*/Collections/*]g54*/./*[g99*/Generic;/*]g82*/
record R/*]g99*/(/*]g4*/int A, string B) /*[g55*//*[g11*/{ public int Calls; public/*]g11*/ /*[g27*/int Side { get { Console/*]g27*/.WriteLine(/*[g107*/"Side")/*]g55*/; return A; } } }
/*[g97*/class P
{
    static /*[g13*/int F/*]g97*//*]g13*/(/*[g61*/int /*[g115*/n) { Console.WriteLine/*]g115*/(/*]g107*//*]g61*/"F" + n); return n/*[g68*/; }
    /*[g75*/static string/*]g75*/ Classify(/*]g68*//*[g78*/object? o) => o /*[g117*/switch/*]g117*/
    {
        null => "null",
        int /*[g26*/i when i >/*]g78*/ F(/*[g32*/10)/*]g32*/ => /*[g88*/"big" + i,/*]g88*/
        int /*[g101*/and (/*]g26*/< 0 or >/*]g101*/ 5/*[g72*//*[g28*/) =>/*]g72*/ "odd",
        R {/*]g28*/ A: > 1, B/*[g118*/: { Length: /*[g53*/var l } } /*[g36*/r /*[g60*/=> "R" + l +/*]g60*/ r./*[g40*/Side,
        /*[g14*/(int a, string/*]g118*/ b/*]g14*/)/*]g40*/ => /*[g5*/"tuple"/*]g53*//*]g36*/ + a + b,/*]g5*/
        int[/*[g110*/] and [1,/*]g110*/ /*[g90*//*[g41*/.. /*[g111*/var/*]g41*/ /*[g67*/rest,/*]g67*/ 3] => /*[g33*/"list" + rest/*[g64*/.Length,/*]g64*/
        string { /*[g105*//*[g86*/Length/*]g111*/:/*]g105*/ /*[g7*/0 } /*[g16*/=> /*[g112*/"empty",/*]g7*/
        /*[g119*/string/*]g16*/ s/*]g90*/ /*[g91*/=> s,
        _ => "other"/*]g112*//*]g91*//*]g33*/
    };
    static void Main()/*]g86*/
    {
        object?[]/*]g119*/ xs /*[g30*/=/*]g30*/ { null, 20, -1/*[g80*/, 3, new/*]g80*/ R(/*[g43*/2, "bb"), (1, "t"/*[g19*/)/*[g81*/,/*]g19*/ new/*[g83*/[] { 1, /*[g89*/2/*]g89*//*]g43*/, /*[g114*/2/*]g81*/,/*]g114*/ 3 }, "", "str",/*]g83*/ /*[g46*/2.5 };
        foreach/*]g46*/ (/*[g93*/var x in xs/*]g93*/) Console.WriteLine(Classify(/*[g37*/x)/*]g37*/);
        var r /*[g79*/= /*[g66*//*[g56*/new/*]g56*/ R(F/*]g66*//*[g77*//*[g51*/(/*]g51*/1),/*]g77*/ "x"/*[g22*//*[g21*/);
        if (/*[g95*/r/*]g21*/ is /*[g69*//*[g57*/{ A/*]g79*//*[g23*/:/*]g57*/ 1/*]g23*/ /*[g52*//*[g47*/} q /*[g15*/&& q./*]g69*//*]g15*/B/*]g52*/ is/*]g95*/ [/*[g108*/'x']) Console/*]g108*/.WriteLine/*]g22*/(/*]g47*/"ok " + q.Side);
        /*[g18*/var/*]g18*/ (a/*[g85*/, b) =/*]g85*/ r;
        var r2 = r /*[g17*/with { A = /*[g116*/F(/*]g17*/a /*[g50*/+/*]g116*/ 1/*[g71*/) };
        Console/*]g50*/.WriteLine(r2 /*[g20*/+ " " /*[g103*//*[g84*/+/*]g103*/ (r == r2/*[g104*/) +/*]g20*/ " " + b);
        int /*[g34*/n/*]g71*/ /*[g102*/= /*[g12*/F/*]g84*//*]g34*//*[g113*/(/*]g102*/7);
        string t = n switch { </*]g104*/ 3 => "low"/*]g113*/, >= /*[g87*//*[g45*/3/*]g12*/ /*[g63*/and/*]g45*/ < 9 => "mid"/*[g38*//*[g6*/,/*]g63*//*]g6*/ _ => "hi" }/*]g38*/;
        Console/*[g44*/./*]g87*/WriteLine(/*[g59*/t)/*]g59*/;
        List</*[g65*/int> list = /*[g25*/[/*[g0*/1/*]g0*/, /*[g29*/2/*[g73*/,/*]g25*/ 3]/*]g29*/;/*]g73*//*]g44*/
        if (list is [var/*]g65*/ first, ../*[g100*//*[g2*/, /*[g62*/var/*]g2*/ last] &&/*]g100*/ /*[g24*/first/*]g62*/ < last) Console/*]g24*/.WriteLine/*[g98*/(/*[g70*/first + last);
        Console.WriteLine((/*[g35*/n, t) is /*[g74*/(7/*]g98*/, "mid"/*]g35*/) /*[g58*/? "yes" : "no"/*[g49*/)/*]g70*/;/*]g58*//*]g49*/
        /*[g39*/switch (n/*[g42*/, t.Length)
        {
            /*[g8*/case /*[g96*/(/*]g74*/7/*]g42*/, var/*]g39*/ /*[g48*/len) when len == F(3)/*]g96*/: /*[g31*//*[g10*/Console/*[g94*//*[g9*/./*]g8*/WriteLine/*]g10*/("case1")/*]g9*/; break;
            case (/*]g31*/_, 3/*]g48*/)/*]g94*/: Console.WriteLine("case2"/*[g92*/)/*[g76*/; /*[g109*/break/*]g76*/;
            default:/*]g92*/ Console.WriteLine(/*[g1*/"dflt")/*]g1*/; break;
        }
    }
/*[g106*/}/*]g109*//*]g106*/

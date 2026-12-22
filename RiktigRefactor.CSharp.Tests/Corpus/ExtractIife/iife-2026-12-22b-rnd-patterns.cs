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

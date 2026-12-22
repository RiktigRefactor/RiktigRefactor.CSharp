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
/*[g84*/using System/*]g84*//*[g95*/;
/*[g81*/using System./*]g95*//*]g81*//*[g78*/Collections./*[g38*/Generic;
class P
{
    static/*]g38*/ int /*[g10*/F(int /*[g58*/n/*]g58*/) {/*]g78*/ /*[g52*/Console/*]g52*/./*]g10*/WriteLine/*[g69*/("F" + n); /*[g22*/return/*]g69*/ n; /*[g4*/}
    static IEnumerable/*]g4*//*[g7*/<int> /*[g32*/It(int n)/*]g32*/
    /*[g67*/{/*]g67*/
        int acc =/*]g22*/ /*[g74*/0;
        for (int i = /*[g11*/0/*]g7*//*[g28*//*[g3*/; i < n/*]g28*//*[g109*/;/*]g11*/ i++)
        {
            acc/*]g3*/ += F(/*]g74*//*[g46*/i/*[g2*/)/*[g118*/;
            if/*]g109*/ (/*[g5*/acc/*]g46*/ %/*]g118*/ 2/*]g5*/ == 0) { yield return /*[g12*/acc;/*]g2*/ continue; /*[g85*/}/*]g12*/
            acc++;
            /*[g8*/yield return /*[g57*/-/*[g18*/acc/*]g57*//*[g15*/;
        }/*]g18*//*]g8*/
        int last/*]g15*/ = acc * 2;
        Console./*]g85*/WriteLine("it done " + /*[g108*//*[g83*/last);
    }
    /*[g26*/static/*]g108*/ void Main/*[g44*/()
    /*[g86*/{
        int/*]g86*/ i/*]g83*/ = 0, sum = 0;
        top:
        sum/*]g26*/ /*[g113*/+= /*[g71*/i;/*]g113*//*]g71*/
        /*[g47*/i/*]g47*/++;
        if/*]g44*/ (/*[g104*/i < 3) goto top;
        Console.WriteLine(sum);
        for/*]g104*/ /*[g114*/(/*[g54*/int /*[g65*/j =/*]g114*/ /*[g98*/F(0)/*]g98*//*[g73*//*[g33*//*[g0*/,/*]g33*/ k/*]g0*/ = /*[g93*/10;/*]g73*/ j </*]g54*/ k/*]g65*/; j += 3, k--)
        {
            if (/*[g25*/j == 3/*]g93*/) /*[g117*/continue;/*]g25*/
            sum += j * k;
            if (sum/*]g117*/ > 100) break;
        }
        int w = 5;
        while (w-- > /*[g112*/0) { sum /*[g37*/^= w;/*]g37*/ if (w == 2) { w--; continue/*[g31*/; }/*]g112*/ /*[g105*//*[g62*/}
        /*[g19*/do /*[g89*/{ /*[g21*/sum/*]g31*//*[g90*/++/*]g105*//*]g21*/;/*]g19*/ w/*]g62*/++/*]g89*/; } /*[g23*/while /*[g110*/(w < 2/*]g23*/);/*]g110*/
        switch /*[g94*/(sum %/*]g94*//*]g90*/ 4)
        {
            /*[g30*/case /*[g77*/0:/*]g77*/ /*[g111*/sum += 1; goto case/*]g30*/ 2;
            case /*[g41*/1/*]g111*/: { int /*[g55*/t = sum/*]g55*//*[g66*/;/*]g41*/ sum = t * 2/*]g66*/; /*[g56*/break/*]g56*/; }
            case 2: sum /*[g107*//*[g36*/+= 2; /*[g75*/goto /*[g53*/default/*]g75*//*]g36*/;
            default: sum += /*[g45*/F/*]g107*//*]g45*/(/*[g1*/3); break;
        /*[g16*/}/*]g1*/
        foreach (var/*]g53*/ v in It(4)) { /*[g103*/sum += v; if (/*]g103*/v < -100) break;/*]g16*/ }
        /*[g40*/int/*]g40*/ u;
        /*[g20*/if/*]g20*/ /*[g27*/(/*]g27*/sum /*[g72*/> 0) u = 1; else u = 2;
        bool flag/*]g72*/ /*[g51*/= sum > 3 /*[g100*/&& F/*]g100*/(4) > 2 || F(5/*[g76*/) == 5;
        int /*[g50*/cond/*]g50*/ =/*]g51*/ flag ? /*[g101*/F(6/*]g76*//*[g9*/) /*[g88*/: F/*]g9*/(7/*[g13*/)/*]g88*//*]g13*/;
        /*[g102*//*[g29*/int? maybe =/*]g29*/ flag/*]g102*/ ? /*[g70*//*[g61*//*[g6*/null /*[g35*/:/*]g61*/ u/*]g35*//*]g6*/;
        sum/*]g101*//*]g70*/ /*[g42*/+= maybe ?? cond;
        maybe/*]g42*/ ??= F/*[g99*/(8);
        Console./*]g99*//*[g82*//*[g60*/WriteLine/*[g64*//*[g34*/(sum + " " + u/*]g34*/ + /*[g97*/" "/*]g64*/ + /*[g115*/maybe /*[g92*/+ " " +/*]g92*/ i);
        /*[g119*/{
            /*[g106*/int /*[g79*/inner/*]g119*//*]g82*/ = /*[g24*/sum/*]g97*/; /*[g96*/{/*]g60*/ int deeper =/*]g24*/ inner /*[g49*/+/*]g115*//*]g49*/ 1; /*[g80*/sum = deeper/*]g79*/; /*[g43*/}/*]g80*/ 
        }/*]g106*/
        lock (/*]g43*//*[g116*/typeof(P)/*]g96*//*[g59*/) { sum++/*[g68*/; }
        /*[g91*/checked /*[g48*/{ sum/*]g116*/ +=/*]g91*//*]g48*/ 1/*]g68*/; unchecked { sum /*[g17*/*= 3/*[g87*//*[g39*/;/*]g39*/ }/*]g17*/ /*[g14*/}
        Console/*[g63*/.WriteLine/*]g87*//*]g59*/(sum);
    }
}/*]g63*//*]g14*/

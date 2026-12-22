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

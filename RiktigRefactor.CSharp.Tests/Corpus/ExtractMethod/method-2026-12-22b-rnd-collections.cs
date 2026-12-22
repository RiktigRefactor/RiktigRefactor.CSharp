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
using System/*[g38*/./*[g27*/Collections.Generic;
using/*]g27*/ System.Linq;
/*[g47*/using System.Runtime/*]g47*/./*]g38*/CompilerServices;
[InlineArray(4)/*[g117*/]
struct Buf { int /*[g112*/e0;/*]g112*/ }
class Bag :/*]g117*/ System.Collections.IEnumerable
{
    public /*[g35*/List<int/*[g116*//*[g11*/> items/*]g35*/ =/*]g116*/ new(/*[g17*/);
    public/*]g17*/ void Add(int x) { Console./*[g107*/WriteLine(/*]g107*/"Add " + x)/*]g11*/; items.Add/*[g63*/(x)/*]g63*/; }
    public void Add(int x, int y/*[g59*/) { Console.WriteLine("Add2 " + x /*[g89*/+ y);/*]g59*/ items.Add(x * y); }
    public/*]g89*/ int this[int i] { get => items[/*[g97*//*[g84*//*[g34*/i/*[g96*/]/*]g34*/;/*]g97*/ set/*]g96*/ { Console.WriteLine(/*]g84*/"set[" + i + "]"); /*[g104*/items[/*[g23*/i] = value;/*]g23*/ /*[g114*/} /*[g54*/}
    /*[g62*/public/*]g62*/ /*[g1*/System./*[g102*/Collections.IEnumerator/*]g1*/ GetEnumerator()/*]g114*/ => items.GetEnumerator()/*]g104*/;
}/*]g102*/
/*[g95*//*[g55*/class P
{/*]g54*/
    /*[g58*/static/*]g58*/ int F(int /*[g33*/n) /*[g111*/{ Console./*]g95*//*]g33*/WriteLine("F"/*]g111*/ + n); return/*]g55*/ n; /*[g2*/}
    static int Sum(/*[g98*/params int[]/*]g2*/ xs) => xs.Sum();/*]g98*/
    static int SumS(params ReadOnlySpan<int> xs) { int t /*[g0*/= /*[g83*//*[g10*/0; foreach (/*]g10*/var /*[g69*/x in xs/*]g69*/) /*[g22*/t += x; return/*]g83*/ /*[g37*/t; }
    static/*]g37*//*]g22*/ IEnumerable</*[g110*/int/*]g0*/> Gen/*[g64*/(/*]g64*//*[g71*/int n) { Console.WriteLine("Gen" + n/*[g75*/)/*[g118*/; for/*]g118*/ (/*]g110*/int i/*]g75*/ = 0; i/*]g71*/ < n; /*[g43*/i/*[g41*/++)/*]g43*/ yield /*[g51*/return/*]g41*/ i; }
    static void /*[g44*/Main()
    {
        int[] /*[g3*/a = [F(1/*]g51*/), /*[g78*/F(/*]g78*/2), .. Gen/*]g44*/(2)/*[g29*/, F(/*]g3*/3/*[g87*/)]/*]g29*/;
        /*[g82*/List/*]g87*/<int> l = [../*]g82*/ a, a.Length/*[g36*/];
        IEnumerable</*[g68*/int/*[g15*/>/*]g36*/ e /*[g16*/= [/*]g15*/.. l.Where/*]g68*/(x => x > /*[g106*/1/*]g106*/)];
        Console/*[g99*/./*]g99*//*[g119*/WriteLine(/*]g119*//*]g16*/string./*[g115*/Join(",", a/*]g115*/) + "|" + string./*[g108*/Join/*]g108*//*[g85*/(",", l/*]g85*/) + "|" + string.Join(",", e));
        /*[g49*/var bag = new Bag {/*]g49*/ /*[g12*/F(4)/*[g90*/, /*[g67*/{/*]g12*/ F(/*[g91*/5/*]g91*/)/*]g90*//*[g45*/, F(6/*]g45*/) }, a[^1] };
        /*[g9*/bag/*[g86*/[F/*]g67*//*]g9*/(0/*]g86*/)] = bag[1] + /*[g42*/a[1..3]/*[g52*/./*[g48*/Length/*[g81*/;
        Console.WriteLine/*]g81*/(Sum(/*[g7*/F/*]g48*//*]g7*/(7),/*]g42*/ F/*[g26*/(8)/*]g26*/) + /*[g53*/Sum/*]g52*/() + Sum/*[g80*/(a) + SumS(F/*]g53*/(9), /*[g93*/a[0]));
        var d = new/*]g80*/ Dictionary<string, int> { /*[g70*/[/*]g93*/"a"] /*[g79*/= F/*]g70*/(10)/*]g79*/, ["b"] = /*[g13*/l[^2/*[g50*//*[g25*/] /*[g20*/}/*]g50*/;
        d["a"] += d/*[g101*/./*]g13*/TryGetValue("b", out /*[g77*/var/*]g20*/ bv) ?/*]g77*/ bv : /*[g30*/0/*[g4*/;/*]g101*//*]g25*//*]g4*/
        Buf /*[g65*/buf = default/*]g30*/;
        buf[1] /*[g66*/=/*]g66*/ /*[g109*//*[g57*/F(/*]g65*/11);
        buf/*]g57*/[^1] = buf[1/*[g100*/]/*]g109*/ + 1;
        int total = 0/*[g28*/;
        foreach /*[g56*//*[g46*/(/*]g28*/var x/*]g100*//*]g56*/ in/*]g46*/ buf) total += /*[g31*/x;
        var/*]g31*/ arr2 = /*[g6*/new int/*]g6*/[2][] /*[g60*/{ new[]/*]g60*/ /*[g74*/{ 1 }, new int[F/*[g19*/(/*]g74*//*]g19*/2)] };
        var md = /*[g18*/new int[2,/*]g18*/ 2] { { 1, 2 }, /*[g39*/{ /*[g40*/F(3),/*]g39*/ /*[g76*/4 } }/*[g92*/;
        Console/*]g40*/.WriteLine(total + /*[g14*/" " + d/*]g92*//*]g76*/["a"] + " " + arr2[1/*[g21*/]/*]g14*/./*]g21*/Length + md[1, 0] + /*[g105*/" " + string.Join(",", bag.items/*]g105*/));
        /*[g73*/(int x,/*]g73*/ int y)/*[g61*/[] tups = [(F(/*[g5*/1), 2),/*]g5*/ (3, /*[g72*/F(/*]g72*/4))];/*]g61*/
        var lookup = tups.ToDictionary(t => t/*[g103*/.x, t =>/*]g103*/ t/*[g113*/.y)/*]g113*//*[g88*/;
        Console/*]g88*/.WriteLine(lookup[1] + lookup[3] + tups[^1]./*[g32*/y + a.AsSpan()[1..]./*[g94*//*[g8*/Length)/*]g32*/;
    /*[g24*/}/*]g8*/
}/*]g94*//*]g24*/

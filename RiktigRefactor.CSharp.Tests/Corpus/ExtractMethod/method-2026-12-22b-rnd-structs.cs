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
readonly struct RS { public readonly int a/*[g59*/; public RS(/*]g59*/int a) { this./*[g5*/a = a; } public/*]g5*/ int Twice() => a /*[g109*/* 2/*]g109*/; public RS With(int n) => new RS(n); }
record struct Pt(/*[g44*/int/*]g44*/ /*[g118*/X, int Y) { public readonly /*[g70*/int/*]g70*/ Sum => /*[g94*/X + /*[g47*/Y; }
struct/*]g47*/ M { public int v; public/*]g118*/ int/*[g77*/[] arr;/*]g94*/ public readonly int/*]g77*/ Get() => v; /*[g55*/public readonly int Peek => v + 1; }
class /*[g4*/Holder { /*[g56*/public M m/*]g55*/;/*]g56*/ public /*[g10*/RS rs = new RS(3)/*]g4*/; public Pt pt =/*]g10*/ new Pt(1, 2/*[g63*/); public (int a, M/*]g63*/ b) tup; public int? ni/*[g28*/; public Pt?/*]g28*/ /*[g11*/np/*]g11*/; }
class P
{
    static int /*[g22*/F(int /*[g112*/n/*[g106*/)/*]g22*/ { Console.WriteLine("F" + n);/*]g106*/ return n;/*]g112*/ /*[g39*/}
    static/*]g39*/ /*[g3*/RS MakeRS(int /*[g27*/n/*]g3*/) => new RS(n)/*[g32*/;/*]g32*/
    static /*[g24*/void Main/*]g27*/()
    {/*]g24*/
        RS rs = new RS(F(1/*[g95*/))/*]g95*/;
        int t /*[g1*/= rs.Twice/*[g82*/()/*]g82*/ + rs.a + rs.With/*]g1*/(5).a /*[g30*/+/*]g30*/ MakeRS(2).Twice()/*[g104*/;
        Pt p =/*]g104*/ new Pt(F(2/*[g119*/), 3)/*[g80*/;
        Pt p2 = p /*[g17*/with/*]g17*/ { X /*[g65*/= 10 };
        var (x/*]g119*/, y) = /*[g42*/p2;
        bool eq =/*]g80*/ p/*]g65*/ == p2 || /*[g36*/p.Equals/*[g75*/(p2);/*]g42*/
        /*[g48*/string ps = p.ToString()/*]g48*/ + p2.Sum + p/*[g61*/./*]g75*/GetHashCode()/*]g36*/ /*[g66*/%/*]g66*//*]g61*/ 1;
        /*[g34*/M /*[g107*/m /*[g76*/= new M {/*]g34*/ v/*]g76*/ /*[g29*/= F(/*]g29*//*[g91*/3/*]g107*/), arr = new /*[g54*/int/*]g54*//*[g101*/[2] }/*[g115*/;
        int g =/*]g115*/ m.Get() + /*[g74*/m./*]g91*/Peek/*]g74*/ + m./*]g101*/v + m.arr[0]/*[g21*/;
        m/*[g105*/.arr/*]g21*/[1] /*[g83*/= g;
        var h = /*[g99*/new/*]g105*//*]g99*/ Holder();
        h.m/*[g73*/.v /*[g23*/=/*]g83*//*]g73*/ F(/*]g23*/4);
        h.m/*[g8*/.v++;
        h/*[g2*/.tup.b.v/*]g2*/ /*[g45*/= /*[g40*/h/*[g33*//*[g13*/.m/*[g78*/./*]g33*/v +/*]g45*/ h/*]g78*/.rs/*]g8*/.a;
        h./*]g40*/tup.a += h.tup.b.Get/*]g13*/(/*[g89*/)/*[g58*//*[g19*/;/*]g89*/
        /*[g38*/h.pt/*]g19*/./*]g58*//*]g38*/X = h.pt.Sum;
        h.ni = h.pt.X/*[g93*/;
        h./*[g84*/ni /*[g52*/+= 1/*[g31*/;
        /*[g46*/h.np =/*]g52*/ h/*]g46*//*[g111*//*[g97*/./*]g111*/pt;
        int?/*]g93*/ lifted = h/*]g97*/.ni /*[g68*/+ (h.np/*]g31*/?/*]g84*/.X ?? F/*]g68*//*[g90*/(5)/*]g90*/);
        bool has = h/*[g81*/.np./*]g81*/HasValue /*[g114*//*[g86*/&& h./*]g86*/np.Value/*[g117*/.Y/*]g117*/ == 2 && h.ni is/*]g114*/ int /*[g102*/iv && iv/*]g102*/ > 0;
        (/*[g79*//*[g9*/int a, string b) tup = (/*[g37*/F/*[g12*/(6)/*]g79*//*]g37*/,/*]g9*/ "s")/*[g53*/;
        /*[g116*/tup/*[g67*/.a++/*[g50*/;
        var/*]g116*/ tup2 = (tup/*]g53*//*]g50*/./*]g12*//*[g108*/a, tup/*]g108*/.b, c: 3.5);
        (int/*[g14*/,/*]g14*/ string/*]g67*/) tup3 = /*[g85*//*[g26*/tup;
        long ticks =/*]g85*/ new DateTime(2020, 1, 1).AddDays/*]g26*/(/*[g92*//*[g71*/t).Ticks/*]g92*/ %/*]g71*/ 7;
        TimeSpan ts = TimeSpan./*[g20*/FromSeconds(g) + TimeSpan.FromSeconds(1);
        Guid gd = default/*[g100*/;
        Console/*]g20*/.WriteLine(t /*[g72*/+/*]g72*/ " " + x + y/*]g100*/ + eq + ps + /*[g110*/g + m./*]g110*/arr[1/*[g88*/] + h/*]g88*/.m.v /*[g18*/+ h.tup +/*]g18*/ h.pt + lifted + /*[g7*/has + tup + tup2/*]g7*/ + tup3 + ticks + ts.TotalSeconds + /*[g51*/gd);
        Span<int/*]g51*/> sp = /*[g96*//*[g15*/stackalloc int[3/*]g15*/];
        sp[0] = t/*[g98*//*[g41*/; /*[g87*/sp/*]g96*//*]g41*/[/*]g98*/1] = sp[0] + /*[g62*/1/*[g57*/;/*]g62*//*]g57*/
        ReadOnlySpan<char> ros = "hello".AsSpan(1,/*]g87*/ 3);
        Console.WriteLine/*[g6*/(sp[1] +/*]g6*/ ros.Length + /*[g0*/ros.ToString/*]g0*/() + /*[g49*/sp./*]g49*/ToArray().Length)/*[g103*/;/*]g103*/
        ArraySegment<int/*[g16*/> seg =/*]g16*/ new ArraySegment<int>(m/*[g25*/./*]g25*/arr, 0, /*[g35*/1/*]g35*/);
        /*[g60*/Index idx = /*[g113*/^/*]g60*/1; Range rg = 0../*[g43*/1;
        Console.WriteLine/*]g113*/(/*[g69*/seg.Count +/*]g69*/ m.arr[idx] + m/*[g64*/.arr[rg/*]g43*/].Length);
    }
}/*]g64*/

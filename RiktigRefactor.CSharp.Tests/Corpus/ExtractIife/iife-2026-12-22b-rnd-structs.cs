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

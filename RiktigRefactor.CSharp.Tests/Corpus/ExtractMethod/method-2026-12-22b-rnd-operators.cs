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
using /*[g106*/System;/*]g106*/
class B3
{
    public int v/*[g85*/;
    public B3(int v) { /*[g88*/this/*]g85*/.v /*[g9*/= v; /*[g103*//*[g38*/}
    public/*]g9*/ static/*]g103*/ bool operator/*]g38*/ true(B3 /*[g50*/b) {/*]g50*/ Console/*[g2*/.WriteLine/*[g82*/(/*[g54*/"true? " + b/*]g88*//*]g82*/./*]g54*/v/*[g1*/); return b./*]g1*/v > 0; }
    public static bool operator/*]g2*/ false(B3 b/*[g62*/) { Console/*[g72*/./*]g62*/WriteLine/*]g72*/("false? " + b.v/*[g25*/)/*]g25*/; return b.v <= 0; }
    /*[g100*/public static B3 operator/*]g100*/ &(B3 a, B3 b) { Console.WriteLine("&"); return new /*[g21*//*[g14*/B3/*]g21*/(/*[g44*/Math./*]g44*//*]g14*/Min/*[g81*/(a/*]g81*/.v, b.v/*[g39*/)); }
    public/*]g39*/ static B3 operator |(B3 a, B3 b) { Console/*[g107*/.WriteLine/*[g11*/(/*]g11*/"|"/*[g87*/); /*[g42*/return new B3(/*]g87*/Math.Max(a./*[g76*/v, /*[g19*/b/*[g79*/./*]g107*/v/*[g32*/)/*]g76*/); }/*]g79*//*]g42*/
    public static/*]g19*/ B3 /*[g84*/operator/*]g84*/ /*[g110*/+(/*[g29*/B3 a, int/*]g110*/ n/*[g31*/) {/*]g29*/ Console.WriteLine(/*]g31*/"+int"/*[g93*/); return/*]g32*/ new B3/*]g93*/(/*[g99*/a/*]g99*/.v + /*[g91*/n)/*[g111*/; }
    public static B3 operator/*]g111*/ checked +(B3 a, B3 b) { /*[g49*/Console/*]g91*/.WriteLine("checked+")/*]g49*/; return new B3(checked(a./*[g118*/v + b.v)); }
    public static/*]g118*/ B3 operator +(B3 a/*[g43*/, B3 b) { Console.WriteLine("unchecked+");/*]g43*/ return new B3(a.v + b.v); }
    public static /*[g74*/B3/*]g74*/ /*[g119*/operator ++/*]g119*/(B3 a/*[g70*/) { /*[g65*/Console.WriteLine(/*]g70*/"++"); /*[g105*/return new B3/*]g105*//*[g77*/(a.v/*]g77*/ + 1); }
    public static implicit operator B3/*]g65*/(int n) { Console.WriteLine/*[g109*/("conv from " + /*[g58*/n/*[g30*/)/*]g109*/; return new/*]g58*/ /*[g68*/B3(n)/*[g102*/;/*]g68*/ }
    public /*[g0*/static/*]g102*/ /*[g90*/explicit/*]g30*/ /*[g27*//*[g8*/operator int(/*]g27*/B3 b/*[g94*/)/*]g8*/ { /*[g78*/Console.WriteLine(/*]g90*/"conv to int")/*]g78*/; /*[g86*//*[g5*/return/*]g0*/ b./*]g86*/v;/*]g94*/ }
    public /*[g112*//*[g80*/static/*]g80*/ explicit/*]g112*//*]g5*/ operator checked int(B3 b) { Console.WriteLine("checked conv to int"); return b.v; }
    public /*[g75*/static implicit/*]g75*/ operator string(/*[g4*/B3 /*[g66*//*[g33*/b) =>/*]g33*/ "B3:" +/*]g4*/ b.v;/*]g66*/
    public static bool operator ==(B3 a, B3 b) { Console./*[g67*/WriteLine/*]g67*/("=="); return a.v == b.v; }
    /*[g97*/public static /*[g28*/bool operator !=(B3 a, B3 b) => !(a ==/*]g28*/ b)/*[g96*/;
    /*[g98*/public override bool/*]g98*//*]g96*/ Equals/*]g97*/(object? o) => o /*[g108*/is B3 b && b.v == v;
    public /*[g34*/override int GetHashCode(/*]g34*/) =>/*]g108*/ v;
}
class P
{
    static B3 Mk(/*[g40*/int n) /*[g7*/{ Console./*]g7*/WriteLine/*[g35*/("Mk" + n/*[g115*/)/*]g35*/; return new B3(n/*]g40*//*[g60*/); }
    /*[g37*/static void/*]g115*//*]g37*/ Show(string s/*[g104*/) =>/*]g60*/ /*[g18*/Console.WriteLine(s);
    static void Main(/*[g64*/)/*]g104*/
    {
        B3 a/*]g64*/ = Mk(/*]g18*/1), b = Mk(-1);
        B3 c = a && b;
        B3 d = a /*[g101*//*[g57*/|| Mk/*[g53*/(5)/*]g57*//*]g53*/;
        if/*]g101*/ (b || /*[g59*/a && Mk(2)) Show/*[g69*/(/*]g69*/"branch");
        B3 e = a +/*]g59*/ 3;
        B3 f = checked(a + e);
        B3 g = unchecked(a + e)/*[g113*/;
        e/*]g113*/++;
        ++e;
        /*[g83*/int i /*[g117*/=/*]g83*/ (int)e +/*]g117*/ checked((int/*[g52*//*[g20*/)f)/*]g20*/;
        B3 h = i;
        string s = h;
        Show/*]g52*/(s + (a == b) + (h /*[g41*/!= g) /*[g73*/+ (/*[g46*/string/*]g41*/)/*]g73*/d + c./*[g36*/v)/*[g63*/;/*]g63*/
        /*[g10*/B3/*]g10*/? n = null;
        B3/*]g36*/ m = n ?? Mk/*]g46*/(7);
        m += /*[g24*/2;
        /*[g51*/int sh/*]g24*/ = i << 2 >> 1;
        /*[g95*/uint u = (/*]g51*/uint)/*]g95*/i;
        /*[g23*/long /*[g47*/l/*]g47*/ = u /*[g22*/+/*]g22*/ i;
        double dd /*[g116*/= i /*[g12*// /*[g16*/2 +/*]g16*/ i/*]g12*/ / 2.0/*]g23*/;
        Show(m + " " + sh + " " + l /*[g89*/+ " " +/*]g116*/ dd /*[g3*/+ /*[g61*/" " + (i >/*]g3*/ 3/*]g61*/ ? a : /*[g6*/b).v/*]g89*/ /*[g45*/+/*]g6*/ /*[g17*/" " + ~i/*]g45*/ + " " /*[g26*/+ -/*]g26*/i + " " + (i >>> 1)/*[g48*/);
        nint ni = i/*]g17*/; nuint nu/*]g48*/ = (/*[g71*/nuint)i/*]g71*/;
        decimal dec = i * 1.5m;
        char /*[g114*/ch = (char/*]g114*/)('a' + /*[g92*/i %/*]g92*/ /*[g13*/26/*[g55*/);
        Show(ni +/*]g55*/ " " + nu + " " + dec + " " /*[g56*/+/*]g13*/ ch +/*]g56*/ " " + (/*[g15*/ch + 1) + " " + (ch + "x") + " " +/*]g15*/ sizeof(long) + typeof(B3).Name + nameof(Mk));
    }
}

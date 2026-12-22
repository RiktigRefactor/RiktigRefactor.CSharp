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
using System.Collections/*[g103*/./*[g80*//*[g67*/Generic/*]g103*/;
interface INamed { string/*]g80*/ Name { get; /*[g90*/}/*]g90*/ string Greet() => "hi " /*[g113*//*[g86*/+ Name;/*]g67*/ }/*]g113*/
/*[g66*/abstract /*[g41*/class Animal : INamed
{
    static int created/*]g86*//*[g109*/;
    public static int Created =>/*]g109*/ /*[g34*/created/*[g100*/;
    /*[g21*/protected/*]g100*/ int/*]g34*/ legs =/*]g21*/ 4;/*]g41*/
    public/*]g66*/ virtual string Name => "animal";
    public event Action<string>? Spoke;
    public int this[/*[g16*/int i/*[g30*/] {/*]g30*/ get /*[g54*/{ Console/*]g54*/.WriteLine/*[g24*/(/*]g24*//*[g71*/"get[" + i /*[g78*/+ "]"/*]g16*//*[g105*/); return/*]g78*/ legs /*[g112*/* i/*]g105*/; } /*[g107*/set /*[g95*/{ Console/*]g95*/./*]g112*//*]g107*/WriteLine("set[" +/*]g71*/ i + "]"); /*[g46*/legs = /*[g74*/value; } }
    public /*[g18*/int Legs/*]g18*/ { get { Console.WriteLine/*]g46*/("get Legs"); return/*]g74*/ legs; } set /*[g17*/{ Console./*[g19*/WriteLine(/*[g87*/"set Legs")/*]g87*//*[g11*/;/*]g19*/ legs/*]g11*/ = value/*[g52*/; } }/*]g17*/
    /*[g49*/protected/*]g49*/ /*[g93*/Animal/*]g52*/() /*[g65*/{ created++; }
    public/*]g93*/ /*[g82*/virtual string /*[g83*/Speak()/*]g82*/ /*[g5*/{ Spoke/*]g83*//*]g65*//*]g5*/?.Invoke(Name); return /*[g31*/Name + /*[g48*/" speaks";/*]g48*/ }
    /*[g7*/protected void Raise(/*[g92*/string s) /*[g12*/=>/*]g12*/ Spoke/*]g92*/?./*[g56*/Invoke/*]g31*/(/*[g88*/s/*]g7*//*[g43*/)/*]g56*//*[g64*/;/*]g64*/
}
/*[g111*/class Dog/*]g111*//*]g43*/ : Animal
{
    readonly/*]g88*/ string nick/*[g117*//*[g32*/;/*]g117*/
    /*[g26*/public Dog/*]g26*/(string nick/*[g70*/) : base/*]g32*/(/*]g70*/) { this.nick = /*[g40*/nick;/*]g40*/ legs = Legs; }
    /*[g39*/public override /*[g2*/string Name/*]g2*/ => "dog " + nick;
    public /*[g115*/override/*]g39*/ string Speak()
    {
        string b = base.Speak/*[g60*/();/*]g60*/
        Legs += 1;/*]g115*/
        this[2] = this[/*[g114*/1/*]g114*/] /*[g118*/+ Legs;
        Legs++/*[g61*/;
        Raise(nick/*]g61*/ + legs);
        /*[g94*/string g =/*]g94*/ ((INamed/*[g101*/)/*]g101*/this)/*[g96*/./*[g55*/Greet(/*]g118*/)/*]g96*/;/*]g55*/
        return b + "!" + g + /*[g4*/legs + Created + ToString()!/*[g36*/.Length;
    }
    public/*]g36*/ Dog /*[g98*/Self() => this;
    public int /*[g38*/Count(/*[g81*/Func/*]g4*/<Dog/*]g81*/, int/*]g98*/> f) => /*[g28*/f(this) +/*]g28*/ f(Self/*]g38*/());
}
class /*[g79*//*[g68*/P/*]g79*/
{
    static/*]g68*/ /*[g69*/void Main()
    {
        /*[g15*/var log/*]g69*/ = new /*[g110*//*[g33*/List<string/*]g110*/>();
        /*[g102*/var d = /*[g47*/new Dog/*]g33*//*]g15*/(/*]g47*/"rex");
        /*[g13*/Action<string/*]g13*/> h /*[g73*/= s => log./*[g25*/Add/*]g102*/(/*]g25*/s/*]g73*//*[g85*/)/*]g85*/;
        d.Spoke += h;
        d.Spoke += Console/*[g8*/.WriteLine/*[g59*/;/*]g59*/
        /*[g119*/string /*[g42*/s = d./*[g1*/Speak();
        d/*[g53*//*[g35*/./*]g8*/Spoke/*]g53*/ -=/*]g42*//*]g1*/ h/*]g35*/;
        Animal a = d/*[g108*//*[g84*/;
        a/*]g84*/.Legs =/*]g119*//*]g108*/ a[/*[g58*/3] + a./*[g97*/Legs;
        a/*]g97*//*[g63*/[/*]g58*/0] /*[g45*/+= /*[g91*/2;/*]g63*/
        a.Legs/*]g91*/ *= 2;
        INamed n/*]g45*/ /*[g20*/= a;
        Console/*]g20*/.WriteLine(s + " " + /*[g23*/a.Speak(/*[g37*/) /*[g29*/+ n./*]g29*/Greet() + n.Name /*[g75*/+ /*[g76*/log.Count + d./*]g76*//*]g75*//*]g23*/Count(x => /*[g77*/x./*]g37*/Legs) + Animal/*[g14*/.Created/*]g14*//*[g104*/);
        var d2 = new/*]g104*/ Dog("fido")/*]g77*/ /*[g116*/{/*]g116*/ /*[g57*/Legs = 3, [1] = 5 }/*[g10*/;
        Console/*]g10*//*[g9*/./*]g9*/WriteLine(d2./*[g89*//*[g72*/Self/*[g51*/()./*]g51*/Self/*]g72*/(/*]g57*/)./*]g89*/Legs + (d2 as INamed)/*[g27*/?.Name + (a is Dog dd ? dd/*[g50*/./*[g106*/Name : /*[g99*/""/*]g106*/) + object/*]g50*//*[g6*/./*]g6*/ReferenceEquals/*]g99*//*]g27*//*[g62*//*[g0*/(d/*[g44*/, /*[g22*/a) + /*[g3*/d/*]g22*/.Equals(d2) +/*]g44*//*]g3*/ (d2.GetType()/*]g0*/ == typeof/*]g62*/(Dog)));
    }
}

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

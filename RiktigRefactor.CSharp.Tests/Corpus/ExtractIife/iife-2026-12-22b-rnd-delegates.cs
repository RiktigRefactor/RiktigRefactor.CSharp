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
using /*[g104*/System;
/*[g43*/using/*]g43*/ System/*]g104*/.Collections.Generic;
/*[g100*/using /*[g76*/System/*]g76*//*[g109*/.Linq;
/*[g58*/delegate int Op/*]g58*/(int a, int b = 2/*[g30*/);/*]g100*/
/*[g60*//*[g38*/class/*]g38*/ Btn { public event/*]g109*/ EventHandler? Click;/*]g60*/ public void Fire() => Click?/*]g30*//*[g35*/.Invoke(this/*[g52*/, /*[g59*/EventArgs/*]g35*/./*]g59*/Empty/*[g87*/); public int Subs =>/*]g87*//*]g52*/ /*[g91*/Click/*[g36*/?/*[g75*/./*]g91*/GetInvocationList/*]g75*/().Length /*[g103*/?? 0/*[g64*/; }
class /*[g82*/P
{
    static/*]g64*/ int /*[g111*/calls;
    static int/*]g36*/ Add/*]g111*//*]g103*/(/*[g12*/int a, int b/*[g41*/)/*]g12*/ =>/*]g82*//*]g41*/ a + b;
    static /*[g93*/void OnClick(/*[g26*/object/*[g71*/? s,/*]g26*/ EventArgs/*]g93*/ e) {/*]g71*/ /*[g98*/calls/*[g116*/++/*]g116*/; }
    int inst = /*[g66*//*[g4*/3;/*]g66*/
    int InstAdd(/*]g4*//*[g13*/int a, int b) => /*[g79*/a/*]g98*/ + b + /*[g16*/inst/*[g83*/;
    void /*[g68*/Run/*]g79*/()/*]g68*/
    {/*]g83*/
        Op /*[g107*/op/*]g13*/ = Add/*]g107*/;
        /*[g67*/Op op2 = /*[g89*//*[g10*/InstAdd;/*]g89*/
        /*[g62*//*[g28*/Op/*]g67*//*]g16*/ both =/*]g10*/ /*[g85*/op/*]g62*/ + op2;
        /*[g11*/int r/*]g85*//*]g11*/ = both(1, 2) + op(/*]g28*/5) + op2.Invoke/*[g118*/(1/*]g118*/);
        Func<int, /*[g40*/int/*]g40*/, int> f = Add;
        var g = /*[g65*/(/*[g3*/int/*]g3*/ x, /*[g22*/int/*]g65*/ y = 3) => /*[g63*/x/*]g63*/ /*[g70*/* y;
        var act = () /*[g113*/=> {/*]g70*/ calls/*]g113*//*]g22*/ += 10; }/*[g45*/;
        act();
        Delegate dl = op;
        bool same =/*]g45*/ op /*[g78*//*[g32*//*[g18*/== /*[g21*/new/*]g21*/ Op/*]g32*/(Add/*]g18*/) && op./*[g14*/Equals(/*]g78*/(Op)Add) && !ReferenceEquals(op2, (Op)InstAdd/*[g23*/)/*]g14*/ && op2 == (Op)InstAdd;
        var btn = new Btn/*[g39*/()/*]g23*/;
        btn/*]g39*//*[g0*/.Click +=/*]g0*/ OnClick;
        /*[g15*/btn.Click +=/*]g15*/ OnClick/*[g117*/;
        btn/*[g54*/.Click -= OnClick;/*]g54*/
        /*[g9*/EventHandler eh /*[g25*/= (/*]g25*/s/*]g117*/, e) => calls += 100;
        btn.Click += eh;
        btn./*[g84*/Fire()/*]g9*/;/*]g84*/
        btn/*[g57*//*[g7*/./*[g106*/Click -= eh;
        /*[g102*/var/*]g57*/ set = new HashSet/*]g102*/<Delegate/*[g50*/> { /*[g88*/op,/*]g106*/ (Op/*[g108*/)/*]g88*/Add/*]g108*//*[g19*/, f/*]g7*/, /*[g112*/op2/*]g19*//*[g24*/, (/*]g112*/Op)InstAdd }/*[g92*/;
        /*[g73*/Func/*]g92*/<int/*]g50*/> cached1 =/*]g73*/ /*[g101*/Get()/*]g24*/, /*[g94*/cached2 =/*]g101*/ Get();
        var list/*]g94*/ = new List<Func<int, int>> { x => /*[g31*/x + 1/*[g33*/,/*]g33*//*]g31*/ x => x /*[g77*/* 2/*[g55*/, Math/*[g81*//*[g17*/.Abs };/*]g77*/
        /*[g56*/int folded/*]g81*/ = /*[g80*/list./*]g56*/Aggregate(5, (acc, fn) =>/*]g17*/ /*[g110*/fn/*[g119*/(/*]g55*/acc)/*]g80*/);
        Action/*]g110*//*[g53*/</*]g53*/int> multi = null!/*]g119*/;
        multi /*[g99*/+=/*]g99*/ x => calls += x;
        multi += /*[g74*/x => calls/*]g74*/ -= 1;
        /*[g27*/multi(/*[g48*/4/*]g48*/);
        Converter/*]g27*/<int, /*[g8*/string> /*[g20*/cv = i/*]g20*/ => i.ToString(/*]g8*/);
        Predicate<string> /*[g105*/pr = string/*]g105*//*[g95*/.IsNullOrEmpty;
        Console./*[g96*/WriteLine(r/*]g96*/ + " " + /*[g72*/f(1/*[g2*/,/*]g95*/ 2) + g(2) +/*]g2*/ calls + same + btn/*]g72*//*[g42*/./*[g37*/Subs + set.Count/*]g37*/ /*[g97*/+ (/*]g97*/cached1/*]g42*/ == cached2) + ReferenceEquals(cached1, cached2) + /*[g114*//*[g69*//*[g47*/folded + /*[g44*/cv(/*[g5*/7)/*]g44*/ + /*[g1*/pr(/*]g5*//*]g1*/"") + dl./*[g49*/Method./*[g34*/Name + /*[g90*//*[g86*/(/*[g51*/both./*]g114*//*]g86*/GetInvocationList()/*]g69*//*]g51*/./*]g49*//*]g47*/Length)/*]g90*/);
    /*[g61*/}
    static/*]g61*/ Func<int> Get/*[g115*/() =>/*]g34*/ static () => 1;
    static void /*[g6*/Main()/*]g115*/ { new P(/*]g6*/).Run/*[g46*//*[g29*/();/*]g46*/ }
}/*]g29*/

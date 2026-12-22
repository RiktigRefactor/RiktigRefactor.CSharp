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

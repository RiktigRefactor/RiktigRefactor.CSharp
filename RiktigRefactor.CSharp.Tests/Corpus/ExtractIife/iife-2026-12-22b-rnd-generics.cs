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
using System.Collections.Generic;
using /*[g44*/System.Numerics;
interface IShape<TSelf> where TSelf : IShape<TSelf/*[g16*/> { static/*]g44*//*]g16*/ abstract TSelf Create(int n); static /*[g38*/virtual string Name => "shape"; int Area { get;/*]g38*/ } }
struct Sq : IShape</*[g7*/Sq> { int s/*]g7*/; public static Sq Create(int /*[g13*/n)/*]g13*/ => /*[g107*/new Sq { /*[g27*/s = n }/*]g27*/; public int Area/*]g107*/ => s * s; public static string Name => "sq"; }
class /*[g57*/Circ : IShape<Circ> { int r/*]g57*/; public static Circ Create(int n) => new Circ { r = n }; /*[g45*/public int Area => 3 * /*[g23*/r/*]g23*/ * r/*]g45*/; }
class Stack2<T> where T : notnull
{
    List<T> items = new();
    public int Count => items.Count;
    public /*[g97*/void Push(T/*]g97*/ t) { items.Add(t); }
    public T Pop/*[g113*//*[g73*/() { var t = items[^1]; items/*[g99*/./*[g111*/RemoveAt/*]g111*//*]g73*/(items.Count/*]g99*/ /*[g109*/-/*]g109*/ 1); return/*]g113*/ t; }
    public /*[g30*/U Fold/*[g85*/</*[g90*/U>(/*]g85*//*[g11*/U seed, Func/*]g11*/<U, T, U/*]g30*/> f) { foreach (var/*]g90*/ i /*[g34*/in items) seed = f(/*]g34*/seed, i); return seed; }
    public static Stack2<T> Of(params T[] xs) { var /*[g9*/s =/*]g9*/ new Stack2</*[g14*/T>()/*]g14*//*[g75*/; foreach (var x in/*]g75*/ xs/*[g69*/)/*]g69*/ s.Push(x); return s; }
/*[g32*/}
class P
{
    static int/*]g32*/ /*[g106*/F(int n) /*[g39*/{ /*[g55*//*[g50*/Console.WriteLine/*]g106*/("F" + n)/*]g39*/; return/*]g55*/ n; }
    /*[g60*/static /*[g56*/T Sum/*]g50*/</*[g66*/T>(IEnumerable/*[g35*/<T/*]g35*/> /*[g65*/xs) where T : INumber<T> {/*]g65*/ T/*]g60*//*]g56*/ acc =/*]g66*/ T.Zero; foreach (var x in xs) acc += x; return /*[g47*/acc/*]g47*/ * T.CreateChecked(2); /*[g64*/}
    static string Describe<T>/*[g59*/(int n/*]g59*/) where /*[g46*/T : IShape<T> {/*]g64*/ T t = T.Create(n);/*]g46*/ return T.Name + t.Area + typeof(T/*[g52*/).Name /*[g82*/+ default(/*]g52*/T); }
    static T/*]g82*/ /*[g101*//*[g84*/Max<T>(T/*]g84*/ a,/*]g101*/ T b) /*[g0*/where/*]g0*/ T : IComparable<T> /*[g40*/=> a.CompareTo(b) > 0 ?/*]g40*/ a : b;
    static void Swap/*[g80*/</*[g72*/T>(ref T/*]g80*/ a, ref T b) { T tmp = /*[g104*/a; a =/*]g104*/ b; b = tmp/*]g72*/; }
    /*[g1*/static U Conv/*]g1*/<T, /*[g12*/U>(T t) where T : U => t;
    static /*[g114*/T? Find<T/*]g114*/>/*[g118*/(/*]g118*/T[/*]g12*/] xs/*[g10*/, Predicate<T/*[g42*/> p/*[g93*/) where T : class { foreach (var /*[g26*/x in xs/*]g42*/) if (/*[g115*/p(/*]g10*/x)/*[g74*/) /*[g119*/return x;/*]g93*/ /*[g71*/return/*]g74*/ null; }
    static void/*]g71*/ Main/*[g88*/()/*]g26*/
    {
        Console.WriteLine/*]g119*/(/*]g115*/Sum/*[g110*//*[g33*/(new[/*]g110*//*[g89*/] /*[g63*/{/*]g33*/ F(1), 2, 3 }) + " "/*]g88*/ + Sum/*]g63*//*[g105*/(new/*[g92*/[/*]g92*/] { /*[g22*/1.5,/*]g89*/ 2.5 }/*[g49*/) /*[g8*/+ " " + Sum(/*]g22*//*]g8*/new List<long> /*[g3*/{ 5 /*[g29*/})/*]g105*/)/*]g49*//*]g29*/;
        Console./*[g76*/WriteLine(Describe/*]g76*/<Sq/*]g3*/>(F(3)) + " " + Describe<Circ>(2));
        var st = Stack2/*[g103*/<string>.Of("a", "b", "c");
        string top =/*]g103*/ st/*[g43*/.Pop();
        int /*[g5*/len =/*]g43*/ st.Fold(/*[g98*/0, (acc, s/*[g62*/) => acc/*]g5*/ /*[g78*/+ s./*]g62*/Length)/*]g78*/ + st.Count/*]g98*/;
        string mx = Max(top, /*[g53*/"bb") + Max(F(4/*[g24*/)/*]g53*/, 3) + Max</*[g58*/double>/*]g58*/(/*]g24*/1/*[g100*/, 2.5);
        int p = 1, q = /*[g96*/2/*]g96*/;
        Swap(ref p, ref /*[g15*/q);
        object/*]g15*/ /*[g37*/o/*]g100*//*]g37*/ = Conv<string, object>(mx);
        string? found = Find(new[] { "x", "yy" }, s /*[g20*/=> s.Length == 2);
        var /*[g21*/dict/*]g21*/ = new Dictionary</*[g117*/string, List</*[g54*/int>>()/*]g54*//*[g86*//*[g17*/;/*]g20*/
        /*[g108*/(/*]g17*//*[g95*/dict[/*]g117*//*]g108*/top] = new List<int>/*]g86*/()).Add(len);
        /*[g25*/if (!dict/*]g95*/./*[g68*/TryGetValue/*]g68*//*]g25*/("zz", out var lst)) lst = dict/*[g81*/[top]/*[g91*/;
        Func<int/*[g4*/, int/*]g4*/>/*]g91*/ twice = x => x * /*[g48*/2;/*]g81*//*]g48*/
        /*[g87*/Func<int, Func/*[g70*/</*]g70*/int, int>> adder = x => y => x + y/*]g87*/;
        Console.WriteLine(top + len /*[g67*/+ /*[g83*/mx + /*[g51*/p/*]g51*/ + q/*]g67*/ + o + found + lst[0] /*[g28*/+ twice(F/*]g83*/(5)) + /*[g19*/adder(1)(2) +/*]g28*/ new Stack2<int>/*[g79*/(/*]g79*/).Count)/*[g61*/;
        var kv =/*]g61*/ new KeyValuePair/*]g19*//*[g94*/</*[g116*/string, int>(/*]g116*/top, len);
        var (/*]g94*/k, /*[g6*/v/*]g6*/) = kv;
        Nullable<int> /*[g31*/ni = v;
        Lazy/*]g31*/<int/*[g36*/> lazy /*[g2*/= new/*]g36*/ Lazy/*]g2*/<int>(/*[g102*/() => 42);
        /*[g112*/Console/*]g112*//*[g41*/.WriteLine(k/*]g102*/ + /*[g77*/v + ni./*]g77*/GetValueOrDefault() + lazy./*]g41*/Value + Comparer<int>.Default.Compare(p, q) + EqualityComparer<string>.Default.Equals(k, top)/*[g18*/);
    }
}/*]g18*/

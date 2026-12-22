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
using /*[g6*/System;
using System.Globalization;
using System.Text/*]g6*//*[g31*/;
class Money /*[g74*/: IFormattable { public decimal/*]g74*/ Amt/*[g42*/; public/*]g42*/ string ToString/*[g24*/(/*]g31*/string/*]g24*/? f, IFormatProvider/*[g61*/? p) /*[g115*/{/*]g115*/ Console.WriteLine("fmt " + f); return Amt.ToString/*[g95*/(f ??/*]g95*/ "0.0"/*]g61*/, CultureInfo./*[g82*/InvariantCulture); /*[g111*/} public override /*[g109*/string ToString() {/*]g111*/ /*[g91*//*[g23*/Console./*[g103*/WriteLine/*]g91*/(/*[g69*/"plain");/*]g69*/ return/*]g103*/ "M"/*]g23*/; } }/*]g109*//*]g82*/
class P
{
    /*[g1*/static int/*]g1*/ /*[g9*/F(int /*[g17*/n) { /*[g112*//*[g65*/Console/*[g96*/.WriteLine/*]g17*/("F"/*]g112*//*]g96*/ +/*]g65*/ n); return n; }/*]g9*/
    static string Up/*[g77*/(string s) { /*[g47*/Console.WriteLine("Up " + s); return s./*]g47*/ToUpperInvariant(/*]g77*/); }
    static /*[g29*/void /*[g58*/Main/*]g58*/()
    {
        int n = /*[g68*//*[g50*/F(3)/*[g98*/;
        var/*]g98*/ m =/*]g29*/ new Money/*]g68*/ { Amt =/*]g50*/ 12.345m };
        string name = "wörld"/*[g75*/;
        string /*[g48*/a/*]g48*/ = $"n={n,5/*[g40*/:D3}/*[g41*/ m=/*[g89*/{m:/*]g41*/0.00} /*]g75*/{m} /*]g89*/{Up(name/*[g116*/)}/*[g113*/ {(/*]g116*//*]g40*/n >/*]g113*/ /*[g2*/2 ? "big"/*]g2*/ : /*[g118*/"small"/*[g11*/)} {{lit}}";
        string /*[g117*/b =/*]g11*/ $@"path\{n}\{name/*[g72*/.Length/*]g118*/}" /*[g16*/+ @"\raw"/*]g72*/ + "\t" + 'c' /*[g64*/+ n +/*]g64*/ null/*]g117*/ + 1.5.ToString(CultureInfo.InvariantCulture);
        string/*]g16*/ c = $"""
            raw {n} "quoted" /*[g25*//*[g15*/{Up("x"/*]g15*/)}
              indented
            """;
        FormattableString/*]g25*/ fs = $"{n} and /*[g114*/{/*[g104*/m}";
        string /*[g100*/d = FormattableString.Invariant($"{1234.5:N1} /*[g60*/{/*[g80*/n}/*]g114*//*]g104*/"/*]g60*//*[g85*/)/*]g85*/ /*[g99*/+ fs.ArgumentCount + fs/*]g100*/.Format/*[g66*/;
        /*[g110*/var sb/*]g110*//*]g80*/ = /*[g67*/new/*]g67*/ StringBuilder(/*[g59*/)/*]g59*/;/*]g99*/
        sb/*[g32*/.Append($"/*]g32*/sb /*[g35*/{/*]g35*/n} {/*[g90*/Up("y"/*]g66*/)}/*[g86*/"/*]g90*/).AppendLine().AppendFormat(CultureInfo.InvariantCulture, /*[g119*/"{0:F1}",/*]g119*/ 2.25);
        /*[g63*/string/*]g63*/ e = string./*]g86*/Concat(a.AsSpan(0, /*[g71*/3), b/*]g71*/./*[g76*//*[g5*/AsSpan(1,/*]g76*/ 2)) + string.Join/*]g5*/("-", n/*[g39*/, m.Amt > /*[g101*/1/*[g38*/, 'q')/*]g38*/ + string.Format("{0}{1}"/*]g101*//*]g39*/, n, name);
        string f = a + b /*[g49*/+ c;
        f +=/*]g49*/ d;
        f /*[g18*/+= e/*]g18*/ + sb/*[g102*/;
        /*[g27*/bool cmp/*]g27*/ =/*]g102*/ string.Equals/*[g87*/(name/*[g10*/, "WÖRLD",/*]g87*/ StringComparison/*]g10*/.OrdinalIgnoreCase) && name.StartsWith('w') && (object)"lit" == /*[g78*/(/*]g78*/object)"lit" && string.IsInterned(name) != null;
        char ch = name/*[g106*/[^1]; string sub = name/*[g43*/[1/*]g106*//*[g36*/..^1/*]g36*/]; int /*[g3*/idx = name.IndexOf(/*]g43*//*]g3*/"r", StringComparison./*[g22*/Ordinal)/*[g33*//*[g21*/;
        string esc =/*]g21*/ "tab\there\u00e9\x41\0end".Replace("\0", "0"/*[g84*/) + "a\\b" + /*[g62*//*[g53*/"""q"q"""/*]g53*/ +/*]g62*/ @"dq""dq";
        ReadOnlySpan/*]g22*/</*]g33*/byte> u8 = "héllo"u8/*]g84*/;
        /*[g108*/string interp2/*]g108*/ = $"{n/*[g34*/}{/*]g34*/n + /*[g13*/1/*[g57*/}/*]g13*/{$"nested {n * 2/*]g57*/}"}" + $"/*[g7*/{/*[g20*/name/*]g7*/!}"/*]g20*/ /*[g46*/+ $"{/*]g46*/(object?)null}|{n:X}|{-/*[g81*/n,-4}|";
        /*[g44*/Console.WriteLine(f./*]g44*/Length + " " + /*[g105*/f/*]g105*//*]g81*//*[g79*/./*[g94*//*[g55*//*[g54*/GetHashCode(/*]g79*//*]g54*//*[g88*//*[g73*/) %/*]g55*/ 1/*]g73*/ + /*[g56*/cmp + ch + sub/*]g88*/ + idx/*]g94*/ /*[g8*/+ esc/*]g56*//*]g8*/ + u8./*[g4*/Length + interp2 + f);
        const /*[g92*/string K1/*]g4*/ = "k1";/*]g92*/ /*[g97*/const string K2 = K1 +/*]g97*/ "k2";
        string sw = K2 switch { "k1k2" => /*[g52*/"match", _/*]g52*/ /*[g37*/=> /*[g19*/"no" };/*]g19*/
        /*[g107*/Console.WriteLine(/*]g107*//*[g28*/sw +/*]g28*/ K2/*[g93*/./*]g93*/Length + string.Intern(K2/*]g37*/ /*[g51*/+/*]g51*/ n).Length /*[g30*/+ (/*]g30*/K1 + /*[g12*/K2 == "k1k1k2") + /*[g83*/nameof(K1) /*[g14*/+/*]g12*/ nameof/*[g70*/(String/*[g26*/.Length/*]g14*/)/*[g0*/)/*]g70*//*]g0*/;
    /*[g45*/}
}/*]g83*//*]g45*//*]g26*/

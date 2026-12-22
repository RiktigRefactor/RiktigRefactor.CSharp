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

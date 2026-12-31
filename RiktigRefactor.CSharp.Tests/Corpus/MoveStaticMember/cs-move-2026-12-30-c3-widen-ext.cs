// ATTACK a Q --widen-accessibility
using System;
class P { string G(int i) => "inst"; string Pr => "inst"; public static string /*@a*/F(P p) => p.G(1) + p.Pr; }
static class X { public static string G(this P p, int i) => "ext"; extension(P p) { public string Pr => "extp"; } }
class Q { }
class M { static void Main() { Console.WriteLine(new P().G(1) + new P().Pr + (new P() is { Pr: "extp" })); Console.WriteLine(P.F(new P())); } }

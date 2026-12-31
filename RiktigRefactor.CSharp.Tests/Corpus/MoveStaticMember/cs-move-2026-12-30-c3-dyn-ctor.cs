// ATTACK a Q --widen-accessibility
using System;
class P { public string S; P(int i) { S = "int"; } public P(long i) { S = "long"; } public static P /*@a*/F() => new P(1); }
class Q { }
class M { static void Main() { dynamic d = 1; Console.WriteLine(new P(d).S); Console.WriteLine(P.F().S); } }

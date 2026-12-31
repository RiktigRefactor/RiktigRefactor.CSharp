// ATTACK a Q --widen-accessibility
using System;
class P { string H(int i) => "int"; public string H(long i) => "long"; public static string /*@a*/F(P p) => p.H(1); }
class Q { }
class M { static void Main() { dynamic d = new P(); Console.WriteLine(d.H(1)); Console.WriteLine(P.F(new P())); } }

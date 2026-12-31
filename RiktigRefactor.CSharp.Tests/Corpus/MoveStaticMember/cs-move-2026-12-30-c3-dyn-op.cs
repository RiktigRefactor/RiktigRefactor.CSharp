// ATTACK a Q --widen-accessibility
using System;
class P { int this[int i] => 1; public int this[long i] => 2; public static int /*@a*/F(P p) => p[1]; }
class Q { }
class M { static void Main() { dynamic d = new P(); Console.WriteLine(d[1]); Console.WriteLine(P.F(new P())); } }

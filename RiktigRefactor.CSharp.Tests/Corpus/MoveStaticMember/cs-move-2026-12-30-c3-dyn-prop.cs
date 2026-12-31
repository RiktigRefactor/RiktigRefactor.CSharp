// ATTACK a Q --widen-accessibility
using System;
class B { public int X = 1; } class P : B { new int X = 2; public static int /*@a*/F(P p) => p.X; }
class Q { }
class M { static object Get() => new P(); static void Main() { dynamic d = Get(); Console.WriteLine(d.X); Console.WriteLine(P.F(new P())); } }

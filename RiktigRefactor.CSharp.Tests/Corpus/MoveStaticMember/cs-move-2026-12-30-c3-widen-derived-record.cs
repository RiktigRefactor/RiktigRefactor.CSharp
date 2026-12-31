// ATTACK a Q --widen-accessibility
using System;
record P { int X => 5; public static int /*@a*/F(P p) => p.X; } record D(int Y) : P; record D2 : P { public int X = 3; }
class Q { }
class M { static void Main() { Console.WriteLine(new P()); Console.WriteLine(new D(1)); Console.WriteLine(new D2()); Console.WriteLine(P.F(new D2())); } }

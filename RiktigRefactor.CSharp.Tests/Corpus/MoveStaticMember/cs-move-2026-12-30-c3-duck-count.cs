// ATTACK a Q --widen-accessibility
using System;
class P { int Length => 3; public int Count => 4; public int this[int i] => i; public static int /*@a*/F(P p) => p.Length; }
class Q { }
class M { static void Main() { Console.WriteLine(new P()[^1]); Console.WriteLine(new P() is [_, _, _, _]); Console.WriteLine(P.F(new P())); } }

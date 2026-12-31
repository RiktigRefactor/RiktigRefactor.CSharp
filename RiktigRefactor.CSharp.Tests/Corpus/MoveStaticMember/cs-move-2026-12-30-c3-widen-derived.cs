// ATTACK a Q --widen-accessibility
using System;
class Outer { static string H() => "outer"; class D : P { public static string T() => H(); } static void Main() { Console.WriteLine(D.T() + P.F()); } }
class P { static string H() => "P"; public static string /*@a*/F() => H(); }
class Q { }

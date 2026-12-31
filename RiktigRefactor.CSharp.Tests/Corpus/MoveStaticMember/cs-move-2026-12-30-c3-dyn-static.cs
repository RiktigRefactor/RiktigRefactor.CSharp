// ATTACK a Q --widen-accessibility
using System;
class P { static string H(int i) => "int"; public static string H(long i) => "long"; public static string /*@a*/F() => H(1); }
class Q { }
class M { static void Main() { dynamic d = 1; Console.WriteLine(P.H(d)); Console.WriteLine(P.F()); } }

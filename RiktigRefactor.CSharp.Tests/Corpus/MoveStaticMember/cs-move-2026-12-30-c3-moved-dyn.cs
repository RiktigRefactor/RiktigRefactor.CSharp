// ATTACK a Q --widen-accessibility
using System;
class P { static string /*@a*/F(int x) => "P"; public static string G() => F(1); }
class Q { public static string F(long x) => "Q"; }
class M { static void Main() { object o = 1; Console.WriteLine(Q.F((dynamic)o)); Console.WriteLine(P.G()); } }

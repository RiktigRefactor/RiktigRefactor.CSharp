// ATTACK a Q
using System;
class P { public static string /*@a*/F(int x) => "P"; static void Main() { dynamic d = 1; Console.WriteLine(Q.F(d)); Console.WriteLine(F(1)); } }
class Q { public static string F(object x) => "Q"; }

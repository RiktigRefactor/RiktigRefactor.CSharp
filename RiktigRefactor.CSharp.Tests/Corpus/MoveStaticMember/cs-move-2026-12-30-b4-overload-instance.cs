// ATTACK a Q
using System;
class P { public static string /*@a*/F(object x) => "P"; static void Main() { Console.WriteLine(F(1)); Console.WriteLine(new Z().G()); } }
class B { public string F(long x) => "B"; } class Q : B { } class Z : Q { public string G() => F((short)2); }

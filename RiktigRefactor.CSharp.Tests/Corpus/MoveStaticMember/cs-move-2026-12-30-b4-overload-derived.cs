// ATTACK a Q
using System;
class P { public static string /*@a*/F(int x) => "P"; static void Main() { Console.WriteLine(F(1)); Console.WriteLine(Z.F((byte)1) + new Z().G()); } }
class B { public static string F(long x) => "B"; } class Q : B { } class Z : Q { public string G() => F((short)2); }

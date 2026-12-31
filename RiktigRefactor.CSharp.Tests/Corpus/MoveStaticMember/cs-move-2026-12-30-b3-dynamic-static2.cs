// ATTACK a Q
using System;
class P { public static string /*@a*/F(int x) => "P"; static string Call(object o) { dynamic d = o; return d.F(1); } static void Main() { try { Console.WriteLine(Call(new Z())); } catch (Exception e) { Console.WriteLine(e.GetType()); } Console.WriteLine(F(1)); } }
class Q { } class Z : Q { public string F(long x) => "Q"; }

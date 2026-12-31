// ATTACK a Q
using System;
class P { public static string /*@a*/F() => "P"; static void Main() { dynamic d = new Q(); try { var x = d.F; Console.WriteLine(x); } catch (Exception e) { Console.WriteLine(e.GetType().Name); } Console.WriteLine(F()); } }
class Q { } class Z : Q { }

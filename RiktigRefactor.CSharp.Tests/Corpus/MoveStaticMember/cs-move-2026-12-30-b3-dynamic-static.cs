// ATTACK a Q
using System;
class P { public static string /*@a*/F(int x) => "P"; static void Main() { dynamic d = new Q(); try { Console.WriteLine(d.F(1)); } catch (Exception e) { Console.WriteLine(e.GetType()); } Console.WriteLine(F(1)); } }
class Q { public string F(long x) => "Q"; }

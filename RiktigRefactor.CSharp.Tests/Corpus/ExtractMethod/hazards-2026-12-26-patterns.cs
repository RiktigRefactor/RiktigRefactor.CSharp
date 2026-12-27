// ATTACK a Pulled
// ATTACK b Pulled
// ATTACK c Pulled
// ATTACK d Pulled
using System; using System.Collections.Generic;
class Nd { public int V; public Nd L; public void Deconstruct(out int v, out Nd l) { Console.WriteLine("dec"); v = V; l = L; } }
class P { static int F(object o) { if (/*[a*/o is Nd { V: > 0 } n/*]a*/ && /*[b*/n.L is null/*]b*/) return 1; if (o is Nd (var v, not null) && /*[c*/v < 0/*]c*/) return v; return /*[d*/o switch { Nd m when m.V == 0 => m.V + 5, string s => s.Length, _ => throw new Exception("none") }/*]d*/; }
 static void Main() { Console.WriteLine(F(new Nd { V = 1 })); Console.WriteLine(F(new Nd { V = -2, L = new Nd() })); Console.WriteLine(F(new Nd())); Console.WriteLine(F("abc")); try { F(3); } catch (Exception e) { Console.WriteLine(e.Message); } } }

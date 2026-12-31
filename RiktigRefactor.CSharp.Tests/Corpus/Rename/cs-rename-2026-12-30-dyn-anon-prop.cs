// ATTACK a Total
using System;
class C { public int /*@a*/Count = 4; } class P { static void Main() { var c = new C(); dynamic d = new { c.Count }; Console.WriteLine(d.Count); } }
